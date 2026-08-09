using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>右栏变量表里的一行。</summary>
/// <remarks>
/// 原型的 <c>.vrow</c>：三行——变量名 + 「批次可覆盖 / 配方固定」标签、
/// 类型单位默认值、说明。
///
/// <b>标签必须一眼分得出</b>。这一栏是整个产品的支点：
/// 客户的工程师看的就是"哪些我能改"。绿色实心 = 能改，灰描边 = 不能。
/// </remarks>
public sealed class RecipeVariableViewModel : ObservableObject
{
    private readonly RecipeVariable _model;
    private bool _isSelected;

    public RecipeVariableViewModel(RecipeVariable model)
    {
        _model = model;
        _model.Changed += OnModelChanged;
    }

    public RecipeVariable Model => _model;

    public string Key => _model.Key;

    public string DisplayName => string.IsNullOrWhiteSpace(_model.DisplayName) ? _model.Key : _model.DisplayName;

    /// <summary>「数值 · °C · 默认 80」这一行。</summary>
    public string Summary
    {
        get
        {
            var parts = new List<string> { _model.Kind.ToDisplayName() };

            if (!string.IsNullOrWhiteSpace(_model.Unit))
            {
                parts.Add(_model.Unit);
            }

            parts.Add(_model.IsRequired
                ? "由批次填写"
                : $"默认 {(string.IsNullOrWhiteSpace(_model.DefaultValue) ? "—" : _model.DefaultValue)}");

            if (_model.Kind.IsNumeric() && (_model.Minimum is not null || _model.Maximum is not null))
            {
                parts.Add(Range);
            }

            return string.Join(" · ", parts);
        }
    }

    /// <summary>允许的范围。空表示没设。</summary>
    public string Range => (_model.Minimum, _model.Maximum) switch
    {
        ({ } min, { } max) => $"{Number(min)} ~ {Number(max)}",
        ({ } min, null) => $"≥ {Number(min)}",
        (null, { } max) => $"≤ {Number(max)}",
        _ => string.Empty
    };

    public string? Note => string.IsNullOrWhiteSpace(_model.Note) ? null : _model.Note;

    public bool HasNote => Note is not null;

    public bool IsBatchEditable => _model.IsBatchEditable;

    /// <summary>标签文字。这是整栏最该被看见的一句。</summary>
    public string ScopeText => _model.IsBatchEditable ? "批次可覆盖" : "配方固定";

    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    /// <summary>解除订阅。模型比视图模型活得久，重建前必须断开。</summary>
    public void Detach() => _model.Changed -= OnModelChanged;

    private void OnModelChanged(object? sender, ModelChangedEventArgs e)
    {
        RaisePropertyChanged(nameof(Key));
        RaisePropertyChanged(nameof(DisplayName));
        RaisePropertyChanged(nameof(Summary));
        RaisePropertyChanged(nameof(Range));
        RaisePropertyChanged(nameof(Note));
        RaisePropertyChanged(nameof(HasNote));
        RaisePropertyChanged(nameof(IsBatchEditable));
        RaisePropertyChanged(nameof(ScopeText));
    }

    private static string Number(double value)
        => value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
}
