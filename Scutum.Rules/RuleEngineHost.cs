using System.Reflection;
using System.Text.Json;
using RulesEngine.Models;

namespace Scutum.Rules;

/// <summary>
/// 基于 Microsoft RulesEngine 的规则引擎实现。从嵌入式 JSON 或传入的规则定义加载工作流并执行。
/// </summary>
public class RuleEngineHost : IRuleEngine
{
    private readonly RulesEngine.RulesEngine _engine;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public RuleEngineHost(IEnumerable<Workflow>? workflows = null)
    {
        var list = workflows?.ToList() ?? LoadEmbeddedWorkflows();
        _engine = new RulesEngine.RulesEngine(list.ToArray());
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RuleResult>> ExecuteAsync(string workflowName, object input, CancellationToken cancellationToken = default)
    {
        var ruleParams = new[] { new RuleParameter("input1", input) };
        var results = await _engine.ExecuteAllRulesAsync(workflowName, ruleParams);
        return results.Select(r => new RuleResult
        {
            RuleName = r.Rule.RuleName,
            IsSuccess = r.IsSuccess,
            ExceptionMessage = r.ExceptionMessage
        }).ToList();
    }

    private static List<Workflow> LoadEmbeddedWorkflows()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var names = assembly.GetManifestResourceNames();
        var list = new List<Workflow>();
        foreach (var name in names.Where(n => n.EndsWith(".json", StringComparison.OrdinalIgnoreCase)))
        {
            using var stream = assembly.GetManifestResourceStream(name);
            if (stream == null) continue;
            var workflows = JsonSerializer.Deserialize<List<Workflow>>(stream, JsonOptions);
            if (workflows != null)
                list.AddRange(workflows);
        }
        return list;
    }
}
