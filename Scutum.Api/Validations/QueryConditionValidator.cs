using FluentValidation;
using Scutum.Core;

namespace Scutum.Api.Validations
{
    /// <summary>
    /// 查询条件 DTO 的 FluentValidation 示例验证器。
    /// 当分页条件存在时，校验页码与每页条数为正数。
    /// 更多请求体验证器可在此程序集或 Scutum.Data.Dtos 等程序集中实现
    /// 会被 AddValidatorsFromAssembly 自动扫描注册。
    /// </summary>
    public class QueryConditionValidator : AbstractValidator<QueryCondition>
    {
        public QueryConditionValidator()
        {
            When(x => x.PageCondition != null, () =>
            {
                RuleFor(x => x.PageCondition.PageSize)
                    .GreaterThan(0).WithMessage("每页条数必须大于 0");
                RuleFor(x => x.PageCondition.PageIndex)
                    .GreaterThan(0).WithMessage("页码必须大于 0");
            });
        }
    }
}
