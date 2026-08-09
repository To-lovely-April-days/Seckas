namespace BioFoundry.Next.Core.Workcell;

/// <summary>仪器目录——仪器库里能拖出来的型号从这里来。</summary>
/// <remarks>
/// 真实来源是驱动程序集。驱动层还原之前用声明式目录顶上，
/// 到时候换一个实现即可，界面层不用动。
/// </remarks>
public interface IInstrumentCatalog
{
    Task<IReadOnlyList<InstrumentDefinition>> GetAllAsync(CancellationToken ct = default);
}
