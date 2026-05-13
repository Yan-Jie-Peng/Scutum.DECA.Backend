using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static FastExpressionCompiler.ImTools.FHashMap;

namespace Scutum.Service
{
    public class KingdeeService : IKingdeeService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public KingdeeService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        /// <summary>
        /// 获取原材料列表（根据物料属性：FErpClsID = 1 来区分）
        /// </summary>
        public void GetKingdeeMaterialList()
        {
            try
            {
                // 使用同一个 HttpClient（含 CookieContainer）保证登录会话不丢失
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                using HttpClient client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(10);

                // 先调用登录的接口
                var loginUrl = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc";
                var loginFormData = new Dictionary<string, string>
                {
                    { "acctID", "6979c5525cf778" },
                    { "username", "kingdee" },
                    { "password", "kingdee1!" },
                    { "lcid", "2052" }
                };
                using (var loginContent = new FormUrlEncodedContent(loginFormData))
                using (var loginResponse = client.PostAsync(loginUrl, loginContent).Result)
                {
                    var loginResponseText = loginResponse.Content.ReadAsStringAsync().Result;
                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        throw new BusinessException($"金蝶登录失败，HttpStatusCode={(int)loginResponse.StatusCode}，响应：{loginResponseText}");
                    }

                    var tokenResponse = JsonConvert.DeserializeObject<KingdeeTokenDto>(loginResponseText);
                    if (tokenResponse == null || !(tokenResponse.LoginResultType == 1 || tokenResponse.LoginResultType == -5))
                    {
                        throw new BusinessException($"金蝶登录失败，响应：{loginResponseText}");
                    }
                }

                // 调用获取物料的接口
                var url = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExecuteBillQuery.common.kdsvc";
                var isBreak = true;
                var startRow = 0;
                var limit = 2000;
                while (isBreak)
                {
                    var paramLst = new List<object>();
                    paramLst.Add(new
                    {
                        FormId = "BD_MATERIAL",
                        TopRowCount = 0,
                        Limit = limit,
                        StartRow = startRow,
                        FilterString = "FErpClsID = 1 and FForbidStatus='A' and FDocumentStatus='C'",
                        FieldKeys = "FCategoryID.FNumber,FCategoryID.FName,FNumber,FName,FBaseUnitId.FNumber,FBaseUnitId.FName",
                        OrderString = ""
                    });

                    var requestParam = new
                    {
                        parameters = paramLst
                    };

                    var requestJson = JsonConvert.SerializeObject(requestParam);
                    using var requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
                    using var response = client.PostAsync(url, requestContent).Result;
                    var responseText = response.Content.ReadAsStringAsync().Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"金蝶查询产品失败，HttpStatusCode={(int)response.StatusCode}，响应：{responseText}");
                    }

                    var parsedToken = JToken.Parse(responseText);
                    var dataRows = parsedToken.Type == JTokenType.Array
                        ? parsedToken as JArray
                        : parsedToken["Result"] as JArray;

                    if (dataRows == null)
                    {
                        throw new Exception($"金蝶查询产品返回格式不正确：{responseText}");
                    }

                    List<InventoryDto> list = new List<InventoryDto>();
                    foreach (var row in dataRows)
                    {
                        var item = row as JArray;
                        if (item == null || item.Count < 6)
                        {
                            continue;
                        }

                        // 解析获取的物料信息
                        list.Add(new InventoryDto()
                        {
                            InventoryClassCode = item[0]?.ToString() ?? string.Empty,
                            InventoryClassName = item[1]?.ToString() ?? string.Empty,
                            InventoryCode = item[2]?.ToString() ?? string.Empty,
                            InventoryName = item[3]?.ToString() ?? string.Empty,
                            MainUnitCode = item[4]?.ToString() ?? string.Empty,
                            MainUnitName = item[5]?.ToString() ?? string.Empty
                        });
                    }

                    if (dataRows.Count < limit)
                    {
                        isBreak = false;
                    }
                    startRow = startRow + limit;

                    // 开始往Scutum数据库里面添加物料
                    DateTime now = DateTime.Now;

                    // 获取默认的InventoryType
                    int inventoryTypeId = 0;
                    var inventoryType = _DbContext.InventoryType.FirstOrDefault();
                    if (inventoryType == null)
                    {
                        var invType = new InventoryType()
                        {
                            InventoryTypeId = 1,
                            InventoryTypeCode = "Uncategorized",
                            InventoryTypeName = "无分类",
                            InventoryTypeIcon = "",
                            Memo = ""
                        };
                        _DbContext.SaveChanges();

                        inventoryTypeId = invType.InventoryTypeId;
                    }
                    else
                    {
                        inventoryTypeId = inventoryType.InventoryTypeId;
                    }

