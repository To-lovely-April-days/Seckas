
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Sagian.IS.Modules.ServoShuttle.Controls
{
  public class ActionConfig : UserControl, IComponentConnector
  {
    private bool _contentLoaded;

    public ActionConfig()
    {
      if (Application.Current != null && Application.Current.TryFindResource((object) "PositionTemplate") == null)
        Application.Current.Resources.MergedDictionaries.Add((ResourceDictionary) Application.LoadComponent(new Uri("Resources\\Templates.xaml", UriKind.Relative)));
      this.InitializeComponent();
    }

    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
      if (this._contentLoaded)
        return;
      this._contentLoaded = true;
      Application.LoadComponent((object) this, new Uri("/ServoShuttle;component/controls/actionconfig.xaml", UriKind.Relative));
    }

    [DebuggerNonUserCode]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target) => this._contentLoaded = true;
  }
}
