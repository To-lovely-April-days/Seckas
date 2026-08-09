 

using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Input;
using Utilities;

namespace Sagian.QueueEngine.Viewer
{
  public class QueueBox : UserControl
  {
    private IContainer components;
    private Sagian.QueueEngine.QueueEngine _engine;
    private ArrayList _resources;
    private bool _visualizationChanged;
    private double _scale;
    private GridParameters _gridParams;
    private ArrayList _actionBoxes;
    private ArrayList _resourceBoxes;
    private ArrayList _miscComponents;
    private ArrayList _selectableComponents;
    private Hashtable _hashedResources;
    private Hashtable _hashedContexts;
    private Hashtable _hashedActionStates;
    private Hashtable _hashedContextStates;
    private Hashtable _hashedResourceStates;
    private Point _whereToPutNextActionWithNoResource;
    internal bool _ignoreActionDuration = false;
    internal bool _sortResources = true;
    internal Color _resourceFillColor = Color.Yellow;
    internal Color _resourceBorderColor = Color.Black;
    internal Color _resourceTextColor = Color.Black;
    internal int _resourceBorderPadding = 20;
    internal Point _gridUpperLeft;
    internal bool _scaleFont = true;
    internal float _minFontSize = 6f;
    internal ShowContexts _showContexts = ShowContexts.WhenSelected;
    internal Color _actionBorderColor = Color.Black;
    internal Color _actionTextColor = Color.White;
    internal Color _selectionColor = SystemColors.Highlight;
    internal Color _runningColor = Color.Blue;
    internal Color _frontierColor = Color.Orange;
    internal Color _errorColor = Color.Red;
    internal int _resourceBoxWidth = 100;
    internal int _rowHeight = 60;
    internal int _baseCellWidth = 15;
    internal double _pixelsPerMinute = 60.0;
    internal Point _topLeft = new Point(20, 20);
    internal Point _textOffset = new Point(2, 2);
    internal int _columnSeparation = 20;
    internal int _rowSeparation = 35;
    internal bool _autoSize = false;
    internal Timer fadeTimer;
    internal ToolTip toolTip1;
    internal Size _size = new Size(0, 0);
    internal Point _zoomOffset = new Point(0, 0);
    internal int _bumpPixels = 2;
    internal int _shadowPixels = 5;
    internal int _glowPixels = 8;
    internal bool _showConnectingArcs = true;
    internal int _framesShown = 0;
    private Timer fpsTimer;
    internal int _fps;
    internal TimeSpan _timeSpanBegin = TimeSpan.MinValue;
    internal TimeSpan _timeSpanEnd = TimeSpan.MaxValue;
    internal DateTime _initialTime;
    internal bool _showRunningTime = true;
    private Image doubleBuffer = (Image) null;
    private Graphics bufferedGraphics = (Graphics) null;
    private Point startPoint;
    private Point endPoint;
    private ArrayList initialSelected;
    private bool dragging = false;
    internal bool InvertedGradient = false;
    internal TimeSpan _paintTime = TimeSpan.Zero;
    internal TimeSpan _updateTime = TimeSpan.Zero;
    internal TimeSpan _blitTime = TimeSpan.Zero;
    internal TimeSpan _cellTime = TimeSpan.Zero;

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      this.fadeTimer = new Timer(this.components);
      this.toolTip1 = new ToolTip(this.components);
      this.fpsTimer = new Timer(this.components);
      this.fadeTimer.Interval = 500;
      this.fadeTimer.Tick += new EventHandler(this.fadeTimer_Tick);
      this.toolTip1.AutomaticDelay = 200;
      this.toolTip1.AutoPopDelay = 5000;
      this.toolTip1.InitialDelay = 200;
      this.toolTip1.ReshowDelay = 40;
      this.fpsTimer.Enabled = true;
      this.fpsTimer.Interval = 1000;
      this.fpsTimer.Tick += new EventHandler(this.fpsTimer_Tick);
      this.Name = nameof (QueueBox);
      this.Size = new Size(384, 264);
      this.Resize += new EventHandler(this.QueueBox_Resize);
      this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.QueueBox_MouseUp);
      this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.QueueBox_MouseMove);
      this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.QueueBox_MouseDown);
    }

    public QueueBox()
    {
      this.InitializeComponent();
      this._visualizationChanged = true;
      this._actionBoxes = new ArrayList();
      this._resourceBoxes = new ArrayList();
      this._selectableComponents = new ArrayList();
      this._hashedResources = new Hashtable();
      this._hashedContexts = new Hashtable();
      this._miscComponents = new ArrayList();
      this._hashedActionStates = new Hashtable();
      this._hashedContextStates = new Hashtable();
      this._hashedResourceStates = new Hashtable();
      this._gridParams = new GridParameters();
      this._gridParams.Retrieve(this);
      this._scale = 1.0;
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    [DefaultValue(true)]
    public bool ShowRunningTime
    {
      get => this._showRunningTime;
      set => this._showRunningTime = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int FramesPerSecond => this._fps;

    [DefaultValue(2)]
    public int BumpPixels
    {
      get => this._bumpPixels;
      set
      {
        this._gridParams.BumpPixels = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(5)]
    public int ShadowPixels
    {
      get => this._shadowPixels;
      set
      {
        this._gridParams.ShadowPixels = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(ShowContexts.WhenSelected)]
    public ShowContexts ShowContexts
    {
      get => this._showContexts;
      set => this._showContexts = value;
    }

    [DefaultValue(8)]
    public int GlowPixels
    {
      get => this._gridParams.GlowPixels;
      set
      {
        this._gridParams.GlowPixels = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(60.0)]
    public double PixelsPerMinute
    {
      get => this._gridParams.PixelsPerMinute;
      set
      {
        this._gridParams.PixelsPerMinute = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(6.0)]
    public float MinimumFontSizeInPoints
    {
      get => this._minFontSize;
      set => this._minFontSize = value;
    }

    [DefaultValue(true)]
    public bool ShowConnectingArcs
    {
      get => this._showConnectingArcs;
      set
      {
        this._showConnectingArcs = value;
        this.InvalidateMe();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int ResourceCount => this._resources == null ? 0 : this._resources.Count;

    [DefaultValue(true)]
    public bool ScaleFont
    {
      get => this._scaleFont;
      set => this._scaleFont = value;
    }

    protected bool ShouldSerializeColorError() => this.ColorError != Color.Red;

    public Color ColorError
    {
      get => this._errorColor;
      set
      {
        this._errorColor = value;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeTopLeftPaint() => this.TopLeftPaint != new Point(20, 20);

    public Point TopLeftPaint
    {
      get => this._topLeft;
      set
      {
        this._topLeft = value;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeColorResourceFill() => this.ColorResourceFill != Color.Yellow;

    public Color ColorResourceFill
    {
      get => this._resourceFillColor;
      set
      {
        this._resourceFillColor = value;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeColorResourceBorder() => this.ColorResourceBorder != Color.Black;

    public Color ColorResourceBorder
    {
      get => this._resourceBorderColor;
      set
      {
        this._resourceBorderColor = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(20)]
    public int ResourceBorderPadding
    {
      get => this._gridParams.ResourceBorderPadding;
      set
      {
        this._gridParams.ResourceBorderPadding = value;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeColorActionBorder() => this.ColorActionBorder != Color.Black;

    public Color ColorActionBorder
    {
      get => this._actionBorderColor;
      set
      {
        this._actionBorderColor = value;
        this.InvalidateEngine();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Sagian.QueueEngine.QueueEngine Engine
    {
      get => this._engine;
      set
      {
        this._engine = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(false)]
    public bool IgnoreActionDuration
    {
      get => this._ignoreActionDuration;
      set
      {
        this._ignoreActionDuration = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(true)]
    public bool SortResources
    {
      get => this._sortResources;
      set
      {
        this._sortResources = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(35)]
    public int RowSeparationPixels
    {
      get => this._gridParams.RowSeparation;
      set
      {
        this._gridParams.RowSeparation = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(20)]
    public int ColumnSeparationPixels
    {
      get => this._gridParams.ColumnSeparation;
      set
      {
        this._gridParams.ColumnSeparation = value;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeBaseCellSize() => this.BaseCellSize != new Size(15, 60);

    public Size BaseCellSize
    {
      get => new Size(this._gridParams.BaseCellWidth, this._gridParams.RowHeight);
      set
      {
        this._gridParams.BaseCellWidth = value.Width;
        this._gridParams.RowHeight = value.Height;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeColorSelection() => this.ColorSelection != SystemColors.Highlight;

    public Color ColorSelection
    {
      get => this._selectionColor;
      set
      {
        this._selectionColor = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(100)]
    public int ResourceBoxWidthPixels
    {
      get => this._gridParams.ResourceBoxWidth;
      set
      {
        this._gridParams.ResourceBoxWidth = value;
        this.InvalidateEngine();
      }
    }

    [DefaultValue(1.0)]
    public double Scale
    {
      get => this._scale;
      set
      {
        this._scale = value;
        this.InvalidateEngine();
      }
    }

    protected bool ShouldSerializeZoomOffset() => this.ZoomOffset != new Point(0, 0);

    public Point ZoomOffset
    {
      get => this._zoomOffset;
      set
      {
        this._zoomOffset = value;
        this.InvalidateEngine();
      }
    }

    public event SelectionChangedHandler SelectionChanged;

    public event ActionFocusHandler ActionGotFocus;

    public event ResourceFocusHandler ResourceGotFocus;

    public event ActionFocusHandler ActionLostFocus;

    public event ResourceFocusHandler ResourceLostFocus;

    private void DoResourceLostFocus(object focus)
    {
      if (this.ResourceLostFocus == null)
        return;
      this.ResourceLostFocus(this, focus);
    }

    private void DoActionLostFocus(Sagian.QueueEngine.Action focus)
    {
      if (this.ActionLostFocus == null)
        return;
      this.ActionLostFocus(this, focus);
    }

    private void DoResourceGotFocus(object focus)
    {
      if (this.ResourceGotFocus == null)
        return;
      this.ResourceGotFocus(this, focus);
    }

    private void DoActionGotFocus(Sagian.QueueEngine.Action focus)
    {
      if (this.ActionGotFocus == null)
        return;
      this.ActionGotFocus(this, focus);
    }

    private void DoSelectionChanged()
    {
      if (this.SelectionChanged == null)
        return;
      this.SelectionChanged(this, (EventArgs) null);
    }

    public void InvalidateEngine()
    {
      this.InvalidateMe();
      this._visualizationChanged = true;
    }

    public ArrayList GetSelectedActions()
    {
      ArrayList selectedActions = new ArrayList();
      foreach (ActionBox actionBox in this._actionBoxes)
      {
        if (actionBox.CurrentState == SelectionState.Selected)
          selectedActions.Add((object) actionBox.Action);
      }
      return selectedActions;
    }

    public void SetSelectedActions(IList list)
    {
      foreach (ContextInfo hashedContext in this._hashedContexts)
        hashedContext.Visible = false;
      foreach (ActionBox actionBox in this._actionBoxes)
      {
        if (list.Contains((object) actionBox.Action))
        {
          actionBox.CurrentState = SelectionState.Selected;
          if (actionBox.Cells[0].Panel.ContextInfo != null)
            actionBox.Cells[0].Panel.ContextInfo.Visible = true;
        }
        else
          actionBox.CurrentState = SelectionState.Normal;
      }
      this.InvalidateMe();
    }

    public ArrayList GetSelectedResources()
    {
      ArrayList selectedResources = new ArrayList();
      foreach (ResourceBox resourceBox in this._resourceBoxes)
      {
        if (resourceBox.CurrentState == SelectionState.Selected)
          selectedResources.Add(resourceBox.Resource);
      }
      return selectedResources;
    }

    public void SetSelectedResources(IList list)
    {
      foreach (ResourceBox resourceBox in this._resourceBoxes)
      {
        if (list.Contains(resourceBox.Resource))
          resourceBox.CurrentState = SelectionState.Selected;
        else
          resourceBox.CurrentState = SelectionState.Normal;
      }
      this.InvalidateMe();
    }

    public void LimitTimeFrame() => this.LimitTimeFrame(TimeSpan.MinValue, TimeSpan.MaxValue);

    public void LimitTimeFrame(TimeSpan spanBegin, TimeSpan spanEnd)
    {
      this._timeSpanBegin = spanBegin;
      this._timeSpanEnd = spanEnd;
      foreach (ActionBox actionBox in this._actionBoxes)
      {
        actionBox.Active = true;
        if (actionBox.StartTime - this._initialTime > this._timeSpanEnd)
          actionBox.Active = false;
        if (actionBox.StartTime - this._initialTime + actionBox.Action.TimeEstimate < this._timeSpanBegin)
          actionBox.Active = false;
      }
      this.InvalidateMe();
    }

    public void SelectAll()
    {
      this.SelectAllActions();
      this.SelectAllResources();
    }

    public void SelectAllActions()
    {
      foreach (SelectableBox actionBox in this._actionBoxes)
        actionBox.CurrentState = SelectionState.Selected;
    }

    public void SelectAllResources()
    {
      foreach (SelectableBox actionBox in this._actionBoxes)
        actionBox.CurrentState = SelectionState.Selected;
    }

    public void ZoomDefault() => this.ZoomToBoxes((ArrayList) null);

    public void ZoomToAll()
    {
      this.NormalizeZoom();
      ArrayList zoom = new ArrayList();
      foreach (SelectableBox selectableComponent in this._selectableComponents)
      {
        if (selectableComponent.Active)
          zoom.Add((object) selectableComponent);
      }
      this.ZoomToBoxes(zoom);
    }

    public void ZoomToActions(IList list, bool includeResources)
    {
      this.NormalizeZoom();
      ArrayList zoom = new ArrayList();
      foreach (ActionBox actionBox in this._actionBoxes)
      {
        if (list.Contains((object) actionBox.Action))
          zoom.Add((object) actionBox);
      }
      if (includeResources)
      {
        foreach (ResourceBox resourceBox in this._resourceBoxes)
          zoom.Add((object) resourceBox);
      }
      this.ZoomToBoxes(zoom);
    }

    public void ZoomToSelectedItems()
    {
      this.NormalizeZoom();
      ArrayList zoom = new ArrayList();
      foreach (SelectableBox selectableComponent in this._selectableComponents)
      {
        if (selectableComponent.CurrentState == SelectionState.Selected)
          zoom.Add((object) selectableComponent);
      }
      this.ZoomToBoxes(zoom);
    }

    private void NormalizeZoom()
    {
      if (this._scale == 1.0 && !(this._zoomOffset != this._topLeft))
        return;
      this._scale = 1.0;
      this._zoomOffset = this._topLeft;
      this.UpdateContents();
    }

    private void ZoomToBoxes(ArrayList zoom)
    {
      if (zoom == null || zoom.Count == 0)
      {
        this._zoomOffset = new Point(0, 0);
        this._scale = 1.0;
        this.InvalidateEngine();
      }
      else
      {
        Rectangle r1 = ((Box) zoom[0]).Bounds;
        ActionBox actionBox1 = (ActionBox) null;
        ActionBox actionBox2 = (ActionBox) null;
        foreach (Box box in zoom)
        {
          if ((actionBox1 == null || box.Bounds.X < actionBox1.Bounds.X) && box is ActionBox)
            actionBox1 = (ActionBox) box;
          if ((actionBox2 == null || box.Bounds.Y < actionBox2.Bounds.Y) && box is ActionBox)
            actionBox2 = (ActionBox) box;
          r1 = RectUtils.Merge(r1, box.Bounds);
        }
        int num1 = (int) ((double) this._topLeft.X * this._scale) + this.AutoScrollMargin.Width;
        int num2 = (int) ((double) this._topLeft.Y * this._scale) + this.AutoScrollMargin.Height;
        r1.X -= num1;
        r1.Y -= num2;
        r1.Width += num1 * 2;
        r1.Height += num2 * 2;
        this._scale = Math.Min((double) this.Width / (double) r1.Width, (double) this.Height / (double) r1.Height);
        this.UpdateContents();
        if (actionBox1 != null)
          this._zoomOffset.X = this.FindActionWithUniqueID(actionBox1.UniqueID).Bounds.X - this._topLeft.X / 2;
        if (actionBox2 != null)
          this._zoomOffset.Y = this.FindActionWithUniqueID(actionBox2.UniqueID).Bounds.Y - this._topLeft.Y / 2;
        this.ScrollTo(this._zoomOffset);
        this.InvalidateMe();
      }
    }

    private ActionBox FindActionWithUniqueID(int uid)
    {
      foreach (ActionBox actionBox in this._actionBoxes)
      {
        if (actionBox.UniqueID == uid)
          return actionBox;
      }
      return (ActionBox) null;
    }

    internal static Color ColorizeWithoutWhite(int ci) => DistributedColors.Colorize(ci);

    private int CalculateXAxisWidth(Sagian.QueueEngine.Action a)
    {
      int num = (int) (a.TimeEstimate.TotalMinutes * this._pixelsPerMinute);
      return this._ignoreActionDuration ? this._baseCellWidth : this._baseCellWidth + num;
    }

    private int GetResourceRowNumber(object res)
    {
      for (int index = 0; index < this._resources.Count; ++index)
      {
        if (this._resources[index].Equals(res))
          return index;
      }
      return -1;
    }

    private bool ConflictExists(Sagian.QueueEngine.Action a1, ArrayList aList)
    {
      foreach (Sagian.QueueEngine.Action a in aList)
      {
        if (this.Conflict(a1, a))
          return true;
      }
      return false;
    }

    private bool Conflict(Sagian.QueueEngine.Action a1, Sagian.QueueEngine.Action a2)
    {
      foreach (object resource in a1.Resources)
      {
        if (a2.Resources.Contains(resource))
          return true;
      }
      return false;
    }

    internal void AddAction(Sagian.QueueEngine.Action currentAction, int uniqueID)
    {
      ActionBox box = new ActionBox(new Rectangle(0, 0, 0, 0));
      int num1 = this._gridUpperLeft.X;
      DateTime dateTime = this._initialTime;
      foreach (object resource in currentAction.Resources)
      {
        if (this._hashedResources.ContainsKey(resource))
        {
          ActionBox hashedResource = (ActionBox) this._hashedResources[resource];
          int num2 = hashedResource.Cells[0].Bounds.X + hashedResource.Cells[0].Bounds.Width;
          if (num2 > num1)
          {
            num1 = num2;
            dateTime = hashedResource.EndTime;
          }
        }
      }
      int x1 = num1 + this._columnSeparation;
      foreach (object resource in currentAction.Resources)
        this._hashedResources[resource] = (object) box;
      Point p1 = new Point(0, 0);
      Point p2 = new Point(0, 0);
      int xaxisWidth = this.CalculateXAxisWidth(currentAction);
      ArrayList arrayList = new ArrayList();
      Rectangle bounds;
      if (currentAction.Resources.Count == 0)
      {
        Cell cell = new Cell(new Rectangle(this._whereToPutNextActionWithNoResource, new Size(xaxisWidth, this._rowHeight)));
        this._whereToPutNextActionWithNoResource.Y += this._rowHeight + this._rowSeparation;
        cell.Resource = (object) null;
        cell.Panel = new ContextPanel(cell, this._columnSeparation, this._rowSeparation);
        p1 = RectUtils.UpperLeft(cell.Panel.Bounds);
        p2 = RectUtils.LowerRight(cell.Panel.Bounds);
        arrayList.Add((object) cell);
      }
      else
      {
        int y1 = this._gridUpperLeft.Y;
        int num3 = 0;
        for (int index = 0; index < this._resources.Count; ++index)
        {
          if (currentAction.Resources.Contains(this._resources[index]))
          {
            int rowHeight = this._rowHeight;
            int y2 = y1 + (this._rowHeight + this._rowSeparation) * index;
            for (; index + 1 < this._resources.Count && currentAction.Resources.Contains(this._resources[index + 1]); ++index)
              rowHeight += this._rowHeight + this._rowSeparation;
            Cell cell = new Cell(new Rectangle(x1, y2, xaxisWidth, rowHeight))
            {
              Resource = this._resources[index]
            };
            cell.Panel = new ContextPanel(cell, this._columnSeparation, this._rowSeparation);
            if (num3 == 0)
            {
              p1 = RectUtils.UpperLeft(cell.Panel.Bounds);
              p2 = RectUtils.LowerRight(cell.Panel.Bounds);
            }
            else
            {
              ref Point local1 = ref p1;
              int x2 = p1.X;
              bounds = cell.Panel.Bounds;
              int left = bounds.Left;
              int num4 = Math.Min(x2, left);
              local1.X = num4;
              ref Point local2 = ref p1;
              int y3 = p1.Y;
              bounds = cell.Panel.Bounds;
              int top = bounds.Top;
              int num5 = Math.Min(y3, top);
              local2.Y = num5;
              ref Point local3 = ref p2;
              int x3 = p2.X;
              bounds = cell.Panel.Bounds;
              int right = bounds.Right;
              int num6 = Math.Max(x3, right);
              local3.X = num6;
              ref Point local4 = ref p2;
              int y4 = p2.Y;
              bounds = cell.Panel.Bounds;
              int bottom = bounds.Bottom;
              int num7 = Math.Max(y4, bottom);
              local4.Y = num7;
            }
            arrayList.Add((object) cell);
            ++num3;
          }
        }
      }
      box.Bounds = RectUtils.FromPoints(p1, p2);
      Cell[] cellArray = new Cell[arrayList.Count];
      for (int index = 0; index < arrayList.Count; ++index)
        cellArray[index] = (Cell) arrayList[index];
      box.Cells = cellArray;
      ContextInfo ci = (ContextInfo) null;
      if (currentAction.Context != null)
      {
        if (this._hashedContexts.ContainsKey((object) currentAction.Context))
        {
          ci = (ContextInfo) this._hashedContexts[(object) currentAction.Context];
          ci.GradientBounds = RectUtils.Merge(ci.GradientBounds, box.Bounds);
        }
        else
        {
          ci = new ContextInfo(currentAction.Context);
          ci.GradientBounds = box.Bounds;
          ci.UniqueID = this._hashedContexts.Keys.Count;
          this._hashedContexts[(object) currentAction.Context] = (object) ci;
        }
      }
      foreach (Cell cell in box.Cells)
      {
        cell.Parent = box;
        cell.Panel.ContextInfo = ci;
        ref Size local5 = ref this._size;
        int width = this._size.Width;
        bounds = cell.Panel.Bounds;
        int val2_1 = bounds.Right + 1;
        int num8 = Math.Max(width, val2_1);
        local5.Width = num8;
        ref Size local6 = ref this._size;
        int height = this._size.Height;
        bounds = cell.Panel.Bounds;
        int val2_2 = bounds.Bottom + 1;
        int num9 = Math.Max(height, val2_2);
        local6.Height = num9;
      }
      box.Action = currentAction;
      box.Text = currentAction.Description;
      box.Font = this.Font;
      box.TextOffset = this._textOffset;
      box.TextColor = this._actionTextColor;
      box.MainColor = Color.FromArgb(80, Color.DodgerBlue);
      box.BorderColor = this._actionBorderColor;
      box.UniqueID = uniqueID;
      box.StartTime = dateTime;
      box.Active = true;
      if (dateTime - this._initialTime > this._timeSpanEnd)
        box.Active = false;
      if (dateTime - this._initialTime + currentAction.TimeEstimate < this._timeSpanBegin)
        box.Active = false;
      if (this._hashedActionStates.ContainsKey((object) currentAction))
      {
        ActionStateInfo hashedActionState = (ActionStateInfo) this._hashedActionStates[(object) currentAction];
        box.CurrentState = hashedActionState.SelectionState;
        box.UniqueID = hashedActionState.UniqueID;
      }
      else
        this.StoreActionState(box);
      if (ci != null)
      {
        if (this._hashedContextStates.ContainsKey((object) ci.Context))
        {
          ContextStateInfo hashedContextState = (ContextStateInfo) this._hashedContextStates[(object) ci.Context];
          ci.UniqueID = hashedContextState.UniqueID;
          ci.Visible = hashedContextState.Visible;
        }
        else
          this.StoreContextState(ci);
        ci.Color = QueueBox.ColorizeWithoutWhite(ci.UniqueID);
      }
      this._actionBoxes.Add((object) box);
      this._selectableComponents.Add((object) box);
      box.Initialize(this);
    }

    public void Clear()
    {
      this._selectableComponents.Clear();
      this._miscComponents.Clear();
      this._resourceBoxes.Clear();
      this._actionBoxes.Clear();
      this._hashedResources.Clear();
      this._hashedContexts.Clear();
      this._size = new Size(0, 0);
      this._hashedActionStates.Clear();
      this._hashedContextStates.Clear();
      this._hashedResourceStates.Clear();
    }

    internal void UpdateContents()
    {
      this._initialTime = DateTime.Now;
      DateTime now = DateTime.Now;
      this._gridParams.Apply(this, this._scale);
      foreach (ActionBox actionBox in this._actionBoxes)
        this.StoreActionState(actionBox);
      foreach (ContextInfo ci in (IEnumerable) this._hashedContexts.Values)
        this.StoreContextState(ci);
      foreach (ResourceBox resourceBox in this._resourceBoxes)
        this.StoreResourceState(resourceBox);
      if (this._engine == null)
        return;
      this._gridUpperLeft = this._topLeft;
      this._whereToPutNextActionWithNoResource = this._gridUpperLeft;
      this._resources = this._engine.CurrentResources;
      if (this._sortResources)
        this._resources.Sort((IComparer) new ToStringNoCaseCompare());
      this._selectableComponents.Clear();
      this._miscComponents.Clear();
      this._resourceBoxes.Clear();
      this._actionBoxes.Clear();
      this._hashedResources.Clear();
      this._hashedContexts.Clear();
      this._size = new Size(0, 0);
      if (this._resources.Count > 0)
      {
        int width = this._resourceBoxWidth + this._resourceBorderPadding * 2;
        int height = this._resourceBorderPadding * 2 + this._resources.Count * this._rowHeight + (this._resources.Count - 1) * this._rowSeparation;
        BorderBox borderBox = new BorderBox(new Rectangle(this._gridUpperLeft.X, this._gridUpperLeft.Y, width, height));
        borderBox.MainColor = this._resourceBorderColor;
        this._miscComponents.Add((object) borderBox);
        this._size.Width = borderBox.Width + 1;
        this._size.Height = borderBox.Height + 1;
        this._gridUpperLeft.X += this._resourceBorderPadding;
        this._gridUpperLeft.Y += this._resourceBorderPadding;
        for (int index = 0; index < this._resources.Count; ++index)
        {
          object resource = this._resources[index];
          ResourceBox res = new ResourceBox(new Rectangle(this._gridUpperLeft.X, this._gridUpperLeft.Y, this._resourceBoxWidth, this._rowHeight), resource);
          res.MainColor = this._resourceFillColor;
          res.Text = resource.ToString();
          res.TextOffset = this._textOffset;
          res.Font = this.Font;
          res.Resource = resource;
          res.UniqueID = index;
          if (this._hashedResourceStates.ContainsKey(res.Resource))
          {
            ResourceStateInfo hashedResourceState = (ResourceStateInfo) this._hashedResourceStates[resource];
            res.UniqueID = hashedResourceState.UniqueID;
            res.CurrentState = hashedResourceState.SelectionState;
          }
          else
            this.StoreResourceState(res);
          this._resourceBoxes.Add((object) res);
          this._selectableComponents.Add((object) res);
          this._gridUpperLeft.Y += this._rowHeight + this._rowSeparation;
        }
        this._gridUpperLeft = new Point(this._topLeft.X + width + this._columnSeparation, this._topLeft.Y + this._resourceBorderPadding);
        this._whereToPutNextActionWithNoResource = new Point(this._topLeft.X + this._resourceBorderPadding, this._topLeft.Y + height + this._rowSeparation);
      }
      ArrayList currentActions = this._engine.CurrentActions;
      if (currentActions.Count > 0)
      {
        for (int index = 0; index < currentActions.Count; ++index)
          this.AddAction((Sagian.QueueEngine.Action) currentActions[index], index);
      }
      if (this._autoSize && (this.Width != this._size.Width || this.Height != this._size.Height))
        this.Size = new Size(this._size.Width + this._columnSeparation, this._size.Height + this._rowSeparation);
      if (!this._autoSize && this.AutoScroll)
      {
        this.HScroll = this._size.Width > this.Width;
        this.VScroll = this._size.Height > this.Height;
        this.AutoScrollMinSize = new Size(this._size.Width, this._size.Height);
      }
      else
      {
        this.HScroll = false;
        this.VScroll = false;
      }
      foreach (SelectableBox selectableComponent in this._selectableComponents)
        selectableComponent.PaintBounds = selectableComponent.CalculatePaintBounds(this);
      this._visualizationChanged = false;
      this._updateTime += DateTime.Now - now;
    }

    public void InvalidateMe() => this.Invalidate();

    public void InvalidateMe(Rectangle rect) => this.Invalidate(rect);

    protected override void OnPaintBackground(PaintEventArgs e)
    {
      if (this._visualizationChanged)
      {
        this.UpdateContents();
        this._visualizationChanged = false;
      }
      DateTime now1 = DateTime.Now;
      if (this.doubleBuffer == null || this.doubleBuffer.Width != this.Width || this.doubleBuffer.Height != this.Height)
      {
        if (this.doubleBuffer != null)
        {
          this.bufferedGraphics.Dispose();
          this.doubleBuffer.Dispose();
          this.bufferedGraphics = (Graphics) null;
          this.doubleBuffer = (Image) null;
        }
        if (this.Width != 0 && this.Height != 0)
        {
          this.doubleBuffer = (Image) new Bitmap(this.Width, this.Height, e.Graphics);
          this.bufferedGraphics = Graphics.FromImage(this.doubleBuffer);
        }
      }
      Graphics g = this.bufferedGraphics == null ? e.Graphics : this.bufferedGraphics;
      g.Clear(Color.White);
      Point autoScrollPosition = this.AutoScrollPosition;
      Rectangle rectangle1 = new Rectangle(-autoScrollPosition.X, -autoScrollPosition.Y, this.Width, this.Height);
      foreach (Box miscComponent in this._miscComponents)
        miscComponent.Draw(g, autoScrollPosition, this);
      foreach (SelectableBox selectableComponent in this._selectableComponents)
      {
        if (selectableComponent.Active && (rectangle1.Contains(selectableComponent.PaintBounds) || rectangle1.IntersectsWith(selectableComponent.PaintBounds)))
          selectableComponent.Draw(g, autoScrollPosition, this);
      }
      if (this.dragging)
      {
        Rectangle rectangle2 = RectUtils.FromPoints(this.startPoint, this.endPoint);
        g.DrawRectangle(new Pen((Brush) new SolidBrush(Color.DarkGray), 1f), rectangle2.X + autoScrollPosition.X, rectangle2.Y + autoScrollPosition.Y, rectangle2.Width, rectangle2.Height);
      }
      DateTime now2 = DateTime.Now;
      if (this.doubleBuffer != null)
        e.Graphics.DrawImage(this.doubleBuffer, 0, 0);
      this._blitTime += DateTime.Now - now2;
      this._paintTime += DateTime.Now - now1;
      ++this._framesShown;
    }

    public void ScrollTo(Point p) => this.AutoScrollPosition = new Point(p.X, p.Y);

    internal void DeselectAll()
    {
      foreach (Box selectableComponent in this._selectableComponents)
        selectableComponent.Deselect(this, this.AutoScrollPosition);
    }

    internal void FadeAll()
    {
      foreach (Box selectableComponent in this._selectableComponents)
        selectableComponent.Fade(this, this.AutoScrollPosition);
      this.InvalidateMe();
    }

    internal void NormalizeAll()
    {
    }

    internal void SelectActionsUsingResource(object o1)
    {
      foreach (Box selectableComponent in this._selectableComponents)
        selectableComponent.SelectActionsUsingResource(this, this.AutoScrollPosition, o1);
    }

    internal void ToggleSelectActionsUsingResource(object o1)
    {
      foreach (Box selectableComponent in this._selectableComponents)
        selectableComponent.ToggleSelectActionsUsingResource(this, this.AutoScrollPosition, o1);
    }

    private ArrayList GetSelectedComponents()
    {
      ArrayList selectedComponents = new ArrayList();
      foreach (SelectableBox selectableComponent in this._selectableComponents)
      {
        if (selectableComponent.CurrentState == SelectionState.Selected)
          selectedComponents.Add((object) selectableComponent);
      }
      return selectedComponents;
    }

    private void QueueBox_MouseDown(object sender, MouseEventArgs e)
    {
      Point mouse = new Point(e.X - this.AutoScrollPosition.X, e.Y - this.AutoScrollPosition.Y);
      foreach (ContextInfo contextInfo in (IEnumerable) this._hashedContexts.Values)
        contextInfo.Visible = false;
      bool flag = false;
      foreach (Box selectableComponent in this._selectableComponents)
        flag = flag || selectableComponent.TestMouseDown(this.AutoScrollPosition, mouse, this);
      foreach (ResourceBox resourceBox in this._resourceBoxes)
      {
        if (resourceBox.HasFocus)
        {
          if (resourceBox.CurrentState == SelectionState.Selected)
            this.SelectActionsUsingResource(resourceBox.Resource);
          this.fadeTimer.Start();
          break;
        }
      }
      if (e.Button == MouseButtons.Left)
      {
        this.startPoint = mouse;
        this.endPoint = mouse;
        this.initialSelected = this.GetSelectedComponents();
      }
      if (flag)
        this.DoSelectionChanged();
      this.InvalidateMe();
    }

    private void QueueBox_MouseUp(object sender, MouseEventArgs e)
    {
      bool flag = false;
      if (this.dragging && e.Button == MouseButtons.Left)
      {
        flag = true;
        this.dragging = false;
        this.DragSelect();
      }
      foreach (SelectableBox selectableComponent in this._selectableComponents)
      {
        if (selectableComponent is ActionBox && selectableComponent.CurrentState == SelectionState.Selected)
        {
          ActionBox actionBox = (ActionBox) selectableComponent;
          if (actionBox.Cells[0].Panel.ContextInfo != null)
            actionBox.Cells[0].Panel.ContextInfo.Visible = true;
        }
        if (selectableComponent.CurrentState == SelectionState.Faded)
          selectableComponent.CurrentState = SelectionState.Normal;
      }
      if (flag)
        this.DoSelectionChanged();
      this.InvalidateMe();
    }

    private Rectangle ContainingRectangle(Point p1, Point p2, Point offset)
    {
      Rectangle rectangle = RectUtils.FromPoints(RectUtils.Shift(p1, offset), RectUtils.Shift(p2, offset));
      --rectangle.X;
      --rectangle.Y;
      rectangle.Width += 2;
      rectangle.Height += 2;
      return rectangle;
    }

    private void QueueBox_MouseMove(object sender, MouseEventArgs e)
    {
      Point mouse = new Point(e.X - this.AutoScrollPosition.X, e.Y - this.AutoScrollPosition.Y);
      if (e.Button == MouseButtons.Left && (Math.Abs(this.startPoint.X - mouse.X) >= 3 || Math.Abs(this.startPoint.Y - mouse.Y) >= 3))
        this.dragging = true;
      bool flag = false;
      foreach (Box selectableComponent in this._selectableComponents)
      {
        if (selectableComponent.CheckForLoseFocus(this.AutoScrollPosition, mouse, this))
        {
          flag = true;
          if (selectableComponent is ActionBox)
            this.DoActionLostFocus(((ActionBox) selectableComponent).Action);
          else if (selectableComponent is ResourceBox)
            this.DoResourceLostFocus(((ResourceBox) selectableComponent).Resource);
        }
      }
      foreach (Box selectableComponent in this._selectableComponents)
      {
        if (selectableComponent.CheckForGetFocus(this.AutoScrollPosition, mouse, this))
        {
          flag = true;
          if (selectableComponent is ActionBox)
            this.DoActionGotFocus(((ActionBox) selectableComponent).Action);
          else if (selectableComponent is ResourceBox)
            this.DoResourceGotFocus(((ResourceBox) selectableComponent).Resource);
        }
      }
      if (this.dragging)
      {
        Point endPoint = this.endPoint;
        this.endPoint = mouse;
        this.DragSelect();
        Point autoScrollPosition = this.AutoScrollPosition;
        Point point = autoScrollPosition;
        autoScrollPosition.X = -autoScrollPosition.X;
        autoScrollPosition.Y = -autoScrollPosition.Y;
        if (e.X < 0)
          autoScrollPosition.X += e.X;
        if (e.Y < 0)
          autoScrollPosition.Y += e.Y;
        if (e.X > this.Width)
          autoScrollPosition.X += e.X - this.Width;
        if (e.Y > this.Height)
          autoScrollPosition.Y += e.Y - this.Height;
        this.AutoScrollPosition = autoScrollPosition;
        if (autoScrollPosition != point)
          this.InvalidateMe();
        else
          this.InvalidateMe(RectUtils.Merge(this.ContainingRectangle(this.startPoint, endPoint, this.AutoScrollPosition), this.ContainingRectangle(this.startPoint, this.endPoint, this.AutoScrollPosition)));
        flag = true;
      }
      int num = flag ? 1 : 0;
    }

    private void ChangeState(SelectableBox box, SelectionState state)
    {
      if (box.CurrentState == state)
        return;
      SelectableBox selectableBox = box;
      Point autoScrollPosition = this.AutoScrollPosition;
      int x = autoScrollPosition.X;
      autoScrollPosition = this.AutoScrollPosition;
      int y = autoScrollPosition.Y;
      Point offset = new Point(x, y);
      selectableBox.InvalidateMe(this, offset);
      box.CurrentState = state;
    }

    private void DragSelect()
    {
      Rectangle r = RectUtils.FromPoints(this.startPoint, this.endPoint);
      foreach (ContextInfo contextInfo in (IEnumerable) this._hashedContexts.Values)
        contextInfo.Visible = false;
      if (Box.CtrlKeyPressed())
      {
        foreach (SelectableBox selectableComponent in this._selectableComponents)
          this.ChangeState(selectableComponent, SelectionState.Normal);
        foreach (SelectableBox box in this.initialSelected)
          this.ChangeState(box, SelectionState.Selected);
        foreach (SelectableBox selectableComponent in this._selectableComponents)
        {
          if (selectableComponent.Contains(r))
          {
            if (this.initialSelected.Contains((object) selectableComponent))
              this.ChangeState(selectableComponent, SelectionState.Normal);
            else
              this.ChangeState(selectableComponent, SelectionState.Selected);
          }
        }
      }
      else if (Box.ShiftKeyPressed())
      {
        foreach (SelectableBox selectableComponent in this._selectableComponents)
        {
          if (selectableComponent.Contains(r))
            this.ChangeState(selectableComponent, SelectionState.Selected);
          else
            this.ChangeState(selectableComponent, SelectionState.Normal);
        }
        foreach (SelectableBox box in this.initialSelected)
          this.ChangeState(box, SelectionState.Selected);
      }
      else
      {
        foreach (SelectableBox selectableComponent in this._selectableComponents)
        {
          if (selectableComponent.Contains(r))
            this.ChangeState(selectableComponent, SelectionState.Selected);
          else
            this.ChangeState(selectableComponent, SelectionState.Normal);
        }
      }
    }

    private void fadeTimer_Tick(object sender, EventArgs e)
    {
      this.fadeTimer.Stop();
      if ((Control.MouseButtons & MouseButtons.Left) == MouseButtons.None || this.dragging)
        return;
      this.FadeAll();
      foreach (ResourceBox resourceBox in this._resourceBoxes)
      {
        if (resourceBox.CurrentState == SelectionState.Selected)
          this.SelectActionsUsingResource(resourceBox.Resource);
      }
    }

    private void QueueBox_Resize(object sender, EventArgs e) => this.InvalidateMe();

    internal void StoreActionState(ActionBox box)
    {
      ActionStateInfo actionStateInfo;
      if (this._hashedActionStates.ContainsKey((object) box.Action))
      {
        actionStateInfo = (ActionStateInfo) this._hashedActionStates[(object) box.Action];
      }
      else
      {
        actionStateInfo = new ActionStateInfo();
        this._hashedActionStates[(object) box.Action] = (object) actionStateInfo;
      }
      actionStateInfo.SelectionState = box.CurrentState;
      actionStateInfo.UniqueID = box.UniqueID;
    }

    internal void StoreContextState(ContextInfo ci)
    {
      ContextStateInfo contextStateInfo;
      if (this._hashedContextStates.ContainsKey((object) ci.Context))
      {
        contextStateInfo = (ContextStateInfo) this._hashedContextStates[(object) ci.Context];
      }
      else
      {
        contextStateInfo = new ContextStateInfo();
        this._hashedContextStates[(object) ci.Context] = (object) contextStateInfo;
      }
      contextStateInfo.UniqueID = ci.UniqueID;
      contextStateInfo.Visible = ci.Visible;
    }

    internal void StoreResourceState(ResourceBox res)
    {
      ResourceStateInfo resourceStateInfo;
      if (this._hashedResourceStates.ContainsKey(res.Resource))
      {
        resourceStateInfo = (ResourceStateInfo) this._hashedResourceStates[res.Resource];
      }
      else
      {
        resourceStateInfo = new ResourceStateInfo();
        this._hashedResourceStates[res.Resource] = (object) resourceStateInfo;
      }
      resourceStateInfo.UniqueID = res.UniqueID;
      resourceStateInfo.SelectionState = res.CurrentState;
    }

    public event EventHandler FPSChanged;

    private void fpsTimer_Tick(object sender, EventArgs e)
    {
      this._fps = this._framesShown;
      this._framesShown = 0;
      if (this.FPSChanged == null)
        return;
      this.FPSChanged((object) this, (EventArgs) null);
    }
  }
}
