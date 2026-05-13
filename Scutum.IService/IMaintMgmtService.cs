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
    /// Eq管理分类（不包含Eq添加，Eq添加属于工厂模型，此处只是绑定分类）
    /// 维修、保养、巡点检
    /// </summary>
    public interface IMaintMgmtService
    {
        #region EqClass

        void CreateEqClass(EqClassDto entity);

        void UpdateEqClass(EqClassDto entity);

        void DeleteEqClassByID(int id);

        EqClassDto GetEqClassByID(int id);

        QueryResult<EqClassDto> GetEqClassList(QueryCondition queryCondition);

        #endregion

        #region Eq

        List<Core.EnumEntry<Core.EquipmentStatus, int>> GetEqStatusList();

        #endregion
    }
}
