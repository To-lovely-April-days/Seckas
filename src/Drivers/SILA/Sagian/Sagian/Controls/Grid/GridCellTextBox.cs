
// Type: Sagian.Controls.Grid.GridCellTextBox




using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  [ToolboxItem(false)]
  public class GridCellTextBox : RichTextBox
  {
    private bool _AllowEnter = false;
    private bool _SeamlessArrowKeyIntegration = true;

    public GridCellTextBox()
    {
      this.CausesValidation = false;
      this.BorderStyle = BorderStyle.None;
      this.AcceptsTab = false;
      this.SetStyle(ControlStyles.Selectable, false);
    }

    [DefaultValue(false)]
    public bool AllowEnter
    {
      get => this._AllowEnter;
      set => this._AllowEnter = value;
    }

    [DefaultValue(true)]
    public bool SeamlessArrowKeyIntegration
    {
      get => this._SeamlessArrowKeyIntegration;
      set => this._SeamlessArrowKeyIntegration = value;
    }

    protected override CreateParams CreateParams
    {
      get
      {
        int num1 = 256;
        int num2 = 2;
        CreateParams createParams = base.CreateParams;
        createParams.ExStyle &= ~(num1 | num2);
        return createParams;
      }
    }

    protected override bool IsInputKey(Keys keyData)
    {
      bool flag1 = (Control.ModifierKeys & Keys.Control) == Keys.Control;
      bool flag2 = (Control.ModifierKeys & Keys.Alt) == Keys.Alt;
      int modifierKeys = (int) Control.ModifierKeys;
      switch (keyData & Keys.KeyCode)
      {
        case Keys.Return:
          if (this.AllowEnter)
            return base.IsInputKey(keyData);
          if (!flag1 && !flag2)
            return true;
          break;
        case Keys.Escape:
        case Keys.F2:
          return true;
      }
      return base.IsInputKey(keyData);
    }

    protected override bool ProcessKeyMessage(ref Message m)
    {
      bool flag1 = (Control.ModifierKeys & Keys.Control) == Keys.Control;
      bool flag2 = (Control.ModifierKeys & Keys.Alt) == Keys.Alt;
      bool flag3 = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
      Keys keys = (Keys) ((int) m.WParam & (int) ushort.MaxValue);
      if (m.Msg == 258)
        return keys == Keys.Return || keys == Keys.Escape || this.ProcessKeyEventArgs(ref m);
      bool flag4 = false;
      bool flag5 = false;
      switch (keys)
      {
        case Keys.Tab:
          if (!this.AcceptsTab)
          {
            flag4 = true;
            break;
          }
          break;
        case Keys.Return:
          if (!this.AllowEnter && !flag1)
          {
            flag4 = true;
            break;
          }
          break;
        case Keys.Escape:
          flag4 = true;
          break;
        case Keys.End:
        case Keys.Home:
        case Keys.Insert:
        case Keys.Delete:
          flag5 = true;
          break;
        case Keys.Left:
          if (this.SeamlessArrowKeyIntegration && this.SelectionStart <= 0 && !flag3)
          {
            flag4 = true;
            break;
          }
          flag5 = true;
          break;
        case Keys.Up:
          if (this.SeamlessArrowKeyIntegration && this.GetLineFromCharIndex(this.SelectionStart) <= 0 && !flag3)
          {
            flag4 = true;
            break;
          }
          flag5 = true;
          break;
        case Keys.Right:
          if (this.SeamlessArrowKeyIntegration && this.SelectionStart + this.SelectionLength >= this.Text.Length && !flag3)
          {
            flag4 = true;
            break;
          }
          flag5 = true;
          break;
        case Keys.Down:
          if (this.SeamlessArrowKeyIntegration && this.GetLineFromCharIndex(this.SelectionStart) >= this.GetLineFromCharIndex(this.Text.Length) && !flag3)
          {
            flag4 = !flag2;
            break;
          }
          flag5 = true;
          break;
        case Keys.C:
          if (flag1 && !flag2 && !flag3)
          {
            flag4 = false;
            break;
          }
          break;
        case Keys.V:
          if (flag1 && !flag2 && !flag3)
          {
            flag4 = false;
            break;
          }
          break;
        case Keys.X:
          if (flag1 && !flag2 && !flag3)
          {
            flag4 = false;
            break;
          }
          break;
        case Keys.F2:
          flag4 = true;
          break;
        case Keys.F4:
          if (flag1 || flag2)
            return base.ProcessKeyMessage(ref m);
          break;
        default:
          flag4 = flag1 || flag2;
          break;
      }
      if (flag4)
      {
        this.ProcessKeyPreview(ref m);
        return true;
      }
      return !flag5 && base.ProcessKeyMessage(ref m);
    }

    protected override void OnKeyPress(KeyPressEventArgs e)
    {
      if (e.KeyChar == '\t' && !this.AcceptsTab)
        e.Handled = true;
      base.OnKeyPress(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
      if (e.KeyCode == Keys.V && e.Control && !e.Alt || e.KeyCode == Keys.Insert && e.Shift && !e.Alt)
      {
        IDataObject dataObject = Clipboard.GetDataObject();
        if (dataObject != null && dataObject.GetDataPresent(DataFormats.Text))
          this.Paste(DataFormats.GetFormat(DataFormats.Text));
        e.Handled = true;
      }
      base.OnKeyDown(e);
    }

    protected override bool ProcessDialogKey(Keys keyData) => (keyData != Keys.Tab || this.AcceptsTab) && base.ProcessDialogKey(keyData);

    public void SimulateMouseClick(Point p)
    {
      int lParam = NativeMethods.MAKELPARAM(p.X, p.Y);
      int wParam = 1;
      NativeMethods.PostMessage(this.Handle, 513, wParam, lParam);
      NativeMethods.PostMessage(this.Handle, 514, wParam, lParam);
    }
  }
}
