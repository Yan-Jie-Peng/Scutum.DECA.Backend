using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class ServerService : IServerService
    {
        private readonly ScutumContext _DbContext;
        private readonly IConfiguration _Configuration;
        private readonly IHostApplicationLifetime _HostApplicationLifetime;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        private static object obj = new object();

        public ServerService(ScutumContext context, IConfiguration configuration, IHostApplicationLifetime hostApplicationLifetime, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Configuration = configuration;
            _HostApplicationLifetime = hostApplicationLifetime;
            _Appsetting = settings;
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
                    IPv6 = v6UnicastAddress.Address.ToString(),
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
                throw new BusinessException("IP��ַ�������������");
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
    }
}
