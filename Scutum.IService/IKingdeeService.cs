using Scutum.Core;
using Scutum.Data.Dtos;
using System;
using System.Collections.Generic;

namespace Scutum.IService
{
    /// <summary>
    /// 金蝶对接接口
    /// </summary>
    public interface IKingdeeService
    {
        void GetKingdeeMaterialList();

        void GetKingdeeProductList();

        void GetKingdeeMoldList();

        QueryResult<MfgOrderDto> GetKingdeeMoList(DateTime beginDateTime, DateTime endDateTime, QueryPager pager);

        void CreateKingdeeMoList(List<MfgOrderDto> entities);
    }
}
