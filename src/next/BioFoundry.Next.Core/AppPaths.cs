namespace BioFoundry.Next.Core;

/// <summary>
/// 应用目录解析。
/// </summary>
/// <remarks>
/// 老代码把根目录写死成 <c>GlobalValue.FileRootPath = @"C:\BioHandler"</c>
/// (BioFoundry.Base/Globals/GlobalValue.cs:13)，这是跨平台的第一个障碍。
/// 这里按平台约定解析，并允许用环境变量 <c>BIOFOUNDRY_ROOT</c> 覆盖，便于测试与多工作站共存。
/// </remarks>
public static class AppPaths
{
    public const string RootOverrideVariable = "BIOFOUNDRY_ROOT";

    /// <summary>数据根目录。Windows 下沿用 <c>C:\BioHandler</c> 以兼容现有安装。</summary>
    public static string Root { get; } = ResolveRoot();

    /// <summary>实验方法（.pro）默认存放目录。</summary>
    public static string Programs => Path.Combine(Root, "Programs");

    /// <summary>应用自身的配置与缓存。</summary>
    public static string AppData => Path.Combine(Root, "BioFoundryApp");

    /// <summary>方法文件扩展名，与老版本保持一致。</summary>
    public const string ProgramExtension = ".pro";

    private static string ResolveRoot()
    {
        var overridden = Environment.GetEnvironmentVariable(RootOverrideVariable);
        if (!string.IsNullOrWhiteSpace(overridden))
        {
            return Path.GetFullPath(overridden);
        }

        if (OperatingSystem.IsWindows())
        {
            // 兼容既有安装布局。
            return @"C:\BioHandler";
        }

        // Linux/macOS 走 XDG 风格的用户数据目录，不需要管理员权限。
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return Path.Combine(home, ".biofoundry");
    }

    /// <summary>确保目录存在。返回目录本身，便于链式调用。</summary>
    public static string EnsureDirectory(string path)
    {
        Directory.CreateDirectory(path);
        return path;
    }
}
