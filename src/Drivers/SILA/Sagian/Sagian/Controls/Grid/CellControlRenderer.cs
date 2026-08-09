
// Type: Sagian.Controls.Grid.CellControlRenderer




using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public abstract class CellControlRenderer : CellRenderer
  {
    private Control _Control;
    private int _LeftControlMargin = 0;
    private int _RightControlMargin = 0;
    private int _TopControlMargin = 0;
    private int _BottomControlMargin = 0;
    private bool _SolidBackgroundWhenEditing = true;

    public Control Control => this._Control;

    public GridView ActiveView => this.Owner.ActiveView;

    public int LeftControlMargin
    {
      get => this._LeftControlMargin;
      set
      {
        if (this._LeftControlMargin == value)
          return;
        this._LeftControlMargin = value;
        this.SetControlLocationAndSize();
        this.ContentsChanged();
      }
    }

    public int RightControlMargin
    {
      get => this._RightControlMargin;
      set
      {
        if (this._RightControlMargin == value)
          return;
        this._RightControlMargin = value;
        this.SetControlLocationAndSize();
        this.ContentsChanged();
      }
    }

    public int TopControlMargin
    {
      get => this._TopControlMargin;
      set
      {
        if (this._TopControlMargin == value)
          return;
        this._TopControlMargin = value;
        this.SetControlLocationAndSize();
        this.ContentsChanged();
      }
    }

    public int BottomControlMargin
    {
      get => this._BottomControlMargin;
      set
      {
        if (this._BottomControlMargin == value)
          return;
        this._BottomControlMargin = value;
        this.SetControlLocationAndSize();
        this.ContentsChanged();
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected bool SolidBackgroundWhenEditing
    {
      get => this._SolidBackgroundWhenEditing;
      set
      {
        if (this._SolidBackgroundWhenEditing == value)
          return;
        this._SolidBackgroundWhenEditing = value;
        this.ContentsChanged();
      }
    }

    public event ControlChangedEventHandler ControlChanged;

    protected virtual void OnControlChanged(ControlChangedEventArgs e)
    {
      if (this.ControlChanged == null)
        return;
      this.ControlChanged((object) this, e);
    }

    public override void Dispose()
    {
      base.Dispose();
      this.SetControl((Control) null);
    }

    protected abstract Control CreateControl();

    protected void SetControl(Control value)
    {
      if (this._Control == value)
        return;
      if (this._Control != null)
        this.UnhookEvents(this._Control);
      Control control = this._Control;
      this._Control = value;
      if (value != null)
        this.HookEvents(value);
      this.OnControlChanged(new ControlChangedEventArgs(control, value));
      if (control == null || control.IsDisposed)
        return;
      control.Dispose();
    }

    protected virtual void UpdateControlProperties(Control ctrl, Cell cell)
    {
      ctrl.Font = cell.Font;
      ctrl.Enabled = cell.Enabled;
    }

    protected virtual void UpdateControlMargins(Cell cell, Point cellLocation, Size cellSize)
    {
      this.LeftControlMargin = cell.TextMargin.Width;
      this.RightControlMargin = 1;
      this.TopControlMargin = cell.TextMargin.Height;
      this.BottomControlMargin = 1;
    }

    protected void UpdateControlMargins(Cell cell)
    {
      Point cellLocation = this.ActiveView.RelativeUpperLeftOfCell(cell);
      Size cellSize = this.ActiveView.CellSize(cell);
      this.UpdateControlMargins(cell, cellLocation, cellSize);
    }

    protected virtual void SetControlLocationAndSize()
    {
      if (this.Control == null || !(this.EditingCell != (Cell) null))
        return;
      Point point = this.ActiveView.RelativeUpperLeftOfCell(this.EditingCell);
      Size size = this.ActiveView.CellSize(this.EditingCell);
      this.Control.Location = new Point(point.X + this.LeftControlMargin, point.Y + this.TopControlMargin);
      this.Control.Size = new Size(size.Width - this.RightControlMargin - this.LeftControlMargin, size.Height - this.BottomControlMargin - this.TopControlMargin);
    }

    protected virtual void HookEvents(Control control)
    {
      this.Control.TextChanged += new EventHandler(this.HandleControlTextChanged);
      this.Control.GotFocus += new EventHandler(this.HandleControlGotFocus);
      this.Control.LostFocus += new EventHandler(this.HandleControlLostFocus);
    }

    protected virtual void UnhookEvents(Control control)
    {
      this.Control.TextChanged -= new EventHandler(this.HandleControlTextChanged);
      this.Control.GotFocus -= new EventHandler(this.HandleControlGotFocus);
      this.Control.LostFocus -= new EventHandler(this.HandleControlLostFocus);
    }

    protected virtual void OnControlTextChanged(string newText)
    {
      if (!(this.EditingCell != (Cell) null))
        return;
      this.Core.DoCellActiveTextChanged(this.EditingCell);
    }

    public override void RenderCellImage(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      if (!cell.ImageInfo.ShowWhileEditing && !(cell != this.EditingCell))
        return;
      base.RenderCellImage(view, cell, graphics, destination, hasFocus);
    }

    public override void OnBeginInPlaceEdit(Cell cell, string initialText, IEditInPlaceInfo info)
    {
      bool flag = cell.ActiveText != initialText;
      base.OnBeginInPlaceEdit(cell, initialText, info);
      Control ctrl = this.Control ?? this.CreateControl();
      ctrl.Text = initialText;
      this.UpdateControlProperties(ctrl, cell);
      this.SetControl(ctrl);
      this.UpdateControlMargins(cell);
      this.SetControlLocationAndSize();
      this.ShowControl();
      if (!flag)
        return;
      this.Core.DoCellActiveTextChanged(cell);
    }

    public override void OnEndInPlaceEdit(Cell cell, bool acceptChanges)
    {
      bool flag = false;
      if (acceptChanges)
      {
        if (this.PopulateCellTextFromControl(cell, this.Control))
          this.PopulateCellValueFromControl(cell, this.Control);
      }
      else
        flag = cell.Text != this.Control.Text;
      base.OnEndInPlaceEdit(cell, acceptChanges);
      this.HideControl();
      if (!flag)
        return;
      this.Core.DoCellActiveTextChanged(cell);
    }

    public override bool ChildControlHasFocus() => this.EditingCell != (Cell) null && this.Control.ContainsFocus;

    public override string GetActiveCellText(Cell cell) => this.EditingCell == cell ? this.Control.Text : cell.Text;

    public override void RenderCellBackground(
      GridView view,
      Cell cell,
      Graphics graphics,
      Rectangle destination,
      bool hasFocus)
    {
      if (hasFocus && view.PerformingInPlaceEdit && this.SolidBackgroundWhenEditing)
      {
        using (SolidBrush solidBrush = new SolidBrush(cell.Background.Color1))
          graphics.FillRectangle((Brush) solidBrush, destination);
      }
      else
        base.RenderCellBackground(view, cell, graphics, destination, hasFocus);
    }

    protected virtual bool PopulateCellTextFromControl(Cell cell, Control control) => cell.SetText(control.Text);

    protected virtual void PopulateCellValueFromControl(Cell cell, Control control) => cell.SetValue((object) cell.FormattedText, false);

    protected void ShowControl()
    {
      if (this.Control == null)
        return;
      if (this.Control.Parent == null || this.Control.Parent != this.ActiveView.Window)
        this.Control.Parent = (Control) this.ActiveView.Window;
      this.Control.Show();
      this.Control.Focus();
    }

    protected void HideControl()
    {
      if (this.Control == null || this.Control.Parent == null)
        return;
      Control parent = this.Control.Parent;
      this.Owner.SuspendLayout();
      parent.SuspendLayout();
      try
      {
        this.Control.Hide();
        parent.Focus();
      }
      finally
      {
        this.Owner.ResumeLayout(false);
        parent.ResumeLayout(false);
      }
    }

    private void HandleControlTextChanged(object sender, EventArgs e)
    {
      if (!this.Control.Visible)
        return;
      this.OnControlTextChanged(this.Control.Text);
    }

    private void HandleControlGotFocus(object sender, EventArgs e)
    {
      if (!(this.EditingCell != (Cell) null))
        return;
      this.Owner.InvalidateCellAndSurroundingArea(this.EditingCell);
    }

    private void HandleControlLostFocus(object sender, EventArgs e)
    {
      if (!(this.EditingCell != (Cell) null))
        return;
      this.Owner.InvalidateCellAndSurroundingArea(this.EditingCell);
    }
  }
}
