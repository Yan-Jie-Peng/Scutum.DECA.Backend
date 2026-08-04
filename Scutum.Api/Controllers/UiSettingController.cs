using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "UiSetting")]
    public class UiSettingController : ControllerBase
    {
        private readonly IUiSettingService _Service;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public UiSettingController(IUiSettingService service)
        {
            _Service = service;
        }

        #region Dashboard

        [HttpPost]
        public ExecResult SaveUiSetting(UiSettingDto entity)
        {
            _Service.SaveUiSetting(entity);
            return ExecResult.Success();
        }

        [HttpPost]
        public ExecResult<UiSettingDto> GetUiSetting(string tableCode, int userId, string sysClient)
        {
            var result = _Service.GetUiSetting(tableCode, userId, sysClient);
            return ExecResult.Success(result);
        }

        [HttpGet]
        public ExecResult DeleteUiSetting(string tableCode, int userId, string sysClient)
        {
            _Service.DeleteUiSetting(tableCode, userId, sysClient);
            return ExecResult.Success();
        }

        #endregion
    }
}
