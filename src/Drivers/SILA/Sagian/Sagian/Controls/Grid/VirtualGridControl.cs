
// Type: Sagian.Controls.Grid.VirtualGridControl




using System.ComponentModel;

namespace Sagian.Controls.Grid
{
  public class VirtualGridControl : GridBase
  {
    private IContainer components = (IContainer) null;

    public VirtualGridControl()
      : base((GridCore) new VirtualGridCore())
    {
      this.InitializeComponent();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = (IContainer) new Container();

    public VirtualGridCore VirtualCore => (VirtualGridCore) this.Core;

    public event VirtualGridTextEventHandler GetText;

    public event VirtualGridTextEventHandler SetText;

    public event VirtualGridValueEventHandler GetValue;

    public event VirtualGridValueEventHandler SetValue;

    protected virtual void OnGetText(VirtualGridTextEventArgs e)
    {
      if (this.GetText == null)
        return;
      this.GetText((object) this, e);
    }

    protected virtual void OnSetText(VirtualGridTextEventArgs e)
    {
      if (this.SetText == null)
        return;
      this.SetText((object) this, e);
    }

    protected virtual void OnGetValue(VirtualGridValueEventArgs e)
    {
      if (this.GetValue == null)
        return;
      this.GetValue((object) this, e);
    }

    protected virtual void OnSetValue(VirtualGridValueEventArgs e)
    {
      if (this.SetValue == null)
        return;
      this.SetValue((object) this, e);
    }

    protected override void Initialize()
    {
      base.Initialize();
      this.VirtualCore.GetText += new VirtualGridTextEventHandler(this.HandleGetText);
      this.VirtualCore.SetText += new VirtualGridTextEventHandler(this.HandleSetText);
      this.VirtualCore.GetValue += new VirtualGridValueEventHandler(this.HandleGetValue);
      this.VirtualCore.SetValue += new VirtualGridValueEventHandler(this.HandleSetValue);
    }

    private void HandleGetText(object sender, VirtualGridTextEventArgs args) => this.OnGetText(args);

    private void HandleSetText(object sender, VirtualGridTextEventArgs args) => this.OnSetText(args);

    private void HandleGetValue(object sender, VirtualGridValueEventArgs args) => this.OnGetValue(args);

    private void HandleSetValue(object sender, VirtualGridValueEventArgs args) => this.OnSetValue(args);
  }
}
