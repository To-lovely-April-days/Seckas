
// Type: Sagian.Controls.Grid.GridBase




using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  [ToolboxBitmap(typeof (GridBase), "GridBase.bmp")]
  public class GridBase : Control
  {
    private Container components = (Container) null;
    private Panel TopPanel;
    private Panel RowHeaderPanel;
    private Panel CellPanel;
    private Panel ColumnHeaderPanel;
    private Panel TableHeaderPanel;
    private GridCore _Core;
    private GridViewCollection _Views = new GridViewCollection();
    private GridClipboardManager _ClipboardManager;
    private GridRenderer _GridRenderer;
    private GridView _ActiveView;
    private GridView _RowHeaderView;
    private GridView _ColumnHeaderView;
    private GridView _TableHeaderView;
    private GridView _PrimaryView;
    private GridInputHandler _InputHandler = new GridInputHandler();
    private bool HasLoaded = false;
    private int _CellInvalidateBuffer = 4;
    private bool _TrackScrollbars = true;
    private bool _CleanupCoreWhenDisposed = true;
    private int UpdateCount = 0;
    private int UpdateScrollCount = 0;

    public GridBase(GridCore core)
    {
      this.InitializeComponent();
      this._Core = core;
      this._InputHandler.SetOwner(this);
      this._ClipboardManager = new GridClipboardManager(core);
      this.GridRenderer = new GridRenderer();
      this.Views.ViewAdded += new GridViewEventHandler(this.OnViewAdded);
      this.Views.ViewRemoved += new GridViewEventHandler(this.OnViewRemoved);
      this.Initialize();
      this.HookCoreEventHandlers();
      this.SetRendererOwners();
    }

    public GridBase()
      : this(new GridCore())
    {
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        if (this._Core != null)
        {
          this.UnhookCoreEventHandlers();
          if (this.CleanupCoreWhenDisposed)
          {
            this._Core.UnhookCells();
            this.InputHandler.ClearAndDisposeRenderers();
          }
          this._Core = (GridCore) null;
        }
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.TopPanel = new Panel();
      this.ColumnHeaderPanel = new Panel();
      this.TableHeaderPanel = new Panel();
      this.RowHeaderPanel = new Panel();
      this.CellPanel = new Panel();
      this.TopPanel.SuspendLayout();
      this.SuspendLayout();
      this.TopPanel.Controls.Add((Control) this.ColumnHeaderPanel);
      this.TopPanel.Controls.Add((Control) this.TableHeaderPanel);
      this.TopPanel.Dock = DockStyle.Top;
      this.TopPanel.Location = new Point(0, 0);
      this.TopPanel.Name = "TopPanel";
      this.TopPanel.Size = new Size(376, 48);
      this.TopPanel.TabIndex = 0;
      this.ColumnHeaderPanel.Dock = DockStyle.Fill;
      this.ColumnHeaderPanel.Location = new Point(64, 0);
      this.ColumnHeaderPanel.Name = "ColumnHeaderPanel";
      this.ColumnHeaderPanel.Size = new Size(312, 48);
      this.ColumnHeaderPanel.TabIndex = 1;
      this.TableHeaderPanel.Dock = DockStyle.Left;
      this.TableHeaderPanel.Location = new Point(0, 0);
      this.TableHeaderPanel.Name = "TableHeaderPanel";
      this.TableHeaderPanel.Size = new Size(64, 48);
      this.TableHeaderPanel.TabIndex = 0;
      this.RowHeaderPanel.Dock = DockStyle.Left;
      this.RowHeaderPanel.Location = new Point(0, 48);
      this.RowHeaderPanel.Name = "RowHeaderPanel";
      this.RowHeaderPanel.Size = new Size(64, 248);
      this.RowHeaderPanel.TabIndex = 1;
      this.CellPanel.Dock = DockStyle.Fill;
      this.CellPanel.Location = new Point(64, 48);
      this.CellPanel.Name = "CellPanel";
      this.CellPanel.Size = new Size(312, 248);
      this.CellPanel.TabIndex = 2;
      this.Controls.Add((Control) this.CellPanel);
      this.Controls.Add((Control) this.RowHeaderPanel);
      this.Controls.Add((Control) this.TopPanel);
      this.Size = new Size(376, 296);
      this.TopPanel.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    [Description("The Grid Engine.  Contains all grid data and logic.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public GridCore Core => this._Core != null ? this._Core : throw new ObjectDisposedException(nameof (GridBase));

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public CellMatrix Cells => this.Core.Cells;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public GridRowInfoCollection Rows => this.Core.Rows;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GridColumnInfoCollection Columns => this.Core.Columns;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public GridViewCollection Views => this._Views;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GridClipboardManager ClipboardManager => this._ClipboardManager;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public GridRenderer GridRenderer
    {
      get => this._GridRenderer;
      set
      {
        this._GridRenderer = value;
        this._GridRenderer.SetOwner(this);
        this.Invalidate();
      }
    }

    [Browsable(false)]
    public new string Text
    {
      get => base.Text;
      set => base.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public GridView ActiveView
    {
      get => this._ActiveView;
      set
      {
        if (this._ActiveView == value || !this.CanChangeActiveView(value))
          return;
        this._ActiveView.EndInPlaceEdit(true);
        this._ActiveView = value;
        this.OnActiveViewChanged(new GridViewEventArgs(value));
      }
    }

    [Browsable(false)]
    public GridView RowHeaderView => this._RowHeaderView;

    [Browsable(false)]
    public GridView ColumnHeaderView => this._ColumnHeaderView;

    [Browsable(false)]
    public GridView TableHeaderView => this._TableHeaderView;

    public GridView PrimaryView => this._PrimaryView;

    [Description("Handles all keyboard and mouse input for the grid.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public GridInputHandler InputHandler
    {
      get => this._InputHandler;
      set
      {
        this._InputHandler = value != null ? value : throw new ArgumentNullException(nameof (InputHandler));
        this._InputHandler.SetOwner(this);
      }
    }

    [Description("When calling InvalidateCellAndSurroundingArea, this is the default buffer size.")]
    [DefaultValue(4)]
    public int CellInvalidateBuffer
    {
      get => this._CellInvalidateBuffer;
      set => this._CellInvalidateBuffer = value;
    }

    [Description("When true, updates the grid view(s) dynamically as the scrollbar is moved.")]
    [DefaultValue(true)]
    public bool TrackScrollbars
    {
      get => this._TrackScrollbars;
      set => this._TrackScrollbars = value;
    }

    public override bool Focused => base.Focused || this.PrimaryView.Window.Focused;

    [Browsable(false)]
    public bool InEditInPlaceMode => this.Core.ActiveCell != (Cell) null && this.EditingCell(this.Core.ActiveCell);

    [Browsable(false)]
    public bool ShowingHorizontalScrollbar => this.PrimaryView.Window.HorzScrollbarShowing;

    [Browsable(false)]
    public bool ShowingVerticalScrollbar => this.PrimaryView.Window.VertScrollbarShowing;

    [Description("Set this to false if you intend to re-use the GridCore again with another owner GridBase control.")]
    [DefaultValue(true)]
    public bool CleanupCoreWhenDisposed
    {
      get => this._CleanupCoreWhenDisposed;
      set => this._CleanupCoreWhenDisposed = value;
    }

    protected virtual void Initialize()
    {
      this._PrimaryView = new GridView(this);
      this.PrimaryView.Size = this.Size;
      this.PrimaryView.ViewType = GridViewType.Cells;
      this.Views.Add(this.PrimaryView);
      this._ActiveView = this.PrimaryView;
      this.PrimaryView.Window.Dock = DockStyle.Fill;
      this.PrimaryView.Window.TabStop = this.TabStop;
      this.PrimaryView.Window.ScrollPositionChanged += new EventHandler(this.PrimaryWindowScrollPositionChanged);
      this._RowHeaderView = new GridView(this);
      this.RowHeaderView.ViewType = GridViewType.RowHeader;
      this.Views.Add(this.RowHeaderView);
      this._ColumnHeaderView = new GridView(this);
      this.ColumnHeaderView.ViewType = GridViewType.ColumnHeader;
      this.Views.Add(this.ColumnHeaderView);
      this._TableHeaderView = new GridView(this);
      this.TableHeaderView.ViewType = GridViewType.TableHeader;
      this.Views.Add(this.TableHeaderView);
      this.RowHeaderView.VerticalScrollLink = this.PrimaryView;
      this.ColumnHeaderView.HorizontalScrollLink = this.PrimaryView;
      this.Core.CellTemplates.SetOwner(this);
      this.Core.RowTemplates.SetOwner(this);
      this.Core.ColumnTemplates.SetOwner(this);
      this.UpdateViews();
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.UserMouse | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint, true);
      this.SetStyle(ControlStyles.Selectable, false);
    }

    protected void SetRendererOwners()
    {
      for (int rowIndex = 0; rowIndex < this.Core.RowCount; ++rowIndex)
      {
        ICellIterator cellIterator = (ICellIterator) this.Core.Cells.IterateAcrossRow(rowIndex, 0, this.Core.ColumnCount);
        while (cellIterator.JumpToNextRealCell())
        {
          if (cellIterator.Current.Renderer != null)
            cellIterator.Current.Renderer.SetOwner(this);
        }
      }
    }

    public event CancelEventHandler InPlaceEditStarting;

    public event EventHandler InPlaceEditStarted;

    public event InPlaceEditFinishedEventHandler InPlaceEditFinished;

    public event GridViewEventHandler ActiveViewChanged;

    public event GridViewCancelEventHandler ActiveViewChanging;

    public event EventHandler PrimaryWindowScrolled;

    public event EventHandler Loaded;

    public event EventHandler Load;

    protected virtual void OnInPlaceEditStarting(CancelEventArgs args)
    {
      if (this.InPlaceEditStarting == null)
        return;
      this.InPlaceEditStarting((object) this, args);
    }

    protected virtual void OnInPlaceEditStarted(EventArgs args)
    {
      if (this.InPlaceEditStarted == null)
        return;
      this.InPlaceEditStarted((object) this, args);
    }

    protected virtual void OnInPlaceEditFinished(InPlaceEditFinishedEventArgs args)
    {
      if (this.InPlaceEditFinished == null)
        return;
      this.InPlaceEditFinished((object) this, args);
    }

    protected virtual void OnPrimaryWindowScrolled(EventArgs e)
    {
      if (this.PrimaryWindowScrolled == null)
        return;
      this.PrimaryWindowScrolled((object) this, e);
    }

    protected virtual void OnActiveViewChanged(GridViewEventArgs e)
    {
      if (this.ActiveViewChanged == null)
        return;
      this.ActiveViewChanged((object) this, e);
    }

    protected virtual void OnActiveViewChanging(GridViewCancelEventArgs e)
    {
      if (this.ActiveViewChanging == null)
        return;
      this.ActiveViewChanging((object) this, e);
    }

    protected virtual void OnLoaded(EventArgs e)
    {
      if (this.Loaded == null)
        return;
      this.Loaded((object) this, e);
    }

    protected virtual void OnLoad(EventArgs e)
    {
      if (this.Load == null)
        return;
      this.Load((object) this, e);
    }

    [Browsable(false)]
    public bool IsUpdating => this.UpdateCount > 0;

    public void BeginUpdate() => ++this.UpdateCount;

    public void EndUpdate(bool invalidate)
    {
      --this.UpdateCount;
      if (this.UpdateCount != 0)
        return;
      this.UpdateViews();
      if (!invalidate)
        return;
      this.InvalidateAllViews();
    }

    internal bool IsUpdatingScrollbars => this.UpdateScrollCount > 0;

    protected void BeginUpdateScroll() => ++this.UpdateScrollCount;

    protected void EndUpdateScroll(bool update)
    {
      --this.UpdateScrollCount;
      if (this.UpdateScrollCount != 0 || !update)
        return;
      this.UpdateViews();
    }

    public void InvalidateRow(int row)
    {
      if (this.IsUpdating)
        return;
      foreach (GridView view in (CollectionBase) this.Views)
      {
        if (row >= view.FirstRowInView && row <= view.LastRowInView)
        {
          Rectangle rc = new Rectangle(0, view.RelativeUpperLeftOfCell(this.Core.GetCell(row, view.FirstColumnInView)).Y, view.Window.Width, this.Core.Rows[row].Height);
          view.Window.Invalidate(rc);
        }
      }
    }

    public void InvalidateColumn(int column)
    {
      if (this.IsUpdating)
        return;
      foreach (GridView view in (CollectionBase) this.Views)
      {
        if (column >= view.FirstColumnInView && column <= view.LastColumnInView)
        {
          Rectangle rc = new Rectangle(view.RelativeUpperLeftOfCell(this.Core.GetCell(view.FirstRowInView, column)).X, 0, this.Core.Columns[column].Width, view.Window.Height);
          view.Window.Invalidate(rc);
        }
      }
    }

    public void InvalidateResizeLine()
    {
      foreach (GridView view in (CollectionBase) this.Views)
      {
        Point point1 = this.GridRenderer.ResizeLineStart(view);
        Point point2 = this.GridRenderer.ResizeLineEnd(view);
        if (point1 != Point.Empty && point2 != Point.Empty)
        {
          Rectangle rc = Rectangle.FromLTRB(point1.X - 3, point1.Y - 3, point2.X + 3, point2.Y + 3);
          view.Window.Invalidate(rc);
        }
      }
    }

    public void InvalidateCell(Cell cell)
    {
      if (this.IsUpdating)
        return;
      this.InvalidateCellAndSurroundingArea(cell, 1);
    }

    public void InvalidateCellAndSurroundingArea(Cell cell)
    {
      if (this.IsUpdating)
        return;
      this.InvalidateCellAndSurroundingArea(cell, this.CellInvalidateBuffer);
    }

    public void InvalidateCellAndSurroundingArea(Cell cell, int bufferSize)
    {
      if (this.IsUpdating)
        return;
      foreach (GridView view in (CollectionBase) this.Views)
      {
        if (view.ViewableCells.Contains(cell.Row, cell.Column))
        {
          Rectangle rc = view.RelativeCellBounds(cell);
          rc.Inflate(bufferSize, bufferSize);
          view.Window.Invalidate(rc);
        }
      }
    }

    public void InvalidateRange(Range range)
    {
      if (this.IsUpdating || !this.Core.RangeIsValid(range))
        return;
      foreach (GridView view in (CollectionBase) this.Views)
      {
        Rectangle rc = view.RelativeBounds(range);
        rc.Inflate(this.CellInvalidateBuffer, this.CellInvalidateBuffer);
        view.Window.Invalidate(rc);
      }
    }

    public void InvalidateAllViews()
    {
      if (this.IsUpdating)
        return;
      foreach (GridView view in (CollectionBase) this.Views)
        view.Window.Invalidate();
    }

    public new void Invalidate()
    {
      if (this.IsUpdating)
        return;
      this.InvalidateAllViews();
    }

    public void DrawTo(Graphics g, Point offset)
    {
      foreach (GridView view in (CollectionBase) this.Views)
      {
        Point locationOnGridBase = view.Window.LocationOnGridBase;
        Point point = new Point(offset.X + locationOnGridBase.X, offset.Y + locationOnGridBase.Y);
        Region clip = g.Clip;
        try
        {
          g.SetClip(new Rectangle(point, view.Size));
          view.DrawCells(g, point);
        }
        finally
        {
          g.SetClip(clip, CombineMode.Replace);
        }
      }
    }

    protected virtual GridViewWindow CreateGridViewWindow(GridView view) => new GridViewWindow();

    private void AddViewWindow(GridViewWindow window)
    {
      switch (window.View.ViewType)
      {
        case GridViewType.Cells:
        case GridViewType.Custom:
          this.CellPanel.Controls.Add((Control) window);
          break;
        case GridViewType.RowHeader:
          this.RowHeaderPanel.Controls.Add((Control) window);
          break;
        case GridViewType.ColumnHeader:
          this.ColumnHeaderPanel.Controls.Add((Control) window);
          break;
        case GridViewType.TableHeader:
          this.TableHeaderPanel.Controls.Add((Control) window);
          break;
      }
      window.Dock = DockStyle.Fill;
    }

    internal void UpdateNonPrimaryViews()
    {
      foreach (GridView view in (CollectionBase) this.Views)
      {
        if (!this.IsPrimaryView(view))
          view.Window.Update();
      }
    }

    protected void UpdateViews()
    {
      if (this.Core.RowCount == 0 || this.Core.ColumnCount == 0)
        return;
      this.BeginUpdateScroll();
      try
      {
        this.RowHeaderPanel.Width = this.Core.HasRowHeader ? this.Core.Columns[0].Width : 0;
        this.TopPanel.Height = this.Core.HasColumnHeader ? this.Core.Rows[0].Height : 0;
        this.TableHeaderPanel.Width = !this.Core.HasRowHeader || !this.Core.HasColumnHeader ? 0 : this.Core.Columns[0].Width;
        foreach (GridView view in (CollectionBase) this.Views)
        {
          switch (view.ViewType)
          {
            case GridViewType.Cells:
              view.ViewableCells = this.Core.GetRangeForInnerCells();
              view.Origin = this.GetViewOrigin(GridViewType.Cells);
              continue;
            case GridViewType.RowHeader:
              view.ViewableCells = this.Core.GetRangeForRowHeaders();
              view.ShowHorizontalScrollbar = false;
              view.ShowVerticalScrollbar = false;
              view.Origin = this.GetViewOrigin(GridViewType.RowHeader);
              continue;
            case GridViewType.ColumnHeader:
              view.ViewableCells = this.Core.GetRangeForColumnHeaders();
              view.ShowHorizontalScrollbar = false;
              view.ShowVerticalScrollbar = false;
              view.Origin = this.GetViewOrigin(GridViewType.ColumnHeader);
              continue;
            case GridViewType.TableHeader:
              view.ViewableCells = new Range(0, 0, 1, 1);
              view.Size = this.GetCanvasSize(view.ViewableCells);
              view.ShowHorizontalScrollbar = false;
              view.ShowVerticalScrollbar = false;
              view.Origin = this.GetViewOrigin(GridViewType.TableHeader);
              continue;
            default:
              continue;
          }
        }
      }
      finally
      {
        this.EndUpdateScroll(false);
      }
      foreach (GridView view in (CollectionBase) this.Views)
        view.Window.UpdateScrollbars();
    }

    protected bool CanChangeActiveView(GridView newView)
    {
      GridViewCancelEventArgs e = new GridViewCancelEventArgs(newView);
      this.OnActiveViewChanging(e);
      return !e.Cancel;
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
      base.OnVisibleChanged(e);
      if (!this.Visible || this.HasLoaded)
        return;
      this.BeginInvoke((Delegate) new EventHandler(this.HandleLoaded), (object) this, (object) EventArgs.Empty);
    }

    protected override void OnParentChanged(EventArgs e)
    {
      base.OnParentChanged(e);
      if (this.HasLoaded)
        return;
      this.OnLoad(EventArgs.Empty);
    }

    protected override void OnFontChanged(EventArgs e)
    {
      base.OnFontChanged(e);
      this.Core.DefaultTemplate.Format.Font = this.Font;
      this.Core.RowHeaderTemplate.Format.Font = new Font(this.Font, this.Core.RowHeaderTemplate.Format.Font.Style);
      this.Core.ColumnHeaderTemplate.Format.Font = new Font(this.Font, this.Core.ColumnHeaderTemplate.Format.Font.Style);
    }

    protected override void OnGotFocus(EventArgs e)
    {
      base.OnGotFocus(e);
      this.PrimaryView.Window.Focus();
    }

    private void HandleLoaded(object sender, EventArgs e)
    {
      if (this.HasLoaded)
        return;
      this.OnLoaded(e);
      this.HasLoaded = true;
    }

    public bool EditingCell(Cell cell) => cell.Renderer != null && cell.Renderer.EditingCell == cell;

    public bool IsPrimaryView(GridView view) => view == this.PrimaryView;

    public void SetCursor(Cursor cursor) => Cursor.Current = cursor;

    public void RestoreCursor() => Cursor.Current = Cursors.Default;

    public bool ContainsInputFocus() => this.Parent == null || this.ContainsFocus || this.ActiveView != null && this.ActiveView.PerformingInPlaceEdit && this.Core.ActiveCell.Renderer.ChildControlHasFocus();

    public Size GetCanvasSize(Range range)
    {
      int num1 = range.ColumnCount == 0 ? 0 : this.Core.Columns[range.Column].XOffset;
      int num2 = range.ColumnCount == 0 ? 0 : this.Core.Columns[range.LastColumn].XOffset + this.Core.Columns[range.LastColumn].Width;
      int num3 = range.RowCount == 0 ? 0 : this.Core.Rows[range.Row].YOffset;
      int num4 = range.RowCount == 0 ? 0 : this.Core.Rows[range.LastRow].YOffset + this.Core.Rows[range.LastRow].Height;
      return new Size(num2 - num1, num4 - num3);
    }

    public Point GetViewOrigin(GridViewType type)
    {
      if (this.Core.Rows.Count == 0 || this.Core.Columns.Count == 0)
        return new Point(0, 0);
      switch (type)
      {
        case GridViewType.Cells:
          return new Point(this.Core.HasRowHeader ? this.Core.Columns[0].Width : 0, this.Core.HasColumnHeader ? this.Core.Rows[0].Height : 0);
        case GridViewType.RowHeader:
          return new Point(0, this.Core.HasColumnHeader ? this.Core.Rows[0].Height : 0);
        case GridViewType.ColumnHeader:
          return new Point(this.Core.HasRowHeader ? this.Core.Columns[0].Width : 0, 0);
        case GridViewType.TableHeader:
          return new Point(0, 0);
        default:
          return new Point(0, 0);
      }
    }

    public bool StartInPlaceEdit(IEditInPlaceInfo info) => this.StartInPlaceEdit((string) null, info);

    public bool StartInPlaceEdit() => this.StartInPlaceEdit((string) null, (IEditInPlaceInfo) null);

    public bool StartInPlaceEdit(string initialText, IEditInPlaceInfo info)
    {
      if (info == null)
        info = (IEditInPlaceInfo) EditInPlaceInfo.Default;
      return this.ActiveView != null && this.Core.ActiveCell != (Cell) null && this.ActiveView.StartInPlaceEdit(initialText, info);
    }

    public void EndInPlaceEdit(bool acceptChanges)
    {
      if (this.ActiveView == null || !(this.Core.ActiveCell != (Cell) null))
        return;
      this.ActiveView.EndInPlaceEdit(acceptChanges);
    }

    public Rectangle GetCellBounds(Cell cell)
    {
      foreach (GridView view in (CollectionBase) this.Views)
      {
        if (view.ViewableCells.Contains(cell.Row, cell.Column))
        {
          Rectangle rectangle = view.RelativeCellBounds(cell);
          return new Rectangle(view.Window.RelativizePointToParent(rectangle.Location), rectangle.Size);
        }
      }
      return Rectangle.Empty;
    }

    public void ScrollInView(Cell cell)
    {
      if (!this.PrimaryView.ViewableCells.Contains(cell.Row, cell.Column))
        return;
      this.PrimaryView.ScrollInView(cell);
    }

    public void ScrollRowInView(int row)
    {
      if (row < this.Core.FirstDataRow || row >= this.Core.RowCount)
        return;
      this.PrimaryView.ScrollRowInView(row);
    }

    public void ScrollColumnInView(int column)
    {
      if (column < this.Core.FirstDataColumn || column >= this.Core.ColumnCount)
        return;
      this.PrimaryView.ScrollColumnInView(column);
    }

    public void ScrollToTop(int row)
    {
      if (row < this.Core.FirstDataRow || row >= this.Core.RowCount)
        return;
      this.PrimaryView.ScrollToTop(row);
    }

    public bool RowIsInView(int rowIndex) => this.PrimaryView.RowIsInView(rowIndex);

    public GridHitTestResults HitTest(Point p, int tolerance)
    {
      foreach (GridView view1 in (CollectionBase) this.Views)
      {
        Point view2 = view1.RelativizePointToView(p);
        GridHitTestResults gridHitTestResults = view1.HitTest(view2, tolerance);
        if (gridHitTestResults.HitType != GridHitTestType.Nowhere)
          return gridHitTestResults;
      }
      return GridHitTestResults.Nowhere;
    }

    protected virtual void HookCoreEventHandlers()
    {
      this.Core.Cells.CellCreated += new CellEventHandler(this.Core_CellCreated);
      this.Core.ActiveCellChanging += new CancelCellEventHandler(this.Core_ActiveCellChanging);
      this.Core.ActiveCellChanged += new CellEventHandler(this.Core_ActiveCellChanged);
      this.Core.SizeChanged += new GridSizeChangedEventHandler(this.Core_SizeChanged);
      this.Core.CellRendererChanged += new CellRendererChangedEventHandler(this.Core_CellRendererChanged);
      this.Core.CellTextChanged += new CellTextEventHandler(this.Core_CellTextChanged);
      this.Core.CellValidatorChanged += new CellValidatorChangedEventHandler(this.Core_CellValidatorChanged);
      this.Core.CellFormatChanged += new CellFormatChangedEventHandler(this.Core_CellFormatChanged);
      this.Core.BeforeActiveCellChanged += new CellEventHandler(this.Core_BeforeActiveCellChanged);
      this.Core.HeaderStyleChanged += new EventHandler(this.Core_HeaderStyleChanged);
      this.Core.RowHeightChanged += new RowHeightChangedEventHandler(this.Core_RowHeightChanged);
      this.Core.ColumnWidthChanged += new ColumnWidthChangedEventHandler(this.Core_ColumnWidthChanged);
      this.Core.CellSelectionAnchorChanged += new CellEventHandler(this.Core_CellSelectionAnchorChanged);
      this.Core.SelectionChanged += new GridSelectionChangedEventHandler(this.Core_SelectionChanged);
      this.Core.CellRendererDataChanged += new CellEventHandler(this.Core_CellRendererDataChanged);
      this.Core.CellSpanChanged += new CellSpanChangedEventHandler(this.Core_CellSpanChanged);
      this.Core.WholeGridSelectedChanged += new EventHandler(this.Core_WholeGridSelectedChanged);
      this.Core.RowVisibleChanged += new GridIndexEventHandler(this.Core_RowVisibleChanged);
      this.Core.BeforeRowRemoved += new GridIndexCancelEventHandler(this.Core_BeforeRowRemoved);
      this.Core.BeforeColumnRemoved += new GridIndexCancelEventHandler(this.Core_BeforeColumnRemoved);
      this.Core.ColumnVisibleChanged += new GridIndexEventHandler(this.Core_ColumnVisibleChanged);
      this.Core.Rows.SelectionChanged += new GridIndexEventHandler(this.Rows_SelectionChanged);
      this.Core.Columns.SelectionChanged += new GridIndexEventHandler(this.Columns_SelectionChanged);
    }

    protected virtual void UnhookCoreEventHandlers()
    {
      this.Core.Cells.CellCreated -= new CellEventHandler(this.Core_CellCreated);
      this.Core.ActiveCellChanging -= new CancelCellEventHandler(this.Core_ActiveCellChanging);
      this.Core.ActiveCellChanged -= new CellEventHandler(this.Core_ActiveCellChanged);
      this.Core.SizeChanged -= new GridSizeChangedEventHandler(this.Core_SizeChanged);
      this.Core.CellRendererChanged -= new CellRendererChangedEventHandler(this.Core_CellRendererChanged);
      this.Core.CellTextChanged -= new CellTextEventHandler(this.Core_CellTextChanged);
      this.Core.CellValidatorChanged -= new CellValidatorChangedEventHandler(this.Core_CellValidatorChanged);
      this.Core.CellFormatChanged -= new CellFormatChangedEventHandler(this.Core_CellFormatChanged);
      this.Core.BeforeActiveCellChanged -= new CellEventHandler(this.Core_BeforeActiveCellChanged);
      this.Core.HeaderStyleChanged -= new EventHandler(this.Core_HeaderStyleChanged);
      this.Core.RowHeightChanged -= new RowHeightChangedEventHandler(this.Core_RowHeightChanged);
      this.Core.ColumnWidthChanged -= new ColumnWidthChangedEventHandler(this.Core_ColumnWidthChanged);
      this.Core.CellSelectionAnchorChanged -= new CellEventHandler(this.Core_CellSelectionAnchorChanged);
      this.Core.SelectionChanged -= new GridSelectionChangedEventHandler(this.Core_SelectionChanged);
      this.Core.CellRendererDataChanged -= new CellEventHandler(this.Core_CellRendererDataChanged);
      this.Core.CellSpanChanged -= new CellSpanChangedEventHandler(this.Core_CellSpanChanged);
      this.Core.WholeGridSelectedChanged -= new EventHandler(this.Core_WholeGridSelectedChanged);
      this.Core.RowVisibleChanged -= new GridIndexEventHandler(this.Core_RowVisibleChanged);
      this.Core.BeforeRowRemoved -= new GridIndexCancelEventHandler(this.Core_BeforeRowRemoved);
      this.Core.BeforeColumnRemoved -= new GridIndexCancelEventHandler(this.Core_BeforeColumnRemoved);
      this.Core.ColumnVisibleChanged -= new GridIndexEventHandler(this.Core_ColumnVisibleChanged);
      this.Core.Rows.SelectionChanged -= new GridIndexEventHandler(this.Rows_SelectionChanged);
      this.Core.Columns.SelectionChanged -= new GridIndexEventHandler(this.Columns_SelectionChanged);
    }

    private void Core_ActiveCellChanging(object sender, CancelCellEventArgs e)
    {
      if (!(this.Core.ActiveCell != (Cell) null))
        return;
      this.InvalidateCellAndSurroundingArea(this.Core.ActiveCell);
    }

    private void Core_ActiveCellChanged(object sender, CellEventArgs e)
    {
      if (!(this.Core.ActiveCell != (Cell) null))
        return;
      this.InvalidateCellAndSurroundingArea(this.Core.ActiveCell);
      this.ScrollInView(this.Core.ActiveCell);
    }

    private void Core_SizeChanged(object sender, GridSizeChangedEventArgs e)
    {
      if (this.IsUpdating)
        return;
      this.UpdateViews();
      this.InvalidateAllViews();
    }

    private void Core_CellRendererChanged(object sender, CellRendererChangedEventArgs e)
    {
      if (e.Cell.Renderer != null)
        e.Cell.Renderer.SetOwner(this);
      this.InvalidateCellAndSurroundingArea(e.Cell);
    }

    private void Core_CellTextChanged(object sender, CellTextEventArgs e) => this.InvalidateCell(e.Cell);

    private void Core_CellValidatorChanged(object sender, CellValidatorChangedEventArgs e) => this.InvalidateCell(e.Cell);

    private void Core_CellFormatChanged(object sender, CellFormatChangedEventArgs e) => this.InvalidateCellAndSurroundingArea(e.Cell);

    private void Core_CellCreated(object sender, CellEventArgs e)
    {
      if (e.Cell.Renderer == null)
        return;
      e.Cell.Renderer.SetOwner(this);
    }

    private void Core_BeforeActiveCellChanged(object sender, CellEventArgs e)
    {
      this.EndInPlaceEdit(true);
      if (!(this.Core.ActiveCell != (Cell) null))
        return;
      this.InvalidateCellAndSurroundingArea(this.Core.ActiveCell);
    }

    private void OnViewAdded(object sender, GridViewEventArgs e)
    {
      GridViewWindow gridViewWindow = this.CreateGridViewWindow(e.View);
      e.View.SetWindow(gridViewWindow);
      gridViewWindow.View = e.View;
      gridViewWindow.Location = new Point(0, 0);
      gridViewWindow.Size = e.View.Size;
      this.AddViewWindow(gridViewWindow);
      e.View.InPlaceEditFinished += new InPlaceEditFinishedEventHandler(this.View_InPlaceEditFinished);
      e.View.InPlaceEditStarted += new EventHandler(this.View_InPlaceEditStarted);
      e.View.InPlaceEditStarting += new CancelEventHandler(this.View_InPlaceEditStarting);
    }

    private void OnViewRemoved(object sender, GridViewEventArgs e)
    {
      e.View.InPlaceEditFinished -= new InPlaceEditFinishedEventHandler(this.View_InPlaceEditFinished);
      e.View.InPlaceEditStarted -= new EventHandler(this.View_InPlaceEditStarted);
      e.View.InPlaceEditStarting -= new CancelEventHandler(this.View_InPlaceEditStarting);
      if (e.View.Window == null)
        return;
      this.Focus();
      e.View.Window.Parent = (Control) null;
      this.Focus();
    }

    private void Core_HeaderStyleChanged(object sender, EventArgs e)
    {
      if (this.IsUpdating)
        return;
      this.UpdateViews();
    }

    private void Core_RowHeightChanged(object sender, RowHeightChangedEventArgs e)
    {
      if (this.Core.Rows.Updating || this.IsUpdating)
        return;
      this.InvalidateAllViews();
      this.UpdateViews();
    }

    private void Core_ColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e)
    {
      if (this.Core.Rows.Updating || this.IsUpdating)
        return;
      this.InvalidateAllViews();
      this.UpdateViews();
    }

    private void Core_CellSelectionAnchorChanged(object sender, CellEventArgs e)
    {
      if (this.InputHandler.DragSelectBehavior != DragSelectBehavior.MoveSelectionAnchor || !(e.Cell != (Cell) null) || this.ActiveView == null)
        return;
      this.ActiveView.ScrollInView(e.Cell);
    }

    private void Core_SelectionChanged(object sender, GridSelectionChangedEventArgs e)
    {
      this.InvalidateRange(e.OldSelection);
      this.InvalidateRange(e.NewSelection);
      foreach (Cell subsumedCell in this.Core.Cells.GetSubsumedCells())
      {
        Range range = e.OldSelection;
        if (!range.Contains(subsumedCell.Row, subsumedCell.Column))
        {
          range = e.NewSelection;
          if (!range.Contains(subsumedCell.Row, subsumedCell.Column))
            continue;
        }
        this.InvalidateCell(subsumedCell.ParentCell);
      }
    }

    private void Rows_SelectionChanged(object sender, GridIndexEventArgs e)
    {
      if (this.Rows.Updating)
        return;
      this.InvalidateRow(e.Index);
    }

    private void Columns_SelectionChanged(object sender, GridIndexEventArgs e)
    {
      if (this.Columns.Updating)
        return;
      this.InvalidateColumn(e.Index);
    }

    private void Core_CellRendererDataChanged(object sender, CellEventArgs e) => this.InvalidateCell(e.Cell);

    private void Core_CellSpanChanged(object sender, CellSpanChangedEventArgs e)
    {
      Range range1 = new Range(e.Cell.Row, e.Cell.Column, e.PreviousRowSpan, e.PreviousColulmnSpan);
      Range range2 = new Range(e.Cell.Row, e.Cell.Column, e.Cell.RowSpan, e.Cell.ColumnSpan);
      this.InvalidateRange(range1);
      this.InvalidateRange(range2);
    }

    private void Core_WholeGridSelectedChanged(object sender, EventArgs e) => this.InvalidateAllViews();

    private void Core_RowVisibleChanged(object sender, GridIndexEventArgs e)
    {
      if (this.ActiveView != null && this.ActiveView.PerformingInPlaceEdit && this.Core.ActiveCell != (Cell) null && this.Core.ActiveCell.Row >= e.Index)
        this.EndInPlaceEdit(true);
      if (this.Core.Rows.Updating || this.IsUpdating)
        return;
      this.InvalidateAllViews();
      this.UpdateViews();
    }

    private void Core_ColumnVisibleChanged(object sender, GridIndexEventArgs e)
    {
      if (this.ActiveView != null && this.ActiveView.PerformingInPlaceEdit && this.Core.ActiveCell != (Cell) null && this.Core.ActiveCell.Column >= e.Index)
        this.EndInPlaceEdit(true);
      if (this.Core.Columns.Updating || this.IsUpdating)
        return;
      this.InvalidateAllViews();
      this.UpdateViews();
    }

    private void Core_BeforeRowRemoved(object sender, GridIndexCancelEventArgs e)
    {
      if (!this.InEditInPlaceMode || !(this.Core.ActiveCell != (Cell) null) || this.Core.ActiveCell.Row < e.Index)
        return;
      this.EndInPlaceEdit(true);
    }

    private void Core_BeforeColumnRemoved(object sender, GridIndexCancelEventArgs e)
    {
      if (!this.InEditInPlaceMode || !(this.Core.ActiveCell != (Cell) null) || this.Core.ActiveCell.Column < e.Index)
        return;
      this.EndInPlaceEdit(true);
    }

    private void PrimaryWindowScrollPositionChanged(object sender, EventArgs e) => this.OnPrimaryWindowScrolled(EventArgs.Empty);

    private void View_InPlaceEditFinished(object sender, InPlaceEditFinishedEventArgs e) => this.OnInPlaceEditFinished(e);

    private void View_InPlaceEditStarted(object sender, EventArgs e) => this.OnInPlaceEditStarted(e);

    private void View_InPlaceEditStarting(object sender, CancelEventArgs e) => this.OnInPlaceEditStarting(e);
  }
}
