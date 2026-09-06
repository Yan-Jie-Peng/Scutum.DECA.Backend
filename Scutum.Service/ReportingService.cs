using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;
using Scutum.Service.Reporting;

namespace Scutum.Service
{
    public class ReportingService : IReportingService
    {
        private readonly ScutumContext _DbContext;
        private readonly Microsoft.Extensions.Hosting.IHostEnvironment _HostingEnvironment;
        private readonly IHttpContextAccessor _HttpContextAccessor;

        public ReportingService(
            ScutumContext context,
            Microsoft.Extensions.Hosting.IHostEnvironment hostingEnvironment,
            IHttpContextAccessor httpContextAccessor)
        {
            _DbContext = context;
            _HostingEnvironment = hostingEnvironment;
            _HttpContextAccessor = httpContextAccessor;
        }

        #region 数据源

        public Dictionary<string, string> GetDataSourceList()
        {
            //此处提供打印模板需要的数据源类型，按实际需要在此添加
            Dictionary<string, string> dsList = new Dictionary<string, string>();
            dsList.Add(nameof(InventoryDto), "Inventory");
            dsList.Add(nameof(EqDto), "Equipment");
            dsList.Add(nameof(WorkOrderDto), "WorkOrder");
            dsList.Add(nameof(MfgOrderDto), "MfgOrder");
            dsList.Add(nameof(FixedLabelDto), "FixedLabel");
            dsList.Add(nameof(ProdCpltOrderDto), "ProdCpltOrder");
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

                    if (entity.TemplateCustomField != null && entity.TemplateCustomField.Count > 0)
                    {
                        foreach (var item in entity.TemplateCustomField)
                        {
                            if (item == null) continue;
                            model.TemplateCustomField.Add(new TemplateCustomField
                            {
                                Id = 0,
                                FieldName = item.FieldName ?? "",
                                DefaultValue = item.DefaultValue ?? "",
                            });
                        }
                    }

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
            catch (Exception)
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
                    var model = _DbContext.PrintTemplate
                        .Include(a => a.TemplateCustomField)
                        .FirstOrDefault(a => a.PrintTemplateId == entity.PrintTemplateId);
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

                    // 同步模板自定义字段：删除请求中不存在的旧项
                    foreach (var itemOld in model.TemplateCustomField.ToList())
                    {
                        if (entity.TemplateCustomField == null || !entity.TemplateCustomField.Any(m => m.Id == itemOld.Id && itemOld.Id > 0))
                            _DbContext.TemplateCustomField.Remove(itemOld);
                    }
                    _DbContext.SaveChanges();

                    if (entity.TemplateCustomField != null && entity.TemplateCustomField.Count > 0)
                    {
                        foreach (var item in entity.TemplateCustomField)
                        {
                            if (item == null) continue;

                            var existing = item.Id > 0
                                ? model.TemplateCustomField.FirstOrDefault(m => m.Id == item.Id)
                                : null;

                            if (existing == null)
                            {
                                model.TemplateCustomField.Add(new TemplateCustomField
                                {
                                    Id = 0,
                                    PrintTemplateId = model.PrintTemplateId,
                                    FieldName = item.FieldName ?? "",
                                    DefaultValue = item.DefaultValue ?? "",
                                });
                            }
                            else
                            {
                                existing.FieldName = item.FieldName ?? "";
                                existing.DefaultValue = item.DefaultValue ?? "";
                            }
                        }
                        _DbContext.SaveChanges();
                    }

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
            catch (Exception)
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

                    if (_DbContext.PrintHistory.Any(h => h.PrintTemplateId == id))
                        throw new BusinessException("该模板已有打印历史，无法删除");

                    // 删除模板自定义字段
                    _DbContext.TemplateCustomField.RemoveRange(_DbContext.TemplateCustomField.Where(a => a.PrintTemplateId == id));
                    _DbContext.SaveChanges();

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
                                TemplateCustomField = (from cf in _DbContext.TemplateCustomField.AsNoTracking()
                                                       where cf.PrintTemplateId == a.PrintTemplateId
                                                       select new TemplateCustomFieldDto
                                                       {
                                                           Id = cf.Id,
                                                           PrintTemplateId = cf.PrintTemplateId,
                                                           FieldName = cf.FieldName,
                                                           DefaultValue = cf.DefaultValue,
                                                       }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("打印模板不存在，请检查");
                if (string.IsNullOrEmpty(model.ServerPath))
                {
                    model.TemplateFile = Array.Empty<byte>();
                    return model;
                }

                var serverFullPath = _HostingEnvironment.ContentRootPath + model.ServerPath;
                byte[] templateFile;
                if (System.IO.File.Exists(serverFullPath))
                {
                    using (var fs = new FileStream(serverFullPath, FileMode.Open, FileAccess.Read))
                    {
                        templateFile = new byte[fs.Length];
                        fs.Read(templateFile, 0, Convert.ToInt32(fs.Length));
                    }
                }
                else
                {
                    templateFile = Array.Empty<byte>();
                }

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
                                TemplateCustomField = (from cf in _DbContext.TemplateCustomField.AsNoTracking()
                                                       where cf.PrintTemplateId == a.PrintTemplateId
                                                       select new TemplateCustomFieldDto
                                                       {
                                                           Id = cf.Id,
                                                           PrintTemplateId = cf.PrintTemplateId,
                                                           FieldName = cf.FieldName,
                                                           DefaultValue = cf.DefaultValue,
                                                       }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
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

        public byte[] RenderLabel(RenderLabelRequest request)
        {
            if (request == null)
                throw new BusinessException("请求参数不能为空");
            if (request.PrintTemplateId <= 0)
                throw new BusinessException("打印模板无效，请检查");
            if (request.OrderId <= 0)
                throw new BusinessException("单据无效，请检查");

            // 本期仅支持完工入库单标签，固定 1 张
            if (request.OrderType != (int)OrderType.ProdCpltOrder)
                throw new BusinessException("当前仅支持完工入库单标签打印");

            var labelCount = 1;

            var template = _DbContext.PrintTemplate.AsNoTracking()
                .FirstOrDefault(a => a.PrintTemplateId == request.PrintTemplateId);
            if (template == null)
                throw new BusinessException("打印模板不存在，请检查");
            if (!string.Equals(template.DataSourceName, "ProdCpltOrder", StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("打印模板数据源不匹配，请选择完工入库单标签模板");

            var templateDto = GetPrintTemplateById(request.PrintTemplateId);
            if (templateDto.TemplateFile == null || templateDto.TemplateFile.Length == 0)
                throw new BusinessException("打印模板文件不存在，请先在 HMI 设计并上传模板");

            var printRow = BuildProdCpltOrderPrintRow(request.OrderId, request.CurrentUserName);
            var table = LabelReportPdfHelper.BuildPrintTable(printRow, labelCount);
            try
            {
                return LabelReportPdfHelper.ExportToPdf(templateDto.TemplateFile, table);
            }
            catch (Exception ex)
            {
                // TypeInitializationException 等异常的真正原因在最内层 InnerException
                var root = ex;
                while (root.InnerException != null)
                    root = root.InnerException;
                var detail = root.Message ?? ex.Message ?? "未知错误";
                throw new BusinessException("标签渲染失败：" + detail, ex);
            }
        }

        #endregion

        #region 打印历史

        public int CreatePrintHistory(PrintHistoryDto entity)
        {
            if (entity == null)
                throw new BusinessException("请求参数不能为空");

            if (entity.PrintTemplateId <= 0)
                throw new BusinessException("打印模板无效，请检查");

            if (entity.PageCount < 1)
                throw new BusinessException("页数必须大于 0");

            if (!Enum.IsDefined(typeof(OrderType), entity.OrderType))
                throw new BusinessException("单据类型无效，请检查");

            if (!_DbContext.PrintTemplate.Any(a => a.PrintTemplateId == entity.PrintTemplateId))
                throw new BusinessException("打印模板不存在，请检查");

            if (entity.OrderType == (int)OrderType.None)
            {
                if (entity.OrderId != 0)
                    throw new BusinessException("固定标签打印不应关联单据，请检查");
            }
            else
            {
                if (entity.OrderId <= 0)
                    throw new BusinessException("单据无效，请检查");

                var orderNo = ResolveOrderNo(entity.OrderType, entity.OrderId);
                if (string.IsNullOrEmpty(orderNo))
                    throw new BusinessException("关联单据不存在，请检查");
            }

            var printedBy = GetCurrentUserId();

            var model = new PrintHistory
            {
                Id = 0,
                PrintTemplateId = entity.PrintTemplateId,
                OrderType = entity.OrderType,
                OrderId = entity.OrderId,
                PageCount = entity.PageCount,
                DynamicFields = TruncateDynamicFields(entity.DynamicFields),
                PrintedAt = DateTime.Now,
                PrintedBy = printedBy
            };

            _DbContext.PrintHistory.Add(model);
            _DbContext.SaveChanges();

            return model.Id;
        }

        public PrintHistoryDto GetPrintHistoryById(int id)
        {
            var result = BuildPrintHistoryQuery()
                .Where(h => h.Id == id)
                .FirstOrDefault();

            if (result == null)
                throw new BusinessException("打印历史不存在，请检查");

            EnrichPrintHistoryDto(result);
            return result;
        }

        public List<PrintHistoryDto> GetPrintHistoryByOrder(int orderType, int orderId)
        {
            if (orderId <= 0)
                throw new BusinessException("单据无效，请检查");

            if (!Enum.IsDefined(typeof(OrderType), orderType))
                throw new BusinessException("单据类型无效，请检查");

            var list = BuildPrintHistoryQuery()
                .Where(h => h.OrderType == orderType && h.OrderId == orderId)
                .OrderByDescending(h => h.PrintedAt)
                .ToList();

            foreach (var item in list)
                EnrichPrintHistoryDto(item);

            return list;
        }

        public QueryResult<PrintHistoryDto> GetPrintHistoryList(QueryCondition queryCondition)
        {
            var result = BuildPrintHistoryQuery()
                .OrderByDescending(h => h.PrintedAt)
                .ToQueryResultByCondition(queryCondition ?? new QueryCondition());

            if (result.Collection != null)
            {
                foreach (var item in result.Collection)
                    EnrichPrintHistoryDto(item);
            }

            return result;
        }

        private IQueryable<PrintHistoryDto> BuildPrintHistoryQuery()
        {
            var mfgOrderType = (int)OrderType.MfgOrder;
            var workOrderType = (int)OrderType.WorkOrder;
            var prodCpltOrderType = (int)OrderType.ProdCpltOrder;
            var inspOrderType = (int)OrderType.InspOrder;
            var eqInspOrderType = (int)OrderType.EqInspOrder;
            var eqMaintOrderType = (int)OrderType.EqMaintOrder;
            var eqRepairReqType = (int)OrderType.EqRepairReq;
            var eqRepairOrderType = (int)OrderType.EqRepairOrder;

            return from h in _DbContext.PrintHistory.AsNoTracking()
                   join pt in _DbContext.PrintTemplate.AsNoTracking() on h.PrintTemplateId equals pt.PrintTemplateId
                   join u in _DbContext.User.AsNoTracking() on h.PrintedBy equals u.UserId
                   join m in _DbContext.MfgOrder.AsNoTracking() on h.OrderId equals m.MfgOrderId into mTemp
                   from m in mTemp.DefaultIfEmpty()
                   join w in _DbContext.WorkOrder.AsNoTracking() on h.OrderId equals w.WorkOrderId into wTemp
                   from w in wTemp.DefaultIfEmpty()
                   join wm in _DbContext.MfgOrder.AsNoTracking() on w.MfgOrderId equals wm.MfgOrderId into wmTemp
                   from wm in wmTemp.DefaultIfEmpty()
                   join pc in _DbContext.ProdCpltOrder.AsNoTracking() on h.OrderId equals pc.ProdCpltOrderId into pcTemp
                   from pc in pcTemp.DefaultIfEmpty()
                   join pcm in _DbContext.MfgOrder.AsNoTracking() on pc.MfgOrderId equals pcm.MfgOrderId into pcmTemp
                   from pcm in pcmTemp.DefaultIfEmpty()
                   join ma in _DbContext.Area.AsNoTracking() on m.AreaId equals ma.AreaId into maTemp
                   from ma in maTemp.DefaultIfEmpty()
                   join wma in _DbContext.Area.AsNoTracking() on wm.AreaId equals wma.AreaId into wmaTemp
                   from wma in wmaTemp.DefaultIfEmpty()
                   join pca in _DbContext.Area.AsNoTracking() on pc.AreaId equals pca.AreaId into pcaTemp
                   from pca in pcaTemp.DefaultIfEmpty()
                   join mp in _DbContext.Inventory.AsNoTracking() on m.ProductId equals mp.InventoryId into mpTemp
                   from mp in mpTemp.DefaultIfEmpty()
                   join wmp in _DbContext.Inventory.AsNoTracking() on wm.ProductId equals wmp.InventoryId into wmpTemp
                   from wmp in wmpTemp.DefaultIfEmpty()
                   join pcp in _DbContext.Inventory.AsNoTracking() on pc.ProductId equals pcp.InventoryId into pcpTemp
                   from pcp in pcpTemp.DefaultIfEmpty()
                   join i in _DbContext.InspOrder.AsNoTracking() on h.OrderId equals i.InspOrderId into iTemp
                   from i in iTemp.DefaultIfEmpty()
                   join ei in _DbContext.EqInspOrder.AsNoTracking() on h.OrderId equals ei.EqInspOrderId into eiTemp
                   from ei in eiTemp.DefaultIfEmpty()
                   join em in _DbContext.EqMaintOrder.AsNoTracking() on h.OrderId equals em.EqMaintOrderId into emTemp
                   from em in emTemp.DefaultIfEmpty()
                   join er in _DbContext.EqRepairReq.AsNoTracking() on h.OrderId equals er.EqRepairReqId into erTemp
                   from er in erTemp.DefaultIfEmpty()
                   join eo in _DbContext.EqRepairOrder.AsNoTracking() on h.OrderId equals eo.EqRepairOrderId into eoTemp
                   from eo in eoTemp.DefaultIfEmpty()
                   select new PrintHistoryDto
                   {
                       Id = h.Id,
                       PrintTemplateId = h.PrintTemplateId,
                       OrderType = h.OrderType,
                       OrderId = h.OrderId,
                       PageCount = h.PageCount,
                       DynamicFields = h.DynamicFields,
                       PrintedAt = h.PrintedAt,
                       PrintedBy = h.PrintedBy,
                       PrintTemplateName = pt.PrintTemplateName,
                       PrintedByName = u.UserName,
                       OrderNo = h.OrderType == (int)OrderType.None ? "固定标签"
                           : h.OrderType == mfgOrderType ? m.MfgOrderNo
                           : h.OrderType == workOrderType ? w.WorkOrderNo
                           : h.OrderType == prodCpltOrderType ? pc.OrderNo
                           : h.OrderType == inspOrderType ? i.InspOrderNo
                           : h.OrderType == eqInspOrderType ? ei.OrderNO
                           : h.OrderType == eqMaintOrderType ? em.OrderNO
                           : h.OrderType == eqRepairReqType ? er.EqRepairReqNO
                           : h.OrderType == eqRepairOrderType ? eo.EqRepairOrderNO
                           : "",
                       MfgOrderNo = h.OrderType == mfgOrderType ? m.MfgOrderNo
                           : h.OrderType == workOrderType ? wm.MfgOrderNo
                           : h.OrderType == prodCpltOrderType ? pcm.MfgOrderNo
                           : "",
                       AreaId = h.OrderType == mfgOrderType ? m.AreaId
                           : h.OrderType == workOrderType ? wm.AreaId
                           : h.OrderType == prodCpltOrderType ? pc.AreaId
                           : 0,
                       AreaName = h.OrderType == mfgOrderType ? ma.AreaName
                           : h.OrderType == workOrderType ? wma.AreaName
                           : h.OrderType == prodCpltOrderType ? pca.AreaName
                           : "",
                       ProductCode = h.OrderType == mfgOrderType ? mp.InventoryCode
                           : h.OrderType == workOrderType ? wmp.InventoryCode
                           : h.OrderType == prodCpltOrderType ? pcp.InventoryCode
                           : ""
                   };
        }

        private string ResolveOrderNo(int orderType, int orderId)
        {
            return orderType switch
            {
                (int)OrderType.MfgOrder => _DbContext.MfgOrder.AsNoTracking()
                    .Where(x => x.MfgOrderId == orderId)
                    .Select(x => x.MfgOrderNo)
                    .FirstOrDefault(),
                (int)OrderType.WorkOrder => _DbContext.WorkOrder.AsNoTracking()
                    .Where(x => x.WorkOrderId == orderId)
                    .Select(x => x.WorkOrderNo)
                    .FirstOrDefault(),
                (int)OrderType.ProdCpltOrder => _DbContext.ProdCpltOrder.AsNoTracking()
                    .Where(x => x.ProdCpltOrderId == orderId)
                    .Select(x => x.OrderNo)
                    .FirstOrDefault(),
                (int)OrderType.InspOrder => _DbContext.InspOrder.AsNoTracking()
                    .Where(x => x.InspOrderId == orderId)
                    .Select(x => x.InspOrderNo)
                    .FirstOrDefault(),
                (int)OrderType.EqInspOrder => _DbContext.EqInspOrder.AsNoTracking()
                    .Where(x => x.EqInspOrderId == orderId)
                    .Select(x => x.OrderNO)
                    .FirstOrDefault(),
                (int)OrderType.EqMaintOrder => _DbContext.EqMaintOrder.AsNoTracking()
                    .Where(x => x.EqMaintOrderId == orderId)
                    .Select(x => x.OrderNO)
                    .FirstOrDefault(),
                (int)OrderType.EqRepairReq => _DbContext.EqRepairReq.AsNoTracking()
                    .Where(x => x.EqRepairReqId == orderId)
                    .Select(x => x.EqRepairReqNO)
                    .FirstOrDefault(),
                (int)OrderType.EqRepairOrder => _DbContext.EqRepairOrder.AsNoTracking()
                    .Where(x => x.EqRepairOrderId == orderId)
                    .Select(x => x.EqRepairOrderNO)
                    .FirstOrDefault(),
                _ => null
            };
        }

        private ProdCpltOrderLabelPrintRow BuildProdCpltOrderPrintRow(int prodCpltOrderId, string currentUserName)
        {
            var query = from a in _DbContext.ProdCpltOrder.Include(m => m.StorageZone).Include(m => m.StorageCell).AsNoTracking()
                        join b in _DbContext.MfgOrder.Include(m => m.Dept).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                        join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                        join d in _DbContext.Area.AsNoTracking() on a.AreaId equals d.AreaId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                        from cu in cuGrp.DefaultIfEmpty()
                        where a.ProdCpltOrderId == prodCpltOrderId && !a.IsDelete
                        select new { a, b, c, d, CreatedByName = cu != null ? cu.UserName : "" };

            var row = query.FirstOrDefault();
            if (row == null)
                throw new BusinessException("成品完工单不存在");
            if (row.a.ReviewedBy == null || row.a.ReviewedAt == null)
                throw new BusinessException("仅已审核入库的完工单可打印标签");

            var userName = (currentUserName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(userName))
                userName = GetCurrentUserName();

            return new ProdCpltOrderLabelPrintRow
            {
                ProdCpltOrderId = row.a.ProdCpltOrderId,
                OrderNo = row.a.OrderNo ?? "",
                OrderDate = row.a.OrderDate.ToDateTime(TimeOnly.MinValue),
                MfgOrderNo = row.b.MfgOrderNo ?? "",
                ProductCode = row.c.InventoryCode ?? "",
                ProductName = row.c.InventoryName ?? "",
                ProductModelNo = row.c.InventoryModelNo ?? "",
                AreaCode = row.d.AreaCode ?? "",
                AreaName = row.d.AreaName ?? "",
                DeptCode = row.b.Dept != null ? (row.b.Dept.DeptCode ?? "") : "",
                DeptName = row.b.Dept != null ? (row.b.Dept.DeptName ?? "") : "",
                StorageZoneCode = row.a.StorageZone == null ? "" : (row.a.StorageZone.StorageZoneCode ?? ""),
                StorageZoneName = row.a.StorageZone == null ? "" : (row.a.StorageZone.StorageZoneName ?? ""),
                StorageCellName = row.a.StorageCell == null ? "" : (row.a.StorageCell.StorageCellName ?? ""),
                Qty = row.a.Qty,
                Memo = row.a.Memo ?? "",
                CreatedByName = row.CreatedByName ?? "",
                ErpStockInOrderNo = row.a.ErpStockInOrderNo ?? "",
                ErpInspOrderNo = "",
                CurrentUserName = userName,
            };
        }

        private string GetCurrentUserName()
        {
            var userId = GetCurrentUserId();
            return _DbContext.User.AsNoTracking()
                       .Where(u => u.UserId == userId)
                       .Select(u => u.UserName)
                       .FirstOrDefault()
                   ?? "";
        }

        private static string TruncateDynamicFields(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            value = value.Trim();
            return value.Length <= 500 ? value : value.Substring(0, 500);
        }

        private static void EnrichPrintHistoryDto(PrintHistoryDto dto)
        {
            if (dto == null)
                return;

            dto.OrderTypeName = GetOrderTypeName(dto.OrderType);
            dto.OrderNo ??= "";
            dto.MfgOrderNo ??= "";
            dto.AreaName ??= "";
            dto.ProductCode ??= "";
            dto.PrintTemplateName ??= "";
            dto.PrintedByName ??= "";
        }

        private static string GetOrderTypeName(int orderType)
        {
            if (!Enum.IsDefined(typeof(OrderType), orderType))
                return orderType.ToString();

            return EnumHelper.GetEnumDisplay((OrderType)orderType);
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _HttpContextAccessor.HttpContext?.User?.Claims
                .FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                throw new BusinessException("未登录或登录已失效，请重新登录");

            if (!_DbContext.User.Any(u => u.UserId == userId && u.IsDelete == false))
                throw new BusinessException("当前用户不存在或已失效，请重新登录");

            return userId;
        }

        #endregion

    }

    /// <summary>
    /// 完工入库单标签打印行（字段名对齐 HMI ProdCpltOrderDto）
    /// </summary>
    internal class ProdCpltOrderLabelPrintRow
    {
        public int ProdCpltOrderId { get; set; }
        public string OrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string MfgOrderNo { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductModelNo { get; set; }
        public string AreaCode { get; set; }
        public string AreaName { get; set; }
        public string DeptCode { get; set; }
        public string DeptName { get; set; }
        public string StorageZoneCode { get; set; }
        public string StorageZoneName { get; set; }
        public string StorageCellName { get; set; }
        public decimal Qty { get; set; }
        public string Memo { get; set; }
        public string CreatedByName { get; set; }
        public string ErpStockInOrderNo { get; set; }
        public string ErpInspOrderNo { get; set; }
        public string CurrentUserName { get; set; }
    }
}
