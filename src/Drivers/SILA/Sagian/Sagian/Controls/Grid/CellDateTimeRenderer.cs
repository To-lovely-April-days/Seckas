
// Type: Sagian.Controls.Grid.CellDateTimeRenderer




using System;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class CellDateTimeRenderer : GenericDropDownRenderer
  {
    private const string DefaultFormatString = "MMMM dd, yyyy hh:mm:ss tt";
    private string _FormatString = "MMMM dd, yyyy hh:mm:ss tt";
    private DateTime _DefaultValue = DateTime.Today;
    private int UpdateCount = 0;

    public static CellDateTimeRenderer Default => new CellDateTimeRenderer(DateTime.Today, CellButtonStyle.Normal);

    public CellDateTimeRenderer(DateTime defaultValue, CellButtonStyle buttonStyle)
      : this(defaultValue, DateTimePicker.MinDateTime, DateTimePicker.MaxDateTime, buttonStyle, "MMMM dd, yyyy hh:mm:ss tt")
    {
    }

    public CellDateTimeRenderer(
      DateTime defaultValue,
      CellButtonStyle buttonStyle,
      string formatString)
      : this(defaultValue, DateTimePicker.MinDateTime, DateTimePicker.MaxDateTime, buttonStyle, formatString)
    {
    }

    public CellDateTimeRenderer(
      DateTime defaultValue,
      DateTime minValue,
      DateTime maxValue,
      CellButtonStyle buttonStyle,
      string formatString)
      : base((Control) null, (Control) null, buttonStyle)
    {
      this.EditControl = new GridCellDateTimePicker();
      this.EditControl.MinDate = minValue;
      this.EditControl.MaxDate = maxValue;
      this.EditControl.ShowUpDown = true;
      this.EditControl.Format = DateTimePickerFormat.Custom;
      this.EditControl.CustomFormat = formatString;
      this.EditControl.ValueChanged += new EventHandler(this.EditControl_ValueChanged);
      this.FormatString = formatString;
      this.DefaultValue = defaultValue;
      this.PopupControl = new MonthCalendar();
      this.PopupControl.MinDate = minValue;
      this.PopupControl.MaxDate = maxValue;
      this.PopupControl.MaxSelectionCount = 1;
      this.PopupControl.Width = 200;
      this.PopupControl.DateChanged += new DateRangeEventHandler(this.PopupControl_DateChanged);
    }

    public string FormatString
    {
      get => this._FormatString;
      set
      {
        this._FormatString = value;
        this.EditControl.CustomFormat = value;
      }
    }

    public DateTime DefaultValue
    {
      get => this._DefaultValue;
      set => this._DefaultValue = value;
    }

    public MonthCalendar PopupControl
    {
      get => ((MonthCalendarPanel) base.PopupControl).ChildControl;
      set => this.PopupControl = (Control) new MonthCalendarPanel(value);
    }

    public GridCellDateTimePicker EditControl
    {
      get => (GridCellDateTimePicker) ((DateTimePickerPanel) base.EditControl).ChildControl;
      set => this.EditControl = (Control) new DateTimePickerPanel((DateTimePicker) value);
    }

    public bool Updating => this.UpdateCount > 0;

    public void BeginUpdate() => ++this.UpdateCount;

    public void EndUpdate() => --this.UpdateCount;

    public DateTime GetCurrentValue(Cell cell)
    {
      if (cell == this.EditingCell)
        return this.EditControl.Value;
      return cell.Value is DateTime ? (DateTime) cell.Value : this.DefaultValue;
    }

    private void PopupControl_DateChanged(object sender, DateRangeEventArgs e)
    {
      if (!(GenericDropDownRenderer.PoppedCell != (Cell) null) || !GenericDropDownRenderer.PopupIsShowing)
        return;
      DateTime currentValue = this.GetCurrentValue(GenericDropDownRenderer.PoppedCell);
      ref DateTime local = ref currentValue;
      DateTime selectionStart = this.PopupControl.SelectionStart;
      int year = selectionStart.Year;
      selectionStart = this.PopupControl.SelectionStart;
      int month = selectionStart.Month;
      selectionStart = this.PopupControl.SelectionStart;
      int day = selectionStart.Day;
      int hour = currentValue.Hour;
      int minute = currentValue.Minute;
      int second = currentValue.Second;
      int millisecond = currentValue.Millisecond;
      local = new DateTime(year, month, day, hour, minute, second, millisecond);
      GenericDropDownRenderer.PoppedCell.Value = (object) currentValue;
      GenericDropDownRenderer.PoppedCell.Text = currentValue.ToString(this.FormatString);
      if (!(this.EditingCell == GenericDropDownRenderer.PoppedCell))
        return;
      this.EditControl.Value = currentValue;
    }

    private void EditControl_ValueChanged(object sender, EventArgs e)
    {
      if (!(this.EditingCell != (Cell) null))
        return;
      if (GenericDropDownRenderer.PoppedCell == this.EditingCell)
      {
        this.PopupControl.SelectionStart = this.EditControl.Value;
        this.PopupControl.SelectionEnd = this.EditControl.Value;
      }
      if (this.Updating)
        return;
      this.Core.DoCellActiveTextChanged(this.EditingCell);
    }

    public override bool AllowDropDown(Cell cell) => !cell.ReadOnly;

    public override string GetActiveCellText(Cell cell)
    {
      if (this.EditingCell == cell)
        return this.EditControl.Value.ToString(this.FormatString);
      try
      {
        return DateTime.Parse(cell.Text).ToString(this.FormatString);
      }
      catch
      {
        return cell.Text;
      }
    }

    public override int GetOptimalCellWidth(Cell cell) => base.GetOptimalCellWidth(cell) + 16;

    protected override bool PopulateCellTextFromControl(Cell cell, Control control)
    {
      cell.Text = this.EditControl.Value.ToString(this.FormatString);
      return true;
    }

    protected override void PopulateCellValueFromControl(Cell cell, Control control) => cell.Value = (object) this.EditControl.Value;

    public override void PasteText(Cell cell, string text)
    {
      try
      {
        if (!(cell.RendererData is CellDateTimeData))
          return;
        DateTime dateTime = DateTime.Parse(text);
        if (!(dateTime >= this.EditControl.MinDate) || !(dateTime <= this.EditControl.MaxDate))
          return;
        cell.Value = (object) dateTime;
      }
      catch
      {
      }
    }

    public override CellRendererData CreateCellData(Cell cell) => (CellRendererData) new CellDateTimeData(cell, this.FormatString);

    protected override void UpdatePopup(Cell cell)
    {
      base.UpdatePopup(cell);
      if (cell == this.EditingCell)
      {
        this.PopupControl.SelectionStart = this.EditControl.Value;
        this.PopupControl.SelectionEnd = this.EditControl.Value;
      }
      else
      {
        this.PopupControl.SelectionStart = cell.Value is DateTime ? (DateTime) cell.Value : this.DefaultValue;
        this.PopupControl.SelectionEnd = this.PopupControl.SelectionStart;
      }
    }

    public override bool InterceptKeyDown(Cell cell, Keys keyCode, Keys modifierKeys)
    {
      if (this.EditingCell == cell)
      {
        switch (keyCode)
        {
          case Keys.Left:
          case Keys.Up:
          case Keys.Right:
          case Keys.Down:
          case Keys.Delete:
            return true;
        }
      }
      return base.InterceptKeyDown(cell, keyCode, modifierKeys);
    }

    protected override void UpdateControlProperties(Control ctrl, Cell cell)
    {
      base.UpdateControlProperties(ctrl, cell);
      this.EditControl.Value = cell.Value is DateTime ? (DateTime) cell.Value : this.DefaultValue;
      ctrl.BackColor = cell.Background.Color1;
      ctrl.ForeColor = cell.TextColor;
    }

    protected override void UpdateControlMargins(Cell cell, Point cellLocation, Size cellSize)
    {
      base.UpdateControlMargins(cell, cellLocation, cellSize);
      this.LeftControlMargin = 1;
      this.TopControlMargin = 1;
    }

    public override bool AllowInPlaceEdit(Cell cell) => base.AllowInPlaceEdit(cell) && !cell.ReadOnly;

    public override void OnBeginInPlaceEdit(Cell cell, string initialText, IEditInPlaceInfo info)
    {
      this.BeginUpdate();
      try
      {
        base.OnBeginInPlaceEdit(cell, initialText, info);
        this.EditControl.Focus();
        if (info.Reason == EditCellFlags.Typing)
        {
          this.EditControl.SendKey(info.KeyPressed);
        }
        else
        {
          if (info.Reason != EditCellFlags.SingleClick && info.Reason != EditCellFlags.DoubleClick)
            return;
          this.EditControl.SelectDatePart(info.MouseDownAt);
        }
      }
      finally
      {
        this.EndUpdate();
      }
    }

    public override void OnEndInPlaceEdit(Cell cell, bool acceptChanges)
    {
      bool flag = false;
      if (!acceptChanges)
        flag = cell.Text != cell.ActiveText;
      if (this.EditControl != null && this.EditControl.Parent != null)
        this.EditControl.Parent.Focus();
      base.OnEndInPlaceEdit(cell, acceptChanges);
      if (!flag)
        return;
      this.Core.DoCellActiveTextChanged(cell);
    }

    protected override void OnPopupShown(Cell cell)
    {
      base.OnPopupShown(cell);
      if (cell.Value is DateTime)
        return;
      cell.Value = (object) this.DefaultValue;
    }

    public override bool CanDelete(Cell cell) => !cell.ReadOnly;

    public override bool CanPaste(Cell cell) => !cell.ReadOnly;

    public override void Dispose()
    {
      this.EditControl.ValueChanged -= new EventHandler(this.EditControl_ValueChanged);
      this.PopupControl.DateChanged -= new DateRangeEventHandler(this.PopupControl_DateChanged);
      base.Dispose();
    }
  }
}
