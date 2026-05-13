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
        public async Task<ExecResult> GetNetWorkInfo()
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

        #region Attachment

        /// <summary>
        /// 上传附件
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult Upload(IFormFile file)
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
        public ExecResult Download(string relativeFileName)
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

        #region License

        /// <summary>
        /// 上传授权文件
        /// </summary>
        /// <param name="licenseFile"></param>
        /// <returns></returns>
        [HttpPost]
        public ExecResult UploadLicenseFile(IFormFile licenseFile)
        {
            // ��Ȩ�ļ����·���ϼ�Ŀ¼
            var serverPath = Path.Combine(_HostingEnvironment.ContentRootPath, "Upload", "License");

            //��ȡ�ļ���
            string fileName = licenseFile.FileName;

            // ��Ȩ�ļ����·��
            var filePath = Path.Combine(serverPath, fileName);

            //�ж���Ȩ�ļ����·���ϼ�Ŀ¼�Ƿ����
            if (!Directory.Exists(serverPath))
            {
                Directory.CreateDirectory(serverPath);
            }

            //��ȡ��Ȩ�ļ���·���µ������ļ�
            var directoryInfo = new DirectoryInfo(serverPath);

            //ɾ���ɵ���Ȩ�ļ�
            var oldFileInfos = directoryInfo.GetFiles();
            if (oldFileInfos != null && oldFileInfos.Count() > 0)
            {
                foreach (var oldFileInfo in oldFileInfos)
                {
                    oldFileInfo.Delete();
                }
            }

            //�ϴ���Ȩ�ļ�
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                var licenseStruct = LicenseHelper.GetLicenseStruct(licenseFile.OpenReadStream());
                licenseFile.CopyTo(stream);
            }

            if (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS())
            {
                var fileInfo = new FileInfo(filePath);
                //����Ϊ�������߿ɶ�д����������û�ֻ��
                fileInfo.UnixFileMode = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.GroupRead | UnixFileMode.OtherRead;
            }

            return ExecResult.Success(new { licenseKey = fileName, message = "��Ȩ�ļ��ϴ��ɹ�" });
        }

        /// <summary>
        /// 获取授权文件信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetLicenseInfo()
        {
            LicenseHelper.LicenseStruct licenseStruct = new LicenseHelper.LicenseStruct();
            var serverPath = Path.Combine(_HostingEnvironment.ContentRootPath, "Upload", "License");
            if (!Directory.Exists(serverPath))
                throw new BusinessException("No License");

            var directoryInfo = new DirectoryInfo(serverPath);
            var fileInfos = directoryInfo.GetFiles();
            if (fileInfos != null && fileInfos.Count() > 0)
            {
                var licenseFile = fileInfos.Last();
                var licenseKey = System.IO.Path.GetFileNameWithoutExtension(licenseFile.FullName);

                if (licenseStruct == null)
                    licenseStruct = new LicenseHelper.LicenseStruct();

                var filePath = Path.Combine(serverPath, $"{licenseKey}.lic");
                if (!System.IO.File.Exists(filePath))
                    throw new Exception("No License");

                licenseStruct = LicenseHelper.GetLicenseStruct(filePath);
            }
            else
            {
                throw new BusinessException("No License");
            }

            return ExecResult.Success(licenseStruct);
        }

        #endregion

        /// <summary>
        /// ��ȡ��ǰ����ʱ��
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetNow()
        {
            var now = DateTime.Now;
            return ExecResult.Success(now);

        }

        /// <summary>
        /// ��ȡ��ǰUTCʱ��
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult GetUtcNow()
        {
            var utcNow = DateTime.UtcNow;
            return ExecResult.Success(utcNow);

        }

        /// <summary>
        /// ��ȡCPUID
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ExecResult GetCPUID()
        {
            ManagementObjectSearcher searcher =
                       new ManagementObjectSearcher("select * from Win32_Processor");

            string cpuIds = string.Empty;
            List<ManagementObject> managementObjects = searcher.Get().ToDynamicList<ManagementObject>();

            return ExecResult.Success(managementObjects.Select(p => p["ProcessorId"]).FirstOrDefault());
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult SendMail(string target, string title, string content)
        {
            var fromAddress = new MailAddress("your-email@example.com", "Your Name");
            var toAddressObj = new MailAddress(target);

            var smtp = new SmtpClient
            {
                Host = "smtp.example.com", // SMTP��������ַ
                Port = 587, // SMTP�������˿ڣ�����587��ͨ������TLS����465��SSL��
                EnableSsl = true, // ���ʹ��SSL����Ϊtrue�����ʹ��TLS����Ϊfalse
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("your-email@example.com", "your-email-password") // SMTP�������û���������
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
