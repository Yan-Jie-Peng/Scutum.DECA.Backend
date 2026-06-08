using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class OrderMgmtService : IOrderMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _HttpContext;

        public OrderMgmtService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HttpContext = httpContext;
        }

        public List<Core.EnumEntry<Core.OrderType, int>> GetOrderTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.OrderType, int>();
            }
            catch
            {
                throw;
            }
        }

        #region MfgOrderType

        public void CreateMfgOrderType(MfgOrderTypeDto entity)
        {
            try
            {
                //�������������
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //��������
                    var model = new MfgOrderType()
                    {
                        MfgOrderTypeId = 0,
                        MfgOrderTypeCode = entity.MfgOrderTypeCode,
                        MfgOrderTypeName = entity.MfgOrderTypeName,
                        Memo = entity.Memo,
                    };

                    if (entity.MfgOrderPropTmpl != null && entity.MfgOrderPropTmpl.Count > 0)
                    {
                        foreach (var item in entity.MfgOrderPropTmpl)
                        {
                            var propTmpl = new MfgOrderPropTmpl()
                            {
                                MfgOrderPropTmplId = 0,
                                MfgOrderTypeId = model.MfgOrderTypeId,
                                PropId = item.PropId,
                                Memo = item.Memo,
                            };

                            model.MfgOrderPropTmpl.Add(propTmpl);
                        }
                    }

                    _DbContext.MfgOrderType.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateMfgOrderType(MfgOrderTypeDto entity)
        {
            try
            {
                //�������������Լ��
                var model = _DbContext.MfgOrderType
                    .Include(a => a.MfgOrderPropTmpl)
                    .FirstOrDefault(a => a.MfgOrderTypeId == entity.MfgOrderTypeId);
                if (model == null)
                    throw new BusinessException($"��ǰ��������������");

                //�������������
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //������������
                    model.MfgOrderTypeCode = entity.MfgOrderTypeCode;
                    model.MfgOrderTypeName = entity.MfgOrderTypeName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    //�Ѿ���ϸΪĿ��ȡ��ɾ����ϸ
                    foreach (var itemOld in model.MfgOrderPropTmpl)
                    {
                        if (!entity.MfgOrderPropTmpl.Any(m => m.MfgOrderPropTmplId == itemOld.MfgOrderPropTmplId))
                        {
                            // 删除��MfgOrderPropTmpl
                            _DbContext.MfgOrderPropTmpl.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.MfgOrderPropTmpl != null && entity.MfgOrderPropTmpl.Count > 0)
                    {
                        //������ϸΪĿ��ִ�����������
                        foreach (var item in entity.MfgOrderPropTmpl)
                        {
                            var propTmpl = model.MfgOrderPropTmpl.FirstOrDefault(m => m.MfgOrderPropTmplId == item.MfgOrderPropTmplId);
                            if (propTmpl == null)
                            {
                                var propTmplModel = new MfgOrderPropTmpl()
                                {
                                    MfgOrderPropTmplId = 0,
                                    MfgOrderTypeId = model.MfgOrderTypeId,
                                    PropId = item.PropId,
                                    Memo = item.Memo,
                                };

                                model.MfgOrderPropTmpl.Add(propTmplModel);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                propTmpl.PropId = item.PropId;
                                propTmpl.Memo = item.Memo;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteMfgOrderTypeByID(int id)
        {
            try
            {
                //�������������Լ��
                var model = _DbContext.MfgOrderType.Find(id);
                if (model == null)
                    throw new BusinessException($"��ǰ��������������");

                //�������������
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.MfgOrderPropTmpl.RemoveRange(_DbContext.MfgOrderPropTmpl.Where(a => a.MfgOrderTypeId == id));
                    _DbContext.SaveChanges();

                    // 删除����������
                    _DbContext.MfgOrderType.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public MfgOrderTypeDto GetMfgOrderTypeByID(int id)
        {
            try
            {
                var query = from a in _DbContext.MfgOrderType.AsNoTracking()
                            where a.MfgOrderTypeId == id
                            select new MfgOrderTypeDto
                            {
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                MfgOrderTypeCode = a.MfgOrderTypeCode,
                                MfgOrderTypeName = a.MfgOrderTypeName,
                                Memo = a.Memo,
                                MfgOrderPropTmpl = (from aa in _DbContext.MfgOrderPropTmpl.AsNoTracking()
                                                    join ab in _DbContext.Prop.AsNoTracking() on aa.PropId equals ab.PropId
                                                    where aa.MfgOrderTypeId == a.MfgOrderTypeId
                                                    select new MfgOrderPropTmplDto
                                                    {
                                                        MfgOrderPropTmplId = aa.MfgOrderPropTmplId,
                                                        MfgOrderTypeId = aa.MfgOrderTypeId,
                                                        PropId = aa.PropId,
                                                        PropName = ab.PropName,
                                                        Memo = aa.Memo,
                                                    }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException($"��ѯ����������������");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<MfgOrderTypeDto> GetMfgOrderTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MfgOrderType.AsNoTracking()
                            select new MfgOrderTypeDto
                            {
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                MfgOrderTypeCode = a.MfgOrderTypeCode,
                                MfgOrderTypeName = a.MfgOrderTypeName,
                                Memo = a.Memo,
                                MfgOrderPropTmpl = (from aa in _DbContext.MfgOrderPropTmpl.AsNoTracking()
                                                    join ab in _DbContext.Prop.AsNoTracking() on aa.PropId equals ab.PropId
                                                    where aa.MfgOrderTypeId == a.MfgOrderTypeId
                                                    select new MfgOrderPropTmplDto
                                                    {
                                                        MfgOrderPropTmplId = aa.MfgOrderPropTmplId,
                                                        MfgOrderTypeId = aa.MfgOrderTypeId,
                                                        PropId = aa.PropId,
                                                        PropName = ab.PropName,
                                                        Memo = aa.Memo,
                                                    }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region MfgOrder

        public void CreateMfgOrder(MfgOrderDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (_DbContext.MfgOrder.Any(m => m.MfgOrderNo == entity.MfgOrderNo))
                        throw new BusinessException("生产订单编码不能重复！");

                    //生产订单
                    var model = new MfgOrder()
                    {
                        MfgOrderId = 0,
                        MfgOrderTypeId = entity.MfgOrderTypeId,
                        SiteId = entity.SiteId,
                        AreaId = entity.AreaId,
                        ProdOrderNo = entity.ProdOrderNo,
                        MfgOrderNo = entity.MfgOrderNo,
                        MfgOrderStatus = MfgOrderStatus.Created.ToInt32(),
                        MfgOrderDate = entity.MfgOrderDate,
                        ProductId = entity.ProductId,
                        Qty = entity.Qty,
                        StartDateTime = entity.StartDateTime,
                        EndDateTime = entity.EndDateTime,
                        Memo = entity.Memo ?? "",
                    };

                    if (entity.MfgOrderPropItem != null && entity.MfgOrderPropItem.Count > 0)
                    {
                        foreach (var item in entity.MfgOrderPropItem)
                        {
                            model.MfgOrderPropItem.Add(new MfgOrderPropItem()
                            {
                                MfgOrderPropItemId = 0,
                                MfgOrderId = model.MfgOrderId,
                                PropId = item.PropId,
                                PropValue = item.PropValue,
                            });
                        }
                    }

                    _DbContext.MfgOrder.Add(model);
                    _DbContext.SaveChanges();

                    //增加生产订单的创建记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Created.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateMfgOrder(MfgOrderDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //生产订单存在性检查
                    var model = _DbContext.MfgOrder
                        .Include(a => a.MfgOrderPropItem)
                        .FirstOrDefault(a => a.MfgOrderId == entity.MfgOrderId);
                    if (model == null)
                        throw new BusinessException($"当前生产订单不存在");

                    if (model.MfgOrderStatus != (int)MfgOrderStatus.Created)

                        //代码重复检查
                        if (_DbContext.MfgOrder.Any(m => m.MfgOrderNo == entity.MfgOrderNo && m.MfgOrderId != entity.MfgOrderId))
                            throw new BusinessException("生产订单编码不能重复！");

                    model.MfgOrderTypeId = entity.MfgOrderTypeId;
                    model.SiteId = entity.SiteId;
                    model.AreaId = entity.AreaId;
                    model.ProdOrderNo = entity.ProdOrderNo;
                    model.MfgOrderNo = entity.MfgOrderNo;
                    model.MfgOrderDate = entity.MfgOrderDate;
                    model.MfgOrderDate = entity.MfgOrderDate;
                    model.ProductId = entity.ProductId;
                    model.Qty = entity.Qty;
                    model.StartDateTime = entity.StartDateTime;
                    model.EndDateTime = entity.EndDateTime;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in model.MfgOrderPropItem)
                    {
                        if (!entity.MfgOrderPropItem.Any(m => m.MfgOrderPropItemId == itemOld.MfgOrderPropItemId))
                        {
                            //删除MfgOrderPropItem
                            _DbContext.MfgOrderPropItem.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.MfgOrderPropItem != null && entity.MfgOrderPropItem.Count > 0)
                    {
                        //已新明细为目标执行新增与更新
                        foreach (var item in entity.MfgOrderPropItem)
                        {
                            var propItem = model.MfgOrderPropItem.FirstOrDefault(m => m.MfgOrderPropItemId == item.MfgOrderPropItemId);
                            if (propItem == null)
                            {
                                var propItemModel = new MfgOrderPropItem()
                                {
                                    MfgOrderPropItemId = 0,
                                    MfgOrderId = model.MfgOrderId,
                                    PropId = item.PropId,
                                    PropValue = item.PropValue,
                                };

                                model.MfgOrderPropItem.Add(propItemModel);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                propItem.PropId = item.PropId;
                                propItem.PropValue = item.PropValue;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 审核生产订单
        /// </summary>
        /// <param name="id"></param>
        public void Check(int id, int opUserId)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.MfgOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非创建状态不可审核
                if (model.MfgOrderStatus != MfgOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是新建状态，不可审核");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32();
                    _DbContext.SaveChanges();

                    //增加生产订单的审核记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32(),
                        OpUserId = opUserId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 撤审生产订单
        /// </summary>
        /// <param name="id"></param>
        public void UnCheck(int id, int opUserId)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.MfgOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非审核状态不可撤审
                if (model.MfgOrderStatus != MfgOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是审核状态，不可撤审");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderStatus = MfgOrderStatus.Created.ToInt32();
                    _DbContext.SaveChanges();

                    //增加生产订单的撤审记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Created.ToInt32(),
                        OpUserId = opUserId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteMfgOrderByID(int id)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.MfgOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非创建状态不可删除
                if (model.MfgOrderStatus != MfgOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是新建状态，不可删除");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public MfgOrderDto GetMfgOrderByID(int id)
        {
            try
            {
                var query = from a in _DbContext.MfgOrder.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                            join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                            join e in _DbContext.Area.AsNoTracking() on a.AreaId equals e.AreaId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            where a.MfgOrderId == id
                            select new MfgOrderDto
                            {
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                SiteId = a.SiteId,
                                SiteCode = c.SiteCode,
                                SiteName = c.SiteName,
                                AreaId = a.AreaId,
                                AreaCode = es == null ? "" : es.AreaCode,
                                AreaName = es == null ? "" : es.AreaName,
                                MfgOrderTypeCode = d.MfgOrderTypeCode,
                                MfgOrderTypeName = d.MfgOrderTypeName,
                                ProdOrderNo = a.ProdOrderNo,
                                MfgOrderNo = a.MfgOrderNo,
                                MfgOrderDate = a.MfgOrderDate,
                                MfgOrderStatus = a.MfgOrderStatus,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                Qty = a.Qty,
                                StartDateTime = a.StartDateTime,
                                EndDateTime = a.EndDateTime,
                                Memo = a.Memo,
                                MfgOrderPropItem = (from aa in _DbContext.MfgOrderPropItem.AsNoTracking()
                                                    join ab in _DbContext.Prop.AsNoTracking() on aa.PropId equals ab.PropId
                                                    where aa.MfgOrderId == a.MfgOrderId
                                                    select new MfgOrderPropItemDto
                                                    {
                                                        MfgOrderPropItemId = aa.MfgOrderPropItemId,
                                                        MfgOrderId = aa.MfgOrderId,
                                                        PropId = aa.PropId,
                                                        PropName = ab.PropName,
                                                        PropValue = aa.PropValue,
                                                    }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException($"查询的生产订单不存在");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<MfgOrderDto> GetMfgOrderList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.MfgOrder.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                            join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                            join e in _DbContext.Area.AsNoTracking() on a.AreaId equals e.AreaId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.Unit.AsNoTracking() on b.MainUnitId equals f.UnitId
                            select new MfgOrderDto
                            {
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderTypeId = a.MfgOrderTypeId,
                                SiteId = a.SiteId,
                                SiteCode = c.SiteCode,
                                SiteName = c.SiteName,
                                AreaId = a.AreaId,
                                AreaCode = es == null ? "" : es.AreaCode,
                                AreaName = es == null ? "" : es.AreaName,
                                MfgOrderTypeCode = d.MfgOrderTypeCode,
                                MfgOrderTypeName = d.MfgOrderTypeName,
                                ProdOrderNo = a.ProdOrderNo,
                                MfgOrderNo = a.MfgOrderNo,
                                MfgOrderDate = a.MfgOrderDate,
                                MfgOrderStatus = a.MfgOrderStatus,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                ProductModelNo = b.InventoryModelNo,
                                ProductUnitName = f.UnitName,
                                Qty = a.Qty,
                                StartDateTime = a.StartDateTime,
                                EndDateTime = a.EndDateTime,
                                Memo = a.Memo,
                                MfgOrderPropItem = (from aa in _DbContext.MfgOrderPropItem.AsNoTracking()
                                                    join ab in _DbContext.Prop.AsNoTracking() on aa.PropId equals ab.PropId
                                                    where aa.MfgOrderId == a.MfgOrderId
                                                    select new MfgOrderPropItemDto
                                                    {
                                                        MfgOrderPropItemId = aa.MfgOrderPropItemId,
                                                        MfgOrderId = aa.MfgOrderId,
                                                        PropId = aa.PropId,
                                                        PropName = ab.PropName,
                                                        PropValue = aa.PropValue,
                                                    }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CheckMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32();
                    _DbContext.SaveChanges();

                    //增加生产订单的创建记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UnCheckMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = MfgOrderStatus.Created.ToInt32();
                    _DbContext.SaveChanges();

                    //增加生产订单的创建记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Created.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CloseMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = (int)MfgOrderStatus.Closed;
                    _DbContext.SaveChanges();

                    //增加生产订单的创建记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Closed.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CpltMfgOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.MfgOrder.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("生产订单不存在！");
                    }
                    model.MfgOrderStatus = (int)MfgOrderStatus.Completed;
                    _DbContext.SaveChanges();

                    //增加生产订单的创建记录
                    var orderOpHistory = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = model.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.Completed.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region WorkOrder

        /// <summary>
        /// 创建生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void CreateWorkOrder(WorkOrderDto entity)
        {
            try
            {
                //单据号检查
                if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo))
                    throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");

                if (entity.Qty <= 0)
                    throw new BusinessException($"订单数量不可为0或者小于0");

                //尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //生产工单
                    var model = new WorkOrder()
                    {
                        WorkOrderId = 0,
                        MfgOrderId = entity.MfgOrderId,
                        ProductId = entity.ProductId,
                        WorkOrderType = entity.WorkOrderType > 0 ? entity.WorkOrderType : WorkOrderType.Common.ToInt32(),
                        LinkedWorkOrderId = entity.LinkedWorkOrderId,
                        OperationId = entity.OperationId,
                        WorkOrderNo = entity.WorkOrderNo,
                        WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                        WorkOrderDate = entity.WorkOrderDate,
                        Qty = entity.Qty,
                        StartDateTime = entity.StartDateTime,
                        EndDateTime = entity.EndDateTime,
                        Memo = entity.Memo,
                    };
                    _DbContext.WorkOrder.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.WorkCenterId > 0)
                    {
                        var workOrderCenterAsgmt = new WorkOrderCenterAsgmt()
                        {
                            Id = 0,
                            WorkCenterId = entity.WorkCenterId,
                            WorkOrderId = model.WorkOrderId,
                            RcdStatus = RcdStatus.Active.ToInt32(),
                            RcdTimestamp = DateTime.Now
                        };
                        _DbContext.WorkOrderCenterAsgmt.Add(workOrderCenterAsgmt);
                        _DbContext.SaveChanges();
                    }

                    //增加生产订单的创建记录
                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 编辑生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void UpdateWorkOrder(WorkOrderDto entity)
        {
            try
            {
                //生产订单存在性检查
                var model = _DbContext.WorkOrder
                    .FirstOrDefault(a => a.WorkOrderId == entity.WorkOrderId);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                //生产订单状态检查，非创建状态不可更改
                if (model.WorkOrderStatus != (int)WorkOrderStatus.Created)
                    throw new BusinessException($"当前生产订单不是新建状态，不可编辑");

                //单据号检查
                if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo && m.WorkOrderId != entity.WorkOrderId))
                    throw new BusinessException("$当前单据号【{entity.WorkOrderNo}】重复");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //更新生产订单
                    model.MfgOrderId = entity.MfgOrderId;
                    model.WorkOrderType = entity.WorkOrderType;
                    model.LinkedWorkOrderId = entity.LinkedWorkOrderId;
                    model.OperationId = entity.OperationId;
                    model.ProductId = entity.ProductId;
                    model.WorkOrderDate = entity.WorkOrderDate;
                    model.WorkOrderNo = entity.WorkOrderNo;
                    model.WorkOrderDate = entity.WorkOrderDate;
                    model.Qty = entity.Qty;
                    model.StartDateTime = entity.StartDateTime;
                    model.EndDateTime = entity.EndDateTime;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    var workOrderCenterAsgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == model.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();

                    if (workOrderCenterAsgmt == null)
                    {
                        if (entity.WorkCenterId > 0)
                        {
                            _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                            {
                                Id = 0,
                                WorkCenterId = entity.WorkCenterId,
                                WorkOrderId = model.WorkOrderId,
                                RcdStatus = RcdStatus.Active.ToInt32(),
                                RcdTimestamp = DateTime.Now
                            });
                            _DbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        if (workOrderCenterAsgmt.WorkCenterId != entity.WorkCenterId)
                        {
                            workOrderCenterAsgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                            _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                            {
                                Id = 0,
                                WorkCenterId = entity.WorkCenterId,
                                WorkOrderId = model.WorkOrderId,
                                RcdStatus = RcdStatus.Active.ToInt32(),
                                RcdTimestamp = DateTime.Now
                            });
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            if (workOrderCenterAsgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
                            {
                                workOrderCenterAsgmt.RcdStatus = RcdStatus.Active.ToInt32();
                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 删除生产工单
        /// </summary>
        /// <param name="id"></param>
        public void DeleteWorkOrderByID(int id)
        {
            try
            {
                // 生产订单存在性检查
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前生产订单不存在");

                // 生产订单状态检查，非创建状态不可删除
                if (model.WorkOrderStatus != WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前生产订单不是新建状态，不可删除");

                // 增加判断，是否已产生后续记录，如：完工记录

                // 尽量晚启动事务，调整成物理删除
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.WorkOrderToolingAsgmt.RemoveRange(_DbContext.WorkOrderToolingAsgmt.Where(m => m.WorkOrderId == id));
                    _DbContext.SaveChanges();

                    _DbContext.WorkOrderCenterAsgmt.RemoveRange(_DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == id));
                    _DbContext.SaveChanges();

                    _DbContext.WorkOrderTransRcd.RemoveRange(_DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == id));
                    _DbContext.SaveChanges();

                    _DbContext.WorkOrder.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据ID查询生产订单的信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public WorkOrderDto GetWorkOrderByID(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(b => b.Site).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join c in _DbContext.Area.AsNoTracking() on b.AreaId equals c.AreaId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            where a.WorkOrderId == id
                            select new WorkOrderDto
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                WorkOrderType = a.WorkOrderType,
                                LinkedWorkOrderId = a.LinkedWorkOrderId,
                                OperationId = a.OperationId,
                                OperationName = ds == null ? "" : ds.OperationName,
                                OperationSn = ds == null ? 0 : ds.OperationSn,
                                ProductId = a.Product.InventoryId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                UnitName = a.Product.MainUnit.UnitName,
                                ProductModelNo = a.Product.InventoryModelNo,

                                SiteId = b.Site.SiteId,
                                SiteCode = b.Site.SiteCode,
                                SiteName = b.Site.SiteName,
                                AreaId = cs == null ? 0 : cs.AreaId,
                                AreaCode = cs == null ? "" : cs.AreaCode,
                                AreaName = cs == null ? "" : cs.AreaName,

                                WorkCenterId = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId : 0,
                                WorkCenterCode = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).WorkCenterCode : "",
                                WorkCenterName = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).WorkCenterName : "",

                                WorkOrderDate = a.WorkOrderDate,
                                WorkOrderStatus = a.WorkOrderStatus,
                                WorkOrderNo = a.WorkOrderNo,
                                Qty = a.Qty,

                                CpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId).Sum(m => m.Qty),
                                ReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt != null).Sum(m => m.Qty),
                                UnReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt == null).Sum(m => m.Qty),
                                CpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == m.WorkOrderId).Sum(m => m.BadQty),
                                ReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt != null).Sum(m => m.BadQty),
                                UnReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt == null).Sum(m => m.BadQty),
                                StartDateTime = a.StartDateTime,
                                EndDateTime = a.EndDateTime,
                                Memo = a.Memo,

                                OpUserId = _DbContext.WorkOrderTransRcd.Any(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created) ?
                                        _DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created).First().OpUserId : 0,
                                OpUserName = _DbContext.WorkOrderTransRcd.Any(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created) ?
                                        _DbContext.User.First(m => m.UserId == _DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created).First().OpUserId).UserName : "",
                                OpDateTime = _DbContext.WorkOrderTransRcd.Any(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created) ?
                                        _DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created).First().OpDateTime : DateTime.MinValue,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException($"查询的生产订单不存在");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据筛选条件查询生产订单的信息，并排序分页
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        public QueryResult<WorkOrderDto> GetWorkOrderList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(b => b.Site).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join c in _DbContext.Area.AsNoTracking() on b.AreaId equals c.AreaId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            join e in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on new { a.WorkOrderId, RcdStatus = RcdStatus.Active.ToInt32() } equals new { e.WorkOrderId, e.RcdStatus } into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkCenter.AsNoTracking() on es.WorkCenterId equals f.WorkCenterId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            select new WorkOrderDto
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                WorkOrderType = a.WorkOrderType,
                                LinkedWorkOrderId = a.LinkedWorkOrderId,
                                OperationId = a.OperationId,
                                OperationName = ds == null ? "" : ds.OperationName,
                                OperationSn = ds == null ? 0 : ds.OperationSn,
                                ProductId = a.Product.InventoryId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                UnitName = a.Product.MainUnit.UnitName,
                                ProductModelNo = a.Product.InventoryModelNo,

                                SiteId = b.Site.SiteId,
                                SiteCode = b.Site.SiteCode,
                                SiteName = b.Site.SiteName,
                                AreaId = cs == null ? (fs == null ? 0 : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaId) : cs.AreaId,
                                AreaCode = cs == null ? (fs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaCode) : cs.AreaCode,
                                AreaName = cs == null ? (fs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == fs.AreaId).AreaName) : cs.AreaName,

                                WorkCenterId = es == null ? 0 : es.WorkCenterId,
                                WorkCenterCode = fs == null ? "" : fs.WorkCenterCode,
                                WorkCenterName = fs == null ? "" : fs.WorkCenterName,

                                WorkOrderDate = a.WorkOrderDate,
                                WorkOrderStatus = a.WorkOrderStatus,
                                WorkOrderNo = a.WorkOrderNo,
                                Qty = a.Qty,

                                CpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId).Sum(m => m.Qty),
                                ReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt != null).Sum(m => m.Qty),
                                UnReviewedCpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt == null).Sum(m => m.Qty),
                                CpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == m.WorkOrderId).Sum(m => m.BadQty),
                                ReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt != null).Sum(m => m.BadQty),
                                UnReviewedCpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId && m.ReviewedAt == null).Sum(m => m.BadQty),
                                StartDateTime = a.StartDateTime,
                                EndDateTime = a.EndDateTime,
                                Memo = a.Memo,

                                OpUserId = _DbContext.WorkOrderTransRcd.Any(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created) ?
                                        _DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created).First().OpUserId : 0,
                                OpUserName = _DbContext.WorkOrderTransRcd.Any(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created) ?
                                        _DbContext.User.First(m => m.UserId == _DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created).First().OpUserId).UserName : "",
                                OpDateTime = _DbContext.WorkOrderTransRcd.Any(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created) ?
                                        _DbContext.WorkOrderTransRcd.Where(m => m.WorkOrderId == a.WorkOrderId && m.WorkOrderStatus == (int)WorkOrderStatus.Created).First().OpDateTime : DateTime.MinValue,
                            };

                if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
                {
                    var value = _HttpContext.HttpContext.Request.Headers["Site"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        int siteId = Convert.ToInt32(value);
                        query = query.Where(m => m.SiteId == siteId);
                    }
                }

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CheckWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Include(a => a.WorkOrderCenterAsgmt).FirstOrDefault(a => a.WorkOrderId == id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前工单不是新建状态，不可发布");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 增加判断，没有绑定工作中心，不允许审核
                    if (model.WorkOrderCenterAsgmt == null || model.WorkOrderCenterAsgmt.Count <= 0)
                        throw new BusinessException($"当前工单未绑定生产中心，不可发布");

                    if (!model.WorkOrderCenterAsgmt.Any(a => a.RcdStatus == RcdStatus.Active.ToInt32()))
                        throw new BusinessException($"当前工单未绑定有效的生产中心，不可发布");

                    model.WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32();
                    _DbContext.SaveChanges();

                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UnCheckWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.Scheduled.ToInt32())
                    throw new BusinessException($"当前工单不是下达状态，不可取消发布");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                    _DbContext.SaveChanges();

                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CheckWorkOrders(List<int> ids, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var id in ids)
                    {
                        var model = _DbContext.WorkOrder.Include(a => a.WorkOrderCenterAsgmt).FirstOrDefault(a => a.WorkOrderId == id);
                        if (model == null)
                            throw new BusinessException($"当前工单不存在");

                        if (model.WorkOrderStatus != WorkOrderStatus.Created.ToInt32())
                            throw new BusinessException($"当前工单不是新建状态，不可发布");

                        // 增加判断，没有绑定工作中心，不允许审核
                        if (model.WorkOrderCenterAsgmt == null || model.WorkOrderCenterAsgmt.Count <= 0)
                            throw new BusinessException($"当前工单未绑定生产中心，不可发布");

                        if (!model.WorkOrderCenterAsgmt.Any(a => a.RcdStatus == RcdStatus.Active.ToInt32()))
                            throw new BusinessException($"当前工单未绑定有效的生产中心，不可发布");

                        model.WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32();
                        _DbContext.SaveChanges();

                        var orderOpHistory = new WorkOrderTransRcd()
                        {
                            Id = 0,
                            WorkOrderId = model.WorkOrderId,
                            WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32(),
                            OpUserId = userId,
                            OpDateTime = DateTime.Now,
                        };
                        _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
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

        public void UnCheckWorkOrders(List<int> ids, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var id in ids)
                    {
                        var model = _DbContext.WorkOrder.Find(id);
                        if (model == null)
                            throw new BusinessException($"当前工单不存在");

                        if (model.WorkOrderStatus != WorkOrderStatus.Scheduled.ToInt32())
                            throw new BusinessException($"当前工单不是下达状态，不可取消发布");

                        model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                        _DbContext.SaveChanges();

                        var orderOpHistory = new WorkOrderTransRcd()
                        {
                            Id = 0,
                            WorkOrderId = model.WorkOrderId,
                            WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                            OpUserId = userId,
                            OpDateTime = DateTime.Now,
                        };
                        _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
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

        public void SplitWorkOrder(List<WorkOrderDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        //生产订单存在性检查
                        var model = _DbContext.WorkOrder.FirstOrDefault(a => a.WorkOrderId == entity.WorkOrderId);
                        if (model == null)
                        {
                            //单据号检查
                            if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo))
                                throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");

                            if (entity.Qty <= 0)
                                throw new BusinessException($"订单数量不可为0或者小于0");

                            //生产工单
                            var workOrder = new WorkOrder()
                            {
                                WorkOrderId = 0,
                                MfgOrderId = entity.MfgOrderId,
                                ProductId = entity.ProductId,
                                WorkOrderType = entity.WorkOrderType,
                                OperationId = entity.OperationId,
                                WorkOrderNo = entity.WorkOrderNo,
                                WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                                WorkOrderDate = entity.WorkOrderDate,
                                Qty = entity.Qty,
                                StartDateTime = entity.StartDateTime,
                                EndDateTime = entity.EndDateTime,
                                Memo = entity.Memo,
                            };
                            _DbContext.WorkOrder.Add(workOrder);
                            _DbContext.SaveChanges();

                            if (entity.WorkCenterId > 0)
                            {
                                var workOrderCenterAsgmt = new WorkOrderCenterAsgmt()
                                {
                                    Id = 0,
                                    WorkCenterId = entity.WorkCenterId,
                                    WorkOrderId = workOrder.WorkOrderId,
                                    RcdStatus = RcdStatus.Active.ToInt32(),
                                    RcdTimestamp = DateTime.Now
                                };
                                _DbContext.WorkOrderCenterAsgmt.Add(workOrderCenterAsgmt);
                                _DbContext.SaveChanges();
                            }

                            //增加生产订单的创建记录
                            var orderOpHistory = new WorkOrderTransRcd()
                            {
                                Id = 0,
                                WorkOrderId = workOrder.WorkOrderId,
                                WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                                OpUserId = entity.OpUserId,
                                OpDateTime = entity.OpDateTime,
                            };
                            _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            //生产订单状态检查，非创建状态不可更改
                            if (model.WorkOrderStatus != (int)WorkOrderStatus.Created)
                                throw new BusinessException($"当前生产订单不是新建状态，不可拆分");

                            //单据号检查
                            if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo && m.WorkOrderId != entity.WorkOrderId))
                                throw new BusinessException("$当前单据号【{entity.WorkOrderNo}】重复");

                            //更新生产订单
                            model.MfgOrderId = entity.MfgOrderId;
                            model.WorkOrderType = entity.WorkOrderType;
                            model.OperationId = entity.OperationId;
                            model.ProductId = entity.ProductId;
                            model.WorkOrderDate = entity.WorkOrderDate;
                            model.WorkOrderNo = entity.WorkOrderNo;
                            model.WorkOrderDate = entity.WorkOrderDate;
                            model.Qty = entity.Qty;
                            model.StartDateTime = entity.StartDateTime;
                            model.EndDateTime = entity.EndDateTime;
                            model.Memo = entity.Memo;
                            _DbContext.SaveChanges();

                            var workOrderCenterAsgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == model.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();

                            if (workOrderCenterAsgmt == null)
                            {
                                if (entity.WorkCenterId > 0)
                                {
                                    _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                                    {
                                        Id = 0,
                                        WorkCenterId = entity.WorkCenterId,
                                        WorkOrderId = model.WorkOrderId,
                                        RcdStatus = RcdStatus.Active.ToInt32(),
                                        RcdTimestamp = DateTime.Now
                                    });
                                    _DbContext.SaveChanges();
                                }
                            }
                            else
                            {
                                if (workOrderCenterAsgmt.WorkCenterId != entity.WorkCenterId)
                                {
                                    workOrderCenterAsgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                                    _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                                    {
                                        Id = 0,
                                        WorkCenterId = entity.WorkCenterId,
                                        WorkOrderId = model.WorkOrderId,
                                        RcdStatus = RcdStatus.Active.ToInt32(),
                                        RcdTimestamp = DateTime.Now
                                    });
                                    _DbContext.SaveChanges();
                                }
                                else
                                {
                                    if (workOrderCenterAsgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
                                    {
                                        workOrderCenterAsgmt.RcdStatus = RcdStatus.Active.ToInt32();
                                        _DbContext.SaveChanges();
                                    }
                                }
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveWorkOrder(List<WorkOrderDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        //生产订单存在性检查
                        var model = _DbContext.WorkOrder.FirstOrDefault(a => a.WorkOrderId == entity.WorkOrderId);
                        if (model == null)
                            throw new BusinessException($"当前生产订单不存在");

                        //生产订单状态检查，非创建状态不可更改
                        if (!(model.WorkOrderStatus == (int)WorkOrderStatus.Created || model.WorkOrderStatus == (int)WorkOrderStatus.Scheduled || model.WorkOrderStatus == (int)WorkOrderStatus.Suspended))
                            throw new BusinessException($"当前生产订单不是新建、下达或者挂起状态，不可保存");

                        //更新生产订单
                        model.WorkOrderType = entity.WorkOrderType;
                        model.ProductId = entity.ProductId;
                        model.WorkOrderDate = entity.WorkOrderDate;
                        model.WorkOrderNo = entity.WorkOrderNo;
                        model.WorkOrderDate = entity.WorkOrderDate;
                        model.Qty = entity.Qty;
                        model.StartDateTime = entity.StartDateTime;
                        model.EndDateTime = entity.EndDateTime;
                        model.Memo = entity.Memo;
                        _DbContext.SaveChanges();

                        var workOrderCenterAsgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == model.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();
                        if (workOrderCenterAsgmt == null)
                        {
                            if (entity.WorkCenterId > 0)
                            {
                                _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                                {
                                    Id = 0,
                                    WorkCenterId = entity.WorkCenterId,
                                    WorkOrderId = model.WorkOrderId,
                                    RcdStatus = RcdStatus.Active.ToInt32(),
                                    RcdTimestamp = DateTime.Now
                                });
                                _DbContext.SaveChanges();
                            }
                        }
                        else
                        {
                            if (workOrderCenterAsgmt.WorkCenterId != entity.WorkCenterId)
                            {
                                workOrderCenterAsgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                                _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt()
                                {
                                    Id = 0,
                                    WorkCenterId = entity.WorkCenterId,
                                    WorkOrderId = model.WorkOrderId,
                                    RcdStatus = RcdStatus.Active.ToInt32(),
                                    RcdTimestamp = DateTime.Now
                                });
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                if (workOrderCenterAsgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
                                {
                                    workOrderCenterAsgmt.RcdStatus = RcdStatus.Active.ToInt32();
                                    _DbContext.SaveChanges();
                                }
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void StartWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus == WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前工单为创建状态，无法启动");
                if (model.WorkOrderStatus == WorkOrderStatus.Closed.ToInt32())
                    throw new BusinessException($"当前工单为关闭状态，无法启动");
                if (model.WorkOrderStatus == WorkOrderStatus.Completed.ToInt32())
                    throw new BusinessException($"当前工单为完成状态，无法启动");

                var asgmt = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkCenter).Where(m => m.WorkOrderId == id).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();
                if (asgmt == null || asgmt.RcdStatus != (int)RcdStatus.Active)
                {
                    throw new BusinessException($"未指定生产中心，无法启动");
                }
                else
                {
                    //查看该生产中心，是否有其他的工单正在生产
                    if (_DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).Any(m => m.WorkOrderId != id && m.WorkCenterId == asgmt.WorkCenterId && m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.InProcess))
                    {
                        var wo = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).First(m => m.WorkOrderId != id && m.WorkCenterId == asgmt.WorkCenterId && m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.InProcess);
                        throw new BusinessException($"【{asgmt.WorkCenter.WorkCenterName}】正在执行工单【{wo.WorkOrder.WorkOrderNo}】");
                    }
                    else
                    {
                        if (_DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).Any(m => m.WorkOrderId != id && m.WorkCenterId == asgmt.WorkCenterId && m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.Suspended && m.RcdStatus == (int)RcdStatus.Active))
                        {
                            var wo = _DbContext.WorkOrderCenterAsgmt.Include(m => m.WorkOrder).First(m => m.WorkOrderId != id && m.WorkCenterId == asgmt.WorkCenterId && m.WorkOrder.WorkOrderStatus == (int)WorkOrderStatus.Suspended && m.RcdStatus == (int)RcdStatus.Active);
                            throw new BusinessException($"【{asgmt.WorkCenter.WorkCenterName}】被工单【{wo.WorkOrder.WorkOrderNo}】占用");
                        }
                    }
                }

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderStatus = WorkOrderStatus.InProcess.ToInt32();
                    _DbContext.SaveChanges();

                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.InProcess.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CpltWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus == WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前工单为创建状态，不允许完成");
                if (model.WorkOrderStatus == WorkOrderStatus.Closed.ToInt32())
                    throw new BusinessException($"当前工单为关闭状态，无法完成");
                if (model.WorkOrderStatus == WorkOrderStatus.Completed.ToInt32())
                    throw new BusinessException($"当前工单为完成状态，无需再次完成");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderStatus = WorkOrderStatus.Completed.ToInt32();
                    _DbContext.SaveChanges();

                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Completed.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CloseWorkOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus == WorkOrderStatus.Completed.ToInt32())
                    throw new BusinessException($"当前工单为完成状态，无法关闭");
                if (model.WorkOrderStatus == WorkOrderStatus.Closed.ToInt32())
                    throw new BusinessException($"当前工单为关闭状态，无需再次关闭");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderStatus = WorkOrderStatus.Closed.ToInt32();
                    _DbContext.SaveChanges();

                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Closed.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };

                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SuspendWorkOrder(int id, int userId, bool isRelease)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus != WorkOrderStatus.InProcess.ToInt32())
                    throw new BusinessException($"当前工单不是执行状态，无法挂起");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (isRelease)
                    {
                        model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                        _DbContext.SaveChanges();

                        var asgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == id).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();
                        if (asgmt != null)
                        {
                            asgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                            _DbContext.SaveChanges();
                        }

                        var orderOpHistory = new WorkOrderTransRcd()
                        {
                            Id = 0,
                            WorkOrderId = model.WorkOrderId,
                            WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                            OpUserId = userId,
                            OpDateTime = DateTime.Now,
                        };
                        _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        model.WorkOrderStatus = WorkOrderStatus.Suspended.ToInt32();
                        _DbContext.SaveChanges();

                        var orderOpHistory = new WorkOrderTransRcd()
                        {
                            Id = 0,
                            WorkOrderId = model.WorkOrderId,
                            WorkOrderStatus = WorkOrderStatus.Suspended.ToInt32(),
                            OpUserId = userId,
                            OpDateTime = DateTime.Now,
                        };
                        _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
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

        /// <summary>
        /// 创建简易的生产订单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void CreateSimpleWorkOrderForApp(WorkOrderDto entity)
        {
            try
            {
                if (entity.WorkCenterId <= 0)
                    throw new BusinessException($"请指定生产中心");

                // 单据号检查
                if (_DbContext.WorkOrder.Any(m => m.WorkOrderNo == entity.WorkOrderNo))
                    throw new BusinessException($"当前单据号【{entity.WorkOrderNo}】重复");

                if (entity.Qty <= 0)
                    throw new BusinessException($"订单数量不可为0或者小于0");

                // 尽量晚启动事务
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 生产订单类型
                    int mfgOrderTypeId = 0;
                    var mfgOrderType = _DbContext.MfgOrderType.FirstOrDefault();
                    if (mfgOrderType == null)
                    {
                        var orderType = new MfgOrderType()
                        {
                            MfgOrderTypeId = 0,
                            MfgOrderTypeCode = "Common",
                            MfgOrderTypeName = "普通",
                            Memo = "",
                        };
                        _DbContext.MfgOrderType.Add(orderType);
                        _DbContext.SaveChanges();

                        mfgOrderTypeId = orderType.MfgOrderTypeId;
                    }
                    else
                    {
                        mfgOrderTypeId = mfgOrderType.MfgOrderTypeId;
                    }

                    // 生产订单
                    var mfgOrder = new MfgOrder()
                    {
                        MfgOrderId = 0,
                        MfgOrderTypeId = mfgOrderTypeId,
                        SiteId = entity.SiteId,
                        ProdOrderNo = entity.WorkOrderNo,
                        MfgOrderNo = entity.WorkOrderNo,
                        MfgOrderStatus = MfgOrderStatus.InProcess.ToInt32(),
                        MfgOrderDate = entity.WorkOrderDate,
                        ProductId = entity.ProductId,
                        Qty = entity.Qty,
                        StartDateTime = entity.StartDateTime,
                        EndDateTime = entity.EndDateTime,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.MfgOrder.Add(mfgOrder);
                    _DbContext.SaveChanges();

                    // 增加生产订单的执行记录
                    var orderTransRcd = new MfgOrderTransRcd()
                    {
                        Id = 0,
                        MfgOrderId = mfgOrder.MfgOrderId,
                        MfgOrderStatus = MfgOrderStatus.InProcess.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.MfgOrderTransRcd.Add(orderTransRcd);
                    _DbContext.SaveChanges();

                    // 根据产品编码去寻找Tooling(Mold)是否创建
                    int moldId = 0;
                    var mold = _DbContext.Tooling.FirstOrDefault(a => a.ToolingCode == entity.ProductCode);
                    if (mold == null)
                    {
                        // 工装类型
                        var toolingType = _DbContext.ToolingType.FirstOrDefault(a => a.ToolingTypeCode == "InjectionMold");

                        // 根据产品创建工装
                        var tooling = new Tooling()
                        {
                            ToolingId = 0,
                            ToolingTypeId = toolingType.ToolingTypeId, // 缺少查询接口
                            ToolingCode = entity.ProductCode,
                            ToolingName = entity.ProductName,
                            Manufacturer = "",
                            MfdDate = DateTime.Now,
                            Memo = "",
                        };
                        _DbContext.Tooling.Add(tooling);
                        _DbContext.SaveChanges();

                        // 模具的模穴数
                        var injectionMold = new InjectionMold()
                        {
                            InjectionMoldId = 0,
                            ToolingId = tooling.ToolingId,
                            CavityQty = entity.CavityQty,
                            UsefulCavityQty = entity.CavityQty,
                        };
                        _DbContext.InjectionMold.Add(injectionMold);
                        _DbContext.SaveChanges();

                        moldId = tooling.ToolingId;
                    }
                    else
                    {
                        moldId = mold.ToolingId;
                    }

                    // 生产工单
                    var model = new WorkOrder()
                    {
                        WorkOrderId = 0,
                        MfgOrderId = mfgOrder.MfgOrderId,
                        ProductId = entity.ProductId,
                        WorkOrderType = WorkOrderType.Common.ToInt32(),
                        WorkOrderNo = entity.WorkOrderNo,
                        WorkOrderStatus = WorkOrderStatus.InProcess.ToInt32(),
                        WorkOrderDate = entity.WorkOrderDate,
                        Qty = entity.Qty,
                        StartDateTime = entity.StartDateTime,
                        EndDateTime = entity.EndDateTime,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.WorkOrder.Add(model);
                    _DbContext.SaveChanges();

                    // 工作中心
                    var workOrderCenterAsgmt = new WorkOrderCenterAsgmt()
                    {
                        Id = 0,
                        WorkCenterId = entity.WorkCenterId,
                        WorkOrderId = model.WorkOrderId,
                        RcdStatus = RcdStatus.Active.ToInt32(),
                        RcdTimestamp = DateTime.Now
                    };
                    _DbContext.WorkOrderCenterAsgmt.Add(workOrderCenterAsgmt);
                    _DbContext.SaveChanges();

                    // 工装（目前特指模具）
                    var workOrderToolingAsgmt = new WorkOrderToolingAsgmt()
                    {
                        Id = 0,
                        ToolingId = moldId,
                        WorkOrderId = model.WorkOrderId,
                        RcdStatus = RcdStatus.Active.ToInt32(),
                        RcdTimestamp = DateTime.Now
                    };
                    _DbContext.WorkOrderToolingAsgmt.Add(workOrderToolingAsgmt);
                    _DbContext.SaveChanges();

                    // 增加生产订单的执行记录
                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.InProcess.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CpltSimpleWorkOrderForApp(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkOrder.Find(id);
                if (model == null)
                    throw new BusinessException($"当前工单不存在");

                if (model.WorkOrderStatus == WorkOrderStatus.Created.ToInt32())
                    throw new BusinessException($"当前工单为创建状态，不允许完成");
                if (model.WorkOrderStatus == WorkOrderStatus.Closed.ToInt32())
                    throw new BusinessException($"当前工单为关闭状态，无法完成");
                if (model.WorkOrderStatus == WorkOrderStatus.Completed.ToInt32())
                    throw new BusinessException($"当前工单为完成状态，无需再次完成");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 生产工单完成
                    model.WorkOrderStatus = WorkOrderStatus.Completed.ToInt32();
                    _DbContext.SaveChanges();

                    var orderOpHistory = new WorkOrderTransRcd()
                    {
                        Id = 0,
                        WorkOrderId = model.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Completed.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.WorkOrderTransRcd.Add(orderOpHistory);
                    _DbContext.SaveChanges();

                    // 生产订单完成
                    var mfgOrder = _DbContext.MfgOrder.Find(model.MfgOrderId);
                    if (mfgOrder != null)
                    {
                        mfgOrder.MfgOrderStatus = MfgOrderStatus.Completed.ToInt32();

                        var orderTransRcd = new MfgOrderTransRcd()
                        {
                            Id = 0,
                            MfgOrderId = model.MfgOrderId,
                            MfgOrderStatus = MfgOrderStatus.Completed.ToInt32(),
                            OpUserId = userId,
                            OpDateTime = DateTime.Now,
                        };
                        _DbContext.MfgOrderTransRcd.Add(orderTransRcd);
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

        #endregion

        #region WorkCpltOrder

        public void CreateWorkCpltOrder(WorkCpltOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("完工单数据不能为空");
                var createdBy = entity.CreatedBy > 0 ? entity.CreatedBy : entity.OpUserId;
                if (createdBy <= 0) throw new BusinessException("创建人不能为空");
                var createdAt = entity.CreatedAt != default ? entity.CreatedAt
                    : (entity.OpDateTime != default ? entity.OpDateTime : DateTime.Now);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new WorkCpltOrder
                    {
                        WorkCpltOrderId = 0,
                        WorkOrderId = entity.WorkOrderId,
                        WorkCpltOrderDate = entity.WorkCpltOrderDate,
                        ProductId = entity.ProductId,
                        WorkCenterId = entity.WorkCenterId,
                        Qty = entity.Qty,
                        BadQty = entity.BadQty,
                        CreatedBy = createdBy,
                        CreatedAt = createdAt,
                        Memo = entity.Memo,
                    };

                    _DbContext.WorkCpltOrder.Add(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateWorkCpltOrder(WorkCpltOrderDto entity)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder
                    .FirstOrDefault(a => a.WorkCpltOrderId == entity.WorkCpltOrderId);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt != null)
                    throw new BusinessException("已审核的完工单不可修改");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.WorkOrderId = entity.WorkOrderId;
                    model.WorkCpltOrderDate = entity.WorkCpltOrderDate;
                    model.ProductId = entity.ProductId;
                    model.WorkCenterId = entity.WorkCenterId;
                    model.Qty = entity.Qty;
                    model.BadQty = entity.BadQty;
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

        public void DeleteWorkCpltOrderByID(int id)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder.Find(id);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt != null)
                    throw new BusinessException("已审核的完工单不可删除");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.WorkCpltOrder.Remove(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CheckWorkCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder.Find(id);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt != null)
                    throw new BusinessException("当前完工单已审核");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.ReviewedBy = userId;
                    model.ReviewedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UnCheckWorkCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.WorkCpltOrder.Find(id);
                if (model == null)
                    throw new BusinessException("当前完工单不存在");
                if (model.ReviewedAt == null)
                    throw new BusinessException("当前完工单未审核");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.ReviewedBy = null;
                    model.ReviewedAt = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public WorkCpltOrderDto GetWorkCpltOrderByID(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkCpltOrder.AsNoTracking()
                            join b in _DbContext.WorkOrder.AsNoTracking() on a.WorkOrderId equals b.WorkOrderId
                            join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                            join d in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals d.WorkCenterId
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            where a.WorkCpltOrderId == id
                            select new WorkCpltOrderDto
                            {
                                WorkCpltOrderId = a.WorkCpltOrderId,
                                WorkOrderId = a.WorkOrderId,
                                WorkOrderNo = b.WorkOrderNo,
                                WorkCpltOrderDate = a.WorkCpltOrderDate,
                                ProductId = a.ProductId,
                                ProductCode = c.InventoryCode,
                                ProductName = c.InventoryName,
                                ProductModelNo = c.InventoryModelNo,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = d.WorkCenterCode,
                                WorkCenterName = d.WorkCenterName,
                                Qty = a.Qty,
                                BadQty = a.BadQty,
                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                Memo = a.Memo,
                                OpUserId = a.CreatedBy,
                                OpUserName = cu != null ? cu.UserName : "",
                                OpDateTime = a.CreatedAt,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("查询的完工单不存在");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<WorkCpltOrderDto> GetWorkCpltOrderList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkCpltOrder.AsNoTracking()
                            join b in _DbContext.WorkOrder.AsNoTracking() on a.WorkOrderId equals b.WorkOrderId
                            join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                            join d in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals d.WorkCenterId
                            join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                            from cu in cuGrp.DefaultIfEmpty()
                            join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                            from ru in ruGrp.DefaultIfEmpty()
                            select new WorkCpltOrderDto
                            {
                                WorkCpltOrderId = a.WorkCpltOrderId,
                                WorkOrderId = a.WorkOrderId,
                                WorkOrderNo = b.WorkOrderNo,
                                WorkCpltOrderDate = a.WorkCpltOrderDate,
                                ProductId = a.ProductId,
                                ProductCode = c.InventoryCode,
                                ProductName = c.InventoryName,
                                ProductModelNo = c.InventoryModelNo,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = d.WorkCenterCode,
                                WorkCenterName = d.WorkCenterName,
                                Qty = a.Qty,
                                BadQty = a.BadQty,
                                CreatedBy = a.CreatedBy,
                                CreatedByName = cu != null ? cu.UserName : "",
                                CreatedAt = a.CreatedAt,
                                ReviewedBy = a.ReviewedBy,
                                ReviewedByName = ru != null ? ru.UserName : "",
                                ReviewedAt = a.ReviewedAt,
                                Memo = a.Memo,
                                OpUserId = a.CreatedBy,
                                OpUserName = cu != null ? cu.UserName : "",
                                OpDateTime = a.CreatedAt,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region ProdCpltOrder

        public void CreateProdCpltOrder(ProdCpltOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("成品完工单数据不能为空");
                var createdBy = entity.CreatedBy > 0 ? entity.CreatedBy : 0;
                if (createdBy <= 0) throw new BusinessException("创建人不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new ProdCpltOrder
                    {
                        ProdCpltOrderId = 0,
                        MfgOrderId = entity.MfgOrderId,
                        ProductId = entity.ProductId,
                        AreaId = entity.AreaId,
                        StorageZoneId = entity.StorageZoneId,
                        ProdCpltOrderDate = entity.ProdCpltOrderDate,
                        Qty = entity.Qty,
                        CreatedBy = createdBy,
                        CreatedAt = entity.CreatedAt != default ? entity.CreatedAt : DateTime.Now,
                        Memo = entity.Memo,
                    };
                    _DbContext.ProdCpltOrder.Add(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateProdCpltOrder(ProdCpltOrderDto entity)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(entity.ProdCpltOrderId);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt != null) throw new BusinessException("已审核的成品完工单不可修改");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.MfgOrderId = entity.MfgOrderId;
                    model.ProductId = entity.ProductId;
                    model.AreaId = entity.AreaId;
                    model.StorageZoneId = entity.StorageZoneId;
                    model.ProdCpltOrderDate = entity.ProdCpltOrderDate;
                    model.Qty = entity.Qty;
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

        public void DeleteProdCpltOrderByID(int id)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(id);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt != null) throw new BusinessException("已审核的成品完工单不可删除");

                _DbContext.ProdCpltOrder.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CheckProdCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(id);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt != null) throw new BusinessException("当前成品完工单已审核");

                model.ReviewedBy = userId;
                model.ReviewedAt = DateTime.Now;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UnCheckProdCpltOrder(int id, int userId)
        {
            try
            {
                var model = _DbContext.ProdCpltOrder.Find(id);
                if (model == null) throw new BusinessException("成品完工单不存在");
                if (model.ReviewedAt == null) throw new BusinessException("当前成品完工单未审核");

                model.ReviewedBy = null;
                model.ReviewedAt = null;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ProdCpltOrderDto GetProdCpltOrderByID(int id)
        {
            var query = from a in _DbContext.ProdCpltOrder.AsNoTracking()
                        join b in _DbContext.MfgOrder.AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                        join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                        join d in _DbContext.Area.AsNoTracking() on a.AreaId equals d.AreaId
                        join e in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals e.StorageZoneId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                        from cu in cuGrp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                        from ru in ruGrp.DefaultIfEmpty()
                        where a.ProdCpltOrderId == id
                        select new ProdCpltOrderDto
                        {
                            ProdCpltOrderId = a.ProdCpltOrderId,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = b.MfgOrderNo,
                            ProductId = a.ProductId,
                            ProductCode = c.InventoryCode,
                            ProductName = c.InventoryName,
                            AreaId = a.AreaId,
                            AreaCode = d.AreaCode,
                            AreaName = d.AreaName,
                            StorageZoneId = a.StorageZoneId,
                            StorageZoneCode = e.StorageZoneCode,
                            StorageZoneName = e.StorageZoneName,
                            ProdCpltOrderDate = a.ProdCpltOrderDate,
                            Qty = a.Qty,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu != null ? cu.UserName : "",
                            CreatedAt = a.CreatedAt,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedByName = ru != null ? ru.UserName : "",
                            ReviewedAt = a.ReviewedAt,
                            Memo = a.Memo,
                        };

            var model = query.FirstOrDefault();
            if (model == null) throw new BusinessException("成品完工单不存在");
            return model;
        }

        public QueryResult<ProdCpltOrderDto> GetProdCpltOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.ProdCpltOrder.AsNoTracking()
                        join b in _DbContext.MfgOrder.AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                        join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                        join d in _DbContext.Area.AsNoTracking() on a.AreaId equals d.AreaId
                        join e in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals e.StorageZoneId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuGrp
                        from cu in cuGrp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                        from ru in ruGrp.DefaultIfEmpty()
                        select new ProdCpltOrderDto
                        {
                            ProdCpltOrderId = a.ProdCpltOrderId,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = b.MfgOrderNo,
                            ProductId = a.ProductId,
                            ProductCode = c.InventoryCode,
                            ProductName = c.InventoryName,
                            AreaId = a.AreaId,
                            AreaCode = d.AreaCode,
                            AreaName = d.AreaName,
                            StorageZoneId = a.StorageZoneId,
                            StorageZoneCode = e.StorageZoneCode,
                            StorageZoneName = e.StorageZoneName,
                            ProdCpltOrderDate = a.ProdCpltOrderDate,
                            Qty = a.Qty,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu != null ? cu.UserName : "",
                            CreatedAt = a.CreatedAt,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedByName = ru != null ? ru.UserName : "",
                            ReviewedAt = a.ReviewedAt,
                            Memo = a.Memo,
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion
    }
}
