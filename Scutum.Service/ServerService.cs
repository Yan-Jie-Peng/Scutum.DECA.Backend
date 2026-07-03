using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Npgsql;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class ServerService : IServerService
    {
        private const string BackupFileExtension = ".dump";
        private const string DatabaseStorageStrategySection = "DatabaseStorageStrategy";

        private readonly IConfiguration _Configuration;
        private readonly IHostApplicationLifetime _HostApplicationLifetime;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly ILogger<ServerService> _Logger;

        private static readonly object BackupLock = new object();

        public ServerService(
            IConfiguration configuration,
            IHostApplicationLifetime hostApplicationLifetime,
            IOptions<AppSettingArgs> settings,
            ILogger<ServerService> logger)
        {
            _Configuration = configuration;
            _HostApplicationLifetime = hostApplicationLifetime;
            _Appsetting = settings;
            _Logger = logger;
        }

        public Task<NetworkInfoDto> GetNetWorkInfo()
        {
            var result = new NetworkInfoDto();
            var nic = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(p => p.OperationalStatus == OperationalStatus.Up &&
                (p.NetworkInterfaceType == NetworkInterfaceType.Ethernet || p.NetworkInterfaceType == NetworkInterfaceType.Wireless80211));

            if (nic != null)
            {
                var currentUnicastAddress = nic.GetIPProperties().UnicastAddresses.FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                var v6UnicastAddress = nic.GetIPProperties().UnicastAddresses.FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6);

                result = new NetworkInfoDto()
                {
                    IPAddress = currentUnicastAddress.Address.ToString(),
                    SubNetMask = currentUnicastAddress.IPv4Mask.ToString(),
                    Gateway = nic.GetIPProperties().GatewayAddresses.FirstOrDefault()?.Address.ToString(),
                    IPv4 = currentUnicastAddress.Address.ToString(),
                    IPv6 = v6UnicastAddress?.Address.ToString(),
                    SSId = nic.Description
                };
            }

            return Task.FromResult(result);
        }

        public Task SetNetWorkInfo(NetworkInfoDto networkInfo)
        {
            if (string.IsNullOrWhiteSpace(networkInfo.IPAddress)
                || string.IsNullOrWhiteSpace(networkInfo.SubNetMask))
            {
                throw new BusinessException("IP地址格式不正确");
            }

            var NetworkInterfaceInfo = NetworkInterface.GetAllNetworkInterfaces()
                .Where(p => p.OperationalStatus == OperationalStatus.Up
                && (p.NetworkInterfaceType == NetworkInterfaceType.Ethernet || p.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                .FirstOrDefault();


            var unicastAddress = NetworkInterfaceInfo.GetIPProperties().UnicastAddresses
                .FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);

            string ethernetName = NetworkInterfaceInfo.Description;
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "bash",
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (System.Diagnostics.Process process = System.Diagnostics.Process.Start(startInfo))
            {
                using (StreamWriter sw = process.StandardInput)
                {
                    sw.WriteLine($"ip addr del {unicastAddress.Address}/{unicastAddress.IPv4Mask} dev {ethernetName}");
                    sw.WriteLine($"ip addr add {networkInfo.IPAddress}/{networkInfo.SubNetMask} dev {ethernetName}");
                    sw.WriteLine($"ip route del default dev {ethernetName}");
                    sw.WriteLine($"sudo ip route add default via {networkInfo.Gateway} dev {ethernetName}");
                    sw.WriteLine("exit");
                }
                process.WaitForExit();
            }

            _HostApplicationLifetime.StopApplication();
            return Task.CompletedTask;
        }

        public Task<DatabaseStorageStrategyDto> GetDatabaseStorageStrategy()
        {
            return Task.FromResult(LoadDatabaseStorageStrategy());
        }

        public Task SetDatabaseStorageStrategy(DatabaseStorageStrategyDto strategy)
        {
            if (strategy?.BackupStrategy == null || strategy.PreservationStrategy == null)
                throw new BusinessException("备份策略配置不完整");

            if (strategy.BackupStrategy.IntervalDays <= 0)
                throw new BusinessException("备份间隔天数必须大于0");

            if (strategy.PreservationStrategy.RetentionDays <= 0)
                throw new BusinessException("备份保留天数必须大于0");

            if (!string.IsNullOrWhiteSpace(strategy.BackupStrategy.StartDateTime)
                && !DateTime.TryParse(strategy.BackupStrategy.StartDateTime, out _))
            {
                throw new BusinessException("生效开始日期格式不正确");
            }

            if (!string.IsNullOrWhiteSpace(strategy.BackupStrategy.EndDateTime)
                && !DateTime.TryParse(strategy.BackupStrategy.EndDateTime, out _))
            {
                throw new BusinessException("生效结束日期格式不正确");
            }

            SaveDatabaseStorageStrategy(strategy);
            return Task.CompletedTask;
        }

        private DatabaseStorageStrategyDto LoadDatabaseStorageStrategy()
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(filePath))
                throw new BusinessException("未找到配置文件 appsettings.json");

            JObject config;
            try
            {
                var json = File.ReadAllText(filePath);
                config = JObject.Parse(json, new JsonLoadSettings { CommentHandling = CommentHandling.Ignore });
            }
            catch (Exception ex)
            {
                throw new BusinessException($"配置文件格式错误：{ex.Message}");
            }

            var section = config[DatabaseStorageStrategySection];
            if (section == null)
                throw new BusinessException($"未配置 {DatabaseStorageStrategySection}");

            DatabaseStorageStrategyDto strategy;
            try
            {
                strategy = section.ToObject<DatabaseStorageStrategyDto>();
            }
            catch (Exception ex)
            {
                throw new BusinessException($"数据库备份策略配置格式错误：{ex.Message}");
            }

            if (strategy?.BackupStrategy == null || strategy.PreservationStrategy == null)
                throw new BusinessException("数据库备份策略配置不完整");

            return strategy;
        }

        public Task ExecuteScheduledDatabaseBackup()
        {
            var strategy = LoadDatabaseStorageStrategy();
            var backupStrategy = strategy.BackupStrategy;
            var now = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(backupStrategy.StartDateTime)
                && DateTime.TryParse(backupStrategy.StartDateTime, out var startDate)
                && now.Date < startDate.Date)
            {
                _Logger.LogInformation("数据库自动备份：未到执行间隔或不在有效期内，跳过");
                return Task.CompletedTask;
            }

            if (!string.IsNullOrWhiteSpace(backupStrategy.EndDateTime)
                && DateTime.TryParse(backupStrategy.EndDateTime, out var endDate)
                && now.Date > endDate.Date)
            {
                _Logger.LogInformation("数据库自动备份：未到执行间隔或不在有效期内，跳过");
                return Task.CompletedTask;
            }

            var intervalDays = backupStrategy.IntervalDays > 0 ? backupStrategy.IntervalDays : 7;
            if (!string.IsNullOrWhiteSpace(backupStrategy.LastBackupDateTime)
                && DateTime.TryParse(backupStrategy.LastBackupDateTime, out var lastBackup)
                && (now - lastBackup).TotalDays < intervalDays)
            {
                _Logger.LogInformation("数据库自动备份：未到执行间隔或不在有效期内，跳过");
                return Task.CompletedTask;
            }

            RunDatabaseBackup(strategy);
            return Task.CompletedTask;
        }

        public Task<string> BackupDatabaseNow()
        {
            var strategy = LoadDatabaseStorageStrategy();
            var backupFilePath = RunDatabaseBackup(strategy);
            return Task.FromResult(backupFilePath);
        }

        public Task<List<DatabaseBackupFileDto>> GetDatabaseBackupFiles()
        {
            var strategy = LoadDatabaseStorageStrategy();
            var backupDir = ResolveBackupDirectory(strategy.BackupStrategy.BackupFilePath);
            if (!Directory.Exists(backupDir))
                return Task.FromResult(new List<DatabaseBackupFileDto>());

            var files = Directory.GetFiles(backupDir, $"*{BackupFileExtension}")
                .Select(filePath =>
                {
                    var fileInfo = new FileInfo(filePath);
                    return new DatabaseBackupFileDto
                    {
                        FileName = fileInfo.Name,
                        FilePath = fileInfo.FullName,
                        FileSize = fileInfo.Length,
                        CreatedTime = fileInfo.CreationTime
                    };
                })
                .OrderByDescending(f => f.CreatedTime)
                .ToList();

            return Task.FromResult(files);
        }

        private string RunDatabaseBackup(DatabaseStorageStrategyDto strategy)
        {
            lock (BackupLock)
            {
                var backupStrategy = strategy.BackupStrategy;
                var preservationStrategy = strategy.PreservationStrategy;
                var backupDir = ResolveBackupDirectory(backupStrategy.BackupFilePath);

                if (!Directory.Exists(backupDir))
                    Directory.CreateDirectory(backupDir);

                var connectionString = _Appsetting.Value.RdbmsConnectionString
                    ?? _Configuration["AppSettings:RdbmsConnectionString"];
                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new BusinessException("数据库连接字符串未配置");

                var builder = new NpgsqlConnectionStringBuilder(connectionString);
                if (string.IsNullOrWhiteSpace(builder.Database))
                    throw new BusinessException("数据库连接字符串中未指定数据库名");

                var fileName = $"scutum_{DateTime.Now:yyyyMMdd_HHmmss}{BackupFileExtension}";
                var outputPath = Path.Combine(backupDir, fileName);

                _Logger.LogInformation("开始数据库备份，输出文件：{OutputPath}", outputPath);

                var startInfo = new ProcessStartInfo
                {
                    FileName = "pg_dump",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                startInfo.ArgumentList.Add("-h");
                startInfo.ArgumentList.Add(builder.Host ?? "localhost");
                startInfo.ArgumentList.Add("-p");
                startInfo.ArgumentList.Add((builder.Port > 0 ? builder.Port : 5432).ToString());
                startInfo.ArgumentList.Add("-U");
                startInfo.ArgumentList.Add(builder.Username ?? "postgres");
                startInfo.ArgumentList.Add("-F");
                startInfo.ArgumentList.Add("c");
                startInfo.ArgumentList.Add("-f");
                startInfo.ArgumentList.Add(outputPath);
                startInfo.ArgumentList.Add(builder.Database);

                if (!string.IsNullOrEmpty(builder.Password))
                    startInfo.Environment["PGPASSWORD"] = builder.Password;

                using var process = Process.Start(startInfo);
                if (process == null)
                    throw new BusinessException("无法启动 pg_dump 进程，请确认已安装 PostgreSQL 客户端工具");

                var stderr = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    _Logger.LogError("pg_dump 执行失败，退出码 {ExitCode}，错误：{Error}", process.ExitCode, stderr);
                    throw new BusinessException($"数据库备份失败：{stderr}");
                }

                if (!File.Exists(outputPath) || new FileInfo(outputPath).Length == 0)
                    throw new BusinessException("数据库备份失败，未生成有效备份文件");

                if (preservationStrategy.RetentionDays > 0)
                {
                    var expireTime = DateTime.Now.AddDays(-preservationStrategy.RetentionDays);
                    foreach (var filePath in Directory.GetFiles(backupDir, $"*{BackupFileExtension}"))
                    {
                        var fileInfo = new FileInfo(filePath);
                        if (fileInfo.CreationTime < expireTime)
                            fileInfo.Delete();
                    }
                }

                backupStrategy.LastBackupDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                if (string.IsNullOrWhiteSpace(backupStrategy.BackupFilePath))
                    backupStrategy.BackupFilePath = backupDir;

                SaveDatabaseStorageStrategy(strategy);
                _Logger.LogInformation("数据库备份完成：{OutputPath}", outputPath);
                return outputPath;
            }
        }

        private static string ResolveBackupDirectory(string configuredPath)
        {
            if (!string.IsNullOrWhiteSpace(configuredPath))
                return configuredPath;

            return Path.Combine(AppContext.BaseDirectory, "Backup", "Database");
        }

        private void SaveDatabaseStorageStrategy(DatabaseStorageStrategyDto strategy)
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(filePath))
                throw new BusinessException("未找到配置文件 appsettings.json");

            JObject config;
            try
            {
                var json = File.ReadAllText(filePath);
                config = JObject.Parse(json, new JsonLoadSettings { CommentHandling = CommentHandling.Ignore });
            }
            catch (Exception ex)
            {
                throw new BusinessException($"配置文件格式错误：{ex.Message}");
            }

            config[DatabaseStorageStrategySection] = JObject.FromObject(strategy);
            File.WriteAllText(filePath, config.ToString(Formatting.Indented));
        }
    }
}