                    // 获取默认的UnitGroup
                    int unitGroupId = 0;
                    var unitGroup = _DbContext.UnitGroup.FirstOrDefault();
                    if (unitGroup == null)
                    {
                        var uGroup = new UnitGroup()
                        {
                            UnitGroupId = 0,
                            UnitGroupCode = "Common",
                            UnitGroupName = "常用单位",
                            IsFixedExchangeRate = false,
                            Memo = ""
                        };

                        _DbContext.UnitGroup.Add(uGroup);
                        _DbContext.SaveChanges();

                        unitGroupId = uGroup.UnitGroupId;
                    }
                    else
                    {
                        unitGroupId = unitGroup.UnitGroupId;
                    }

                    // 获取InventoryClassList
                    var inventoryClassList = _DbContext.InventoryClass.ToList();

                    // 获取UnitList
                    var unitList = _DbContext.Unit.Where(a => a.UnitGroupId == unitGroupId).ToList();

                    // 获取InventoryList
                    var inventoryList = _DbContext.Inventory.Where(a => a.IsSelf == true).ToList();

                    if (list != null && list.Count > 0)
                    {
                        foreach (var item in list)
                        {
                            // 判断Inventory是否存在
                            var inventory = inventoryList.FirstOrDefault(a => a.InventoryCode == item.InventoryCode);
                            if (inventory != null)
                                continue;

                            // 判断InventoryClass是否存在
                            int inventoryClassId = 0;
                            var inventoryClass = inventoryClassList.FirstOrDefault(a => a.InventoryClassCode == item.InventoryClassCode);
                            if (inventoryClass == null)
                            {
                                // 创建存货分类
                                var invClass = new InventoryClass()
                                {
                                    InventoryClassId = 0,
                                    InventoryClassCode = item.InventoryClassCode,
                                    InventoryClassName = item.InventoryClassName,
                                    ParentId = 0,
                                    Memo = ""
                                };
                                _DbContext.InventoryClass.Add(invClass);
                                _DbContext.SaveChanges();

                                inventoryClassList.Add(invClass);

                                inventoryClassId = invClass.InventoryClassId;
                            }
                            else
                            {
                                inventoryClassId = inventoryClass.InventoryClassId;
                            }

                            // 判断Unit是否存在
                            int unitId = 0;
                            var unit = unitList.FirstOrDefault(a => a.UnitCode == item.MainUnitCode);
                            if (unit == null)
                            {
                                // 创建单位
                                var un = new Unit()
                                {
                                    UnitId = 0,
                                    UnitCode = item.MainUnitCode,
                                    UnitName = item.MainUnitName,
                                    UnitGroupId = unitGroupId,
                                    ExchangeRate = 0,
                                    IsBasicUnit = false,
                                    Memo = ""
                                };
                                _DbContext.Unit.Add(un);
                                _DbContext.SaveChanges();

                                unitList.Add(un);

                                unitId = un.UnitId;
                            }
                            else
                            {
                                unitId = unit.UnitId;
                            }

                            // 创建Inventory
                            var model = new Inventory()
                            {
                                InventoryId = 0,
                                InventoryClassId = inventoryClassId,
                                InventoryTypeId = inventoryTypeId,
                                InventoryCode = item.InventoryCode,
                                InventoryName = item.InventoryName,
                                InventoryModelNo = item.InventoryModelNo ?? "",
                                InventoryExtCode = item.InventoryExtCode ?? "",
                                InventoryBrand = item.InventoryBrand ?? "",
                                InventoryOrigin = item.InventoryOrigin ?? "",
                                UnitGroupId = unitGroupId,
                                MainUnitId = unitId,
                                StockUnitId = unitId,
                                StartDate = now,
                                EndDate = now.AddYears(100),
                                HasBatch = false,
                                BatchMode = 0,
                                HasSN = false,
                                HasShelfLife = false,
                                ShelfLifeDays = 0,
                                IsSelf = false,
                                IsPurchase = true,
                                IsOutsourcing = false,
                                IsSale = false,
                                IsParts = false,
                                Memo = ""
                            };
                            _DbContext.Inventory.Add(model);
                            _DbContext.SaveChanges();

                            // 把新建的Inventory加入InventoryList
                            inventoryList.Add(model);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取产成品列表（根据物料属性：FErpClsID = 2 来区分）
        /// </summary>
        public void GetKingdeeProductList()
        {
            try
            {
                // 使用同一个 HttpClient（含 CookieContainer）保证登录会话不丢失
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                using HttpClient client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(10);

                // 先调用登录的接口
                var loginUrl = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc";
                var loginFormData = new Dictionary<string, string>
                {
                    { "acctID", "6979c5525cf778" },
                    { "username", "kingdee" },
                    { "password", "kingdee1!" },
                    { "lcid", "2052" }
                };
                using (var loginContent = new FormUrlEncodedContent(loginFormData))
                using (var loginResponse = client.PostAsync(loginUrl, loginContent).Result)
                {
                    var loginResponseText = loginResponse.Content.ReadAsStringAsync().Result;
                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        throw new BusinessException($"金蝶登录失败，HttpStatusCode={(int)loginResponse.StatusCode}，响应：{loginResponseText}");
                    }

                    var tokenResponse = JsonConvert.DeserializeObject<KingdeeTokenDto>(loginResponseText);
                    if (tokenResponse == null || !(tokenResponse.LoginResultType == 1 || tokenResponse.LoginResultType == -5))
                    {
                        throw new BusinessException($"金蝶登录失败，响应：{loginResponseText}");
                    }
                }

                // 调用获取物料的接口
                var url = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExecuteBillQuery.common.kdsvc";
                var isBreak = true;
                var startRow = 0;
                var limit = 2000;
                while (isBreak)
                {
                    var paramLst = new List<object>();
                    paramLst.Add(new
                    {
                        FormId = "BD_MATERIAL",
                        TopRowCount = 0,
                        Limit = limit,
                        StartRow = startRow,
                        FilterString = "FErpClsID = 2 and FForbidStatus='A' and FDocumentStatus='C'",
                        FieldKeys = "FCategoryID.FNumber,FCategoryID.FName,FNumber,FName,FBaseUnitId.FNumber,FBaseUnitId.FName",
                        OrderString = ""
                    });

                    var requestParam = new
                    {
                        parameters = paramLst
                    };

                    var requestJson = JsonConvert.SerializeObject(requestParam);
                    using var requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
                    using var response = client.PostAsync(url, requestContent).Result;
                    var responseText = response.Content.ReadAsStringAsync().Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"金蝶查询产品失败，HttpStatusCode={(int)response.StatusCode}，响应：{responseText}");
                    }

                    var parsedToken = JToken.Parse(responseText);
                    var dataRows = parsedToken.Type == JTokenType.Array
                        ? parsedToken as JArray
                        : parsedToken["Result"] as JArray;

                    if (dataRows == null)
                    {
                        throw new Exception($"金蝶查询产品返回格式不正确：{responseText}");
                    }

                    List<InventoryDto> list = new List<InventoryDto>();
                    foreach (var row in dataRows)
                    {
                        var item = row as JArray;
                        if (item == null || item.Count < 6)
                        {
                            continue;
                        }

                        // 解析获取的物料信息
                        list.Add(new InventoryDto()
                        {
                            InventoryClassCode = item[0]?.ToString() ?? string.Empty,
                            InventoryClassName = item[1]?.ToString() ?? string.Empty,
                            InventoryCode = item[2]?.ToString() ?? string.Empty,
                            InventoryName = item[3]?.ToString() ?? string.Empty,
                            MainUnitCode = item[4]?.ToString() ?? string.Empty,
                            MainUnitName = item[5]?.ToString() ?? string.Empty
                        });
                    }

                    if (dataRows.Count < limit)
                    {
                        isBreak = false;
                    }
                    startRow = startRow + limit;

                    // 开始往Scutum数据库里面添加物料
                    DateTime now = DateTime.Now;

                    // 获取默认的InventoryType
                    int inventoryTypeId = 0;
                    var inventoryType = _DbContext.InventoryType.FirstOrDefault();
                    if (inventoryType == null)
                    {
                        var invType = new InventoryType()
                        {
                            InventoryTypeId = 1,
                            InventoryTypeCode = "Uncategorized",
                            InventoryTypeName = "无分类",
                            InventoryTypeIcon = "",
                            Memo = ""
                        };
                        _DbContext.SaveChanges();

                        inventoryTypeId = invType.InventoryTypeId;
                    }
                    else
                    {
                        inventoryTypeId = inventoryType.InventoryTypeId;
                    }

                    // 获取默认的UnitGroup
                    int unitGroupId = 0;
                    var unitGroup = _DbContext.UnitGroup.FirstOrDefault();
                    if (unitGroup == null)
                    {
                        var uGroup = new UnitGroup()
                        {
                            UnitGroupId = 0,
                            UnitGroupCode = "Common",
                            UnitGroupName = "常用单位",
                            IsFixedExchangeRate = false,
                            Memo = ""
                        };

                        _DbContext.UnitGroup.Add(uGroup);
                        _DbContext.SaveChanges();

                        unitGroupId = uGroup.UnitGroupId;
                    }
                    else
                    {
                        unitGroupId = unitGroup.UnitGroupId;
                    }

                    // 获取InventoryClassList
                    var inventoryClassList = _DbContext.InventoryClass.ToList();

                    // 获取UnitList
                    var unitList = _DbContext.Unit.Where(a => a.UnitGroupId == unitGroupId).ToList();

                    // 获取InventoryList
                    var inventoryList = _DbContext.Inventory.Where(a => a.IsSelf == true).ToList();

                    if (list != null && list.Count > 0)
                    {
                        foreach (var item in list)
                        {
                            // 判断Inventory是否存在
                            var inventory = inventoryList.FirstOrDefault(a => a.InventoryCode == item.InventoryCode);
                            if (inventory != null)
                                continue;

                            // 判断InventoryClass是否存在
                            int inventoryClassId = 0;
                            var inventoryClass = inventoryClassList.FirstOrDefault(a => a.InventoryClassCode == item.InventoryClassCode);
                            if (inventoryClass == null)
                            {
                                // 创建存货分类
                                var invClass = new InventoryClass()
                                {
                                    InventoryClassId = 0,
                                    InventoryClassCode = item.InventoryClassCode,
                                    InventoryClassName = item.InventoryClassName,
                                    ParentId = 0,
                                    Memo = ""
                                };
                                _DbContext.InventoryClass.Add(invClass);
                                _DbContext.SaveChanges();

                                inventoryClassList.Add(invClass);

                                inventoryClassId = invClass.InventoryClassId;
                            }
                            else
                            {
                                inventoryClassId = inventoryClass.InventoryClassId;
                            }

                            // 判断Unit是否存在
                            int unitId = 0;
                            var unit = unitList.FirstOrDefault(a => a.UnitCode == item.MainUnitCode);
                            if (unit == null)
                            {
                                // 创建单位
                                var un = new Unit()
                                {
                                    UnitId = 0,
                                    UnitCode = item.MainUnitCode,
                                    UnitName = item.MainUnitName,
                                    UnitGroupId = unitGroupId,
                                    ExchangeRate = 0,
                                    IsBasicUnit = false,
                                    Memo = ""
                                };
                                _DbContext.Unit.Add(un);
                                _DbContext.SaveChanges();

                                unitList.Add(un);

                                unitId = un.UnitId;
                            }
                            else
                            {
                                unitId = unit.UnitId;
                            }

                            // 创建Inventory
                            var model = new Inventory()
                            {
                                InventoryId = 0,
                                InventoryClassId = inventoryClassId,
                                InventoryTypeId = inventoryTypeId,
                                InventoryCode = item.InventoryCode,
                                InventoryName = item.InventoryName,
                                InventoryModelNo = item.InventoryModelNo ?? "",
                                InventoryExtCode = item.InventoryExtCode ?? "",
                                InventoryBrand = item.InventoryBrand ?? "",
                                InventoryOrigin = item.InventoryOrigin ?? "",
                                UnitGroupId = unitGroupId,
                                MainUnitId = unitId,
                                StockUnitId = unitId,
                                StartDate = now,
                                EndDate = now.AddYears(100),
                                HasBatch = false,
                                BatchMode = 0,
                                HasSN = false,
                                HasShelfLife = false,
                                ShelfLifeDays = 0,
                                IsSelf = true,
                                IsPurchase = false,
                                IsOutsourcing = false,
                                IsSale = false,
                                IsParts = false,
                                Memo = ""
                            };
                            _DbContext.Inventory.Add(model);
                            _DbContext.SaveChanges();

                            // 把新建的Inventory加入InventoryList
                            inventoryList.Add(model);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 从金蝶同步模具后，按分页返回本地注塑模工装列表
        /// </summary>
        public void GetKingdeeMoldList()
        {
            try
            {
                // 使用同一个 HttpClient（含 CookieContainer）保证登录会话不丢失
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                using HttpClient client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(10);

                // 先调用登录的接口
                var loginUrl = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc";
                var loginFormData = new Dictionary<string, string>
                {
                    { "acctID", "6979c5525cf778" },
                    { "username", "kingdee" },
                    { "password", "kingdee1!" },
                    { "lcid", "2052" }
                };
                using (var loginContent = new FormUrlEncodedContent(loginFormData))
                using (var loginResponse = client.PostAsync(loginUrl, loginContent).Result)
                {
                    var loginResponseText = loginResponse.Content.ReadAsStringAsync().Result;
                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        throw new BusinessException($"金蝶登录失败，HttpStatusCode={(int)loginResponse.StatusCode}，响应：{loginResponseText}");
                    }

                    var tokenResponse = JsonConvert.DeserializeObject<KingdeeTokenDto>(loginResponseText);
                    if (tokenResponse == null || !(tokenResponse.LoginResultType == 1 || tokenResponse.LoginResultType == -5))
                    {
                        throw new BusinessException($"金蝶登录失败，响应：{loginResponseText}");
                    }
                }

                // 调用获取模具的接口
                var url = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExecuteBillQuery.common.kdsvc";
                var isBreak = true;
                var startRow = 0;
                var limit = 2000;
                while (isBreak)
                {
                    var paramLst = new List<object>();
                    paramLst.Add(new
                    {
                        FormId = "STKD_MJ",
                        TopRowCount = 0,
                        Limit = limit,
                        StartRow = startRow,
                        FilterString = "",
                        FieldKeys = "FNumber,FName,F_STKD_Integer",
                        OrderString = ""
                    });

                    var requestParam = new
                    {
                        parameters = paramLst
                    };

                    var requestJson = JsonConvert.SerializeObject(requestParam);
                    using var requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
                    using var response = client.PostAsync(url, requestContent).Result;
                    var responseText = response.Content.ReadAsStringAsync().Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"金蝶查询模具失败，HttpStatusCode={(int)response.StatusCode}，响应：{responseText}");
                    }

                    var parsedToken = JToken.Parse(responseText);
                    var dataRows = parsedToken.Type == JTokenType.Array
                        ? parsedToken as JArray
                        : parsedToken["Result"] as JArray;

                    if (dataRows == null)
                    {
                        throw new Exception($"金蝶查询模具返回格式不正确：{responseText}");
                    }

                    List<ToolingDto> list = new List<ToolingDto>();
                    foreach (var row in dataRows)
                    {
                        var item = row as JArray;
                        if (item == null || item.Count < 3)
                        {
                            continue;
                        }

                        // 解析获取的模具信息
                        list.Add(new ToolingDto()
                        {
                            ToolingCode = item[0]?.ToString() ?? string.Empty,
                            ToolingName = item[1]?.ToString() ?? string.Empty,
                            CavityQty = string.IsNullOrEmpty(item[2]?.ToString()) ? 1 : Convert.ToInt32(item[2]?.ToString()),
                        });
                    }

                    if (dataRows.Count < limit)
                    {
                        isBreak = false;
                    }
                    startRow = startRow + limit;

                    // 开始插入模具
                    DateTime now = DateTime.Now;
                    // 获取模具的工装类型
                    var toolingType = _DbContext.ToolingType.FirstOrDefault(a => a.ToolingTypeCode == "InjectionMold");
                    if (toolingType == null)
                    {
                        throw new Exception($"工装类型不存在，请检查");
                    }

                    // 获取MoldList
                    var moldList = _DbContext.Tooling.Where(a => a.ToolingTypeId == toolingType.ToolingTypeId).ToList();

                    if (list != null && list.Count > 0)
                    {
                        foreach (var item in list)
                        {
                            var mold = moldList.FirstOrDefault(a => a.ToolingCode == item.ToolingCode);
                            if (mold != null)
                                continue;

                            var tooling = new Tooling()
                            {
                                ToolingId = 0,
                                ToolingTypeId = toolingType.ToolingTypeId,
                                ToolingCode = item.ToolingCode,
                                ToolingName = item.ToolingName,
                                Manufacturer = "",
                                MfdDate = now,
                                Memo = ""
                            };

                            tooling.InjectionMold.Add(new InjectionMold()
                            {
                                InjectionMoldId = 0,
                                ToolingId = tooling.ToolingId,
                                CavityQty = item.CavityQty,
                                UsefulCavityQty = item.CavityQty,
                            });

                            _DbContext.Tooling.Add(tooling);
                            _DbContext.SaveChanges();

                            moldList.Add(tooling);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取机台列表
        /// </summary>
        public void GetKingdeeEqList()
        {
            try
            {
                // 使用同一个 HttpClient（含 CookieContainer）保证登录会话不丢失
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                using HttpClient client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(10);

                // 先调用登录的接口
                var loginUrl = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc";
                var loginFormData = new Dictionary<string, string>
                {
                    { "acctID", "6979c5525cf778" },
                    { "username", "kingdee" },
                    { "password", "kingdee1!" },
                    { "lcid", "2052" }
                };
                using (var loginContent = new FormUrlEncodedContent(loginFormData))
                using (var loginResponse = client.PostAsync(loginUrl, loginContent).Result)
                {
                    var loginResponseText = loginResponse.Content.ReadAsStringAsync().Result;
                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        throw new BusinessException($"金蝶登录失败，HttpStatusCode={(int)loginResponse.StatusCode}，响应：{loginResponseText}");
                    }

                    var tokenResponse = JsonConvert.DeserializeObject<KingdeeTokenDto>(loginResponseText);
                    if (tokenResponse == null || !(tokenResponse.LoginResultType == 1 || tokenResponse.LoginResultType == -5))
                    {
                        throw new BusinessException($"金蝶登录失败，响应：{loginResponseText}");
                    }
                }

                // 调用获取机台的接口
                var url = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExecuteBillQuery.common.kdsvc";
                var isBreak = true;
                var startRow = 0;
                var limit = 2000;
                while (isBreak)
                {
                    var paramLst = new List<object>();
                    paramLst.Add(new
                    {
                        FormId = "k0664cd9f27884d2fbc00da75e727616c",
                        TopRowCount = 0,
                        Limit = limit,
                        StartRow = startRow,
                        FilterString = "",
                        FieldKeys = "FDeptID.FNumber,FDeptID.FName,FNumber,FName,F_STKD_JIXING.FName,F_STKD_Text_CJXH",
                        OrderString = ""
                    });

                    var requestParam = new
                    {
                        parameters = paramLst
                    };

                    var requestJson = JsonConvert.SerializeObject(requestParam);
                    using var requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
                    using var response = client.PostAsync(url, requestContent).Result;
                    var responseText = response.Content.ReadAsStringAsync().Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"金蝶查询机台失败，HttpStatusCode={(int)response.StatusCode}，响应：{responseText}");
                    }

                    var parsedToken = JToken.Parse(responseText);
                    var dataRows = parsedToken.Type == JTokenType.Array
                        ? parsedToken as JArray
                        : parsedToken["Result"] as JArray;

                    if (dataRows == null)
                    {
                        throw new Exception($"金蝶查询机台返回格式不正确：{responseText}");
                    }

                    List<EqDto> list = new List<EqDto>();
                    foreach (var row in dataRows)
                    {
                        var item = row as JArray;
                        if (item == null || item.Count < 6)
                        {
                            continue;
                        }

                        // 解析获取的机台信息
                        list.Add(new EqDto()
                        {
                            SiteCode = item[0]?.ToString() ?? string.Empty,
                            SiteName = item[1]?.ToString() ?? string.Empty,
                            EqCode = item[2]?.ToString() ?? string.Empty,
                            EqName = item[3]?.ToString() ?? string.Empty,
                            EqSpec = item[4]?.ToString() ?? string.Empty,
                            EqBrand = item[5]?.ToString() ?? string.Empty,
                        });
                    }

                    if (dataRows.Count < limit)
                    {
                        isBreak = false;
                    }
                    startRow = startRow + limit;

                    // 开始插入机台
                    if (list != null && list.Count > 0)
                    {
                        foreach (var item in list)
                        {
                            // 需要同步创建WorkCenter,WorkUnit,Eq,DigitalEntity
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 从金蝶按开工日期区间拉取生产订单并分页返回（金蝶条件按日期 yyyy-MM-dd，区间为包含起止日期的整天）。
        /// </summary>
        public QueryResult<MfgOrderDto> GetKingdeeMoList(DateTime beginDateTime, DateTime endDateTime, QueryPager pager)
        {
            try
            {
                DateTime now = DateTime.Now;
                var allOrders = new List<MfgOrderDto>();

                // 使用同一个 HttpClient（含 CookieContainer）保证登录会话不丢失
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                using HttpClient client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(10);

                // 先调用登录的接口
                var loginUrl = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.AuthService.ValidateUser.common.kdsvc";
                var loginFormData = new Dictionary<string, string>
                {
                    { "acctID", "6979c5525cf778" },
                    { "username", "kingdee" },
                    { "password", "kingdee1!" },
                    { "lcid", "2052" }
                };
                using (var loginContent = new FormUrlEncodedContent(loginFormData))
                using (var loginResponse = client.PostAsync(loginUrl, loginContent).Result)
                {
                    var loginResponseText = loginResponse.Content.ReadAsStringAsync().Result;
                    if (!loginResponse.IsSuccessStatusCode)
                    {
                        throw new BusinessException($"金蝶登录失败，HttpStatusCode={(int)loginResponse.StatusCode}，响应：{loginResponseText}");
                    }

                    var tokenResponse = JsonConvert.DeserializeObject<KingdeeTokenDto>(loginResponseText);
                    if (tokenResponse == null || !(tokenResponse.LoginResultType == 1 || tokenResponse.LoginResultType == -5))
                    {
                        throw new BusinessException($"金蝶登录失败，响应：{loginResponseText}");
                    }
                }

                // 调用获取生产订单的接口
                var url = @"http://192.168.0.45/K3CLOUD/Kingdee.BOS.WebApi.ServicesStub.DynamicFormService.ExecuteBillQuery.common.kdsvc";
                var isBreak = true;
                var startRow = 0;
                var limit = 2000;
                while (isBreak)
                {
                    var paramLst = new List<object>();
                    paramLst.Add(new
                    {
                        FormId = "PRD_MO",
                        TopRowCount = 0,
                        Limit = limit,
                        StartRow = startRow,
                        FilterString = "FDate>='" + beginDateTime.ToString("yyyy-MM-dd") + "' and FDate<='" + endDateTime.ToString("yyyy-MM-dd") + "'",
                        FieldKeys = "FWorkShopID.FNumber,FWorkShopID.FName,FSaleOrderNo,FBillNo,FMaterialId.FNumber,FMaterialId.FName,FQty,FDate,FConveyDate,FStartDate,F_STKD_SCZQ,F_STKD_MJQS",
                        OrderString = ""
                    });

                    var requestParam = new
                    {
                        parameters = paramLst
                    };

                    var requestJson = JsonConvert.SerializeObject(requestParam);
                    using var requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
                    using var response = client.PostAsync(url, requestContent).Result;
                    var responseText = response.Content.ReadAsStringAsync().Result;
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"金蝶查询生产订单失败，HttpStatusCode={(int)response.StatusCode}，响应：{responseText}");
                    }

                    var parsedToken = JToken.Parse(responseText);
                    var dataRows = parsedToken.Type == JTokenType.Array
                        ? parsedToken as JArray
                        : parsedToken["Result"] as JArray;

                    if (dataRows == null)
                    {
                        throw new Exception($"金蝶查询生产订单返回格式不正确：{responseText}");
                    }

                    List<MfgOrderDto> list = new List<MfgOrderDto>();
                    foreach (var row in dataRows)
                    {
                        var item = row as JArray;
                        if (item == null || item.Count < 12)
                        {
                            continue;
                        }

                        // 取生产数量
                        var qty = string.IsNullOrEmpty(item[6]?.ToString()) ? 0 : Convert.ToDecimal(item[6]?.ToString());

                        // 取合模周期
                        var cycleTime = string.IsNullOrEmpty(item[10]?.ToString()) ? 0 : Convert.ToDecimal(item[10]?.ToString());

                        // 取模穴数
                        var cavityQty = string.IsNullOrEmpty(item[11]?.ToString()) ? 1 : Convert.ToDecimal(item[11]?.ToString());

                        // 计算生产所需要的时间（s）
                        var productionTime = Convert.ToInt32((qty / cavityQty) * cycleTime);

                        // 解析获取的生产订单信息
                        list.Add(new MfgOrderDto()
                        {
                            AreaCode = item[0]?.ToString() ?? string.Empty,
                            AreaName = item[1]?.ToString() ?? string.Empty,
                            ProdOrderNo = item[2]?.ToString() ?? string.Empty,
                            MfgOrderNo = item[3]?.ToString() ?? string.Empty,
                            ProductCode = item[4]?.ToString() ?? string.Empty,
                            ProductName = item[5]?.ToString() ?? string.Empty,
                            Qty = string.IsNullOrEmpty(item[6]?.ToString()) ? 0 : Convert.ToDecimal(item[6]?.ToString()),
                            MfgOrderDate = string.IsNullOrEmpty(item[7]?.ToString()) ? DateOnly.FromDateTime(now) : DateOnly.FromDateTime(Convert.ToDateTime(item[7]?.ToString())),
                            StartDateTime = string.IsNullOrEmpty(item[9]?.ToString()) ? now : Convert.ToDateTime(item[9]?.ToString()),
                            EndDateTime = string.IsNullOrEmpty(item[9]?.ToString()) ? now.AddSeconds(productionTime) : Convert.ToDateTime(item[9]?.ToString()).AddSeconds(productionTime),
                        });
                    }

                    allOrders.AddRange(list);

                    if (dataRows.Count < limit)
                    {
                        isBreak = false;
                    }
                    startRow = startRow + limit;
                }

                return allOrders.AsQueryable().ToQueryResultByCondition(pager);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CreateKingdeeMoList(List<MfgOrderDto> entities)
        {
            try
            {
                DateTime now = DateTime.Now;

                // 开始往Scutum数据库里面添加生产订单
                var siteList = _DbContext.Site.ToList();

                var areaList = _DbContext.Area.ToList();

                var productList = _DbContext.Inventory.Where(a => a.IsSelf == true).ToList();

                var moList = _DbContext.MfgOrder.ToList();

                var mfgOrderType = _DbContext.MfgOrderType.FirstOrDefault();

                var workOrderType = _DbContext.WorkOrderType.FirstOrDefault();

                if (entities != null && entities.Count > 0)
                {
                    // 在循环外判断目前数据库与当前传入的List中是否有相同的工单号
                    var mfgOrderNos = entities.Select(a => a.MfgOrderNo).ToList();
                    var repetitionNos = _DbContext.MfgOrder.Where(a => mfgOrderNos.Contains(a.MfgOrderNo)).Select(a => a.MfgOrderNo).ToHashSet();

                    // 从List中剔除这些重复的工单
                    entities.RemoveAll(a => repetitionNos.Contains(a.MfgOrderNo));

                    using (var ts = _DbContext.Database.BeginTransaction())
                    {
                        foreach (var entity in entities)
                        {
                            // 判断Area是否存在
                            var area = areaList.FirstOrDefault(a => a.AreaCode == entity.AreaCode);
                            if (area == null)
                                continue;

                            // 判断Site是否存在
                            var site = siteList.FirstOrDefault(a => a.SiteId == area.SiteId);
                            if (site == null)
                                continue;

                            // 判断Product是否存在
                            var product = productList.FirstOrDefault(a => a.InventoryCode == entity.ProductCode);
                            if (product == null)
                                continue;

                            var mo = new MfgOrder()
                            {
                                MfgOrderId = 0,
                                MfgOrderTypeId = mfgOrderType.MfgOrderTypeId,
                                SiteId = site.SiteId,
                                AreaId = area.AreaId,
                                ProdOrderNo = entity.ProdOrderNo ?? "",
                                MfgOrderNo = entity.MfgOrderNo,
                                MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32(),
                                MfgOrderDate = entity.MfgOrderDate,
                                ProductId = product.InventoryId,
                                Qty = entity.Qty,
                                StartDateTime = entity.StartDateTime,
                                EndDateTime = entity.EndDateTime,
                                Memo = ""
                            };

                            mo.MfgOrderTransRcd.Add(new MfgOrderTransRcd()
                            {
                                Id = 0,
                                MfgOrderId = mo.MfgOrderId,
                                MfgOrderStatus = MfgOrderStatus.Scheduled.ToInt32(),
                                OpUserId = 0,
                                OpDateTime = now
                            });

                            _DbContext.MfgOrder.Add(mo);
                            _DbContext.SaveChanges();

                            // 同步生成WorkOrder
                            var wo = new WorkOrder()
                            {
                                WorkOrderId = 0,
                                MfgOrderId = mo.MfgOrderId,
                                ProductId = product.InventoryId,
                                WorkOrderTypeId = workOrderType.WorkOrderTypeId,
                                WorkOrderNo = entity.MfgOrderNo,
                                WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                                WorkOrderDate = entity.MfgOrderDate,
                                Qty = entity.Qty,
                                StartDateTime = entity.StartDateTime,
                                EndDateTime = entity.EndDateTime,
                                Memo = ""
                            };

                            wo.WorkOrderTransRcd.Add(new WorkOrderTransRcd()
                            {
                                Id = 0,
                                WorkOrderId = wo.WorkOrderId,
                                WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                                OpUserId = 0,
                                OpDateTime = now,
                            });

                            // 考虑是否需要补全模具

                            _DbContext.WorkOrder.Add(wo);
                            _DbContext.SaveChanges();
                        }

                        ts.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    // 登录的Dto
    public class KingdeeTokenDto
    {
        public string Message { get; set; }
        public string MessageCode { get; set; }
        public int LoginResultType { get; set; }
    }
}
