
// Type: Sagian.Controls.NumericUpDownEx




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class NumericUpDownEx : NumericUpDown
  {
    private Container components = (Container) null;

    public NumericUpDownEx() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    protected override void OnPaint(PaintEventArgs pe) => base.OnPaint(pe);

    protected override void OnTextBoxTextChanged(object source, EventArgs e)
    {
      base.OnTextBoxTextChanged(source, e);
      this.UserEdit = true;
    }

    protected override void OnValueChanged(EventArgs e)
    {
      base.OnValueChanged(e);
      this.UserEdit = false;
    }

    protected override void OnValidated(EventArgs e)
    {
      this.Value = this.Value;
      base.OnValidated(e);
    }
  }
}
