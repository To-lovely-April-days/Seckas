using System.Diagnostics;

namespace BioFoundry.Next.Desktop.Mvvm;

/// <summary>
/// 临时的日志出口。
/// </summary>
/// <remarks>
/// 真正的日志体系要等 Core 层的 IRunJournal 建起来（追溯域）。
/// 在那之前所有异常必须至少走到这里——目的是<b>禁止再出现静默吞异常</b>。
/// 老代码全仓 136 处空 catch，其中最集中的是驱动层，硬件通讯失败被静默丢弃。
/// </remarks>
public static class AppLog
{
    public static event EventHandler<AppLogEntry>? Logged;

    public static void Info(string message) => Write(AppLogLevel.Info, message, null);

    public static void Warn(string message, Exception? ex = null) => Write(AppLogLevel.Warn, message, ex);

    public static void Error(string message, Exception? ex = null) => Write(AppLogLevel.Error, message, ex);

    private static void Write(AppLogLevel level, string message, Exception? ex)
    {
        var entry = new AppLogEntry(DateTimeOffset.Now, level, message, ex);
        Debug.WriteLine($"[{entry.Level}] {entry.Message}{(ex is null ? "" : Environment.NewLine + ex)}");
        Logged?.Invoke(null, entry);
    }
}

public enum AppLogLevel
{
    Info,
    Warn,
    Error
}

public sealed record AppLogEntry(DateTimeOffset Timestamp, AppLogLevel Level, string Message, Exception? Exception);
