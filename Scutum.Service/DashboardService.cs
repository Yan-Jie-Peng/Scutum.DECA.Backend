using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public class DashboardService : IDashboardService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public DashboardService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        #region Dashboard

        public void CreateDashboard(DashboardDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new Dashboard()
                    {
                        DashboardId = 0,
                        DashboardType = entity.DashboardType,
                        DashboardSN = entity.DashboardSN,
                        DashboardName = entity.DashboardName,
                        BackgroundImage = entity.BackgroundImage,
                        RefreshInterval = entity.RefreshInterval,
                        Memo = entity.Memo
                    };

                    if (entity.DashboardCardCfg != null && entity.DashboardCardCfg.Count > 0)
                    {
                        foreach (var item in entity.DashboardCardCfg)
                        {
                            model.DashboardCardCfg.Add(new DashboardCardCfg()
                            {
                                DashboardCardCfgId = 0,
                                DashboardCardId = item.DashboardCardId,
                                DashboardId = model.DashboardId,
                                Width = item.Width,
                                XPoint = item.XPoint,
                                Height = item.Height,
                                YPoint = item.YPoint
                            });
                        }
                    }

                    _DbContext.Dashboard.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateDashboard(DashboardDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 存在性检查
                    var model = _DbContext.Dashboard
                        .Include(a => a.DashboardCardCfg)
                        .FirstOrDefault(a => a.DashboardId == entity.DashboardId);
                    if (model == null)
                        throw new BusinessException("看板不存在");

                    model.DashboardType = entity.DashboardType;
                    model.DashboardSN = entity.DashboardSN;
                    model.DashboardName = entity.DashboardName;
                    model.BackgroundImage = entity.BackgroundImage;
                    model.RefreshInterval = entity.RefreshInterval;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 已旧明细为目标取得删除明细
                    foreach (var itemOld in model.DashboardCardCfg)
                    {
                        if (!entity.DashboardCardCfg.Any(m => m.DashboardCardCfgId == itemOld.DashboardCardCfgId))
                        {
                            // 删除DashboardCardCfg
                            _DbContext.DashboardCardCfg.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.DashboardCardCfg != null && entity.DashboardCardCfg.Count > 0)
                    {
                        foreach (var item in entity.DashboardCardCfg)
                        {
                            var cardcfg = model.DashboardCardCfg.FirstOrDefault(m => m.DashboardCardCfgId == item.DashboardCardCfgId);
                            if (cardcfg == null)
                            {
                                model.DashboardCardCfg.Add(new DashboardCardCfg()
                                {
                                    DashboardCardCfgId = 0,
                                    DashboardCardId = item.DashboardCardId,
                                    DashboardId = model.DashboardId,
                                    Width = item.Width,
                                    XPoint = item.XPoint,
                                    Height = item.Height,
                                    YPoint = item.YPoint
                                });
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                cardcfg.DashboardCardId = item.DashboardCardId;
                                cardcfg.DashboardId = item.DashboardCardId;
                                cardcfg.Width = item.Width;
                                cardcfg.XPoint = item.XPoint;
                                cardcfg.Height = item.Height;
                                cardcfg.YPoint = item.YPoint;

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

        public void DeleteDashboardById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Dashboard.Find(id);
                    if (model == null)
                        throw new BusinessException("看板不存在");

                    _DbContext.DashboardCardCfg.RemoveRange(_DbContext.DashboardCardCfg.Where(m => m.DashboardId == model.DashboardId));
                    _DbContext.SaveChanges();

                    _DbContext.Dashboard.Remove(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public DashboardDto GetDashboardById(int id)
        {
            try
            {
                var query = from a in _DbContext.Dashboard.AsNoTracking()
                            where a.DashboardId == id
                            select new DashboardDto
                            {
                                DashboardId = a.DashboardId,
                                DashboardType = a.DashboardType,
                                DashboardSN = a.DashboardSN,
                                DashboardName = a.DashboardName,
                                BackgroundImage = a.BackgroundImage,
                                RefreshInterval = a.RefreshInterval,
                                Memo = a.Memo,
                                DashboardCardCfg = (from aa in _DbContext.DashboardCardCfg.Include(aa => aa.DashboardCard)
                                                    where aa.DashboardId == a.DashboardId
                                                    select new DashboardCardCfgDto()
                                                    {
                                                        DashboardCardCfgId = aa.DashboardCardCfgId,
                                                        DashboardCardId = aa.DashboardCardId,
                                                        CardName = aa.DashboardCard.CardName,
                                                        CardAddress = aa.DashboardCard.CardAddress,
                                                        CardImage = aa.DashboardCard.CardImage,
                                                        CardSN = aa.DashboardCard.CardSN,
                                                        DashboardId = aa.DashboardId,
                                                        Width = aa.Width,
                                                        XPoint = aa.XPoint,
                                                        Height = aa.Height,
                                                        YPoint = aa.YPoint
                                                    }).ToList()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("看板记录不存在");
                }

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<DashboardDto> GetDashboardList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Dashboard.AsNoTracking()
                            select new DashboardDto
                            {
                                DashboardId = a.DashboardId,
                                DashboardType = a.DashboardType,
                                DashboardSN = a.DashboardSN,
                                DashboardName = a.DashboardName,
                                BackgroundImage = a.BackgroundImage,
                                RefreshInterval = a.RefreshInterval,
                                Memo = a.Memo,
                                DashboardCardCfg = (from aa in _DbContext.DashboardCardCfg.Include(aa => aa.DashboardCard)
                                                    where aa.DashboardId == a.DashboardId
                                                    select new DashboardCardCfgDto()
                                                    {
                                                        DashboardCardCfgId = aa.DashboardCardCfgId,
                                                        DashboardCardId = aa.DashboardCardId,
                                                        CardName = aa.DashboardCard.CardName,
                                                        CardAddress = aa.DashboardCard.CardAddress,
                                                        CardImage = aa.DashboardCard.CardImage,
                                                        CardSN = aa.DashboardCard.CardSN,
                                                        DashboardId = aa.DashboardId,
                                                        Width = aa.Width,
                                                        XPoint = aa.XPoint,
                                                        Height = aa.Height,
                                                        YPoint = aa.YPoint
                                                    }).ToList()
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<DashboardCardDto> GetDashboardCardList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.DashboardCard.AsNoTracking()
                            select new DashboardCardDto
                            {
                                DashboardCardId = a.DashboardCardId,
                                SystemEdition = a.SystemEdition,
                                CardName = a.CardName,
                                CardSN = a.CardSN,
                                CardImage = a.CardImage,
                                CardAddress = a.CardAddress,
                                IsVisible = a.IsVisible,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region SubtitleType

        public void CreateSubtitleType(SubtitleTypeDto entity)
        {
            try
            {
                var subtitleType = new SubtitleType()
                {
                    SubtitleTypeId = 0,
                    SubtitleTypeName = entity.SubtitleTypeName,
                    Frequency = entity.Frequency,
                    ForeColor = entity.ForeColor,
                    BackColor = entity.BackColor,
                    IsShowAlways = entity.IsShowAlways,
                };

                _DbContext.SubtitleType.Add(subtitleType);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateSubtitleType(SubtitleTypeDto entity)
        {
            try
            {
                var model = _DbContext.SubtitleType.Find(entity.SubtitleTypeId);
                if (model == null)
                    throw new BusinessException("������该大屏������");

                model.SubtitleTypeName = entity.SubtitleTypeName;
                model.Frequency = entity.Frequency;
                model.ForeColor = entity.ForeColor;
                model.BackColor = entity.BackColor;
                model.IsShowAlways = entity.IsShowAlways;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteSubtitleTypeById(int id)
        {
            try
            {
                var model = _DbContext.SubtitleType.Find(id);
                if (model == null)
                    throw new BusinessException("������该大屏������");

                if (_DbContext.Subtitle.Any(a => a.SubtitleTypeId == id))
                    throw new BusinessException("������该大屏�Ѵ��ڣ�������ɾ��");

                _DbContext.SubtitleType.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public SubtitleTypeDto GetSubtitleTypeById(int id)
        {
            try
            {
                var query = from a in _DbContext.SubtitleType.AsNoTracking()
                            where a.SubtitleTypeId == id
                            select new SubtitleTypeDto
                            {
                                SubtitleTypeId = a.SubtitleTypeId,
                                SubtitleTypeName = a.SubtitleTypeName,
                                Frequency = a.Frequency,
                                ForeColor = a.ForeColor,
                                BackColor = a.BackColor,
                                IsShowAlways = a.IsShowAlways,
                                Subtitle = (from aa in _DbContext.Subtitle.AsNoTracking()
                                            where aa.SubtitleTypeId == a.SubtitleTypeId
                                            select new SubtitleDto
                                            {
                                                SubtitleId = aa.SubtitleId,
                                                SubtitleTypeId = aa.SubtitleTypeId,
                                                SubtitleSN = aa.SubtitleSN,
                                                SubtitleContext = aa.SubtitleContext,
                                                IsEnable = aa.IsEnable,
                                            }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("������该大屏������");
                }

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<SubtitleTypeDto> GetSubtitleTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.SubtitleType.AsNoTracking()
                            select new SubtitleTypeDto
                            {
                                SubtitleTypeId = a.SubtitleTypeId,
                                SubtitleTypeName = a.SubtitleTypeName,
                                Frequency = a.Frequency,
                                ForeColor = a.ForeColor,
                                BackColor = a.BackColor,
                                IsShowAlways = a.IsShowAlways,
                                Subtitle = (from aa in _DbContext.Subtitle.AsNoTracking()
                                            where aa.SubtitleTypeId == a.SubtitleTypeId
                                            select new SubtitleDto
                                            {
                                                SubtitleId = aa.SubtitleId,
                                                SubtitleTypeId = aa.SubtitleTypeId,
                                                SubtitleSN = aa.SubtitleSN,
                                                SubtitleContext = aa.SubtitleContext,
                                                IsEnable = aa.IsEnable,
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

        #region Subtitle

        public void CreateSubtitle(SubtitleDto entity)
        {
            try
            {
                var subtitle = new Subtitle()
                {
                    SubtitleId = 0,
                    SubtitleTypeId = entity.SubtitleTypeId,
                    SubtitleSN = entity.SubtitleSN,
                    SubtitleContext = entity.SubtitleContext,
                    IsEnable = entity.IsEnable,
                };

                _DbContext.Subtitle.Add(subtitle);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateSubtitle(SubtitleDto entity)
        {
            try
            {
                var model = _DbContext.Subtitle.Find(entity.SubtitleId);
                if (model == null)
                    throw new BusinessException("������该大屏������");

                model.SubtitleTypeId = entity.SubtitleTypeId;
                model.SubtitleSN = entity.SubtitleSN;
                model.SubtitleContext = entity.SubtitleContext;
                model.IsEnable = entity.IsEnable;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteSubtitleById(int id)
        {
            try
            {
                var model = _DbContext.Subtitle.Find(id);
                if (model == null)
                    throw new BusinessException("������该大屏������");

                _DbContext.Subtitle.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public SubtitleDto GetSubtitleById(int id)
        {
            try
            {
                var query = from a in _DbContext.Subtitle.AsNoTracking()
                            join b in _DbContext.SubtitleType.AsNoTracking() on a.SubtitleTypeId equals b.SubtitleTypeId
                            where a.SubtitleId == id
                            select new SubtitleDto
                            {
                                SubtitleId = a.SubtitleId,
                                SubtitleTypeId = a.SubtitleTypeId,
                                SubtitleTypeName = b.SubtitleTypeName,
                                Frequency = b.Frequency,
                                ForeColor = b.ForeColor,
                                BackColor = b.BackColor,
                                IsShowAlways = b.IsShowAlways,
                                SubtitleSN = a.SubtitleSN,
                                SubtitleContext = a.SubtitleContext,
                                IsEnable = a.IsEnable,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("������该大屏������");
                }

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<SubtitleDto> GetSubtitleList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Subtitle.AsNoTracking()
                            join b in _DbContext.SubtitleType.AsNoTracking() on a.SubtitleTypeId equals b.SubtitleTypeId
                            select new SubtitleDto
                            {
                                SubtitleId = a.SubtitleId,
                                SubtitleTypeId = a.SubtitleTypeId,
                                SubtitleTypeName = b.SubtitleTypeName,
                                Frequency = b.Frequency,
                                ForeColor = b.ForeColor,
                                BackColor = b.BackColor,
                                IsShowAlways = b.IsShowAlways,
                                SubtitleSN = a.SubtitleSN,
                                SubtitleContext = a.SubtitleContext,
                                IsEnable = a.IsEnable,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion
    }
}
