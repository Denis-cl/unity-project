using UnityEngine;

/// <summary>
/// Логгер релиза: обычные логи и предупреждения — только в редакторе,
/// в билде вырезаны компилятором. Ошибки — всегда.
/// </summary>
public static class DebugLogger
{
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void Log(string message) => Debug.Log(message);          // ← Debug., не DebugLogger.

    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    public static void LogWarning(string message) => Debug.LogWarning(message);

    public static void LogError(string message) => Debug.LogError(message);
}