using System.Windows.Input;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>Start 页"最近方法"里的一张卡片。</summary>
public sealed class RecentProgramViewModel : ObservableObject
{
    private readonly IProgramLibrary _library;
    private bool _isPinned;
    private bool _isSelected;

    public RecentProgramViewModel(ProgramSummary summary, IProgramLibrary library, ICommand openCommand)
    {
        _library = library;
        Summary = summary;
        _isPinned = summary.IsPinned;
        _isSelected = summary.IsCurrent;

        OpenCommand = openCommand;
        TogglePinCommand = new AsyncRelayCommand(TogglePinAsync);
    }

    public ProgramSummary Summary { get; }

    /// <summary>点卡片就打开这个方法。命令由 StartViewModel 提供，路径已经绑好。</summary>
    public ICommand OpenCommand { get; }

    public string Name => Summary.Name;

    /// <summary>缩略图占位用的首字。空名字兜底成 "?"，不要让绑定抛越界。</summary>
    public string Initial => string.IsNullOrEmpty(Summary.Name) ? "?" : Summary.Name[..1].ToUpperInvariant();

    public string Path => Summary.Path;

    public string DisplaySize => Summary.DisplaySize;

    /// <summary>备注。方法文件里读不到就留空——不要为了界面好看而编造。</summary>
    public string? Note => Summary.Note;

    public bool HasNote => !string.IsNullOrWhiteSpace(Summary.Note);

    /// <summary>相对时间，例如"今天 09:12"。</summary>
    public string DisplayTime => FormatRelative(Summary.ModifiedAt);

    public bool IsPinned
    {
        get => _isPinned;
        private set => Set(ref _isPinned, value);
    }

    /// <summary>是否为当前打开的方法。</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    public AsyncRelayCommand TogglePinCommand { get; }

    private async Task TogglePinAsync()
    {
        var next = !IsPinned;
        await _library.SetPinnedAsync(Summary.Path, next).ConfigureAwait(true);
        IsPinned = next;
    }

    private static string FormatRelative(DateTimeOffset when)
    {
        var localDate = when.LocalDateTime;
        var today = DateTime.Today;

        if (localDate.Date == today)
        {
            return $"今天 {localDate:HH:mm}";
        }

        if (localDate.Date == today.AddDays(-1))
        {
            return $"昨天 {localDate:HH:mm}";
        }

        return localDate.Year == today.Year
            ? localDate.ToString("M月d日 HH:mm")
            : localDate.ToString("yyyy年M月d日");
    }
}
