
// Type: Sagian.Controls.ValidatingTextBox




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ValidatingTextBox : TextBox
  {
    private IContainer components = (IContainer) null;
    private NumberStyles _InputType = NumberStyles.Any;
    private Decimal _MinValue = 0M;
    private Decimal _MaxValue = 100M;
    private bool _UseMinAndMaxValue = false;
    private Color _NormalBackColor = SystemColors.Window;
    private Color _ErrorBackColor = Color.LightCoral;
    private int UpdateCount = 0;
    private string _LastGoodText = string.Empty;
    private int _LastSelectionLength = 0;
    private int _LastSelectionStart = 0;

    public ValidatingTextBox()
    {
      this.InitializeComponent();
      this.CaptureSelectionState();
      this.UpdateState();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = (IContainer) new Container();

    public NumberStyles InputType
    {
      get => this._InputType;
      set
      {
        this._InputType = value;
        this.UpdateState();
      }
    }

    [DefaultValue(0)]
    public Decimal MinValue
    {
      get => this._MinValue;
      set
      {
        this._MinValue = value;
        this.UpdateState();
      }
    }

    [DefaultValue(100)]
    public Decimal MaxValue
    {
      get => this._MaxValue;
      set
      {
        this._MaxValue = value;
        this.UpdateState();
      }
    }

    [DefaultValue(false)]
    public bool UseMinAndMaxValue
    {
      get => this._UseMinAndMaxValue;
      set
      {
        this._UseMinAndMaxValue = value;
        this.UpdateState();
      }
    }

    public override Color BackColor
    {
      get => base.BackColor;
      set
      {
        base.BackColor = value;
        this._NormalBackColor = value;
        this.UpdateState();
      }
    }

    public Color ErrorBackColor
    {
      get => this._ErrorBackColor;
      set
      {
        this._ErrorBackColor = value;
        this.UpdateState();
      }
    }

    public int GetIntegerValue(int defaultVal)
    {
      double result;
      return double.TryParse(this.Text, NumberStyles.Integer, (IFormatProvider) null, out result) ? (int) result : defaultVal;
    }

    public double GetDoubleValue(double defaultVal)
    {
      double result;
      return double.TryParse(this.Text, NumberStyles.Number, (IFormatProvider) null, out result) ? result : defaultVal;
    }

    public Decimal GetDecimalValue(Decimal defaultVal)
    {
      if (!double.TryParse(this.Text, NumberStyles.Any, (IFormatProvider) null, out double _))
        return defaultVal;
      try
      {
        return Decimal.Parse(this.Text);
      }
      catch (FormatException ex)
      {
        return defaultVal;
      }
      catch (OverflowException ex)
      {
        return defaultVal;
      }
    }

    public bool IsOfType(NumberStyles style)
    {
      double result;
      return style == NumberStyles.Any || double.TryParse(this.Text, style, (IFormatProvider) null, out result) && !double.IsNaN(result) && !double.IsInfinity(result);
    }

    public bool IsOfExpectedNumericType() => this.IsOfType(this.InputType);

    public bool Updating => this.UpdateCount > 0;

    public void BeginUpdate() => ++this.UpdateCount;

    public void EndUpdate() => --this.UpdateCount;

    public event TextValidateEventHandler ValidateText;

    protected virtual void OnValidateText(TextValidateEventArgs e)
    {
      if (this.ValidateText == null)
        return;
      this.ValidateText((object) this, e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
      this.UpdateState();
      base.OnTextChanged(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
      base.OnKeyDown(e);
      this.CaptureSelectionState();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      base.OnMouseDown(e);
      this.CaptureSelectionState();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      base.OnMouseUp(e);
      this.CaptureSelectionState();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
      base.OnEnabledChanged(e);
      this.UpdateState();
    }

    private bool IsValid() => this.Text.Trim() == string.Empty || this.IsAllowedInput();

    private bool IsAllowedInput()
    {
      string str = this.Text.Trim();
      return (!this.UseMinAndMaxValue || !(this.GetDecimalValue(this.MinValue) < this.MinValue)) && (!this.UseMinAndMaxValue || !(this.GetDecimalValue(this.MaxValue) > this.MaxValue)) && (this.IsOfType(this.InputType) || str == NumberFormatInfo.CurrentInfo.PositiveSign && (this.InputType & NumberStyles.AllowLeadingSign) != NumberStyles.None && (this.MaxValue > 0M || !this.UseMinAndMaxValue) || str == NumberFormatInfo.CurrentInfo.NegativeSign && (this.InputType & NumberStyles.AllowLeadingSign) != NumberStyles.None && (this.MinValue < 0M || !this.UseMinAndMaxValue) || str == NumberFormatInfo.CurrentInfo.NegativeSign + NumberFormatInfo.CurrentInfo.NumberDecimalSeparator && (this.InputType & NumberStyles.AllowLeadingSign) != NumberStyles.None && (this.InputType & NumberStyles.AllowDecimalPoint) != NumberStyles.None && (this.MinValue < 0M || !this.UseMinAndMaxValue) || str == NumberFormatInfo.CurrentInfo.PositiveSign + NumberFormatInfo.CurrentInfo.NumberDecimalSeparator && (this.InputType & NumberStyles.AllowLeadingSign) != NumberStyles.None && (this.InputType & NumberStyles.AllowDecimalPoint) != NumberStyles.None && (this.MaxValue > 0M || !this.UseMinAndMaxValue) || str == NumberFormatInfo.CurrentInfo.NumberDecimalSeparator && (this.InputType & NumberStyles.AllowDecimalPoint) != NumberStyles.None);
    }

    private void Revert()
    {
      this.Text = this._LastGoodText;
      if (this._LastSelectionStart >= 0)
        this.SelectionStart = this._LastSelectionStart;
      if (this._LastSelectionLength < 0)
        return;
      this.SelectionLength = this._LastSelectionLength;
    }

    private void CaptureSelectionState()
    {
      if (!this.IsHandleCreated)
        return;
      this._LastSelectionLength = this.SelectionLength;
      this._LastSelectionStart = this.SelectionStart;
    }

    public void UpdateState()
    {
      if (!this.Updating)
      {
        this.BeginUpdate();
        try
        {
          if (!this.IsValid())
          {
            this.Revert();
            return;
          }
          TextValidateEventArgs e = new TextValidateEventArgs(this.Text);
          this.OnValidateText(e);
          if (!e.AcceptChange)
          {
            this.Revert();
            return;
          }
          this.Text = e.Text;
        }
        finally
        {
          this.EndUpdate();
        }
        this._LastGoodText = this.Text;
        this.CaptureSelectionState();
      }
      if (!this.Enabled)
        base.BackColor = SystemColors.Control;
      else if (!this.IsAllowedInput())
        base.BackColor = this.ErrorBackColor;
      else
        base.BackColor = this._NormalBackColor;
    }

    protected override void CreateHandle()
    {
      if (!this.DesignMode)
        ControlBase.CheckParent((Control) this, this.DesignMode);
      base.CreateHandle();
    }
  }
}
