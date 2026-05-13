using System;
using System.Collections.Concurrent;

namespace Scutum.Api.Extensions
{
    public class ReportDesignerDiagnostics
    {
        private static readonly ConcurrentQueue<string> _lastErrors = new ConcurrentQueue<string>();
        private static string? _lastError;
        private static string? _lastInfo;

        public static string? GetLastError()
        {
            // 返回最新一条，避免被队列最早记录“遮住”关键错误
            return _lastError ?? _lastInfo;
        }

        public static void RememberError(Exception ex, string? hint = null)
        {
            var msg = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] hint='{hint ?? ""}'\n{ex}";
            _lastError = msg;
            _lastErrors.Enqueue(msg);
            while (_lastErrors.Count > 20 && _lastErrors.TryDequeue(out _)) { }
        }

        // 记录诊断信息但不覆盖 LastError（避免被“状态码记录”盖掉真正的 payload）
        public static void RememberInfo(string message, string? hint = null)
        {
            var msg = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] hint='{hint ?? ""}'\n{message}";
            _lastInfo = msg;
            _lastErrors.Enqueue(msg);
            while (_lastErrors.Count > 20 && _lastErrors.TryDequeue(out _)) { }
        }
    }
}
