using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Scutum.Api.Filters
{
    /// <summary>
    /// 全局认证过滤器
    /// </summary>
    public class GlobalAuthorizationFilter : IAsyncAuthorizationFilter
    {
        public GlobalAuthorizationFilter()
        {
        }
        //private static readonly IConfiguration _Configuration = new ConfigurationBuilder()
        //    .SetBasePath(Directory.GetCurrentDirectory())
        //    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        //    .AddEnvironmentVariables().Build();

        //private readonly ScutumContext _DbContext = new ScutumContext(_Configuration.GetSection("AppSettings")["RdbmsConnectionString"]);
        //private readonly static string _Issuer = _Configuration["Jwt:Issuer"];
        //private readonly static string _Audience = _Configuration["Jwt:Audience"];
        //private readonly static double _ExpiresSeconds = Convert.ToDouble(_Configuration["Jwt:ExpiresTime"]);

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            //string strJit = context.HttpContext.User.Claims.Where(p => p.Type == JwtRegisteredClaimNames.Jti).FirstOrDefault()?.Value;

            //if (!string.IsNullOrWhiteSpace(strJit))
            //{
            //    var userId = Convert.ToInt32(strJit);
            //    var roleId = Convert.ToInt32(context.HttpContext.User.Claims.Where(p => p.Type == ClaimTypes.Role).FirstOrDefault()?.Value);

            //    var aclList = await _DbContext.ACL.Where(p => p.VisitorId == userID || p.VisitorId == roleId)
            //        .GroupJoin(_DbContext.Role, a => a.VisitorId, b => b.RoleId, (b, c) => new { acl = b, role = c })
            //        .SelectMany(p => p.role.DefaultIfEmpty(), (acl, role) => new { acl.acl, role, })
            //        .GroupJoin(_DbContext.NavigationItem, a => a.acl.AccessItemId, b => b.NavigationItemId, (a, b) => new { a.acl, b })
            //        .SelectMany(p => p.b.DefaultIfEmpty(), (acl, nav) => new { acl.acl, nav })
            //        .Select(p => new CurrentUserFunctionList()
            //        {
            //            FunctionCode = p.nav.SystemModule,
            //            FunctionName = p.nav.NavigationItemName,
            //            FunctionURL = p.nav.NavigationItemAddress,
            //            FunctionRight = p.acl.AccessRight
            //        })
            //        .ToListAsync();

            //    string relativePath = context.HttpContext.Request.Path; // ���·��

            //    // if (relativePath.Contains("")) ƥ�����...

            //    TimeSpan ts = DateTime.Now.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, 0));
            //    string timeStamp = Convert.ToInt64(ts.TotalSeconds).ToString();

            //    // 1. ������Ҫʹ�õ���Claims
            //    var claims = new[] {
            //                new Claim(ClaimTypes.Name, context.HttpContext.User.Claims.Where(p => p.Type == ClaimTypes.Name).FirstOrDefault()?.Value), // �û�����
            //                new Claim(JwtRegisteredClaimNames.Jti, context.HttpContext.User.Claims.Where(p => p.Type == JwtRegisteredClaimNames.Jti).FirstOrDefault()?.Value),
            //                new Claim(JwtRegisteredClaimNames.Iat, timeStamp), // ǩ��ʱ��
            //                new Claim(JwtRegisteredClaimNames.Nbf,timeStamp), // ��Чʱ��
            //                new Claim(JwtRegisteredClaimNames.Exp, _ExpiresSeconds.ToString()), // ����ʱ�����룩
            //                new Claim(ClaimTypes.Expiration, DateTime.Now.AddSeconds(_ExpiresSeconds).ToString()), // ����ʱ��
            //                new Claim(ClaimTypes.Role, roleID.ToString()) //��ɫ
            //            };

            //    // ����token
            //    var jwtSecurityToken = new JwtSecurityToken(
            //        _Issuer,
            //        _Audience,
            //        claims,
            //        DateTime.Now,
            //        DateTime.Now.AddSeconds(_ExpiresSeconds),
            //        new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Configuration["Jwt:SecurityKey"])), SecurityAlgorithms.HmacSha256)
            //    );
            //    // 6. ��token��Ϊstring
            //    var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            //    context.HttpContext.Response.Headers.Authorization = token;
            //    context.HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Authorization");

            //    foreach (var item in aclList)
            //    {
            //        if (item.FunctionURL == relativePath)
            //        {
            //            var policyName = item.FunctionCode;
            //            var authService = context.HttpContext.RequestServices.GetService(typeof(IAuthorizationService)) as IAuthorizationService;
            //            var authorizationResult = await authService.AuthorizeAsync(context.HttpContext.User, null, policyName);

            //            if (!authorizationResult.Succeeded)
            //            {
            //                context.Result = new Microsoft.AspNetCore.Mvc.ForbidResult(); // δͨ����֤������403
            //            }
            //        }
            //    }
            //}
        }
    }
}
