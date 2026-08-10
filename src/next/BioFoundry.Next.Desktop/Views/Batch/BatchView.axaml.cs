using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml;
using BioFoundry.Next.Desktop.ViewModels.Batch;

namespace BioFoundry.Next.Desktop.Views.Batch;

public partial class BatchView : UserControl
{
    public BatchView()
    {
        InitializeComponent();

        // <b>隧道，不是冒泡。</b>格子里是 TextBox / ComboBox，它们会把
        // PointerPressed 标成已处理——冒泡阶段这里根本收不到，
        // 于是"点一下格子选中这一行"永远不发生，而「复制选中行」
        // 就成了一个永远点不动的钮。
        //
        // 也不标 Handled：标了输入框就拿不到焦点，点进去打不了字。
        AddHandler(PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel);
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not BatchViewModel viewModel)
        {
            return;
        }

        if (Row(e.Source as ILogical) is { } row)
        {
            viewModel.SelectedRow = row;
        }
    }

    /// <summary>从点到的那个控件往上找，看它落在哪一行里。</summary>
    /// <remarks>
    /// 走逻辑树而不是视觉树：模板里那几层容器在视觉树上是有的，
    /// 但 DataContext 是顺着逻辑树传下来的，找行的 DataContext 走逻辑树最短。
    /// </remarks>
    private static BatchRowViewModel? Row(ILogical? from)
    {
        for (var node = from; node is not null; node = node.LogicalParent)
        {
            if (node is StyledElement { DataContext: BatchRowViewModel row })
            {
                return row;
            }
        }

        return null;
    }
}
