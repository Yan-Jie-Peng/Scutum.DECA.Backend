using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class UiSettingService : IUiSettingService
    {
        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _httpContext;

        public UiSettingService(ScutumContext context, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _httpContext = httpContext;
        }

        public void DeleteUiSetting(string tableCode, int userId, string sysClient)
        {
            try
            {
                var UiSetting = _DbContext.UiSetting.FirstOrDefault(m => m.UserId == userId && m.SystemClient == sysClient);
                if (UiSetting == null)
                {
                    throw new Exception("用户未设定自定义列");
                }
                var UiTable = _DbContext.UiTable.FirstOrDefault(m => m.UiTableCode == tableCode && m.UiSettingId == UiSetting.UiSettingId);
                if (UiTable == null)
                {
                    throw new Exception("用户未对当前表设定自定义列");
                }
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    _DbContext.UiColumn.RemoveRange(_DbContext.UiColumn.Where(m => m.UiTableId == UiTable.UiTableId));
                    _DbContext.SaveChanges();
                    _DbContext.UiTable.Remove(UiTable);
                    _DbContext.SaveChanges();
                    if (!_DbContext.UiTable.Any(m => m.UiSettingId == UiSetting.UiSettingId))
                    {
                        _DbContext.UiSetting.Remove(UiSetting);
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public UiSettingDto GetUiSetting(string tableCode, int userId, string sysClient)
        {
            try
            {
                var uiSetting = (from x in _DbContext.UiSetting
                                 where x.UserId == userId && x.SystemClient == sysClient
                                 select new UiSettingDto()
                                 {
                                     UiSettingId = x.UiSettingId,
                                     SystemClient = x.SystemClient,
                                     UserId = x.UserId,
                                     IsPublic = x.IsPublic,
                                     UiTables = (from a in _DbContext.UiTable.Include(m => m.UiSetting)
                                                 where a.UiTableCode == tableCode && a.UiSettingId == x.UiSettingId
                                                 select new UiTableDto()
                                                 {
                                                     UiTableId = a.UiTableId,
                                                     UiTableCode = a.UiTableCode,
                                                     UiColumns = (from b in _DbContext.UiColumn
                                                                  where b.UiTableId == a.UiTableId
                                                                  select new UiColumnDto()
                                                                  {
                                                                      AlignMode = b.AlignMode,
                                                                      ColumnCode = b.ColumnCode,
                                                                      ColumnDisplayName = b.ColumnDisplayName,
                                                                      ColumnSn = b.ColumnSn,
                                                                      ColumnWidth = b.ColumnWidth,
                                                                      FormatString = b.FormatString,
                                                                      FreezeMode = b.FreezeMode,
                                                                      IsVisible = b.IsVisible,
                                                                      UiColumnId = b.UiColumnId
                                                                  }).ToList()
                                                 }).ToList()
                                 }).FirstOrDefault();
                if (uiSetting == null)
                {
                    uiSetting = (from x in _DbContext.UiSetting
                                 where x.IsPublic && x.SystemClient == sysClient
                                 select new UiSettingDto()
                                 {
                                     UiSettingId = x.UiSettingId,
                                     SystemClient = x.SystemClient,
                                     UserId = x.UserId,
                                     IsPublic = x.IsPublic,
                                     UiTables = (from a in _DbContext.UiTable.Include(m => m.UiSetting)
                                                 where a.UiTableCode == tableCode && a.UiSettingId == x.UiSettingId
                                                 select new UiTableDto()
                                                 {
                                                     UiTableId = a.UiTableId,
                                                     UiTableCode = a.UiTableCode,
                                                     UiColumns = (from b in _DbContext.UiColumn
                                                                  where b.UiTableId == a.UiTableId
                                                                  select new UiColumnDto()
                                                                  {
                                                                      AlignMode = b.AlignMode,
                                                                      ColumnCode = b.ColumnCode,
                                                                      ColumnDisplayName = b.ColumnDisplayName,
                                                                      ColumnSn = b.ColumnSn,
                                                                      ColumnWidth = b.ColumnWidth,
                                                                      FormatString = b.FormatString,
                                                                      FreezeMode = b.FreezeMode,
                                                                      IsVisible = b.IsVisible,
                                                                      UiColumnId = b.UiColumnId
                                                                  }).ToList()
                                                 }).ToList()
                                 }).FirstOrDefault();
                }
                return uiSetting;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveUiSetting(UiSettingDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var UiSetting = _DbContext.UiSetting.FirstOrDefault(m => m.UserId == entity.UserId && m.SystemClient == entity.SystemClient);
                    if (UiSetting != null)
                    {
                        UiSetting.IsPublic = entity.IsPublic;
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        UiSetting = new UiSetting()
                        {
                            UiSettingId = 0,
                            IsPublic = entity.IsPublic,
                            SystemClient = entity.SystemClient,
                            UserId = entity.UserId
                        };
                        _DbContext.UiSetting.Add(UiSetting);
                        _DbContext.SaveChanges();
                    }
                    foreach (var uiTable in entity.UiTables)
                    {
                        var UiTable = _DbContext.UiTable.FirstOrDefault(m => m.UiTableCode == uiTable.UiTableCode && m.UiSettingId == UiSetting.UiSettingId);
                        if (UiTable != null)
                        {
                            _DbContext.UiColumn.RemoveRange(_DbContext.UiColumn.Where(m => m.UiTableId == UiTable.UiTableId));
                            _DbContext.SaveChanges();
                            _DbContext.UiTable.Remove(UiTable);
                            _DbContext.SaveChanges();
                        }

                        var UiTableModel = new UiTable()
                        {
                            UiSettingId = UiSetting.UiSettingId,
                            UiTableId = 0,
                            UiTableCode = uiTable.UiTableCode
                        };
                        _DbContext.UiTable.Add(UiTableModel);
                        _DbContext.SaveChanges();

                        foreach (var uiColumn in uiTable.UiColumns)
                        {
                            var UiColumnModel = new UiColumn()
                            {
                                UiColumnId = 0,
                                UiTableId = UiTableModel.UiTableId,
                                AlignMode = uiColumn.AlignMode,
                                ColumnCode = uiColumn.ColumnCode,
                                ColumnDisplayName = uiColumn.ColumnDisplayName,
                                ColumnSn = uiColumn.ColumnSn,
                                ColumnWidth = uiColumn.ColumnWidth,
                                FormatString = uiColumn.FormatString,
                                FreezeMode = uiColumn.FreezeMode,
                                IsVisible = uiColumn.IsVisible
                            };
                            _DbContext.UiColumn.Add(UiColumnModel);
                            _DbContext.SaveChanges();
                        }
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
