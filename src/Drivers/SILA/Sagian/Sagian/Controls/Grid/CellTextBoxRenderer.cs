
// Type: Sagian.Controls.Grid.CellTextBoxRenderer




using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellTextBoxRenderer : CellControlRenderer
  {
    private int _MaxTextLength = 0;

    public static CellTextBoxRenderer Default => new CellTextBoxRenderer();

    public CellTextBoxRenderer()
    {
    }

    public CellTextBoxRenderer(int maxTextLength) => this.MaxTextLength = maxTextLength;

    public GridCellTextBox TextBox => this.Control as GridCellTextBox;

    public override bool CanDelete(Cell cell) => !cell.ReadOnly;

    public override bool CanPaste(Cell cell) => !cell.ReadOnly;

    private string ClampText(string text)
    {
      if (this.MaxTextLength > 0 && text.Length > this.MaxTextLength)
        text = text.Substring(0, this.MaxTextLength);
      return text;
    }

    public override void PasteText(Cell cell, string text)
    {
      text = text.Replace('\t', ' ');
      if (this.EditingCell == cell)
      {
        string str = this.TextBox.Text;
        int selectionStart = this.TextBox.SelectionStart;
        int selectionLength = this.TextBox.SelectionLength;
        if (selectionStart >= 0 && selectionLength > 0)
          str = str.Remove(selectionStart, selectionLength);
        this.TextBox.Text = this.ClampText(str.Insert(Math.Max(0, selectionStart), text));
        if (selectionStart >= this.TextBox.Text.Length)
          return;
        this.TextBox.SelectionStart = selectionStart;
        this.TextBox.SelectionLength = 0;
      }
      else
        cell.Text = this.ClampText(text);
    }

    public int MaxTextLength
    {
      get => this._MaxTextLength;
      set
      {
        if (this._MaxTextLength == value)
          return;
        this._MaxTextLength = value;
        this.ContentsChanged();
      }
    }

    public override void RenderCellText(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      if (!(this.EditingCell != cell))
        return;
      base.RenderCellText(view, cell, graphics, destination, hasFocus);
    }

    public override bool AllowInPlaceEdit(Cell cell) => true;

    protected override Control CreateControl() => (Control) new GridCellTextBox();

    protected override bool PopulateCellTextFromControl(Cell cell, Control control) => base.PopulateCellTextFromControl(cell, control);

    protected override void UpdateControlProperties(Control ctrl, Cell cell)
    {
      base.UpdateControlProperties(ctrl, cell);
      GridCellTextBox gridCellTextBox = (GridCellTextBox) ctrl;
      gridCellTextBox.ReadOnly = cell.ReadOnly;
      gridCellTextBox.WordWrap = cell.WrapText;
      gridCellTextBox.Multiline = cell.WrapText;
      gridCellTextBox.MaxLength = this.MaxTextLength;
      gridCellTextBox.AllowEnter = cell.AllowEnter;
      gridCellTextBox.ForeColor = cell.TextColor;
      if (cell.Background.Color1 != Color.Transparent)
        gridCellTextBox.BackColor = cell.Background.Color1;
      else
        gridCellTextBox.BackColor = SystemColors.Window;
      gridCellTextBox.SeamlessArrowKeyIntegration = this.Owner.InputHandler.SeamlessArrowKeyIntegration;
      if (cell.AllowEnter)
        gridCellTextBox.ScrollBars = RichTextBoxScrollBars.Both;
      else
        gridCellTextBox.ScrollBars = RichTextBoxScrollBars.None;
      if (!cell.ReadOnly)
      {
        gridCellTextBox.SelectionStart = gridCellTextBox.Text.Length;
        gridCellTextBox.SelectionLength = 0;
      }
      else
      {
        gridCellTextBox.SelectionStart = 0;
        gridCellTextBox.SelectionLength = 0;
      }
    }

    public override void OnBeginInPlaceEdit(Cell cell, string initialText, IEditInPlaceInfo info)
    {
      base.OnBeginInPlaceEdit(cell, initialText, info);
      if (info.Reason != EditCellFlags.SingleClick && info.Reason != EditCellFlags.DoubleClick)
        return;
      switch (this.Owner.InputHandler.CellClickEditBehavior)
      {
        case CellClickEditBehavior.ClickThrough:
          this.TextBox.SimulateMouseClick(info.MouseDownAt);
          break;
        case CellClickEditBehavior.SelectAll:
          this.TextBox.SelectAll();
          break;
      }
    }

    public override void OnCellKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      switch (keyCode)
      {
        case Keys.Back:
        case Keys.Delete:
          if (this.CanDelete(cell))
          {
            cell.Text = "";
            break;
          }
          break;
      }
      base.OnCellKeyDown(cell, keyCode, modifierKeys);
    }

    public override void RenderCell(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      this.DoDefaultRendering(view, cell, graphics, destination, hasFocus);
    }

    protected override void HookEvents(Control control)
    {
      base.HookEvents(control);
      control.KeyDown += new KeyEventHandler(this.control_KeyDown);
      control.KeyPress += new KeyPressEventHandler(this.control_KeyPress);
    }

    protected override void UnhookEvents(Control control)
    {
      base.UnhookEvents(control);
      control.KeyDown -= new KeyEventHandler(this.control_KeyDown);
      control.KeyPress -= new KeyPressEventHandler(this.control_KeyPress);
    }

    private void control_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode == Keys.Return && (e.Modifiers & Keys.Control) == Keys.None && !this.TextBox.AllowEnter)
      {
        this.Owner.EndInPlaceEdit(true);
      }
      else
      {
        if (e.KeyCode != Keys.Escape)
          return;
        this.Owner.EndInPlaceEdit(false);
      }
    }

    private void control_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar != '\t' || this.TextBox.AcceptsTab)
        return;
      this.Owner.EndInPlaceEdit(true);
    }
  }
}
