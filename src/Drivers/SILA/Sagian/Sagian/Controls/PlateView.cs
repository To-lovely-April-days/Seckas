
// Type: Sagian.Controls.PlateView




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class PlateView : UserControlBase
  {
    private Container components = (Container) null;
    private int _rows = 8;
    private int _cols = 12;
    private int _cellWidth;
    private int _cellHeight;
    private int _headerSize = 17;
    private bool _showHeaders = false;
    private bool _selecting = true;
    private int _mouseRow;
    private int _mouseCol;
    private bool _inHeaders;
    private bool _readOnly;
    private bool _multiSelect = true;
    private bool _fixedAspect = false;
    private Rectangle _downHeaders = new Rectangle(0, 0, 0, 0);
    private Point _focusedWell;
    private Platemap _lastSelection;
    private Platemap _platemap;
    private StringAlignment _headerTextAlign;
    private bool _extendedSelect = true;
    private bool _HeaderClick = true;
    private bool _updatingPlatemap = false;
    private WellShape _WellShape = WellShape.Rectangle;
    private SmoothingMode _SmoothingMode = SmoothingMode.Default;
    private Platemap _LastUpdate = (Platemap) null;

    public PlateView()
    {
      this.InitializeMembers();
      this.InitializeComponent();
      this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
      this.SetStyle(ControlStyles.UserPaint, true);
      this.SetStyle(ControlStyles.DoubleBuffer, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.Name = nameof (PlateView);
      this.Size = new Size(368, 256);
    }

    private void InitializeMembers()
    {
      this._platemap = new Platemap(this._rows, this._cols);
      this._platemap.Changed += new EventHandler(this.PlatemapChanged);
      this._lastSelection = new Platemap(this._platemap);
      this._headerTextAlign = StringAlignment.Center;
      this._focusedWell = new Point(-1, -1);
    }

    public event PaintWellEventHandler PaintWell;

    public event PaintHeaderEventHandler PaintHeader;

    public event EventHandler Changed;

    public event SelectionChangingEventHandler SelectionChanging;

    public void SetSize(int rows, int columns)
    {
      if (rows == this._rows && columns == this._cols)
        return;
      this._rows = rows;
      this._cols = columns;
      if (this._platemap != null)
        this._platemap.Changed -= new EventHandler(this.PlatemapChanged);
      this._platemap = new Platemap(this._rows, this._cols);
      this._platemap.Changed += new EventHandler(this.PlatemapChanged);
      this._lastSelection = new Platemap(this._rows, this._cols);
      this._LastUpdate = (Platemap) null;
      this.RecalcWellSize();
    }

    [Category("PlateView")]
    [DefaultValue(8)]
    public int Rows
    {
      get => this._rows;
      set => this.SetSize(value, this._cols);
    }

    [DefaultValue(12)]
    [Category("PlateView")]
    public int Columns
    {
      get => this._cols;
      set => this.SetSize(this._rows, value);
    }

    [DefaultValue(false)]
    [Category("PlateView")]
    public bool ShowHeaders
    {
      get => this._showHeaders;
      set
      {
        if (value == this._showHeaders)
          return;
        this._showHeaders = value;
        this.RecalcWellSize();
      }
    }

    [DefaultValue(17)]
    [Category("PlateView")]
    public int HeaderSize
    {
      get => this._headerSize;
      set
      {
        if (value == this._headerSize)
          return;
        this._headerSize = value;
        this.RecalcWellSize();
      }
    }

    [IndexerName("UsedWell")]
    public bool this[int Row, int Col]
    {
      get => this._platemap[Row, Col];
      set
      {
        this._updatingPlatemap = true;
        try
        {
          this.InvalidateWell(Row, Col);
          this._platemap[Row, Col] = value;
        }
        finally
        {
          this._updatingPlatemap = false;
        }
      }
    }

    [Browsable(false)]
    public Platemap Selection
    {
      get => this._platemap;
      set
      {
        if (value == null)
          throw new ArgumentNullException(nameof (value));
        if (value.Rows != this.Rows || value.Columns != this.Columns)
          throw new ArgumentException("Platemap must match the shape of the current selection.");
        this._updatingPlatemap = true;
        try
        {
          this.InvalidateWells(this._platemap ^ value);
          this._platemap.Copy(value);
        }
        finally
        {
          this._updatingPlatemap = false;
        }
      }
    }

    protected bool ShouldSerializeSelection() => false;

    [DefaultValue(StringAlignment.Center)]
    [Category("PlateView")]
    public StringAlignment HeaderTextAlign
    {
      get => this._headerTextAlign;
      set
      {
        if (value == this._headerTextAlign)
          return;
        this._headerTextAlign = value;
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    [Category("PlateView")]
    public bool ReadOnly
    {
      get => this._readOnly;
      set => this._readOnly = value;
    }

    [DefaultValue(true)]
    [Category("PlateView")]
    public bool MultiSelect
    {
      get => this._multiSelect;
      set
      {
        if (value == this._multiSelect)
          return;
        this._multiSelect = value;
        if (value)
          return;
        this.Selection.Clear();
      }
    }

    [DefaultValue(false)]
    [Category("PlateView")]
    public bool FixedAspect
    {
      get => this._fixedAspect;
      set
      {
        if (value == this._fixedAspect)
          return;
        this._fixedAspect = value;
        this.RecalcWellSize();
      }
    }

    [Browsable(false)]
    public Point FocusedWell
    {
      get => this._focusedWell;
      set
      {
        if (!(value != this._focusedWell))
          return;
        this.InvalidateWell(this._focusedWell.Y, this._focusedWell.X);
        this._focusedWell.X = Math.Max(Math.Min(value.X, this._cols - 1), -1);
        this._focusedWell.Y = Math.Max(Math.Min(value.Y, this._rows - 1), -1);
        this.InvalidateWell(this._focusedWell.Y, this._focusedWell.X);
      }
    }

    [DefaultValue(true)]
    public bool ExtendedSelect
    {
      get => this._extendedSelect;
      set => this._extendedSelect = value;
    }

    [DefaultValue(true)]
    public bool HeaderClick
    {
      get => this._HeaderClick;
      set
      {
        if (value == this._HeaderClick)
          return;
        this._HeaderClick = value;
        this.Invalidate();
      }
    }

    [DefaultValue(WellShape.Rectangle)]
    public WellShape WellShape
    {
      get => this._WellShape;
      set
      {
        if (value == this._WellShape)
          return;
        this._WellShape = value;
        this.Invalidate();
      }
    }

    [DefaultValue(SmoothingMode.Default)]
    public SmoothingMode SmoothingMode
    {
      get => this._SmoothingMode;
      set
      {
        if (value == this._SmoothingMode || value == SmoothingMode.Invalid)
          return;
        this._SmoothingMode = value;
        this.Invalidate();
      }
    }

    protected override void OnSizeChanged(EventArgs e)
    {
      this.RecalcWellSize();
      base.OnSizeChanged(e);
    }

    protected void PlatemapChanged(object sender, EventArgs e)
    {
      this.OnChanged(EventArgs.Empty);
      try
      {
        if (this._updatingPlatemap)
          return;
        Platemap platemap = new Platemap(this._platemap);
        this.OnSelectionChanging(new SelectionChangingEventArgs(-1, -1, -1, -1, platemap, SelectionMode.Programmatic));
        this._updatingPlatemap = true;
        try
        {
          if (this._LastUpdate == null)
            this.InvalidateWells(platemap);
          else
            this.InvalidateWells(this._LastUpdate ^ platemap);
          this._platemap.Copy(platemap);
        }
        finally
        {
          this._updatingPlatemap = false;
        }
      }
      finally
      {
        this._LastUpdate = new Platemap(this._platemap);
      }
    }

    protected virtual void OnChanged(EventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    protected virtual void OnSelectionChanging(SelectionChangingEventArgs e)
    {
      if (this.SelectionChanging == null)
        return;
      this.SelectionChanging((object) this, e);
    }

    protected virtual bool ShouldExtendSelection(SelectionMode mode)
    {
      if (mode != SelectionMode.User)
        return false;
      return this._extendedSelect || (Control.ModifierKeys & Keys.Control) != Keys.None;
    }

    protected virtual bool GetNewSelectionState(Platemap newSelection, Rectangle rgn) => !newSelection.WellsSelected(rgn);

    protected void SafeSetSelection(
      Platemap lastSelection,
      int startRow,
      int startCol,
      int endRow,
      int endCol,
      bool setSelectingFlag)
    {
      Platemap platemap = new Platemap(lastSelection);
      Rectangle rectangle = platemap.SafeWellRegion(startRow, startCol, endRow, endCol);
      if (setSelectingFlag)
        this._selecting = this.GetNewSelectionState(platemap, rectangle);
      if ((startRow < this._rows || endRow < this._rows) && (startCol < this._cols || endCol < this._cols))
        platemap.Select(rectangle, this._selecting);
      this.OnSelectionChanging(new SelectionChangingEventArgs(rectangle.Top, rectangle.Bottom, rectangle.Left, rectangle.Right, platemap, SelectionMode.User));
      this._updatingPlatemap = true;
      try
      {
        this.InvalidateWells(this._platemap ^ platemap);
        this._platemap.Copy(platemap);
      }
      finally
      {
        this._updatingPlatemap = false;
      }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      try
      {
        if (this._readOnly || (e.Button & MouseButtons.Left) == MouseButtons.None)
          return;
        int row = -1;
        int col = -1;
        bool inHeaders = false;
        if (this.ShouldExtendSelection(SelectionMode.User))
          this._lastSelection.Copy(this._platemap);
        else
          this._lastSelection.Clear();
        if (this.PointToWell(new Point(e.X, e.Y), out row, out col, out inHeaders))
          this.FocusedWell = new Point(col, row);
        else if (this._HeaderClick && inHeaders)
        {
          this._downHeaders = new Rectangle(col, row, 0, 0);
          this.FocusedWell = new Point(-1, -1);
        }
        this._inHeaders = this._HeaderClick && inHeaders;
        this._mouseRow = row;
        this._mouseCol = col;
        this.SafeSetSelection(this._lastSelection, row, col, row, col, true);
      }
      finally
      {
        base.OnMouseDown(e);
      }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      try
      {
        if (this._readOnly || (e.Button & MouseButtons.Left) == MouseButtons.None)
          return;
        int row = -1;
        int col = -1;
        bool inHeaders = false;
        if (this.PointToWell(new Point(e.X, e.Y), out row, out col, out inHeaders))
          this.FocusedWell = new Point(col, row);
        if (this._inHeaders)
        {
          this._downHeaders.Width = col - this._downHeaders.Left;
          this._downHeaders.Height = row - this._downHeaders.Top;
        }
        this.SafeSetSelection(this._lastSelection, this._mouseRow, this._mouseCol, row, col, false);
      }
      finally
      {
        base.OnMouseMove(e);
      }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      if (this._inHeaders)
        this.Invalidate();
      this._downHeaders = new Rectangle(0, 0, 0, 0);
      base.OnMouseUp(e);
    }

    protected override void OnEnter(EventArgs e)
    {
      base.OnEnter(e);
      this.InvalidateWell(this._focusedWell.Y, this._focusedWell.X);
    }

    protected override void OnLeave(EventArgs e)
    {
      base.OnLeave(e);
      this.InvalidateWell(this._focusedWell.Y, this._focusedWell.X);
    }

    protected void RecalcWellSize()
    {
      if (this.Rows == 0 || this.Columns == 0)
      {
        this._cellWidth = 0;
        this._cellHeight = 0;
      }
      else if (this.ShowHeaders)
      {
        this._cellHeight = (this.ClientSize.Height - this.HeaderSize) / this.Rows;
        this._cellWidth = (this.ClientSize.Width - this.HeaderSize) / this.Columns;
      }
      else
      {
        this._cellHeight = this.ClientSize.Height / this.Rows;
        this._cellWidth = this.ClientSize.Width / this.Columns;
      }
      if (this._fixedAspect)
      {
        this._cellHeight = Math.Min(this._cellHeight, this._cellWidth);
        this._cellWidth = Math.Min(this._cellHeight, this._cellWidth);
      }
      this.Invalidate();
    }

    public bool PointToWell(Point p, out int row, out int col, out bool inHeaders)
    {
      if (this.ShowHeaders)
      {
        inHeaders = this.ClientRectangle.Contains(p) && (p.Y <= this.HeaderSize || p.X <= this.HeaderSize);
        p.Y -= this.HeaderSize;
        p.X -= this.HeaderSize;
      }
      else
        inHeaders = false;
      col = p.X < 0 ? -1 : p.X / this._cellWidth;
      row = p.Y < 0 ? -1 : p.Y / this._cellHeight;
      return row > -1 && col > -1 && row < this._rows && col < this._cols;
    }

    public Rectangle WellRectangle(int row, int col)
    {
      Rectangle rectangle = new Rectangle(0, 0, this._cellWidth, this._cellHeight);
      int num = this.ShowHeaders ? this.HeaderSize : 0;
      if (row < 0)
        rectangle.Height = this._cellHeight * this._rows + num;
      else
        rectangle.Offset(0, row * this._cellHeight + num);
      if (col < 0)
        rectangle.Width = this._cellWidth * this._cols + num;
      else
        rectangle.Offset(col * this._cellWidth + num, 0);
      return rectangle;
    }

    public Rectangle HeaderRectangle(int row, int col)
    {
      if (row < 0 && col < 0)
        return new Rectangle(0, 0, this.HeaderSize, this.HeaderSize);
      if (row < 0)
      {
        Rectangle rectangle = new Rectangle(this.HeaderSize, 0, this._cellWidth, this.HeaderSize);
        rectangle.Offset(this._cellWidth * col, 0);
        return rectangle;
      }
      if (col >= 0)
        return new Rectangle(0, 0, 0, 0);
      Rectangle rectangle1 = new Rectangle(0, this.HeaderSize, this.HeaderSize, this._cellHeight);
      rectangle1.Offset(0, this._cellHeight * row);
      return rectangle1;
    }

    public void InvalidateWells(Platemap map)
    {
      if (map == null || map.IsEmpty)
        return;
      for (int index1 = 0; index1 < this.Rows; ++index1)
      {
        for (int index2 = 0; index2 < this.Columns; ++index2)
        {
          if (map[index1, index2])
            this.Invalidate(this.WellRectangle(index1, index2));
        }
      }
    }

    public void InvalidateWell(int row, int col) => this.Invalidate(this.WellRectangle(row, col));

    public void InvalidateRow(int row) => this.InvalidateWell(row, -1);

    public void InvalidateColumn(int col) => this.InvalidateWell(-1, col);

    protected string HeaderLabel(int row, int col)
    {
      if (row < 0 && col < 0)
        return (string) null;
      if (row < 0)
        return Convert.ToString(col + 1);
      if (col < 0 && row <= 25)
        return string.Format("{0}", (object) Convert.ToChar((int) Convert.ToInt16('A') + row));
      if (col >= 0 || row <= 25)
        return (string) null;
      char ch = Convert.ToChar((int) Convert.ToInt16('A') + row - 26);
      return string.Format("{0}{1}", (object) ch, (object) ch);
    }

    protected void OnPaintHeader(PaintHeaderEventArgs e)
    {
      Rectangle headerRectangle = e.HeaderRectangle;
      if (this.PaintHeader != null)
      {
        e.DefaultDrawing = false;
        this.PaintHeader((object) this, e);
        headerRectangle = e.HeaderRectangle;
      }
      if (!e.DefaultDrawing)
        return;
      if (e.Draw3DBorder)
      {
        if (this._HeaderClick)
        {
          if (e.Pushed)
            ControlPaint.DrawBorder3D(e.Graphics, headerRectangle, Border3DStyle.Sunken);
          else
            ControlPaint.DrawBorder3D(e.Graphics, headerRectangle, Border3DStyle.Raised);
          headerRectangle.Inflate(-2, -2);
        }
        else
        {
          ControlPaint.DrawBorder3D(e.Graphics, headerRectangle, Border3DStyle.RaisedInner);
          headerRectangle.Inflate(-1, -1);
        }
      }
      e.Graphics.FillRectangle(e.HeaderBrush, headerRectangle);
      int x = headerRectangle.Left;
      int y = headerRectangle.Top;
      StringFormat format = new StringFormat(StringFormat.GenericTypographic);
      format.FormatFlags |= StringFormatFlags.NoWrap;
      Size size = Size.Truncate(e.Graphics.MeasureString(e.HeaderText, e.HeaderFont, int.MaxValue, format));
      if (e.Row < 0)
      {
        y = headerRectangle.Top + (headerRectangle.Height - size.Height) / 2;
        switch (this._headerTextAlign)
        {
          case StringAlignment.Center:
            x = headerRectangle.Left + (headerRectangle.Width - size.Width) / 2;
            break;
          case StringAlignment.Far:
            x = headerRectangle.Right - size.Width;
            break;
        }
      }
      else
      {
        x = headerRectangle.Left + (headerRectangle.Width - size.Width) / 2;
        switch (this._headerTextAlign)
        {
          case StringAlignment.Center:
            y = headerRectangle.Top + (headerRectangle.Height - size.Height) / 2;
            break;
          case StringAlignment.Far:
            y = headerRectangle.Bottom - size.Height;
            break;
        }
      }
      e.Graphics.DrawString(e.HeaderText, e.HeaderFont, e.HeaderForeBrush, (float) x, (float) y, format);
      if (!e.ExcludeHeaderRectangle)
        return;
      e.Graphics.ExcludeClip(e.HeaderRectangle);
    }

    protected void DrawWellFocus(Graphics g)
    {
      if (this._focusedWell.X < 0 || this._focusedWell.Y < 0)
        return;
      Rectangle rectangle = this.WellRectangle(this._focusedWell.Y, this._focusedWell.X);
      ControlPaint.DrawFocusRectangle(g, rectangle, this.ForeColor, this.BackColor);
    }

    protected virtual void OnPaintWell(PaintWellEventArgs e)
    {
      SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
      e.Graphics.SmoothingMode = this._SmoothingMode;
      try
      {
        Rectangle wellRectangle = e.WellRectangle;
        if (this.PaintWell != null)
        {
          e.DefaultDrawing = false;
          this.PaintWell((object) this, e);
          wellRectangle = e.WellRectangle;
        }
        if (!e.DefaultDrawing)
          return;
        wellRectangle.Inflate(-1, -1);
        if (this._WellShape == WellShape.Rectangle)
          e.Graphics.FillRectangle(e.WellBrush, wellRectangle);
        else
          e.Graphics.FillEllipse(e.WellBrush, wellRectangle);
        if (e.WellPen == null || !(e.WellPen.Color != Color.Transparent))
          return;
        --wellRectangle.Width;
        --wellRectangle.Height;
        if (this._WellShape == WellShape.Rectangle)
          e.Graphics.DrawRectangle(e.WellPen, wellRectangle);
        else
          e.Graphics.DrawEllipse(e.WellPen, wellRectangle);
      }
      finally
      {
        e.Graphics.SmoothingMode = smoothingMode;
      }
    }

    public bool IsHeaderPushed(int row, int column)
    {
      Rectangle downHeaders = this._downHeaders;
      if (downHeaders.Width < 0)
      {
        downHeaders.Offset(downHeaders.Width, 0);
        downHeaders.Width = -downHeaders.Width;
      }
      if (downHeaders.Height < 0)
      {
        downHeaders.Offset(0, downHeaders.Height);
        downHeaders.Height = -downHeaders.Height;
      }
      ++downHeaders.Width;
      ++downHeaders.Height;
      return downHeaders.Contains(column, row);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      if (this.ShowHeaders)
      {
        Brush headerBrush;
        using (headerBrush = (Brush) new SolidBrush(this.BackColor))
        {
          Brush headerForeBrush;
          using (headerForeBrush = (Brush) new SolidBrush(this.ForeColor))
          {
            Rectangle rectangle1 = this.HeaderRectangle(-1, -1);
            Rectangle clipRectangle = e.ClipRectangle;
            if (clipRectangle.IntersectsWith(rectangle1))
              this.OnPaintHeader(new PaintHeaderEventArgs(e.Graphics, -1, -1, rectangle1, this.IsHeaderPushed(-1, -1), headerBrush, headerForeBrush, this.Font, ""));
            for (int row = 0; row < this.Rows; ++row)
            {
              Rectangle rectangle2 = this.HeaderRectangle(row, -1);
              clipRectangle = e.ClipRectangle;
              if (clipRectangle.IntersectsWith(rectangle2))
                this.OnPaintHeader(new PaintHeaderEventArgs(e.Graphics, row, -1, rectangle2, this.IsHeaderPushed(row, -1), headerBrush, headerForeBrush, this.Font, this.HeaderLabel(row, -1)));
            }
            for (int index = 0; index < this.Columns; ++index)
            {
              Rectangle rectangle3 = this.HeaderRectangle(-1, index);
              clipRectangle = e.ClipRectangle;
              if (clipRectangle.IntersectsWith(rectangle3))
                this.OnPaintHeader(new PaintHeaderEventArgs(e.Graphics, -1, index, rectangle3, this.IsHeaderPushed(-1, index), headerBrush, headerForeBrush, this.Font, this.HeaderLabel(-1, index)));
            }
          }
        }
      }
      using (Brush brush = (Brush) new SolidBrush(this.BackColor))
      {
        for (int index1 = 0; index1 < this.Rows; ++index1)
        {
          for (int index2 = 0; index2 < this.Columns; ++index2)
          {
            Rectangle rectangle = this.WellRectangle(index1, index2);
            if (e.ClipRectangle.IntersectsWith(rectangle))
            {
              if (this.EraseWellBackground())
                e.Graphics.FillRectangle(brush, rectangle);
              bool selected = this._platemap[index1, index2];
              this.OnPaintWell(new PaintWellEventArgs(e.Graphics, index1, index2, rectangle, selected, selected ? SystemBrushes.Highlight : SystemBrushes.Window, Pens.Transparent));
            }
          }
        }
        e.Graphics.ExcludeClip(this.WellRectangle(-1, -1));
        e.Graphics.FillRectangle(brush, this.ClientRectangle);
      }
      e.Graphics.ResetClip();
      if (!this.ShouldDrawWellFocus())
        return;
      this.DrawWellFocus(e.Graphics);
    }

    protected virtual bool EraseWellBackground() => true;

    protected virtual bool ShouldDrawWellFocus() => true;

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
    }
  }
}
