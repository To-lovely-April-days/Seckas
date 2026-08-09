namespace BioFoundry.Next.Core.Programs;

/// <summary>方法文件的读写。</summary>
public interface IProgramStore
{
    /// <summary>读取一个方法文件。</summary>
    /// <exception cref="ProgramFormatException">文件不是本程序的方法文件，或格式版本不支持。</exception>
    Task<WorkcellProgram> LoadAsync(string path, CancellationToken ct = default);

    /// <summary>写入一个方法文件。成功后方法会被标记为已保存。</summary>
    Task SaveAsync(WorkcellProgram program, string path, CancellationToken ct = default);
}

/// <summary>方法文件格式不对。</summary>
/// <remarks>
/// 单独一个异常类型是为了让界面能给出人话提示，而不是把 JsonException 原样抛给用户。
/// </remarks>
public sealed class ProgramFormatException : Exception
{
    public ProgramFormatException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
