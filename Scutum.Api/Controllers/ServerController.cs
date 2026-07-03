using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Management;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 日志、版本、附件、系统模块、系统功能、菜单、编码规则接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Server")]
    public class ServerController : ControllerBase
    {
        private readonly IServerService _Server;
        private readonly Microsoft.Extensions.Hosting.IHostEnvironment _HostingEnvironment;
        private readonly IIoT.DataSupervisor _DataSupervisor;
        private readonly IHttpContextAccessor _HttpContextAccessor;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ServerController(IServerService server, Microsoft.Extensions.Hosting.IHostEnvironment hostingEnvironment, IIoT.DataSupervisor dataSupervisor)
        {
            _Server = server;
            _HostingEnvironment = hostingEnvironment;
            _DataSupervisor = dataSupervisor;
        }

        #region NetWork

        /// <summary>
        /// 获取网络信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ExecResult<NetworkInfoDto>> GetNetWorkInfo()
        {
            var result = await _Server.GetNetWorkInfo();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存网络信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ExecResult> SaveNetWorkInfo(NetworkInfoDto networkInfo)
        {
            await _Server.SetNetWorkInfo(networkInfo);
            return ExecResult.Success();
        }

        #endregion

        #region DatabaseBackup

        /// <summary>
        /// 获取数据库备份策略
        /// </summary>
        [HttpPost]
        public async Task<ExecResult<DatabaseStorageStrategyDto>> GetDatabaseStorageStrategy()
        {
            var result = await _Server.GetDatabaseStorageStrategy();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 保存数据库备份策略
        /// </summary>
        [HttpPost]
        public async Task<ExecResult> SetDatabaseStorageStrategy([FromBody] DatabaseStorageStrategyDto strategy)
        {
            await _Server.SetDatabaseStorageStrategy(strategy);
            return ExecResult.Success();
        }

        /// <summary>
        /// 立即执行数据库备份
        /// </summary>
        [HttpPost]
        public async Task<ExecResult<string>> BackupDatabaseNow()
        {
            var result = await _Server.BackupDatabaseNow();
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 获取数据库备份文件列表
        /// </summary>
        [HttpPost]
        public async Task<ExecResult<List<DatabaseBackupFileDto>>> GetDatabaseBackupFiles()
        {
            var result = await _Server.GetDatabaseBackupFiles();
            return ExecResult.Success(result);
        }

        #endregion

        #region Attachment

        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult<string> Upload(IFormFile file)
        {
            var filename = file.FileName;
            byte[] bytes = null;
            var dicToken = "";

            var extensionName = Path.GetExtension(filename).Trim();
            var fname = file.FileName.Split(".")[0] + DateTime.Now.ToString("HHssmm") + extensionName;
            var ServerPath = _HostingEnvironment.ContentRootPath + @"/Upload/Attachment/" + DateTime.Now.ToString("yyyy-MM-dd");
            var filePath = ServerPath + $@"/{fname}";
            if (!Directory.Exists(ServerPath))
            {
                Directory.CreateDirectory(ServerPath);
            }
            FileInfo fileinfo = new FileInfo(filename);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }
            using (System.IO.FileStream fs = new System.IO.FileStream(filePath, FileMode.Open))
            {
                bytes = new byte[fs.Length];
                fs.Read(bytes, 0, System.Convert.ToInt32(fs.Length));
            }

            return ExecResult.Success("/Upload/Attachment/" + DateTime.Now.ToString("yyyy-MM-dd") + "/" + fname);
        }

        /// <summary>
        /// 下载附件
        /// </summary>
        /// <param name="relativeFileName"></param>
        /// <returns></returns>
        [HttpGet]
        public ExecResult<byte[]> Download(string relativeFileName)
        {
            var sServerDirectory = System.Configuration.ConfigurationManager.AppSettings["AttachmentDirectory"];
            if (!Directory.Exists(sServerDirectory))
            {
                throw new Exception("�ļ�Ŀ¼" + sServerDirectory + "�����ڡ�");
            }

            var sServerFileName = sServerDirectory + @"\" + relativeFileName;
            byte[] bFileContain = null;

            if (System.IO.File.Exists(sServerFileName))
                using (var fs = new FileStream(sServerFileName, FileMode.Open, FileAccess.Read))
                {
                    bFileContain = new byte[fs.Length];
                    fs.Read(bFileContain, 0, Convert.ToInt32(fs.Length));
                    fs.Close();
                }
            else
                bFileContain = new byte[0];

            return ExecResult.Success(bFileContain);
        }

        #endregion


        [HttpPost]
        [AllowAnonymous]
        public ExecResult<System.DateTime> GetNow()
        {
            var now = DateTime.Now;
            return ExecResult.Success(now);

        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<System.DateTime> GetUtcNow()
        {
            var utcNow = DateTime.UtcNow;
            return ExecResult.Success(utcNow);

        }

        [HttpGet]
        public ExecResult<object> GetCPUID()
        {
            ManagementObjectSearcher searcher =
                       new ManagementObjectSearcher("select * from Win32_Processor");

            string cpuIds = string.Empty;
            List<ManagementObject> managementObjects = searcher.Get().ToDynamicList<ManagementObject>();

            return ExecResult.Success<object>(managementObjects.Select(p => p["ProcessorId"]).FirstOrDefault());
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SendMail(string target, string title, string content)
        {
            var fromAddress = new MailAddress("your-email@example.com", "Your Name");
            var toAddressObj = new MailAddress(target);

            var smtp = new SmtpClient
            {
                Host = "smtp.example.com", 
                Port = 587, 
                EnableSsl = true, 
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("your-email@example.com", "your-email-password") 
            };

            using (var message = new MailMessage(fromAddress, toAddressObj)
            {
                Subject = title,
                Body = content
            })
            {
                smtp.Send(message);
            }
            return ExecResult.Success();
        }
    }
}
