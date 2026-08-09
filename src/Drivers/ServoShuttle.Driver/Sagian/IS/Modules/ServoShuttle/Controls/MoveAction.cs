

using Microsoft.Windows.Controls;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Sagian.IS.Modules.ServoShuttle.Controls
{
  public class MoveAction : UserControl, IComponentConnector
  {
    internal DataGrid positionTable;
    internal ShuttleView positionListView;
    private bool _contentLoaded;

    public MoveAction() => this.InitializeComponent();

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
      if (this._contentLoaded)
        return;
      this._contentLoaded = true;
      Application.LoadComponent((object) this, new Uri("/ServoShuttle;component/controls/moveaction.xaml", UriKind.Relative));
    }

    [DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler) => Delegate.CreateDelegate(delegateType, (object) this, handler);

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
      switch (connectionId)
      {
        case 1:
          this.positionTable = (DataGrid) target;
          break;
        case 2:
          this.positionListView = (ShuttleView) target;
          break;
        default:
          this._contentLoaded = true;
          break;
      }
    }
  }
}
