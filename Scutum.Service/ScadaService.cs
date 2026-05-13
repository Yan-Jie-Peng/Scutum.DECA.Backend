using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public class ScadaService : IScadaService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHostEnvironment _HostEnvironment;

        public ScadaService(ScutumContext context, IOptions<AppSettingArgs> settings, IHostEnvironment hostEnvironment)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HostEnvironment = hostEnvironment;
        }

        public void CreateFrame(FrameDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (string.IsNullOrEmpty(entity.FrameName))
                        throw new BusinessException("���Ʋ���Ϊ��");

                    if (_DbContext.Frame.Any(p => p.FrameName == entity.FrameName))
                        throw new BusinessException("�����ظ�������");

                    var serverPath = Path.Combine(_HostEnvironment.ContentRootPath, "Upload", "Scada");
                    var fileName = DateTime.Now.ToString("yyyy-MM-dd-HHmmss") + ".json";
                    var filePath = Path.Combine(serverPath, fileName);

                    if (string.IsNullOrEmpty(entity.Content))
                        throw new BusinessException("�ϴ�������Ϊ�գ�����");

                    if (!Directory.Exists(serverPath))
                    {
                        Directory.CreateDirectory(serverPath);
                    }

                    try
                    {
                        File.WriteAllText(filePath, entity.Content, Encoding.UTF8);
                    }
                    catch (Exception ex)
                    { }

                    var model = new Frame
                    {
                        FrameId = 0,
                        FrameType = entity.FrameType,
                        IsRunning = entity.IsRunning,
                        ParentId = entity.ParentId,
                        FrameName = entity.FrameName,
                        FrameAddress = fileName,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Frame.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateFrame(FrameDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Frame.Find(entity.FrameId);
                    if (model == null)
                        throw new BusinessException("Service.Frame_RecordNotExist");

                    //�����ظ����
                    if (_DbContext.Frame.Any(m => m.FrameName == entity.FrameName && m.FrameId != entity.FrameId))
                        throw new BusinessException("Service.Frame_DuplicateName");

                    var serverPath = Path.Combine(_HostEnvironment.ContentRootPath, "Upload", "Scada");
                    var filePath = Path.Combine(serverPath, model.FrameAddress);

                    if (string.IsNullOrEmpty(entity.Content))
                        throw new BusinessException("�ϴ�������Ϊ�գ�����");

                    if (!Directory.Exists(serverPath))
                    {
                        Directory.CreateDirectory(serverPath);
                    }

                    //�������5�εĲ�����¼
                    try
                    {
                        File.Copy(filePath, filePath + "." + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".bak");
                    }
                    catch (Exception ex)
                    { }

                    try
                    {
                        File.WriteAllText(filePath, entity.Content, Encoding.UTF8);
                    }
                    catch (Exception ex)
                    { }

                    try
                    {
                        List<FileInfo> folder = new DirectoryInfo(serverPath).GetFiles("*" + model.FrameAddress + "*.bak").ToList();
                        if (folder.Count >= 21)
                        {
                            var deleteFileName = folder.OrderBy(x => x.CreationTime).Select(x => x.Name).FirstOrDefault();
                            var deleteFilePath = Path.Combine(serverPath, deleteFileName);
                            File.Delete(deleteFilePath);
                        }
                    }
                    catch (Exception ex)
                    { }

                    model.FrameType = entity.FrameType;
                    model.IsRunning = entity.IsRunning;
                    model.ParentId = entity.ParentId;
                    model.FrameName = entity.FrameName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteFrameById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Frame.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.Frame_RecordNotExist");

                    if (_DbContext.Frame.Any(m => m.ParentId == id))
                        throw new BusinessException("存在子节点，删除失败");

                    _DbContext.Frame.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public FrameDto GetFrameById(int id)
        {
            try
            {
                var query = from a in _DbContext.Frame.AsNoTracking()
                            where a.FrameId == id
                            select new FrameDto
                            {
                                FrameId = a.FrameId,
                                FrameType = a.FrameType,
                                IsRunning = a.IsRunning,
                                ParentId = a.ParentId,
                                FrameName = a.FrameName,
                                FrameAddress = a.FrameAddress,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.Frame_RecordNotExist");

                var serverPath = Path.Combine(_HostEnvironment.ContentRootPath, "Upload", "Scada");
                var filePath = Path.Combine(serverPath, model.FrameAddress);
                model.Content = File.ReadAllText(filePath);

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<FrameDto> GetFrameList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Frame.AsNoTracking()
                            select new FrameDto
                            {
                                FrameId = a.FrameId,
                                FrameType = a.FrameType,
                                IsRunning = a.IsRunning,
                                ParentId = a.ParentId,
                                FrameName = a.FrameName,
                                FrameAddress = a.FrameAddress,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
