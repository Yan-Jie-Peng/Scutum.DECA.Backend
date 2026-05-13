namespace Scutum.Rules;

/// <summary>
/// 规则引擎执行接口。按工作流名称执行规则，传入输入对象，返回命中的规则结果。
/// </summary>
public interface IRuleEngine
{
    /// <summary>
    /// 执行指定工作流下的所有规则。
    /// </summary>
    /// <param name="workflowName">工作流名称，与规则 JSON 中的 WorkflowName 一致。</param>
    /// <param name="input">规则输入对象，可为匿名对象或字典，规则表达式中以 input1 引用。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    /// <returns>每条规则的执行结果（是否通过、规则名等），调用方可据此执行动作。</returns>
    Task<IReadOnlyList<RuleResult>> ExecuteAsync(string workflowName, object input, CancellationToken cancellationToken = default);
}

/// <summary>
/// 单条规则执行结果。
/// </summary>
public class RuleResult
{
    public string RuleName { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? ExceptionMessage { get; set; }
}
