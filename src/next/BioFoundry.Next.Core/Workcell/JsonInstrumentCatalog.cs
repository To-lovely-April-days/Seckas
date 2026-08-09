using System.Text.Json;
using System.Text.Json.Serialization;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 从 <c>AppData/instruments.json</c> 读取仪器目录。
/// </summary>
/// <remarks>
/// 文件不存在时把内置目录写出去一份，这样团队可以直接编辑那个文件加型号、
/// 改占地尺寸，不用改代码重编译。这是驱动层还原之前的过渡方案。
///
/// 文件解析失败时回退到内置目录并记一条日志——绝不能因为一个 json 写错了就打不开软件。
/// </remarks>
public sealed class JsonInstrumentCatalog : IInstrumentCatalog
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly IInstrumentCatalog _fallback;
    private readonly Action<string, Exception?>? _onWarning;

    public JsonInstrumentCatalog(
        string? filePath = null,
        IInstrumentCatalog? fallback = null,
        Action<string, Exception?>? onWarning = null)
    {
        _filePath = filePath ?? Path.Combine(AppPaths.AppData, "instruments.json");
        _fallback = fallback ?? new BuiltInInstrumentCatalog();
        _onWarning = onWarning;
    }

    public async Task<IReadOnlyList<InstrumentDefinition>> GetAllAsync(CancellationToken ct = default)
    {
        if (!File.Exists(_filePath))
        {
            var builtIn = await _fallback.GetAllAsync(ct).ConfigureAwait(false);
            await TryWriteAsync(builtIn, ct).ConfigureAwait(false);
            return builtIn;
        }

        try
        {
            var json = await File.ReadAllTextAsync(_filePath, ct).ConfigureAwait(false);
            var parsed = JsonSerializer.Deserialize<List<InstrumentDefinition>>(json, Options);

            if (parsed is { Count: > 0 })
            {
                return parsed;
            }

            _onWarning?.Invoke($"仪器目录为空，回退到内置目录: {_filePath}", null);
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            _onWarning?.Invoke($"仪器目录读取失败，回退到内置目录: {_filePath}", ex);
        }

        return await _fallback.GetAllAsync(ct).ConfigureAwait(false);
    }

    private async Task TryWriteAsync(IReadOnlyList<InstrumentDefinition> definitions, CancellationToken ct)
    {
        try
        {
            AppPaths.EnsureDirectory(Path.GetDirectoryName(_filePath)!);
            var json = JsonSerializer.Serialize(definitions, Options);

            var temp = _filePath + ".tmp";
            await File.WriteAllTextAsync(temp, json, ct).ConfigureAwait(false);
            File.Move(temp, _filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // 写不出去不影响使用，内置目录照样能跑。
            _onWarning?.Invoke($"仪器目录写入失败: {_filePath}", ex);
        }
    }
}
