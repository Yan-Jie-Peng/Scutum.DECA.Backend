using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IUiSettingService
    {
        void SaveUiSetting(UiSettingDto entity);
        UiSettingDto GetUiSetting(string tableCode, int userId, string sysClient);
        void DeleteUiSetting(string tableCode, int userId, string sysClient);
    }
}
