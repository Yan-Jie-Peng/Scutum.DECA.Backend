using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;
using System.ComponentModel;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Scutum.Service
{
    public class SystemMgmtService : ISystemMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IConfiguration _Configuration;
        private static object obj = new object();

        public SystemMgmtService(ScutumContext context, IConfiguration configuration)
        {
            _DbContext = context;
            _Configuration = configuration;
        }

        #region User

        public int CreateUser(UserDto entity)
        {
            // 检验UserCode是否包含敏感字符admin
            if (entity.UserCode.ToUpper().Contains("ADMIN"))
                throw new BusinessException("账号包含了敏感字符");

            var user = _DbContext.User.FirstOrDefault(p => p.UserCode == entity.UserCode);
            if (user != null)
            {
                if (user.IsDelete)
                {
                    throw new BusinessException("该账号已被禁用");
                }
                else if (!user.IsEnable)
                {
                    throw new BusinessException("该账号已存在，尚未启用");
                }
                else
                {
                    throw new BusinessException("该账号已存在");
                }
            }

            var model = new User()
            {
                UserId = 0,
                UserCode = entity.UserCode,
                UserName = entity.UserName,
                Password = entity.Password,
                Telephone = entity.Telephone,
                MobilePhone = entity.MobilePhone,
                EMail = entity.EMail,
                IsEnable = true,
                IsDelete = false,
                Memo = entity.Memo ?? "",
                DeptId = entity.DeptId
            };
            _DbContext.User.Add(model);
            _DbContext.SaveChanges();

            return model.UserId;
        }

        public void UpdateUser(UserDto entity)
        {
            // 存在性检查
            var model = _DbContext.User.Find(entity.UserId)
                ?? throw new BusinessException("未找到记录.");

            // 检验UserCode是否包含敏感字符admin
            if (entity.UserCode.ToUpper() == "ADMIN")
                throw new BusinessException("Admin为内置账号，无法修改");

            var user = _DbContext.User.FirstOrDefault(p => p.UserCode == entity.UserCode && p.UserId != entity.UserId);
            if (user != null)
            {
                if (user.IsDelete)
                {
                    throw new BusinessException("该账号已被禁用");
                }
                else if (!user.IsEnable)
                {
                    throw new BusinessException("该账号已存在，尚未启用");
                }
                else
                {
                    throw new BusinessException("该账号已存在");
                }
            }

            model.UserCode = entity.UserCode;
            model.UserName = entity.UserName;
            model.Telephone = entity.Telephone;
            model.MobilePhone = entity.MobilePhone;
            model.EMail = entity.EMail;
            model.Memo = entity.Memo;
            model.DeptId = entity.DeptId;

            _DbContext.SaveChanges();
        }

        public void DeleteUserById(int id)
        {
            var model = _DbContext.User.Find(id)
                ?? throw new BusinessException("未找到记录.");

            if (model.UserCode.ToUpper() == "ADMIN")
                throw new BusinessException("Admin为内置账号，无法删除");

            // 逻辑删除
            model.IsDelete = true;
            _DbContext.SaveChanges();
        }

        public void DisableUser(int id)
        {
            var model = _DbContext.User.Find(id)
                ?? throw new BusinessException("未找到记录.");

            if (model.UserCode.ToUpper() == "ADMIN")
                throw new BusinessException("Admin为内置账号，无法使用");

            model.IsEnable = false;
            _DbContext.SaveChanges();
        }

        public void EnableUser(int id)
        {
            var model = _DbContext.User.Find(id)
                ?? throw new BusinessException("未找到记录.");

            if (model.UserCode.ToUpper() == "ADMIN")
                throw new BusinessException("Admin为内置账号，无法使用");

            model.IsEnable = true;
            _DbContext.SaveChanges();
        }

        public UserDto GetUserById(int id)
        {
            var query = from a in _DbContext.User
                        where a.UserId == id
                        select new UserDto
                        {
                            UserId = a.UserId,
                            UserCode = a.UserCode,
                            UserName = a.UserName,
                            Password = a.Password,
                            Telephone = a.Telephone,
                            MobilePhone = a.MobilePhone,
                            EMail = a.EMail,
                            IsEnable = a.IsEnable,
                            IsDelete = a.IsDelete,
                            Memo = a.Memo,
                            DeptId = a.DeptId,
                            DeptCode = a.Dept != null ? a.Dept.DeptCode : "",
                            DeptName = a.Dept != null ? a.Dept.DeptName : ""
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public UserDto GetUserByCode(string code)
        {
            var query = from a in _DbContext.User
                        where a.UserCode == code
                        select new UserDto
                        {
                            UserId = a.UserId,
                            UserCode = a.UserCode,
                            UserName = a.UserName,
                            Password = a.Password,
                            Telephone = a.Telephone,
                            MobilePhone = a.MobilePhone,
                            EMail = a.EMail,
                            IsEnable = a.IsEnable,
                            IsDelete = a.IsDelete,
                            Memo = a.Memo,
                            DeptId = a.DeptId,
                            DeptCode = a.Dept != null ? a.Dept.DeptCode : "",
                            DeptName = a.Dept != null ? a.Dept.DeptName : ""
                        };

            return query.FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");
        }

        public QueryResult<UserDto> GetUserList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.User
                        select new UserDto
                        {
                            UserId = a.UserId,
                            UserCode = a.UserCode,
                            UserName = a.UserName,
                            Password = a.Password,
                            Telephone = a.Telephone,
                            MobilePhone = a.MobilePhone,
                            EMail = a.EMail,
                            IsEnable = a.IsEnable,
                            IsDelete = a.IsDelete,
                            Memo = a.Memo,
                            DeptId = a.DeptId,
                            DeptCode = a.Dept != null ? a.Dept.DeptCode : "",
                            DeptName = a.Dept != null ? a.Dept.DeptName : ""
                        };

            return query.ToQueryResultByCondition(queryCondition);
        }

        public UserLoginDto Login(string userCode, string password)
        {
            // 支持工号/手机/邮箱登录
            var model = _DbContext.User.FirstOrDefault(u => u.UserCode == userCode && u.IsDelete == false)
                ?? _DbContext.User.FirstOrDefault(u => u.MobilePhone == userCode && u.IsDelete == false)
                ?? _DbContext.User.FirstOrDefault(u => u.EMail == userCode && u.IsDelete == false)
                ?? throw new BusinessException("该用户不存在");

            if (!model.IsEnable)
                throw new BusinessException("该用户没有被启用");

            if (!string.Equals(model.Password, password, StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("密码输入不正确");

            string issuer = _Configuration["Jwt:Issuer"];
            string audience = _Configuration["Jwt:Audience"];

            // 查询用户角色
            var role = (from a in _DbContext.UserRole.AsNoTracking()
                        join b in _DbContext.Role.AsNoTracking() on a.RoleId equals b.RoleId
                        where a.UserId == model.UserId
                        select new RoleDto
                        {
                            RoleName = b.RoleName
                        }).FirstOrDefault();

            TimeSpan ts = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, 0));
            string timeStamp = Convert.ToInt64(ts.TotalSeconds).ToString();
            double expiresSeconds = Convert.ToDouble(_Configuration["Jwt:ExpiresTime"]);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, model.UserCode),
                new Claim(JwtRegisteredClaimNames.Jti, model.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, timeStamp),
                new Claim(JwtRegisteredClaimNames.Nbf, timeStamp),
                new Claim(JwtRegisteredClaimNames.Exp, expiresSeconds.ToString()),
                new Claim(ClaimTypes.Expiration, DateTime.Now.AddSeconds(expiresSeconds).ToString()),
            };

            var jwtSecurityToken = new JwtSecurityToken(
                issuer,
                audience,
                claims,
                DateTime.Now,
                DateTime.Now.AddSeconds(expiresSeconds),
                new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["Jwt:SecurityKey"])),
                    SecurityAlgorithms.HmacSha256)
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            return new UserLoginDto
            {
                UserId = model.UserId,
                UserCode = model.UserCode,
                UserName = model.UserName,
                Password = model.Password,
                Telephone = model.Telephone,
                MobilePhone = model.MobilePhone,
                EMail = model.EMail,
                Memo = model.Memo,
                RoleName = role?.RoleName ?? "",
                token = token
            };
        }

        public void ChangePassword(int id, string oldPwd, string newPwd)
        {
            var model = _DbContext.User.Find(id)
                ?? throw new BusinessException("未找到记录.");

            if (model.Password != oldPwd)
                throw new BusinessException("旧密码不正确.");

            model.Password = newPwd;
            _DbContext.SaveChanges();
        }

        public void ResetPassword(int id, string defaultPwd)
        {
            var model = _DbContext.User.Find(id)
                ?? throw new BusinessException("未找到记录.");

            model.Password = defaultPwd;
            _DbContext.SaveChanges();
        }

        #endregion

        #region Role

        public int CreateRole(RoleDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new Role()
                    {
                        RoleId = 0,
                        RoleName = entity.RoleName,
                        Memo = entity.Memo ?? "",
                    };

                    //�����û�
                    if (entity.UserRole != null && entity.UserRole.Count > 0)
                    {
                        foreach (var item in entity.UserRole)
                        {
                            var userRole = new UserRole()
                            {
                                UserRoleId = 0,
                                UserId = item.UserId,
                                RoleId = model.RoleId,
                            };
                            model.UserRole.Add(userRole);
                        }
                    }

                    _DbContext.Role.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();

                    return model.RoleId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateRole(RoleDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Role.Find(entity.RoleId);
                    if (model == null)
                        throw new BusinessException("未找到记录.");

                    model.RoleName = entity.RoleName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 删除����ɫ�����û���Ϣ
                    _DbContext.UserRole.RemoveRange(_DbContext.UserRole.Where(ur => ur.RoleId == model.RoleId));
                    _DbContext.SaveChanges();

                    //�����û�
                    if (entity.UserRole != null && entity.UserRole.Count > 0)
                    {
                        var addRange = new List<UserRole>();
                        foreach (var item in entity.UserRole)
                        {
                            var userRole = new UserRole()
                            {
                                UserRoleId = 0,
                                UserId = item.UserId,
                                RoleId = model.RoleId
                            };
                            addRange.Add(userRole);
                        }
                        _DbContext.UserRole.AddRange(addRange);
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

        public void DeleteRoleByID(int id)
        {
            try
            {
                var model = _DbContext.Role.Find(id);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                // 删除��Ȩ������
                _DbContext.Acl.RemoveRange(_DbContext.Acl.Where(a => a.VisitorType == "Role" && a.VisitorId == model.RoleId));
                // 删除����ɫ�����û���Ϣ
                _DbContext.UserRole.RemoveRange(_DbContext.UserRole.Where(ur => ur.RoleId == model.RoleId));
                // 删除����ɫ
                _DbContext.Role.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public RoleDto GetRoleByID(int id)
        {
            try
            {
                var query = from a in _DbContext.Role.AsNoTracking()
                            where a.RoleId == id
                            select new RoleDto
                            {
                                RoleId = a.RoleId,
                                RoleName = a.RoleName,
                                Memo = a.Memo,
                                UserRole = (from aa in _DbContext.UserRole.AsNoTracking()
                                            join ab in _DbContext.User.AsNoTracking() on aa.UserId equals ab.UserId
                                            join ac in _DbContext.Role.AsNoTracking() on aa.RoleId equals ac.RoleId
                                            where aa.RoleId == a.RoleId
                                            select new UserRoleDto
                                            {
                                                UserRoleId = aa.UserRoleId,
                                                RoleId = aa.RoleId,
                                                RoleName = ac.RoleName,
                                                UserId = aa.UserId,
                                                UserName = ab.UserName
                                            }).ToList()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("未找到记录.");
                }

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<RoleDto> GetRoleList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Role.AsNoTracking()
                            select new RoleDto
                            {
                                RoleId = a.RoleId,
                                RoleName = a.RoleName,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Acl

        public IList<VisitorDto> GetVisitors()
        {
            var role = from a in _DbContext.Role
                       select new VisitorDto
                       {
                           VisitorId = a.RoleId,
                           VisitorName = a.RoleName,
                           VisitorType = "Role"
                       };

            var user = from a in _DbContext.User
                       where a.IsEnable == true
                       select new VisitorDto
                       {
                           VisitorId = a.UserId,
                           VisitorName = a.UserName,
                           VisitorType = "User"
                       };

            var query = role.Union(user);
            query = query.OrderBy(m => m.VisitorType);
            return query.ToList();
        }

        public void SetSystemFunctionPermission(string visitorType, int visitorId, List<AclDto> rights)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var acl = _DbContext.Acl.Where(m => m.VisitorType == visitorType && m.VisitorId == visitorId);
                    _DbContext.Acl.RemoveRange(acl);

                    foreach (var item in rights)
                    {
                        var aclItem = new Acl()
                        {
                            AclId = 0,
                            VisitorType = visitorType,
                            VisitorId = visitorId,
                            AccessRightId = item.AccessRightId
                        };
                        _DbContext.Acl.Add(aclItem);
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void SetDataPermission(List<RoleDataRightDto> rights, int roleId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var dellst = _DbContext.RoleDataRight.Where(m => m.RoleId == roleId);
                    _DbContext.RoleDataRight.RemoveRange(dellst);

                    foreach (var item in rights)
                    {
                        var model = new RoleDataRight()
                        {
                            Id = 0,
                            RoleId = item.RoleId,
                            DataEntityType = item.DataEntityType,
                            DataScopeId = item.DataScopeId,
                            DataScopeType = item.DataScopeType
                        };
                        _DbContext.RoleDataRight.Add(model);
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<AclSystemFunctionDto> GetSystemFunctionPermission(string visitorType, int visitorId)
        {
            try
            {
                List<AclSystemFunctionDto> results = null;
                if (visitorType.ToUpper() == "USER")
                {
                    var roles = _DbContext.UserRole.Where(ur => ur.UserId == visitorId).Select(m => m.RoleId).ToList();

                    results = (from a in _DbContext.Acl.Include(m => m.AccessRight)
                               where a.VisitorType == "Role" && roles.Contains(a.VisitorId)
                               select new AclSystemFunctionDto
                               {
                                   AclId = a.AclId,
                                   VisitorType = visitorType,
                                   VisitorId = visitorId,
                                   AccessRightId = a.AccessRightId,
                                   SystemModuleCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.Include(m => m.SystemFunction).Include(m => m.SystemFunction.SystemModule).FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemFunction.SystemModule.SystemModuleCode : "",
                                   SystemFunctionCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.Include(m => m.SystemFunction).FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemFunction.SystemFunctionCode : "",
                                   SystemRightCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemRightCode : ""
                               }).ToList();

                    var userRights = (from a in _DbContext.Acl.Include(m => m.AccessRight)
                                      where a.VisitorType == "User" && a.VisitorId == visitorId
                                      select new AclSystemFunctionDto
                                      {
                                          AclId = a.AclId,
                                          VisitorType = visitorType,
                                          VisitorId = visitorId,
                                          AccessRightId = a.AccessRightId,
                                          SystemModuleCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.Include(m => m.SystemFunction).Include(m => m.SystemFunction.SystemModule).FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemFunction.SystemModule.SystemModuleCode : "",
                                          SystemFunctionCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.Include(m => m.SystemFunction).FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemFunction.SystemFunctionCode : "",
                                          SystemRightCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemRightCode : ""
                                      }).ToList();

                    foreach (var item in userRights)
                    {
                        if (results.Count(m => m.AccessRightId == item.AccessRightId) == 0)
                        {
                            results.Add(item);
                        }
                    }
                }
                else
                {
                    results = (from a in _DbContext.Acl
                               where a.VisitorType == "Role" && a.VisitorId == visitorId
                               select new AclSystemFunctionDto
                               {
                                   AclId = a.AclId,
                                   VisitorType = visitorType,
                                   VisitorId = visitorId,
                                   AccessRightId = a.AccessRightId,
                                   SystemModuleCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.Include(m => m.SystemFunction).Include(m => m.SystemFunction.SystemModule).FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemFunction.SystemModule.SystemModuleCode : "",
                                   SystemFunctionCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.Include(m => m.SystemFunction).FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemFunction.SystemFunctionCode : "",
                                   SystemRightCode = _DbContext.SystemRight.Any(m => m.SystemRightId == a.AccessRightId) ? _DbContext.SystemRight.FirstOrDefault(m => m.SystemRightId == a.AccessRightId).SystemRightCode : ""
                               }).ToList();
                }

                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<RoleDataRightDto> GetDataPermissionByRoleId(int roleId)
        {
            try
            {
                var query = from a in _DbContext.RoleDataRight
                            where a.RoleId == roleId
                            select new RoleDataRightDto()
                            {
                                Id = a.Id,
                                RoleId = roleId,
                                DataScopeType = a.DataScopeType,
                                DataScopeId = a.DataScopeId,
                                DataEntityType = a.DataEntityType
                            };
                return query.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IList<RoleDataRightDto> GetDataPermissionByUserId(int userId)
        {
            try
            {
                //查询这个用户当前的角色
                var roleIds = _DbContext.UserRole.Where(m => m.UserId == userId).Select(m => m.RoleId).Distinct().ToList();
                if (roleIds.Count == 0)
                {
                    return new List<RoleDataRightDto>();
                }
                var query = from a in _DbContext.RoleDataRight
                            where roleIds.Contains(a.RoleId)
                            select new RoleDataRightDto()
                            {
                                Id = a.Id,
                                RoleId = a.RoleId,
                                DataScopeType = a.DataScopeType,
                                DataScopeId = a.DataScopeId,
                                DataEntityType = a.DataEntityType
                            };
                return query.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        #endregion

        #region SystemSetting

        public void SetSystemSetting(SystemSettingDto entity)
        {
            SystemSetting model = entity.KeyId > 0 ? _DbContext.SystemSetting.Find(entity.KeyId) : new SystemSetting();
            if (model == null) return;
            if (entity.KeyId <= 0) _DbContext.SystemSetting.Add(model);
            model.KeyType = entity.KeyType;
            model.KeyName = entity.KeyName;
            model.KeyValue = entity.KeyValue;
            model.Description = entity.Description;
            _DbContext.SaveChanges();
        }

        public SystemSettingDto GetSystemSettingByID(int id)
        {
            var m = _DbContext.SystemSetting.AsNoTracking().FirstOrDefault(a => a.KeyId == id);
            if (m == null) return null;
            return new SystemSettingDto { KeyId = m.KeyId, KeyType = m.KeyType, KeyName = m.KeyName, KeyValue = m.KeyValue, Description = m.Description };
        }

        public QueryResult<SystemSettingDto> GetSystemSettingList(QueryCondition queryCondition)
        {
            var q = from a in _DbContext.SystemSetting.AsNoTracking()
                    select new SystemSettingDto { KeyId = a.KeyId, KeyType = a.KeyType, KeyName = a.KeyName, KeyValue = a.KeyValue, Description = a.Description };
            return q.AddQueryCondition(queryCondition).ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region SystemDictionary

        public IList<SystemDictionaryDto> GetDictionaryByEnumType(string type)
        {
            try
            {
                if (string.IsNullOrEmpty(type))
                    throw new Exception("type 不可为空");

                List<SystemDictionaryDto> list = new List<SystemDictionaryDto>();
                var enums = Assembly.Load("Scutum.Core").GetTypes().Where(m => m.IsEnum);
                if (enums != null && enums.Count() > 0)
                {
                    foreach (var item in enums)
                    {
                        if (item.Name.ToUpper() != type.ToUpper())
                            continue;

                        var arrays = Enum.GetValues(item);
                        foreach (var array in arrays)
                        {
                            var temp = Convert.ToInt32(Enum.Parse(item, array.ToString()));
                            var description = string.Empty;
                            FieldInfo fi = array.GetType().GetField(array.ToString());
                            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);
                            if (attributes.Length > 0)
                            {
                                description = attributes[0].Description;
                            }
                            else
                            {
                                description = array.ToString();
                            }

                            list.Add(new SystemDictionaryDto()
                            {
                                Key = temp.ToString(),
                                Value = array.ToString(),
                                Description = description,
                            });
                        }
                    }
                }

                return list;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.ValueType, int>> GetValueTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ValueType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.RwType, int>> GetRwTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.RwType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.DataScopeType, int>> GetDataScopeTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.DataScopeType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.DataEntityType, int>> GetDataEntityTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.DataEntityType, int>();
            }
            catch
            {
                throw;
            }
        }

        #endregion

        #region SystemModule

        public QueryResult<SystemModuleDto> GetSystemModules(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.SystemModule.AsNoTracking()
                            select new SystemModuleDto
                            {
                                SystemModuleId = a.SystemModuleId,
                                SystemModuleCode = a.SystemModuleCode,
                                SystemModuleName = a.SystemModuleName,
                                Description = a.Description,
                                SystemFunction = (from b in _DbContext.SystemFunction
                                                  where b.SystemModuleId == a.SystemModuleId
                                                  select new SystemFunctionDto()
                                                  {
                                                      SystemFunctionId = b.SystemFunctionId,
                                                      SystemModuleId = b.SystemModuleId,
                                                      SystemFunctionCode = b.SystemFunctionCode,
                                                      SystemFunctionName = b.SystemFunctionName,
                                                      Description = b.Description
                                                  }).ToList()
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region SystemFunction

        public QueryResult<SystemFunctionDto> GetSystemFunctions(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.SystemFunction.AsNoTracking().Include(m => m.SystemModule)
                            select new SystemFunctionDto
                            {
                                SystemModuleId = a.SystemModuleId,
                                SystemModuleCode = a.SystemModule.SystemModuleCode,
                                SystemModuleName = a.SystemModule.SystemModuleName,
                                SystemFunctionId = a.SystemFunctionId,
                                SystemFunctionCode = a.SystemFunctionCode,
                                SystemFunctionName = a.SystemFunctionName,
                                Description = a.Description,
                                SystemRight = (from b in _DbContext.SystemRight
                                               where b.SystemFunctionId == a.SystemFunctionId
                                               select new SystemRightDto()
                                               {
                                                   SystemRightId = b.SystemRightId,
                                                   SystemFunctionId = b.SystemFunctionId,
                                                   SystemRightCode = b.SystemRightCode,
                                                   SystemRightName = b.SystemRightName,
                                                   Description = b.Description
                                               }).ToList()
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region NavItem

        /// <summary>
        /// 创建导航菜单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public void CreateNavItem(NavItemDto entity)
        {
            try
            {
                //检查重复名称
                var mEntity = _DbContext.NavItem
                    .FirstOrDefault(b => b.NavItemName == entity.NavItemName && b.ParentId == entity.ParentId);
                if (mEntity != null)
                    throw new BusinessException("名称已存在.");

                var model = new NavItem()
                {
                    NavItemId = 0,
                    SystemClient = entity.SystemClient,
                    SystemModuleId = entity.SystemModuleId,
                    SystemFunctionId = entity.SystemFunctionId,
                    SystemEdition = entity.SystemEdition,
                    NavItemType = entity.NavItemType,
                    NavItemName = entity.NavItemName,
                    NavItemSN = entity.NavItemSN,
                    NavItemIcon = entity.NavItemIcon,
                    NavItemAddress = entity.NavItemAddress,
                    NavItemParams = entity.NavItemParams,
                    IsVisible = entity.IsVisible,
                    ParentId = entity.ParentId,
                };

                _DbContext.NavItem.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 更新导航菜单
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public void UpdateNavItem(NavItemDto entity)
        {
            try
            {
                //存在性检查
                var model = _DbContext.NavItem.Find(entity.NavItemId);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                //检查重复名称
                if (_DbContext.NavItem.FirstOrDefault(b => b.NavItemName == entity.NavItemName
                && b.NavItemId != entity.NavItemId
                && b.ParentId == entity.ParentId) != null)
                {
                    throw new BusinessException("名称已存在.");
                }

                //更新导航菜单
                model.SystemClient = entity.SystemClient;
                model.SystemModuleId = entity.SystemModuleId;
                model.SystemFunctionId = entity.SystemFunctionId;
                model.SystemEdition = entity.SystemEdition;
                model.NavItemType = entity.NavItemType;
                model.NavItemName = entity.NavItemName;
                model.NavItemSN = entity.NavItemSN;
                model.NavItemIcon = entity.NavItemIcon;
                model.NavItemAddress = entity.NavItemAddress;
                model.NavItemParams = entity.NavItemParams;
                model.IsVisible = entity.IsVisible;
                model.ParentId = entity.ParentId;

                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 删除导航菜单（递归删除子菜单）
        /// </summary>
        /// <param name="id"></param>
        public void DeleteNavItemByID(int id)
        {
            try
            {
                RecursionDelete(id);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据ID获取导航菜单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public NavItemDto GetNavItemByID(int id)
        {
            try
            {
                var query = from a in _DbContext.NavItem.AsNoTracking()
                            where a.NavItemId == id
                            select new NavItemDto
                            {
                                NavItemId = a.NavItemId,
                                SystemClient = a.SystemClient,
                                SystemModuleId = a.SystemModuleId,
                                SystemFunctionId = a.SystemFunctionId,
                                SystemEdition = a.SystemEdition,
                                NavItemType = a.NavItemType,
                                NavItemName = a.NavItemName,
                                NavItemSN = a.NavItemSN,
                                NavItemIcon = a.NavItemIcon,
                                NavItemAddress = a.NavItemAddress,
                                NavItemParams = a.NavItemParams,
                                IsVisible = a.IsVisible,
                                ParentId = a.ParentId
                            };

                //存在性检查
                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据父级ID获取导航菜单列表
        /// </summary>
        /// <param name="ParentId"></param>
        /// <returns></returns>
        public IList<NavItemDto> GetNavItemListByParentId(int id)
        {
            try
            {
                var query = from a in _DbContext.NavItem.AsNoTracking()
                            where a.ParentId == id
                            select new NavItemDto
                            {
                                NavItemId = a.NavItemId,
                                SystemClient = a.SystemClient,
                                SystemModuleId = a.SystemModuleId,
                                SystemFunctionId = a.SystemFunctionId,
                                SystemEdition = a.SystemEdition,
                                NavItemType = a.NavItemType,
                                NavItemName = a.NavItemName,
                                NavItemSN = a.NavItemSN,
                                NavItemIcon = a.NavItemIcon,
                                NavItemAddress = a.NavItemAddress,
                                NavItemParams = a.NavItemParams,
                                IsVisible = a.IsVisible,
                                ParentId = a.ParentId,
                            };

                var result = query.ToList();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取导航菜单列表
        /// </summary>
        /// <param name="sortFilter"></param>
        /// <returns></returns>
        public QueryResult<NavItemDto> GetNavItemList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.NavItem.AsNoTracking()
                            select new NavItemDto
                            {
                                NavItemId = a.NavItemId,
                                SystemClient = a.SystemClient,
                                SystemModuleId = a.SystemModuleId,
                                SystemFunctionId = a.SystemFunctionId,
                                SystemEdition = a.SystemEdition,
                                NavItemType = a.NavItemType,
                                NavItemName = a.NavItemName,
                                NavItemSN = a.NavItemSN,
                                NavItemIcon = a.NavItemIcon,
                                NavItemAddress = a.NavItemAddress,
                                NavItemParams = a.NavItemParams,
                                IsVisible = a.IsVisible,
                                ParentId = a.ParentId
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据用户ID获取导航菜单列表
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="sortFilter"></param>
        /// <returns></returns>
        public IList<NavItemDto> GetNavItemListByUserId(int id, string sysClient)
        {
            try
            {
                var navItems = (from a in _DbContext.NavItem.AsNoTracking()
                                where a.SystemClient == sysClient && a.IsVisible
                                orderby a.NavItemSN
                                select new NavItemDto
                                {
                                    NavItemId = a.NavItemId,
                                    SystemClient = a.SystemClient,
                                    SystemModuleId = a.SystemModuleId,
                                    SystemFunctionId = a.SystemFunctionId,
                                    SystemEdition = a.SystemEdition,
                                    NavItemType = a.NavItemType,
                                    NavItemName = a.NavItemName,
                                    NavItemSN = a.NavItemSN,
                                    NavItemIcon = a.NavItemIcon,
                                    NavItemAddress = a.NavItemAddress,
                                    NavItemParams = a.NavItemParams,
                                    IsVisible = a.IsVisible,
                                    ParentId = a.ParentId
                                }).ToList();

                var allowedFunctionIds = GetUserAllowedSystemFunctionIds(id);

                return FilterNavItemsByUserPermission(navItems, allowedFunctionIds);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取用户通过角色与用户授权可访问的系统功能 ID 集合
        /// </summary>
        private HashSet<int> GetUserAllowedSystemFunctionIds(int userId)
        {
            var roleIds = _DbContext.UserRole.AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Select(m => m.RoleId)
                .Distinct()
                .ToList();

            var accessRightIds = _DbContext.Acl.AsNoTracking()
                .Where(a => (a.VisitorType == "Role" && roleIds.Contains(a.VisitorId))
                         || (a.VisitorType == "User" && a.VisitorId == userId))
                .Select(a => a.AccessRightId)
                .Distinct()
                .ToList();

            if (accessRightIds.Count == 0)
                return new HashSet<int>();

            return _DbContext.SystemRight.AsNoTracking()
                .Where(r => accessRightIds.Contains(r.SystemRightId))
                .Select(r => r.SystemFunctionId)
                .Distinct()
                .ToHashSet();
        }

        /// <summary>
        /// 按用户权限过滤导航菜单：功能菜单(200)按 SystemFunction 权限判定，目录菜单(100)随可访问子功能向上保留
        /// </summary>
        private static IList<NavItemDto> FilterNavItemsByUserPermission(
            IList<NavItemDto> navItems,
            HashSet<int> allowedFunctionIds)
        {
            if (navItems.Count == 0)
                return navItems;

            var navItemById = navItems.ToDictionary(n => n.NavItemId);
            var allowedNavItemIds = new HashSet<int>();

            foreach (var item in navItems)
            {
                if (IsNavItemDirectlyAllowed(item, allowedFunctionIds))
                    AddNavItemWithAncestors(item.NavItemId, navItemById, allowedNavItemIds);
            }

            return navItems
                .Where(n => allowedNavItemIds.Contains(n.NavItemId))
                .OrderBy(n => n.NavItemSN)
                .ToList();
        }

        /// <summary>
        /// 判断功能菜单(200)是否直接具备访问权限
        /// </summary>
        private static bool IsNavItemDirectlyAllowed(
            NavItemDto item,
            HashSet<int> allowedFunctionIds)
        {
            return item.NavItemType == 200
                && item.SystemFunctionId.HasValue
                && item.SystemFunctionId.Value > 0
                && allowedFunctionIds.Contains(item.SystemFunctionId.Value);
        }

        /// <summary>
        /// 将导航项及其全部父级目录标记为可见
        /// </summary>
        private static void AddNavItemWithAncestors(
            int navItemId,
            Dictionary<int, NavItemDto> navItemById,
            HashSet<int> allowedNavItemIds)
        {
            var currentId = navItemId;
            while (currentId > 0 && allowedNavItemIds.Add(currentId))
            {
                if (!navItemById.TryGetValue(currentId, out var current))
                    break;

                currentId = current.ParentId;
            }
        }

        /// <summary>
        /// 递归删除导航菜单
        /// </summary>
        /// <param name="id"></param>
        private void RecursionDelete(int id)
        {
            var model = _DbContext.NavItem.Find(id);
            if (model == null)
                throw new BusinessException("导航菜单不存在");

            //递归删除子菜单
            //var subNavs = _DbContext.NavItem.Where(m => m.ParentId == id);
            //if (subNavs != null)
            //{
            //    foreach (var item in subNavs)
            //    {
            //        //删除子菜单的权限
            //        _DbContext.ACL.RemoveRange(_DbContext.ACL.Where(c => c.AccessItemId == item.NavItemId));

            //        RecursionDelete(item.NavItemId);
            //    }
            //}

            //删除菜单
            _DbContext.NavItem.Remove(model);
            _DbContext.SaveChanges();
        }

        #endregion

        #region OrderNoCfg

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

        public List<Core.EnumEntry<Core.OrderNoPeriod, int>> GetOrderNoPeriodList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.OrderNoPeriod, int>();
            }
            catch
            {
                throw;
            }
        }

        public void CreateOrderNoCfg(OrderNoCfgDto entity)
        {
            try
            {
                //���ݺ����õ����Ͳ����ظ�
                if (_DbContext.OrderNoCfg.Any(a => a.OrderType == entity.OrderType))
                    throw new BusinessException("业务类型已存在.");

                var model = new OrderNoCfg()
                {
                    OrderNoCfgId = 0,
                    OrderType = entity.OrderType,
                    PrefixFormat = entity.PrefixFormat,
                    SuffixFormat = entity.SuffixFormat,
                    SequenceNo = entity.SequenceNo,
                    OrderNoStep = entity.OrderNoStep,
                    OrderNoPeriod = entity.OrderNoPeriod,
                    IsPreix = entity.IsPreix,
                    IsSuffix = entity.IsSuffix,
                    IsDate = entity.IsDate,
                    CurrentDateTime = DateTime.Now,
                    CurrentValue = entity.SequenceNo,
                    Memo = entity.Memo
                };
                _DbContext.OrderNoCfg.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateOrderNoCfg(OrderNoCfgDto entity)
        {
            try
            {
                var model = _DbContext.OrderNoCfg.Find(entity.OrderNoCfgId);
                //�����Լ��
                if (model == null)
                    throw new BusinessException("未找到记录.");

                if (_DbContext.OrderNoCfg.Any(a => a.OrderType == entity.OrderType && a.OrderNoCfgId != model.OrderNoCfgId))
                    throw new BusinessException("业务类型已存在.");

                model.OrderType = entity.OrderType;
                model.PrefixFormat = entity.PrefixFormat;
                model.SuffixFormat = entity.SuffixFormat;
                model.SequenceNo = entity.SequenceNo;
                model.OrderNoStep = entity.OrderNoStep;
                model.OrderNoPeriod = entity.OrderNoPeriod;
                model.IsPreix = entity.IsPreix;
                model.IsSuffix = entity.IsSuffix;
                model.IsDate = entity.IsDate;
                model.CurrentValue = entity.SequenceNo;
                model.CurrentDateTime = DateTime.Now;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteOrderNoCfgByID(int id)
        {
            try
            {
                var entity = _DbContext.OrderNoCfg.Find(id);
                //�����Լ��
                if (entity == null)
                    throw new BusinessException("未找到记录.");

                _DbContext.OrderNoCfg.Remove(entity);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public OrderNoCfgDto GetOrderNoCfgByID(int id)
        {
            try
            {
                var query = from p in _DbContext.OrderNoCfg
                            where p.OrderNoCfgId == id
                            select new OrderNoCfgDto
                            {
                                OrderNoCfgId = p.OrderNoCfgId,
                                OrderType = p.OrderType,
                                PrefixFormat = p.PrefixFormat,
                                SuffixFormat = p.SuffixFormat,
                                SequenceNo = p.SequenceNo,
                                OrderNoStep = p.OrderNoStep,
                                OrderNoPeriod = p.OrderNoPeriod,
                                IsPreix = p.IsPreix,
                                IsSuffix = p.IsSuffix,
                                IsDate = p.IsDate,
                                CurrentValue = p.CurrentValue,
                                Memo = p.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<OrderNoCfgDto> GetOrderNoCfgList(QueryCondition queryCondition)
        {
            try
            {
                var query = from p in _DbContext.OrderNoCfg
                            select new OrderNoCfgDto
                            {
                                OrderNoCfgId = p.OrderNoCfgId,
                                OrderType = p.OrderType,
                                PrefixFormat = p.PrefixFormat,
                                SuffixFormat = p.SuffixFormat,
                                SequenceNo = p.SequenceNo,
                                OrderNoStep = p.OrderNoStep,
                                OrderNoPeriod = p.OrderNoPeriod,
                                IsPreix = p.IsPreix,
                                IsSuffix = p.IsSuffix,
                                IsDate = p.IsDate,
                                CurrentValue = p.CurrentValue,
                                Memo = p.Memo
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string GetOrderNo(int orderType)
        {
            lock (obj)
            {
                try
                {
                    DateTime currentDateTime = DateTime.Now;

                    var newOrderNO = string.Empty;
                    var newcurrentValue = 0;

                    var model = _DbContext.OrderNoCfg.AsTracking().Where(p => p.OrderType == orderType).FirstOrDefault();
                    if (model == null)
                        throw new BusinessException("单号规则未配置.");

                    switch (model.OrderNoPeriod)
                    {
                        case "0"://"Year"
                            if (model.CurrentDateTime.Year.ToString() == currentDateTime.Year.ToString())
                            {
                                newcurrentValue = model.CurrentValue + model.OrderNoStep;
                            }
                            else
                            {
                                newcurrentValue = model.SequenceNo + model.OrderNoStep;
                            }
                            break;
                        case "1":// "Month"
                            if (model.CurrentDateTime.Month.ToString() == currentDateTime.Month.ToString())
                            {
                                newcurrentValue = model.CurrentValue + model.OrderNoStep;
                            }
                            else
                            {
                                newcurrentValue = model.SequenceNo + model.OrderNoStep;
                            }
                            break;
                        case "2":// "Day"
                            if (model.CurrentDateTime.Day.ToString() == currentDateTime.Day.ToString())
                            {
                                newcurrentValue = model.CurrentValue + model.OrderNoStep;
                            }
                            else
                            {
                                newcurrentValue = model.SequenceNo + model.OrderNoStep;
                            }
                            break;
                        default:
                            newcurrentValue = model.CurrentValue + model.OrderNoStep;
                            break;
                    }

                    if (model.IsPreix)
                    {
                        newOrderNO = model.PrefixFormat.ToString();
                    }
                    if (model.IsDate)
                    {
                        switch (model.OrderNoPeriod)
                        {
                            case "0"://"Year"
                                newOrderNO += currentDateTime.ToString("yyyy").Trim();
                                break;
                            case "1":// "Month"
                                newOrderNO += currentDateTime.ToString("yyyyMM").Trim();
                                break;
                            case "2":// "Day"
                                newOrderNO += currentDateTime.ToString("yyyyMMdd").Trim();
                                break;
                            default:
                                break;
                        }
                    }

                    newOrderNO += newcurrentValue.ToString();

                    if (model.IsSuffix)
                    {
                        newOrderNO += model.SuffixFormat.ToString();
                    }

                    model.CurrentDateTime = currentDateTime;
                    model.CurrentValue = newcurrentValue;
                    _DbContext.SaveChanges();
                    return newOrderNO;
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        public IList<string> GetOrderNos(int orderType, int count)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    //�������
                    DateTime currentDateTime = DateTime.Now;
                    int lastcurrentValue = 0;

                    List<string> newOrderNOList = new List<string>();//�¶�����

                    //��ѯ��ǰ���ݿ����õĲ���
                    var model = _DbContext.OrderNoCfg.AsTracking().Where(p => p.OrderType == orderType).FirstOrDefault();
                    if (model == null)
                        throw new BusinessException("单号规则未配置.");

                    for (int i = 0; i < count; i++)
                    {
                        var newOrderNO = string.Empty;
                        var newcurrentValue = 0;

                        //�����ж�
                        switch (model.OrderNoPeriod)
                        {
                            case "0"://"Year"
                                if (model.CurrentDateTime.Year.ToString() == currentDateTime.Year.ToString())
                                {
                                    newcurrentValue = model.CurrentValue + i + model.OrderNoStep;
                                }
                                else
                                {
                                    newcurrentValue = model.SequenceNo + i + model.OrderNoStep;
                                }
                                break;
                            case "1":// "Month"
                                if (model.CurrentDateTime.Month.ToString() == currentDateTime.Month.ToString())
                                {
                                    newcurrentValue = model.CurrentValue + i + model.OrderNoStep;
                                }
                                else
                                {
                                    newcurrentValue = model.SequenceNo + i + model.OrderNoStep;
                                }
                                break;
                            case "2":// "Day"
                                if (model.CurrentDateTime.Day.ToString() == currentDateTime.Day.ToString())
                                {
                                    newcurrentValue = model.CurrentValue + i + model.OrderNoStep;
                                }
                                else
                                {
                                    newcurrentValue = model.SequenceNo + i + model.OrderNoStep;
                                }
                                break;
                            default:
                                newcurrentValue = model.CurrentValue + i + model.OrderNoStep;
                                break;
                        }

                        if (i == count - 1)
                        {
                            lastcurrentValue = newcurrentValue;
                        }

                        if (model.IsPreix)
                        {
                            newOrderNO = model.PrefixFormat.ToString();
                        }
                        if (model.IsDate)
                        {
                            newOrderNO += currentDateTime.ToString("yyyyMMdd").Trim();
                        }

                        newOrderNO += newcurrentValue.ToString();

                        if (model.IsSuffix)
                        {
                            newOrderNO += model.SuffixFormat.ToString();
                        }

                        newOrderNOList.Add(newOrderNO);
                    }

                    //���±�������ֵ�Լ�����ʱ��
                    model.CurrentDateTime = currentDateTime;
                    model.CurrentValue = lastcurrentValue;

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return newOrderNOList;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion


        #region Log
        public async Task<List<LogNameKeyValueDto>> GetLogLevel()
        {
            return await Task.FromResult(Enum.GetNames<LogLevel>().Select(p =>
            {
                var logType = Enum.Parse<LogLevel>(p);
                return new LogNameKeyValueDto()
                {
                    Name = ((DescriptionAttribute)logType.GetType().GetMember(logType.ToString())[0]
                                    .GetCustomAttributes(typeof(DescriptionAttribute), false)[0]).Description,
                    Key = p,
                    Value = logType.GetHashCode().ToString()
                };
            }).ToList());
        }

        public Task<List<LogCategoryDto>> GetLogCategoryTree(string logType)
        {
            var result = Enum.GetNames<LogType>().Select(p =>
            {
                var logType = Enum.Parse<LogType>(p);
                string path = $"{AppContext.BaseDirectory}Log/{logType.ToString()}";
                string[] files = Array.Empty<string>();

                if (Directory.Exists(path))
                    files = Directory.GetFiles(path);

                var dateArray = files.Select(m => DateTime.Parse(Path.GetFileNameWithoutExtension(m))).OrderByDescending(m => m);

                return new LogCategoryDto()
                {
                    CategoryName = ((DescriptionAttribute)logType.GetType().GetMember(logType.ToString())[0]
                                    .GetCustomAttributes(typeof(DescriptionAttribute), false)[0]).Description,
                    CategroyValue = p,
                    Children = dateArray.Select(m =>
                    {
                        return new LogCategoryDto()
                        {
                            CategoryName = m.ToString("yyyy-MM-dd"),
                            CategroyValue = m.ToString("yyyy-MM-dd"),
                        };
                    }).ToList()
                };
            }).ToList();

            if (!string.IsNullOrEmpty(logType))
            {
                result = result.Where(m => m.CategroyValue == logType).ToList();
            }

            return Task.FromResult(result);
        }

        public async Task<QueryResult<LogDto>> GetSystemLogList(QueryCondition condition)
        {
            DateTime? beginDateTime = DateTime.Parse(condition.FilterConditions.FirstOrDefault(p => p.FieldName == "BeginDateTime")?.FieldValues.FirstOrDefault());
            DateTime? endDateTime = DateTime.Parse(condition.FilterConditions.FirstOrDefault(p => p.FieldName == "EndDateTime")?.FieldValues.FirstOrDefault());

            string logType = condition.FilterConditions.FirstOrDefault(p => p.FieldName == "LogType")?.FieldValues.FirstOrDefault();
            string level = condition.FilterConditions.FirstOrDefault(p => p.FieldName == "Level")?.FieldValues.FirstOrDefault();

            string information = condition.FilterConditions.FirstOrDefault(p => p.FieldName == "Information")?.FieldValues.FirstOrDefault();
            string operatorStrValue = condition.FilterConditions.FirstOrDefault(p => p.FieldName == "Operator")?.FieldValues.FirstOrDefault();
            string method = condition.FilterConditions.FirstOrDefault(p => p.FieldName == "Method")?.FieldValues.FirstOrDefault();

            if (logType == null)
                throw new AggregateException("LogType is null or Empty");

            IEnumerable<string> dateRange = Enumerable.Range(0, (int)(endDateTime.Value - beginDateTime.Value).TotalDays + 1)
                                                                .Select(day =>
                                                                {
                                                                    return beginDateTime.Value.AddDays(day).ToString("yyyy-MM-dd");
                                                                });

            string path = $"{AppContext.BaseDirectory}Log/{Enum.GetName(Enum.Parse<LogType>(logType))}";
            var files = Directory.GetFiles(path).Where(p => dateRange.Contains(Path.GetFileNameWithoutExtension(p))).ToArray();
            string fileContent;
            //string[] lines = Array.Empty<string>();
            List<XElement> xElements = new List<XElement>();

            foreach (var file in files)
            {
                using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (StreamReader reader = new StreamReader(fileStream))
                    {
                        fileContent = reader.ReadToEnd();
                        //lines = fileContent.Split(new[] { Environment.NewLine }, StringSplitOptions.None).Where(p => !string.IsNullOrEmpty(p)).ToArray();
                    }
                }

                fileContent = fileContent.Replace("</LogEntries>", "");
                XDocument document = XDocument.Parse($"{fileContent}</LogEntries>");
                IEnumerable<XElement> logEntries = document.Elements("LogEntries").Elements("logevent");

                if (beginDateTime != null)
                {
                    logEntries = logEntries.Where(p => DateTime.Parse(p.Element("date").Value) >= beginDateTime);
                }

                if (endDateTime != null)
                {
                    logEntries = logEntries.Where(p => DateTime.Parse(p.Element("date").Value) < endDateTime);
                }

                if (!string.IsNullOrWhiteSpace(level))
                {
                    logEntries = logEntries.Where(p => p.Element("level")?.Value == level);
                }

                if (!string.IsNullOrWhiteSpace(operatorStrValue))
                {
                    logEntries = logEntries.Where(p => p.Element("operator")?.Value == null ? false : p.Element("operator").Value.Contains(operatorStrValue));
                }

                if (!string.IsNullOrWhiteSpace(method))
                {
                    logEntries = logEntries.Where(p => p.Element("method")?.Value == null ? false : p.Element("method").Value.Contains(method));
                }

                if (!string.IsNullOrWhiteSpace(information))
                {
                    logEntries = logEntries.Where(p => p.Element("information")?.Value == null ? false : p.Element("information").Value.Contains(information));
                }

                xElements.AddRange(logEntries);
            }
            QueryResult<LogDto> result = new QueryResult<LogDto>()
            {
                PageNumber = condition.PageCondition == null ? 1 : condition.PageCondition.PageIndex,
                PageSize = condition.PageCondition == null ? xElements.Count : condition.PageCondition.PageSize,
                PageCount = 0
            };
            result.TotalCount = xElements.Count;
            result.PageCount = xElements.Count > 0 ? xElements.Count / result.PageSize + (xElements.Count % result.PageSize > 0 ? 1 : 0) : 0;
            xElements = xElements.Skip(condition.PageCondition.PageSize * (condition.PageCondition.PageIndex - 1)).Take(result.PageSize).ToList();

            result.Collection = xElements.Select(p => new LogDto()
            {
                Time = DateTime.Parse(p.Element("date")?.Value),
                Level = p.Element("level")?.Value,
                Information = p.Element("information")?.Value,
                Operator = p.Element("operator")?.Value,
                Method = p.Element("method")?.Value,
            }).ToList();


            result.Collection.ForEach(p =>
            {
                LogLevel logLevel = Enum.Parse<LogLevel>(p.Level);
                p.Level = ((DescriptionAttribute)logLevel.GetType().GetMember(logLevel.ToString())[0]
                                    .GetCustomAttributes(typeof(DescriptionAttribute), false)[0]).Description;
            });

            return await Task.FromResult(result);
        }

        public async Task<QueryResult<LogDto>> GetDataAcqLogList(QueryCondition condition)
        {
            DateTime endDateTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
            DateTime beginDateTime = endDateTime.AddDays(-6);

            if (condition != null && condition.FilterConditions != null && condition.FilterConditions.Any(p => p.FieldName == "BeginDateTime"))
            {
                beginDateTime = Convert.ToDateTime(condition.FilterConditions.FirstOrDefault(p => p.FieldName == "BeginDateTime")?.FieldValues.FirstOrDefault());
            }

            if (condition != null && condition.FilterConditions != null && condition.FilterConditions.Any(p => p.FieldName == "EndDateTime"))
            {
                endDateTime = Convert.ToDateTime(condition.FilterConditions.FirstOrDefault(p => p.FieldName == "EndDateTime")?.FieldValues.FirstOrDefault());
            }

            string logType = "DataAcq";
            string level = "";
            if (condition != null && condition.FilterConditions != null)
            {
                level = condition.FilterConditions.FirstOrDefault(p => p.FieldName == "Level")?.FieldValues.FirstOrDefault();
            }
            if (logType == null)
                throw new AggregateException("LogType is null or Empty");

            IEnumerable<string> dateRange = Enumerable.Range(0, (int)(endDateTime - beginDateTime).TotalDays + 1)
                                                                .Select(day =>
                                                                {
                                                                    return beginDateTime.AddDays(day).ToString("yyyy-MM-dd");
                                                                });

            string path = $"{AppContext.BaseDirectory}Log/{Enum.GetName(Enum.Parse<LogType>(logType))}";
            var files = Directory.GetFiles(path).Where(p => dateRange.Contains(Path.GetFileNameWithoutExtension(p))).ToArray();
            string fileContent;
            //string[] lines = Array.Empty<string>();
            List<XElement> xElements = new List<XElement>();

            foreach (var file in files)
            {
                using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (StreamReader reader = new StreamReader(fileStream))
                    {
                        fileContent = reader.ReadToEnd();
                        //lines = fileContent.Split(new[] { Environment.NewLine }, StringSplitOptions.None).Where(p => !string.IsNullOrEmpty(p)).ToArray();
                    }
                }

                fileContent = fileContent.Replace("</LogEntries>", "");
                XDocument document = XDocument.Parse($"{fileContent}</LogEntries>");
                IEnumerable<XElement> logEntries = document.Elements("LogEntries").Elements("logevent");
                logEntries = logEntries.Where(p => DateTime.Parse(p.Element("date").Value) >= beginDateTime);
                logEntries = logEntries.Where(p => DateTime.Parse(p.Element("date").Value) < endDateTime.AddDays(1));
                if (!string.IsNullOrWhiteSpace(level))
                {
                    logEntries = logEntries.Where(p => p.Element("level")?.Value == level);
                }

                xElements.AddRange(logEntries);
            }
            xElements = xElements.OrderByDescending(p => p.Element("date").Value).ToList();
            QueryResult<LogDto> result = new QueryResult<LogDto>()
            {
                PageNumber = condition == null || condition.PageCondition == null ? 1 : condition.PageCondition.PageIndex,
                PageSize = condition == null || condition.PageCondition == null ? xElements.Count : condition.PageCondition.PageSize,
                PageCount = 0
            };

            result.TotalCount = xElements.Count;
            result.PageCount = xElements.Count > 0 ? xElements.Count / result.PageSize + (xElements.Count % result.PageSize > 0 ? 1 : 0) : 0;
            xElements = xElements.Skip(result.PageSize * (result.PageNumber - 1)).Take(result.PageSize).ToList();

            result.Collection = xElements.Select(p => new LogDto()
            {
                Time = DateTime.Parse(p.Element("date")?.Value),
                Level = p.Element("level")?.Value,
                Message = p.Element("message")?.Value,
            }).ToList();


            result.Collection.ForEach(p =>
            {
                LogLevel logLevel = Enum.Parse<LogLevel>(p.Level);
                p.Level = ((DescriptionAttribute)logLevel.GetType().GetMember(logLevel.ToString())[0]
                                    .GetCustomAttributes(typeof(DescriptionAttribute), false)[0]).Description;
            });

            return await Task.FromResult(result);
        }
        #endregion

        #region Dictionary 用户字典

        public int CreateDictionaryIndex(DictionaryIndexDto entity)
        {
            if (entity == null)
                throw new BusinessException("参数不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryIndexCode))
                throw new BusinessException("字典分类编码不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryIndexName))
                throw new BusinessException("字典分类名称不可为空");
            if (_DbContext.DictionaryIndex.Any(a => a.DictionaryIndexCode == entity.DictionaryIndexCode))
                throw new BusinessException("字典分类编码已存在.");

            var model = new DictionaryIndex()
            {
                DictionaryIndexId = 0,
                DictionaryIndexCode = entity.DictionaryIndexCode,
                DictionaryIndexName = entity.DictionaryIndexName
            };
            _DbContext.DictionaryIndex.Add(model);
            _DbContext.SaveChanges();
            return model.DictionaryIndexId;
        }

        public void UpdateDictionaryIndex(DictionaryIndexDto entity)
        {
            if (entity == null)
                throw new BusinessException("参数不可为空");

            var model = _DbContext.DictionaryIndex.Find(entity.DictionaryIndexId);
            if (model == null)
                throw new BusinessException("未找到记录.");

            if (string.IsNullOrWhiteSpace(entity.DictionaryIndexCode))
                throw new BusinessException("字典分类编码不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryIndexName))
                throw new BusinessException("字典分类名称不可为空");
            if (_DbContext.DictionaryIndex.Any(a => a.DictionaryIndexCode == entity.DictionaryIndexCode && a.DictionaryIndexId != model.DictionaryIndexId))
                throw new BusinessException("字典分类编码已存在.");

            model.DictionaryIndexCode = entity.DictionaryIndexCode;
            model.DictionaryIndexName = entity.DictionaryIndexName;
            _DbContext.SaveChanges();
        }

        public void DeleteDictionaryIndexById(int id)
        {
            var model = _DbContext.DictionaryIndex.Find(id);
            if (model == null)
                throw new BusinessException("未找到记录.");

            if (_DbContext.Dictionary.Any(a => a.DictionaryIndexId == id))
                throw new BusinessException("存在关联字典项，无法删除.");

            _DbContext.DictionaryIndex.Remove(model);
            _DbContext.SaveChanges();
        }

        public DictionaryIndexDto GetDictionaryIndexById(int id)
        {
            var model = (from a in _DbContext.DictionaryIndex.AsNoTracking()
                         where a.DictionaryIndexId == id
                         select new DictionaryIndexDto()
                         {
                             DictionaryIndexId = a.DictionaryIndexId,
                             DictionaryIndexCode = a.DictionaryIndexCode,
                             DictionaryIndexName = a.DictionaryIndexName,
                             Dictionary = (from b in _DbContext.Dictionary.AsNoTracking()
                                           where b.DictionaryIndexId == a.DictionaryIndexId
                                           select new DictionaryDto()
                                           {
                                               DictionaryId = b.DictionaryId,
                                               DictionaryIndexId = b.DictionaryIndexId,
                                               DictionaryCode = b.DictionaryCode,
                                               DictionaryName = b.DictionaryName
                                           }).ToList()
                         }).FirstOrDefault();

            if (model == null)
                throw new BusinessException("未找到记录.");

            return model;
        }

        public IList<DictionaryIndexDto> GetDictionaryIndexList()
        {
            var query = from a in _DbContext.DictionaryIndex.AsNoTracking()
                        select new DictionaryIndexDto()
                        {
                            DictionaryIndexId = a.DictionaryIndexId,
                            DictionaryIndexCode = a.DictionaryIndexCode,
                            DictionaryIndexName = a.DictionaryIndexName,
                            Dictionary = (from b in _DbContext.Dictionary.AsNoTracking()
                                          where b.DictionaryIndexId == a.DictionaryIndexId
                                          select new DictionaryDto()
                                          {
                                              DictionaryId = b.DictionaryId,
                                              DictionaryIndexId = b.DictionaryIndexId,
                                              DictionaryCode = b.DictionaryCode,
                                              DictionaryName = b.DictionaryName
                                          }).ToList()
                        };
            return query.ToList();
        }

        public QueryResult<DictionaryIndexDto> GetDictionaryIndexQueryList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.DictionaryIndex.AsNoTracking()
                        select new DictionaryIndexDto()
                        {
                            DictionaryIndexId = a.DictionaryIndexId,
                            DictionaryIndexCode = a.DictionaryIndexCode,
                            DictionaryIndexName = a.DictionaryIndexName
                        };
            return query.ToQueryResultByCondition(queryCondition);
        }

        public int CreateDictionary(DictionaryDto entity)
        {
            if (entity == null)
                throw new BusinessException("参数不可为空");
            if (!entity.DictionaryIndexId.HasValue || entity.DictionaryIndexId.Value <= 0)
                throw new BusinessException("字典分类不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryCode))
                throw new BusinessException("字典编码不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryName))
                throw new BusinessException("字典名称不可为空");
            if (!_DbContext.DictionaryIndex.Any(a => a.DictionaryIndexId == entity.DictionaryIndexId))
                throw new BusinessException("字典分类不存在.");
            if (_DbContext.Dictionary.Any(a => a.DictionaryIndexId == entity.DictionaryIndexId && a.DictionaryCode == entity.DictionaryCode))
                throw new BusinessException("同一分类下字典编码已存在.");

            var model = new Dictionary()
            {
                DictionaryId = 0,
                DictionaryIndexId = entity.DictionaryIndexId,
                DictionaryCode = entity.DictionaryCode,
                DictionaryName = entity.DictionaryName
            };
            _DbContext.Dictionary.Add(model);
            _DbContext.SaveChanges();
            return model.DictionaryId;
        }

        public void UpdateDictionary(DictionaryDto entity)
        {
            if (entity == null)
                throw new BusinessException("参数不可为空");

            var model = _DbContext.Dictionary.Find(entity.DictionaryId);
            if (model == null)
                throw new BusinessException("未找到记录.");

            if (!entity.DictionaryIndexId.HasValue || entity.DictionaryIndexId.Value <= 0)
                throw new BusinessException("字典分类不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryCode))
                throw new BusinessException("字典编码不可为空");
            if (string.IsNullOrWhiteSpace(entity.DictionaryName))
                throw new BusinessException("字典名称不可为空");
            if (!_DbContext.DictionaryIndex.Any(a => a.DictionaryIndexId == entity.DictionaryIndexId))
                throw new BusinessException("字典分类不存在.");
            if (_DbContext.Dictionary.Any(a => a.DictionaryIndexId == entity.DictionaryIndexId
                && a.DictionaryCode == entity.DictionaryCode
                && a.DictionaryId != model.DictionaryId))
                throw new BusinessException("同一分类下字典编码已存在.");

            model.DictionaryIndexId = entity.DictionaryIndexId;
            model.DictionaryCode = entity.DictionaryCode;
            model.DictionaryName = entity.DictionaryName;
            _DbContext.SaveChanges();
        }

        public void DeleteDictionaryById(int id)
        {
            var model = _DbContext.Dictionary.Find(id);
            if (model == null)
                throw new BusinessException("未找到记录.");

            _DbContext.Dictionary.Remove(model);
            _DbContext.SaveChanges();
        }

        public DictionaryDto GetDictionaryById(int id)
        {
            var model = (from a in _DbContext.Dictionary.AsNoTracking()
                         where a.DictionaryId == id
                         select new DictionaryDto()
                         {
                             DictionaryId = a.DictionaryId,
                             DictionaryIndexId = a.DictionaryIndexId,
                             DictionaryCode = a.DictionaryCode,
                             DictionaryName = a.DictionaryName
                         }).FirstOrDefault();

            if (model == null)
                throw new BusinessException("未找到记录.");

            return model;
        }

        public QueryResult<DictionaryDto> GetDictionaryList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.Dictionary.AsNoTracking()
                        select new DictionaryDto()
                        {
                            DictionaryId = a.DictionaryId,
                            DictionaryIndexId = a.DictionaryIndexId,
                            DictionaryCode = a.DictionaryCode,
                            DictionaryName = a.DictionaryName
                        };
            return query.ToQueryResultByCondition(queryCondition);
        }

        #endregion

        #region Question

        public int CreateQuestion(QuestionDto entity)
        {
            if (entity == null)
                throw new BusinessException("参数不可为空");

            //if (string.IsNullOrWhiteSpace(entity.TitleName))
            //    throw new BusinessException("标题不可为空");

            if (!_DbContext.User.Any(u => u.UserId == entity.CreateBy && u.IsDelete == false))
                throw new BusinessException("创建人不存在");

            using (var ts = _DbContext.Database.BeginTransaction())
            {
                var model = new Question
                {
                    QuestionId = 0,
                    TitleName = entity.TitleName ?? "",
                    QuestionDescription = entity.QuestionDescription.Trim() ?? "",
                    IsPublic = entity.IsPublic,
                    IsEnable = true,
                    CreateBy = entity.CreateBy,
                    CreateAt = DateTime.Now,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.Question.Add(model);
                _DbContext.SaveChanges();

                AddAttachments("Question", model.QuestionId, entity.Attachment);

                ts.Commit();
                return model.QuestionId;
            }
        }

        public QueryResult<QuestionDto> GetQuestionList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.Question.AsNoTracking()
                        join u in _DbContext.User.AsNoTracking() on a.CreateBy equals u.UserId
                        where a.IsEnable
                        select new QuestionDto
                        {
                            QuestionId = a.QuestionId,
                            TitleName = a.TitleName,
                            QuestionDescription = a.QuestionDescription,
                            IsPublic = a.IsPublic,
                            IsEnable = a.IsEnable,
                            CreateBy = a.CreateBy,
                            CreateUserCode = u.UserCode,
                            CreateUserName = u.UserName,
                            CreateAt = a.CreateAt,
                            Memo = a.Memo,
                        };

            var result = query.ToQueryResultByCondition(queryCondition);
            FillQuestionDetails(result.Collection);
            return result;
        }

        public QuestionDto GetQuestionById(int questionId)
        {
            var dto = (from a in _DbContext.Question.AsNoTracking()
                       join u in _DbContext.User.AsNoTracking() on a.CreateBy equals u.UserId
                       where a.QuestionId == questionId && a.IsEnable
                       select new QuestionDto
                       {
                           QuestionId = a.QuestionId,
                           TitleName = a.TitleName,
                           QuestionDescription = a.QuestionDescription,
                           IsPublic = a.IsPublic,
                           IsEnable = a.IsEnable,
                           CreateBy = a.CreateBy,
                           CreateUserCode = u.UserCode,
                           CreateUserName = u.UserName,
                           CreateAt = a.CreateAt,
                           Memo = a.Memo,
                       }).FirstOrDefault()
                ?? throw new BusinessException("未找到记录.");

            FillQuestionDetails(new[] { dto });
            return dto;
        }

        public void SetQuestionPublic(int questionId, bool isPublic)
        {
            var model = _DbContext.Question.Find(questionId)
                ?? throw new BusinessException("未找到记录.");

            model.IsPublic = isPublic;
            _DbContext.SaveChanges();
        }

        public void EnableQuestion(int questionId)
        {
            var model = _DbContext.Question.Find(questionId)
                ?? throw new BusinessException("未找到记录.");

            model.IsEnable = true;
            _DbContext.SaveChanges();
        }

        public void DisableQuestion(int questionId)
        {
            var model = _DbContext.Question.Find(questionId)
                ?? throw new BusinessException("未找到记录.");

            model.IsEnable = false;
            _DbContext.SaveChanges();
        }

        public void AttendQuestion(int questionId, int userId)
        {
            var question = _DbContext.Question.AsNoTracking()
                .FirstOrDefault(q => q.QuestionId == questionId && q.IsEnable)
                ?? throw new BusinessException("未找到记录.");

            if (!_DbContext.User.Any(u => u.UserId == userId && u.IsDelete == false))
                throw new BusinessException("用户不存在");

            if (_DbContext.QuestionAttention.Any(a => a.QuestionId == questionId && a.UserId == userId))
                return;

            _DbContext.QuestionAttention.Add(new QuestionAttention
            {
                QuestionAttentionId = 0,
                QuestionId = questionId,
                UserId = userId,
            });
            _DbContext.SaveChanges();
        }

        public void CancelAttendQuestion(int questionId, int userId)
        {
            var records = _DbContext.QuestionAttention
                .Where(a => a.QuestionId == questionId && a.UserId == userId)
                .ToList();

            if (records.Count == 0)
                return;

            _DbContext.QuestionAttention.RemoveRange(records);
            _DbContext.SaveChanges();
        }

        public int CreateAnswer(AnswerDto entity)
        {
            if (entity == null)
                throw new BusinessException("参数不可为空");

            if (string.IsNullOrWhiteSpace(entity.AnswerContent))
                throw new BusinessException("回复内容不可为空");

            var question = _DbContext.Question.AsNoTracking()
                .FirstOrDefault(q => q.QuestionId == entity.QuestionId && q.IsEnable)
                ?? throw new BusinessException("未找到记录.");

            if (!_DbContext.User.Any(u => u.UserId == entity.CreateBy && u.IsDelete == false))
                throw new BusinessException("创建人不存在");

            using (var ts = _DbContext.Database.BeginTransaction())
            {
                var model = new Answer
                {
                    AnswerId = 0,
                    QuestionId = entity.QuestionId,
                    AnswerContent = entity.AnswerContent.Trim(),
                    CreateBy = entity.CreateBy,
                    CreateAt = DateTime.Now,
                    IsDelete = false,
                    IsStandardAnswer = false,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.Answer.Add(model);
                _DbContext.SaveChanges();

                AddAttachments("Answer", model.AnswerId, entity.Attachment);

                ts.Commit();
                return model.AnswerId;
            }
        }

        public void DeleteAnswerById(int answerId, int userId)
        {
            var model = _DbContext.Answer.Find(answerId)
                ?? throw new BusinessException("未找到记录.");

            if (model.IsDelete)
                throw new BusinessException("未找到记录.");

            if (model.CreateBy != userId)
                throw new BusinessException("只能删除自己的回复");

            model.IsDelete = true;
            model.IsStandardAnswer = false;
            _DbContext.SaveChanges();
        }

        public void SetAnswerStandard(int answerId, bool isStandardAnswer)
        {
            var model = _DbContext.Answer.Find(answerId)
                ?? throw new BusinessException("未找到记录.");

            if (model.IsDelete)
                throw new BusinessException("未找到记录.");

            if (!_DbContext.Question.AsNoTracking().Any(q => q.QuestionId == model.QuestionId && q.IsEnable))
                throw new BusinessException("未找到记录.");

            if (isStandardAnswer)
            {
                var others = _DbContext.Answer
                    .Where(a => a.QuestionId == model.QuestionId && a.AnswerId != answerId && a.IsStandardAnswer)
                    .ToList();
                foreach (var other in others)
                {
                    other.IsStandardAnswer = false;
                }

                model.IsStandardAnswer = true;
            }
            else
            {
                model.IsStandardAnswer = false;
            }

            _DbContext.SaveChanges();
        }

        private void FillQuestionDetails(IEnumerable<QuestionDto> questions)
        {
            if (questions == null)
                return;

            var list = questions.Where(q => q != null).ToList();
            if (list.Count == 0)
                return;

            var questionIds = list.Select(q => q.QuestionId).ToList();

            var questionAttachments = (from aa in _DbContext.Attachment.AsNoTracking()
                                       where aa.SourceType == "Question" && questionIds.Contains(aa.SourceId)
                                       select new AttachmentDto
                                       {
                                           AttachmentId = aa.AttachmentId,
                                           SourceType = aa.SourceType,
                                           SourceId = aa.SourceId,
                                           ServerPath = aa.ServerPath,
                                           FileType = aa.FileType,
                                           FileName = aa.FileName,
                                           FileMD5 = aa.FileMD5,
                                           ServerFileName = aa.ServerFileName,
                                           UploadDateTime = aa.UploadDateTime,
                                           Memo = aa.Memo,
                                       }).ToList()
                .GroupBy(a => a.SourceId)
                .ToDictionary(g => g.Key, g => (ICollection<AttachmentDto>)g.ToList());

            var attentions = (from qa in _DbContext.QuestionAttention.AsNoTracking()
                              join uu in _DbContext.User.AsNoTracking() on qa.UserId equals uu.UserId
                              where questionIds.Contains(qa.QuestionId)
                              select new QuestionAttentionDto
                              {
                                  QuestionAttentionId = qa.QuestionAttentionId,
                                  QuestionId = qa.QuestionId,
                                  UserId = qa.UserId,
                                  UserCode = uu.UserCode,
                                  UserName = uu.UserName,
                              }).ToList()
                .GroupBy(a => a.QuestionId)
                .ToDictionary(g => g.Key, g => (ICollection<QuestionAttentionDto>)g.ToList());

            var answers = (from ans in _DbContext.Answer.AsNoTracking()
                           join uu in _DbContext.User.AsNoTracking() on ans.CreateBy equals uu.UserId
                           where questionIds.Contains(ans.QuestionId) && ans.IsDelete == false
                           orderby ans.CreateAt
                           select new AnswerDto
                           {
                               AnswerId = ans.AnswerId,
                               QuestionId = ans.QuestionId,
                               AnswerContent = ans.AnswerContent,
                               CreateBy = ans.CreateBy,
                               CreateUserCode = uu.UserCode,
                               CreateUserName = uu.UserName,
                               CreateAt = ans.CreateAt,
                               IsDelete = ans.IsDelete,
                               IsStandardAnswer = ans.IsStandardAnswer,
                               Memo = ans.Memo,
                           }).ToList();

            var answerIds = answers.Select(a => a.AnswerId).ToList();
            var answerAttachments = answerIds.Count == 0
                ? new Dictionary<int, ICollection<AttachmentDto>>()
                : (from aa in _DbContext.Attachment.AsNoTracking()
                   where aa.SourceType == "Answer" && answerIds.Contains(aa.SourceId)
                   select new AttachmentDto
                   {
                       AttachmentId = aa.AttachmentId,
                       SourceType = aa.SourceType,
                       SourceId = aa.SourceId,
                       ServerPath = aa.ServerPath,
                       FileType = aa.FileType,
                       FileName = aa.FileName,
                       FileMD5 = aa.FileMD5,
                       ServerFileName = aa.ServerFileName,
                       UploadDateTime = aa.UploadDateTime,
                       Memo = aa.Memo,
                   }).ToList()
                    .GroupBy(a => a.SourceId)
                    .ToDictionary(g => g.Key, g => (ICollection<AttachmentDto>)g.ToList());

            foreach (var answer in answers)
            {
                answer.Attachment = answerAttachments.TryGetValue(answer.AnswerId, out var ansAtt)
                    ? ansAtt
                    : new List<AttachmentDto>();
            }

            var answersByQuestion = answers
                .GroupBy(a => a.QuestionId)
                .ToDictionary(g => g.Key, g => (ICollection<AnswerDto>)g.ToList());

            foreach (var question in list)
            {
                question.Attachment = questionAttachments.TryGetValue(question.QuestionId, out var qAtt)
                    ? qAtt
                    : new List<AttachmentDto>();
                question.QuestionAttention = attentions.TryGetValue(question.QuestionId, out var qAttn)
                    ? qAttn
                    : new List<QuestionAttentionDto>();
                question.Answer = answersByQuestion.TryGetValue(question.QuestionId, out var qAns)
                    ? qAns
                    : new List<AnswerDto>();
            }
        }

        private void AddAttachments(string sourceType, int sourceId, ICollection<AttachmentDto> attachments)
        {
            if (attachments == null || attachments.Count == 0)
                return;

            foreach (var item in attachments)
            {
                if (string.IsNullOrEmpty(item.ServerPath))
                    continue;

                _DbContext.Attachment.Add(new Attachment
                {
                    AttachmentId = 0,
                    SourceType = sourceType,
                    SourceId = sourceId,
                    ServerPath = item.ServerPath,
                    FileType = Path.GetExtension(item.ServerPath),
                    FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                    FileMD5 = item.FileMD5 ?? "",
                    ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                    UploadDateTime = DateTime.Now,
                    Memo = item.Memo ?? "",
                });
            }

            _DbContext.SaveChanges();
        }

        #endregion
    }
}
