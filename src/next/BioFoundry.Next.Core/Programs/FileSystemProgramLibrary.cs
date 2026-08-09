using System.Text.Json;

namespace BioFoundry.Next.Core.Programs;

/// <summary>
/// 扫描目录得到方法列表。置顶状态存在 <c>AppData/pinned.json</c>。
/// </summary>
/// <remarks>
/// 目录不存在时返回空列表而不是抛异常——首次安装、或者换台机器打开，都属于正常情况。
/// </remarks>
public sealed class FileSystemProgramLibrary : IProgramLibrary
{
    private readonly string _programsDirectory;
    private readonly string _pinnedFilePath;
    private readonly SemaphoreSlim _pinLock = new(1, 1);

    public FileSystemProgramLibrary(string? programsDirectory = null, string? appDataDirectory = null)
    {
        _programsDirectory = programsDirectory ?? AppPaths.Programs;
        _pinnedFilePath = Path.Combine(appDataDirectory ?? AppPaths.AppData, "pinned.json");
    }

    /// <summary>当前打开的方法路径。由外部（会话）设置，用于在列表里标出 IsCurrent。</summary>
    public string? CurrentProgramPath { get; set; }

    public async Task<IReadOnlyList<ProgramSummary>> GetRecentAsync(int limit = 12, CancellationToken ct = default)
    {
        if (!Directory.Exists(_programsDirectory))
        {
            return Array.Empty<ProgramSummary>();
        }

        var pinned = await LoadPinnedAsync(ct).ConfigureAwait(false);

        var summaries = new List<ProgramSummary>();
        foreach (var path in Directory.EnumerateFiles(
                     _programsDirectory, "*" + AppPaths.ProgramExtension, SearchOption.AllDirectories))
        {
            ct.ThrowIfCancellationRequested();

            FileInfo info;
            try
            {
                info = new FileInfo(path);
            }
            catch (IOException)
            {
                // 文件正在被写、或者权限不足。跳过这一个，不要让整个列表挂掉。
                continue;
            }
            catch (UnauthorizedAccessException)
            {
                continue;
            }

            var fullPath = info.FullName;
            summaries.Add(new ProgramSummary
            {
                Name = Path.GetFileNameWithoutExtension(fullPath),
                Path = fullPath,
                ModifiedAt = info.LastWriteTime,
                SizeInBytes = info.Length,
                IsPinned = pinned.Contains(fullPath, StringComparer.OrdinalIgnoreCase),
                IsCurrent = CurrentProgramPath is not null
                            && string.Equals(CurrentProgramPath, fullPath, StringComparison.OrdinalIgnoreCase)
            });
        }

        return summaries
            .OrderByDescending(s => s.IsCurrent)
            .ThenByDescending(s => s.IsPinned)
            .ThenByDescending(s => s.ModifiedAt)
            .Take(limit)
            .ToList();
    }

    public async Task SetPinnedAsync(string programPath, bool pinned, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(programPath);

        await _pinLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var set = await LoadPinnedAsync(ct).ConfigureAwait(false);
            var full = Path.GetFullPath(programPath);

            if (pinned)
            {
                set.Add(full);
            }
            else
            {
                set.RemoveWhere(p => string.Equals(p, full, StringComparison.OrdinalIgnoreCase));
            }

            AppPaths.EnsureDirectory(Path.GetDirectoryName(_pinnedFilePath)!);
            var json = JsonSerializer.Serialize(set.ToArray(), ProgramLibraryJson.Options);

            // 先写临时文件再替换，避免写到一半断电留下半个 json。
            var temp = _pinnedFilePath + ".tmp";
            await File.WriteAllTextAsync(temp, json, ct).ConfigureAwait(false);
            File.Move(temp, _pinnedFilePath, overwrite: true);
        }
        finally
        {
            _pinLock.Release();
        }
    }

    private async Task<HashSet<string>> LoadPinnedAsync(CancellationToken ct)
    {
        if (!File.Exists(_pinnedFilePath))
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        try
        {
            var json = await File.ReadAllTextAsync(_pinnedFilePath, ct).ConfigureAwait(false);
            var paths = JsonSerializer.Deserialize<string[]>(json, ProgramLibraryJson.Options);
            return new HashSet<string>(paths ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            // 文件坏了就当没有置顶，不要因此打不开软件。
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
        catch (IOException)
        {
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}

internal static class ProgramLibraryJson
{
    public static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
}
