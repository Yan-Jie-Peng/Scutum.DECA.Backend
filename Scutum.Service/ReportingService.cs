using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HslCommunication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;
using static FastExpressionCompiler.ImTools.FHashMap;

namespace Scutum.Service
{
    public class ReportingService : IReportingService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly Microsoft.Extensions.Hosting.IHostEnvironment _HostingEnvironment;

        public ReportingService(ScutumContext context, IOptions<AppSettingArgs> settings, Microsoft.Extensions.Hosting.IHostEnvironment hostingEnvironment)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HostingEnvironment = hostingEnvironment;
        }

        #region 数据源

        public Dictionary<string, string> GetDataSourceList()
        {
            //此处提供打印模板需要的数据源类型，按实际需要在此添加
            Dictionary<string, string> dsList = new Dictionary<string, string>();
            dsList.Add(nameof(InventoryDto), "Inventory");
            dsList.Add(nameof(EqDto), "Equipment");
            return dsList;
        }

        #endregion

        #region 打印模板

        public void CreatePrintTemplate(PrintTemplateDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 检查打印模板名称是否重复
                    if (_DbContext.PrintTemplate.Any(a => a.PrintTemplateName == entity.PrintTemplateName))
                        throw new BusinessException("打印模板名称重复，请检查");

                    // 创建PrintTemplate
                    var model = new PrintTemplate()
                    {
                        PrintTemplateId = 0,
                        PrintTemplateName = entity.PrintTemplateName,
                        DataSourceName = entity.DataSourceName,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.PrintTemplate.Add(model);
                    _DbContext.SaveChanges();

                    if (!string.IsNullOrEmpty(entity.ServerPath))
                    {
                        _DbContext.Attachment.Add(new Attachment()
                        {
                            AttachmentId = 0,
                            SourceType = "PrintTemplate",
                            SourceId = model.PrintTemplateId,
                            ServerPath = entity.ServerPath,
                            FileType = Path.GetExtension(entity.ServerPath),
                            FileName = Path.GetFileNameWithoutExtension(entity.ServerPath),
                            FileMD5 = "",
                            ServerFileName = Path.GetFileNameWithoutExtension(entity.ServerPath),
                            UploadDateTime = DateTime.Now,
                            Memo = entity.Memo ?? "",
                        });

                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdatePrintTemplate(PrintTemplateDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断打印模板是否存在
                    var model = _DbContext.PrintTemplate.FirstOrDefault(a => a.PrintTemplateId == entity.PrintTemplateId);
                    if (model == null)
                        throw new BusinessException("打印模板不存在，请检查");

                    // 代码重复检查
                    if (_DbContext.PrintTemplate.Any(w => w.PrintTemplateName == entity.PrintTemplateName && w.PrintTemplateId != entity.PrintTemplateId))
                        throw new BusinessException("打印模板名称重复，请检查");

                    // 修改PrintTemplate
                    model.PrintTemplateName = entity.PrintTemplateName;
                    model.DataSourceName = entity.DataSourceName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 查询附件
                    var attachment = _DbContext.Attachment.FirstOrDefault(p => p.SourceType == "PrintTemplate" && p.SourceId == entity.PrintTemplateId);

                    if (attachment == null)
                    {
                        if (!string.IsNullOrEmpty(entity.ServerPath))
                        {
                            _DbContext.Attachment.Add(new Attachment()
                            {
                                AttachmentId = 0,
                                SourceType = "PrintTemplate",
                                SourceId = model.PrintTemplateId,
                                ServerPath = entity.ServerPath,
                                FileType = Path.GetExtension(entity.ServerPath),
                                FileName = Path.GetFileNameWithoutExtension(entity.ServerPath),
                                FileMD5 = "",
                                ServerFileName = Path.GetFileNameWithoutExtension(entity.ServerPath),
                                UploadDateTime = DateTime.Now,
                                Memo = entity.Memo ?? "",
                            });

                            _DbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        attachment.ServerPath = entity.ServerPath;
                        attachment.FileType = Path.GetExtension(entity.ServerPath);
                        attachment.FileName = Path.GetFileNameWithoutExtension(entity.ServerPath);
                        attachment.ServerFileName = Path.GetFileNameWithoutExtension(entity.ServerPath);
                        attachment.UploadDateTime = DateTime.Now;
                        attachment.Memo = entity.Memo;

                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeletePrintTemplate(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断 PrintTemplate 是否存在
                    var printTemplate = _DbContext.PrintTemplate.Find(id);
                    if (printTemplate == null)
                        throw new BusinessException("打印模板不存在，请检查");

                    // 删除 PrintTemplate 对应的附件
                    _DbContext.Attachment.RemoveRange(_DbContext.Attachment.Where(a => a.SourceType == "PrintTemplate" && a.SourceId == id));
                    _DbContext.SaveChanges();

                    // 删除 PrintTemplate
                    _DbContext.PrintTemplate.Remove(printTemplate);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public PrintTemplateDto GetPrintTemplateById(int id)
        {
            try
            {
                var query = from a in _DbContext.PrintTemplate.AsNoTracking()
                            join b in _DbContext.Attachment.AsNoTracking() on new { SourceType = "PrintTemplate", SourceId = a.PrintTemplateId } equals new { b.SourceType, b.SourceId } into bTemp
                            from bs in bTemp.DefaultIfEmpty()
                            where a.PrintTemplateId == id
                            select new PrintTemplateDto
                            {
                                PrintTemplateId = a.PrintTemplateId,
                                PrintTemplateName = a.PrintTemplateName,
                                DataSourceName = a.DataSourceName,
                                ServerPath = bs == null ? "" : bs.ServerPath,
                                FileName = bs == null ? "" : bs.FileName,
                                FileType = bs == null ? "" : bs.FileType,
                                ServerFileName = bs == null ? "" : bs.ServerFileName,
                                UploadDateTime = bs == null ? null : bs.UploadDateTime,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("打印模板不存在，请检查");
                var serverFullPath = _HostingEnvironment.ContentRootPath + model.ServerPath;
                byte[] templateFile = null;
                if (System.IO.File.Exists(serverFullPath))
                    using (var fs = new FileStream(serverFullPath, FileMode.Open, FileAccess.Read))
                    {
                        templateFile = new byte[fs.Length];
                        fs.Read(templateFile, 0, Convert.ToInt32(fs.Length));
                        fs.Close();
                    }
                else
                    templateFile = new byte[0];
                model.TemplateFile = templateFile;
                return model;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public QueryResult<PrintTemplateDto> GetPrintTemplateList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.PrintTemplate.AsNoTracking()
                            join b in _DbContext.Attachment.AsNoTracking() on new { SourceType = "PrintTemplate", SourceId = a.PrintTemplateId } equals new { b.SourceType, b.SourceId } into bTemp
                            from bs in bTemp.DefaultIfEmpty()
                            select new PrintTemplateDto
                            {
                                PrintTemplateId = a.PrintTemplateId,
                                PrintTemplateName = a.PrintTemplateName,
                                DataSourceName = a.DataSourceName,
                                ServerPath = bs == null ? "" : bs.ServerPath,
                                FileName = bs == null ? "" : bs.FileName,
                                FileType = bs == null ? "" : bs.FileType,
                                ServerFileName = bs == null ? "" : bs.ServerFileName,
                                UploadDateTime = bs == null ? null : bs.UploadDateTime,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateReportTemplateFile(int id, byte[] templateFile)
        {
            try
            {
                var query = from a in _DbContext.PrintTemplate.AsNoTracking()
                            join b in _DbContext.Attachment.AsNoTracking() on new { SourceType = "PrintTemplate", SourceId = a.PrintTemplateId } equals new { b.SourceType, b.SourceId } into bTemp
                            from bs in bTemp.DefaultIfEmpty()
                            where a.PrintTemplateId == id
                            select new PrintTemplateDto
                            {
                                PrintTemplateId = a.PrintTemplateId,
                                PrintTemplateName = a.PrintTemplateName,
                                DataSourceName = a.DataSourceName,
                                ServerPath = bs == null ? "" : bs.ServerPath,
                                FileName = bs == null ? "" : bs.FileName,
                                FileType = bs == null ? "" : bs.FileType,
                                ServerFileName = bs == null ? "" : bs.ServerFileName,
                                UploadDateTime = bs == null ? null : bs.UploadDateTime,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("打印模板不存在，请检查");
                if (!string.IsNullOrEmpty(model.ServerPath))
                {
                    var serverFullPath = _HostingEnvironment.ContentRootPath + model.ServerPath;
                    //文件路径不变，覆盖原文件
                    using (FileStream fs = new FileStream(serverFullPath, FileMode.Create))
                    {
                        fs.Write(templateFile, 0, templateFile.Length);
                    }
                }
                else
                {
                    //将byte数组转为文件保存到服务器上，再创建Attchment
                    var fileName = Guid.NewGuid().ToString("N").ToLower() + ".repx";
                    var serverFolderPath = "/Upload/Attachment/" + DateTime.Now.ToString("yyyy-MM-dd");// "/" + ;
                    var serverFolderFullPath = _HostingEnvironment.ContentRootPath + serverFolderPath;
                    if (!Directory.Exists(serverFolderFullPath))
                        Directory.CreateDirectory(serverFolderFullPath);
                    using (FileStream fs = new FileStream(serverFolderFullPath + "/" + fileName, FileMode.Create))
                    {
                        fs.Write(templateFile, 0, templateFile.Length);
                    }
                    _DbContext.Attachment.Add(new Attachment()
                    {
                        AttachmentId = 0,
                        SourceType = "PrintTemplate",
                        SourceId = model.PrintTemplateId,
                        ServerPath = serverFolderPath + "/" + fileName,
                        FileType = Path.GetExtension(serverFolderPath + "/" + fileName),
                        FileName = Path.GetFileNameWithoutExtension(serverFolderPath + "/" + fileName),
                        FileMD5 = "",
                        ServerFileName = Path.GetFileNameWithoutExtension(serverFolderPath + "/" + fileName),
                        UploadDateTime = DateTime.Now,
                        Memo = "",
                    });
                    _DbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }
}
