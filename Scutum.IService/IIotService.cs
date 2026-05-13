using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// IoT
    /// </summary>
    public interface IIotService
    {
        #region Channel

        List<Core.EnumEntry<Core.ChannelType, int>> GetChannelTypeList();

        List<Core.EnumEntry<Core.ScanType, int>> GetScanTypeList();

        List<Core.EnumEntry<Core.Parity, int>> GetParityList();

        void CreateChannel(ChannelDto entity);

        void UpdateChannel(ChannelDto entity);

        void DeleteChannelByID(int id);

        ChannelDto GetChannelByID(int id);

        QueryResult<ChannelDto> GetChannelList(QueryCondition queryCondition);

        #endregion

        #region Device

        List<Core.EnumEntry<Core.CommPortocol, int>> GetCommPortocolList();

        QueryResult<DeviceTypeDto> GetDeviceTypeList(QueryCondition queryCondition);

        List<Core.EnumEntry<Core.SecurityMode, int>> GetSecurityModeList();

        List<Core.EnumEntry<Core.AuthMode, int>> GetAuthModeList();

        void CreateDevice(DeviceDto entity);

        void UpdateDevice(DeviceDto entity);

        void DeleteDeviceByID(int id);

        void DisableDevice(int id);

        void EnableDevice(int id);

        DeviceDto GetDeviceByID(int id);

        QueryResult<DeviceDto> GetDeviceList(QueryCondition queryCondition);

        #endregion

        #region DeviceTagTmpl

        void CreateDeviceTagTmpl(DeviceTagTmplDto entity);

        void UpdateDeviceTagTmpl(DeviceTagTmplDto entity);

        void DeleteDeviceTagTmplByID(int id);

        DeviceTagTmplDto GetDeviceTagTmplByID(int id);

        QueryResult<DeviceTagTmplDto> GetDeviceTagTmplList(QueryCondition queryCondition);

        #endregion

        #region Tag

        List<Core.EnumEntry<Core.TagType, int>> GetTagTypeList();

        List<Core.EnumEntry<Core.CalcMethod, int>> GetCalcMethodList();

        List<Core.EnumEntry<Core.UploadMethod, int>> GetUploadMethodList();

        void CreateTag(TagDto entity);

        void CreateTagList(List<TagDto> entities);

        void UpdateTag(TagDto entity);

        void DeleteTagByID(int id);

        TagDto GetTagByID(int id);

        QueryResult<TagDto> GetTagList(QueryCondition queryCondition);

        #endregion
    }
}
