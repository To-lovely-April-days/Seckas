
// Type: Sagian.Controls.TreeBase




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Designer(typeof (TreeBaseDesigner))]
  [ToolboxBitmap(typeof (TreeBase), "Tree.TreeBase.bmp")]
  public class TreeBase : ControlBase, ISupportInitialize
  {
    private BorderStyle _BorderStyle = BorderStyle.Fixed3D;
    private bool _DoubleBuffered = false;
    private bool _VariableNodeHeights = false;
    private Node _Root;
    private NodeCollection _RootNodes;
    private bool _MultiSelect = false;
    private bool _AllowDragSelect = true;
    private bool _ReadOnly = false;
    private bool _FullRowSelect = false;
    private int _NodeHeight = 18;
    private int _HalfNodeHeight = 9;
    private int _Indent = 14;
    private int _HalfIndent = 7;
    private int _TextMargin = 3;
    private int _DoubleTextMargin = 6;
    private int _PlusMinusSize = 8;
    private int _HalfPlusMinusSize = 4;
    private int _PlusMinusMargin = 2;
    private Node _FocusedNode;
    private ImageList _Images;
    private bool _HideSelection;
    private bool _AutoCheck;
    private bool _AutoEdit = true;
    private bool _HotTrack = false;
    private bool _ShowLines = true;
    private bool _ShowButtons = true;
    private bool _HorizontalGridLines = false;
    private bool _VerticalGridLines = false;
    private bool _RightClickSelect;
    private HatchStyle _LineHatchStyle = HatchStyle.Percent50;
    private Color _LineForeColor = SystemColors.ControlText;
    private Color _LineBackColor = SystemColors.Window;
    private bool SetLineBackColor = false;
    private bool _TrackScrollbars = true;
    private bool _ExtendTextIntoEmptyColumns = false;
    private int MinEditWidth;
    private TextBox _Edit;
    private Node _EditingNode = (Node) null;
    private bool _EditChanging = false;
    private Hashtable _SelectedNodes = new Hashtable();
    private Node _SelectionAnchor;
    private Point _MouseDownAt;
    private Point _DragStart;
    private Rectangle _DragRect;
    private bool _DragSelect = false;
    private Node _MouseNode;
    private int _MouseCol;
    private NodeHitTest _MouseHit;
    private Node _HotNode;
    private int _HotColumn;
    private Node _HotCheck;
    private Node _FirstVisible = (Node) null;
    private int _FirstVisibleClientOffset = 0;
    private bool _RecalcFirstVisible = true;
    private int _FirstVisibleIndex = 0;
    private SolidBrush _DefaultNodeBackBrush;
    private SolidBrush _DefaultNodeRowBrush;
    private SolidBrush _DefaultNodeTextBrush;
    private Font _DefaultNodeHotFont;
    private StringFormat _DefaultNodeFormat;
    private StringFormat _DefaultNodeFormatLeft;
    private StringFormat _DefaultNodeFormatRight;
    private StringFormat _DefaultNodeFormatCenter;
    private ThemedCheckBoxRenderer _ThemedCheckBoxes = (ThemedCheckBoxRenderer) null;
    private ThemedHeaderRenderer _ThemedHeader = (ThemedHeaderRenderer) null;
    private int _CheckSize = 13;
    private Bitmap _RowBitmap;
    protected Graphics RowGraphics;
    private int LastRowGraphicsHeight = -1;
    private int UpdateCount = 0;
    private bool _Thumbtrack = false;
    private bool ExpandingNodes = false;
    private bool _ColumnsVisible = false;
    private bool _ColumnsSizable = true;
    private TreeBase.HeaderControl _Header;
    private TreeColumnCollection _Columns;
    private bool InUpdateVirtualArea = false;
    private bool NeedToUpdateVirtualArea = false;
    private Size _VirtualArea = Size.Empty;

    public TreeBase()
    {
      this._Root = new Node(this) { Expanded = true };
      this._RootNodes = this._Root.Children;
      this._Columns = new TreeColumnCollection(this);
      this._Header = new TreeBase.HeaderControl(this);
      this.BackColor = SystemColors.Window;
      this.SetStyle(ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.UserMouse | ControlStyles.AllPaintingInWmPaint, true);
      this.CreateThemedRenderers();
    }

    protected void CreateThemedRenderers()
    {
      if (ThemedControlRenderer.OperatingSystemSupportsThemes && ThemedControlRenderer.IsThemeActive && ThemedControlRenderer.IsAppThemed)
      {
        if (this._ThemedCheckBoxes == null)
          this._ThemedCheckBoxes = new ThemedCheckBoxRenderer((Control) this);
        if (this._ThemedHeader != null)
          return;
        this._ThemedHeader = new ThemedHeaderRenderer((Control) this);
      }
      else
      {
        if (this._ThemedCheckBoxes != null)
        {
          this._ThemedCheckBoxes.Dispose();
          this._ThemedCheckBoxes = (ThemedCheckBoxRenderer) null;
        }
        if (this._ThemedHeader == null)
          return;
        this._ThemedHeader.Dispose();
        this._ThemedHeader = (ThemedHeaderRenderer) null;
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.DisposeNodeBackBrush();
        this.DisposeNodeTextBrush();
        this.DisposeNodeFormat();
        this.DisposeRowCache();
        this.DisposeNodeHotFont();
        this.DisposeNodeRowBrush();
        if (this._Edit != null)
        {
          this._Edit.Dispose();
          this._Edit = (TextBox) null;
        }
      }
      base.Dispose(disposing);
    }

    public void BeginInit() => this.BeginUpdate();

    public void EndInit() => this.EndUpdate();

    protected override CreateParams CreateParams
    {
      get
      {
        CreateParams createParams = base.CreateParams;
        switch (this._BorderStyle)
        {
          case BorderStyle.FixedSingle:
            createParams.Style |= 8388608;
            break;
          case BorderStyle.Fixed3D:
            createParams.ExStyle |= 512;
            break;
        }
        createParams.Style |= 3145728;
        return createParams;
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new string Text
    {
      get => (string) null;
      set
      {
      }
    }

    [DefaultValue(BorderStyle.Fixed3D)]
    public BorderStyle BorderStyle
    {
      get => this._BorderStyle;
      set
      {
        if (value == this._BorderStyle)
          return;
        this._BorderStyle = value;
        this.UpdateStyles();
      }
    }

    public new bool ShouldSerializeBackColor() => base.BackColor != SystemColors.Window;

    public new Color BackColor
    {
      get => base.BackColor;
      set => base.BackColor = value;
    }

    [DefaultValue(false)]
    public new bool DoubleBuffered
    {
      get => this._DoubleBuffered;
      set
      {
        if (value == this._DoubleBuffered)
          return;
        this._DoubleBuffered = value;
        this.SetStyle(ControlStyles.DoubleBuffer, this._DoubleBuffered);
      }
    }

    [DefaultValue(false)]
    public bool VariableNodeHeights
    {
      get => this._VariableNodeHeights;
      set
      {
        if (value == this._VariableNodeHeights)
          return;
        this._VariableNodeHeights = value;
        this.UpdateVirtualArea();
        this.Invalidate();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Editor(typeof (TreeNodeUIEditor), typeof (UITypeEditor))]
    public NodeCollection Nodes => this._RootNodes;

    [DefaultValue(false)]
    public bool MultiSelect
    {
      get => this._MultiSelect;
      set => this._MultiSelect = value;
    }

    [DefaultValue(true)]
    public bool AllowDragSelect
    {
      get => this._AllowDragSelect;
      set => this._AllowDragSelect = value;
    }

    [DefaultValue(false)]
    public bool ReadOnly
    {
      get => this._ReadOnly;
      set => this._ReadOnly = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsEditing => this._Edit != null && this._Edit.Visible;

    [DefaultValue(false)]
    public bool FullRowSelect
    {
      get => this._FullRowSelect;
      set
      {
        if (value == this._FullRowSelect)
          return;
        this._FullRowSelect = value;
        if (this.Updating)
          return;
        this.InvalidateSelected();
      }
    }

    [DefaultValue(18)]
    public int NodeHeight
    {
      get => this._NodeHeight;
      set
      {
        if (value == this._NodeHeight)
          return;
        this._NodeHeight = value;
        this._HalfNodeHeight = value / 2;
        this.UpdateVirtualArea();
        this.DisposeRowCache();
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(14)]
    public int Indent
    {
      get => this._Indent;
      set
      {
        if (value == this._Indent)
          return;
        this._Indent = value;
        this._HalfIndent = value / 2;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(3)]
    public int TextMargin
    {
      get => this._TextMargin;
      set
      {
        if (value == this._TextMargin)
          return;
        this._TextMargin = value;
        this._DoubleTextMargin = value * 2;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(8)]
    public int PlusMinusSize
    {
      get => this._PlusMinusSize;
      set
      {
        if (value == this._PlusMinusSize)
          return;
        this._PlusMinusSize = value;
        this._HalfPlusMinusSize = value / 2;
        this._PlusMinusMargin = value / 4;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public Node FocusedNode
    {
      get => this._FocusedNode;
      set
      {
        if (value == this._FocusedNode || !this.CanFocusedNodeChange(value))
          return;
        Node focusedNode = this._FocusedNode;
        this._FocusedNode = value;
        if (focusedNode != null)
          focusedNode.Focused = false;
        if (this._FocusedNode != null)
        {
          if (this.IsHandleCreated)
          {
            this.ScrollInView(this._FocusedNode, false);
            if (this._FocusedNode.HostedControl != null)
              this.Update();
          }
          this._FocusedNode.Focused = true;
        }
        this.OnFocusedNodeChanged(new NodeEventArgs(this._FocusedNode));
      }
    }

    [DefaultValue(null)]
    public ImageList Images
    {
      get => this._Images;
      set
      {
        if (value == this._Images)
          return;
        this._Images = value;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    public bool HideSelection
    {
      get => this._HideSelection;
      set
      {
        if (value == this._HideSelection)
          return;
        this._HideSelection = value;
        if (this.ContainsFocus || this.Updating)
          return;
        this.UpdateSelectedHostedControlColors(false);
        this.Invalidate();
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ICollection SelectedNodes => this._SelectedNodes.Keys;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Node SelectedNode => this._SelectedNodes.Count == 0 ? (Node) null : (Node) new ArrayList(this._SelectedNodes.Keys)[0];

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public int SelectedNodeCount => this._SelectedNodes.Count;

    [DefaultValue(false)]
    public bool AutoCheck
    {
      get => this._AutoCheck;
      set => this._AutoCheck = value;
    }

    [DefaultValue(true)]
    public bool AutoEdit
    {
      get => this._AutoEdit;
      set => this._AutoEdit = value;
    }

    [DefaultValue(false)]
    public bool HotTrack
    {
      get => this._HotTrack;
      set
      {
        if (value == this._HotTrack)
          return;
        this._HotTrack = value;
        Node foundNode;
        int foundOffset;
        this.FindNodeAndOffset(this._FirstVisible, this._FirstVisibleIndex, this._FirstVisibleClientOffset + this.VertScrollPos, this.VertScrollPos + this.PointToClient(Cursor.Position).Y, out foundNode, out foundOffset, out int _);
        int y = foundOffset - this.VertScrollPos;
        if (this.Updating)
          return;
        this.Invalidate(new Rectangle(0, y, this.ClientSize.Width, this.GetNodeHeight(foundNode)));
      }
    }

    [DefaultValue(true)]
    public bool ShowLines
    {
      get => this._ShowLines;
      set
      {
        if (value == this._ShowLines)
          return;
        this._ShowLines = value;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(true)]
    public bool ShowButtons
    {
      get => this._ShowButtons;
      set
      {
        if (value == this._ShowButtons)
          return;
        this._ShowButtons = value;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    public bool HorizontalGridLines
    {
      get => this._HorizontalGridLines;
      set
      {
        if (value == this._HorizontalGridLines)
          return;
        this._HorizontalGridLines = value;
        if (this.Updating)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    public bool VerticalGridLines
    {
      get => this._VerticalGridLines;
      set
      {
        if (value == this._VerticalGridLines)
          return;
        this._VerticalGridLines = value;
        if (this.Updating || !this.HaveColumns)
          return;
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    public bool RightClickSelect
    {
      get => this._RightClickSelect;
      set => this._RightClickSelect = value;
    }

    [DefaultValue(HatchStyle.Percent50)]
    public HatchStyle LineHatchStyle
    {
      get => this._LineHatchStyle;
      set
      {
        if (value == this._LineHatchStyle)
          return;
        this._LineHatchStyle = value;
        if (!this._ShowLines || this.Updating)
          return;
        this.Invalidate();
      }
    }

    public bool ShouldSerializeLineForeColor() => this._LineForeColor != SystemColors.ControlText;

    public Color LineForeColor
    {
      get => this._LineForeColor;
      set
      {
        if (!(value != this._LineForeColor))
          return;
        this._LineForeColor = value;
        if (!this._ShowLines || this.Updating)
          return;
        this.Invalidate();
      }
    }

    public bool ShouldSerializeLineBackColor() => this.SetLineBackColor;

    public void ResetLineBackColor() => this.SetLineBackColor = false;

    public Color LineBackColor
    {
      get => this.SetLineBackColor ? this._LineBackColor : this.BackColor;
      set
      {
        if (!(value != this._LineBackColor))
          return;
        this._LineBackColor = value;
        this.SetLineBackColor = true;
        if (!this._ShowLines || this.Updating)
          return;
        this.Invalidate();
      }
    }

    [Description("When true, updates the tree dynamically as the scrollbar is moved.")]
    [DefaultValue(true)]
    public bool TrackScrollbars
    {
      get => this._TrackScrollbars;
      set => this._TrackScrollbars = value;
    }

    [Description("When true, text will extend into adjacent columns for nodes that don't have text in those columns.")]
    [DefaultValue(false)]
    public bool ExtendTextIntoEmptyColumns
    {
      get => this._ExtendTextIntoEmptyColumns;
      set
      {
        if (this._ExtendTextIntoEmptyColumns == value)
          return;
        this._ExtendTextIntoEmptyColumns = value;
        this.Invalidate();
      }
    }

    protected TextBox Edit
    {
      get
      {
        if (this._Edit == null)
        {
          this._Edit = new TextBox();
          this._Edit.Visible = false;
          this._Edit.Parent = (Control) this;
          this._Edit.Leave += new EventHandler(this.EditLeave);
          this._Edit.KeyDown += new KeyEventHandler(this.EditKeyDown);
          this._Edit.KeyPress += new KeyPressEventHandler(this.EditKeyPress);
          this._Edit.TextChanged += new EventHandler(this.Edit_TextChanged);
        }
        return this._Edit;
      }
    }

    private void EditLeave(object sender, EventArgs e) => this.CommitEdit();

    private void EditKeyPress(object sender, KeyPressEventArgs e)
    {
      switch (e.KeyChar)
      {
        case '\r':
          e.Handled = true;
          break;
        case '\u001B':
          e.Handled = true;
          break;
      }
    }

    private void EditKeyDown(object sender, KeyEventArgs e)
    {
      switch (e.KeyCode)
      {
        case Keys.Return:
          e.Handled = true;
          this.CommitEdit();
          break;
        case Keys.Escape:
          e.Handled = true;
          this.CancelEdit();
          break;
      }
    }

    private void AutoSizeEdit()
    {
      using (Graphics graphics = this._Edit.CreateGraphics())
      {
        StringFormat genericTypographic = StringFormat.GenericTypographic;
        this._Edit.Width = Math.Max(this.MinEditWidth, 20 + (int) graphics.MeasureString(this._Edit.Text, this._Edit.Font, this.ClientSize.Width - this._Edit.Left - 20, genericTypographic).Width);
      }
    }

    private void Edit_TextChanged(object sender, EventArgs e) => this.AutoSizeEdit();

    protected bool CanEditNode(Node n)
    {
      if (this.ReadOnly)
        return false;
      CancelNodeEventArgs e = new CancelNodeEventArgs(n);
      this.OnNodeEditing(e);
      return !e.Cancel;
    }

    public void MakeNodeVisible(Node n)
    {
      this.ExpandToNode(n);
      this.ScrollInView(n, false);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public Node EditingNode
    {
      get => this._EditingNode;
      set
      {
        if (value == this._EditingNode)
          return;
        if (this._EditingNode != null)
          this.CancelEdit();
        this._EditingNode = value;
        if (this._EditingNode != null)
          this.EditNode(this._EditingNode);
        this.OnEditingNodeChanged(new NodeEventArgs(this._EditingNode));
      }
    }

    public event NodeEventHandler EditingNodeChanged;

    protected virtual void OnEditingNodeChanged(NodeEventArgs e)
    {
      if (this.EditingNodeChanged == null)
        return;
      this.EditingNodeChanged((object) this, e);
    }

    public void EditNode(Node n)
    {
      if (n == this._EditingNode || n == null || !this.CanEditNode(n))
        return;
      this.EditingNode = (Node) null;
      this._EditChanging = true;
      try
      {
        this.MakeNodeVisible(n);
        n.Focused = true;
        Rectangle rectangle = this.NodeRectangle(n, NodeHitTest.Caption);
        rectangle.Inflate(2 - this._TextMargin, 2 - this._TextMargin);
        rectangle.Y -= 3;
        rectangle.X -= 3;
        --rectangle.Height;
        TextBox edit = this.Edit;
        edit.SetBounds(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
        edit.Font = this.Font;
        edit.BackColor = this.BackColor;
        edit.ForeColor = this.ForeColor;
        edit.Text = "";
        edit.Text = n.Text;
        edit.SelectAll();
        this.AutoSizeEdit();
        this.MinEditWidth = rectangle.Width;
        edit.Visible = true;
        edit.Focus();
        this.EditingNode = n;
      }
      finally
      {
        this._EditChanging = false;
      }
    }

    public void CancelEdit()
    {
      if (this._EditChanging || this._Edit == null || !this._Edit.Visible)
        return;
      this._EditChanging = true;
      try
      {
        this.Edit.Hide();
        this.Focus();
        this.EditingNode = (Node) null;
      }
      finally
      {
        this._EditChanging = false;
      }
    }

    public void CommitEdit()
    {
      if (this._EditChanging || this._Edit == null || !this._Edit.Visible)
        return;
      this._EditChanging = true;
      try
      {
        Node editingNode = this._EditingNode;
        NodeTextEventArgs e = new NodeTextEventArgs(editingNode, this.Edit.Text);
        this.OnNodeEdited(e);
        editingNode.Text = e.NewText;
        this.InvalidateNode(editingNode);
      }
      finally
      {
        this._EditChanging = false;
      }
      this.CancelEdit();
    }

    protected Size NodeCaptionSize(Graphics g, Node node)
    {
      Size size = Size.Round(g.MeasureString(node.Text, this.GetNodeFont(node, 0), new PointF(0.0f, 0.0f), this.GetNodeFormat(node, 0)));
      if (size.Height == 0)
        size.Height = this.Font.Height;
      else
        size.Height -= 4;
      size.Width += this._DoubleTextMargin;
      size.Height += this._DoubleTextMargin;
      return size;
    }

    protected Size NodeCaptionSize(Node node)
    {
      using (Graphics graphics = this.CreateGraphics())
        return this.NodeCaptionSize(graphics, node);
    }

    protected internal int NodeCaptionWidth(Node node) => this.NodeCaptionSize(node).Width;

    public Rectangle NodeRectangle(Node node, NodeHitTest area) => this.NodeRectangle(node, area, -1);

    public int GetNodeHeight(Node node) => this.VariableNodeHeights && node != null ? node.Height : this.NodeHeight;

    private int GetHalfNodeHeight(Node n) => this.VariableNodeHeights && n != null ? n.Height / 2 : this._HalfNodeHeight;

    public Rectangle NodeRectangle(Node node, NodeHitTest area, int columnIndex)
    {
      if (node == null)
        return Rectangle.Empty;
      Point location = new Point(node.Level * this._Indent - this.HorzScrollPos, -this.VertScrollPos);
      if (!this.ShowButtons)
        location.X -= this._Indent;
      Node firstVisible;
      int clientOffset;
      this.GetFirstVisible(out firstVisible, out clientOffset, out int _);
      location.Y = clientOffset;
      for (; firstVisible != null; firstVisible = this.NextVisible(firstVisible))
      {
        int nodeHeight = this.GetNodeHeight(firstVisible);
        if (node == firstVisible)
        {
          switch (area)
          {
            case NodeHitTest.Nowhere:
              return new Rectangle(0, location.Y, this.ClientSize.Width, nodeHeight);
            case NodeHitTest.PlusMinus:
              location.X = location.X - this.Indent + (this.Indent - this._PlusMinusSize) / 2;
              location.Y += (nodeHeight - this._PlusMinusSize) / 2;
              return new Rectangle(location, new Size(this._PlusMinusSize, this._PlusMinusSize));
            case NodeHitTest.Icon:
              if (!node.HasImage)
                return Rectangle.Empty;
              if (node.HasCheck)
                location.X += this._CheckSize + 4;
              location.Y += (nodeHeight - node.Image.Height) / 2;
              return new Rectangle(location, node.Image.Size);
            case NodeHitTest.Caption:
              Size size = this.NodeCaptionSize(node);
              location.X += (node.HasImage ? Math.Max(node.Image.Width, this._Indent) : 0) + (node.HasCheck ? this._CheckSize + 4 : 0);
              location.Y += (nodeHeight - size.Height) / 2;
              return new Rectangle(location, size);
            case NodeHitTest.Check:
              if (!node.HasCheck)
                return Rectangle.Empty;
              location.X += 2;
              location.Y += (nodeHeight - this._CheckSize) / 2;
              return new Rectangle(location, new Size(this._CheckSize, this._CheckSize));
            case NodeHitTest.Item:
              if (columnIndex < 0 || columnIndex >= this.Columns.Count)
                return Rectangle.Empty;
              if (!this.HaveColumns)
                return new Rectangle(0, location.Y, this.ClientSize.Width, nodeHeight);
              location.X = -this.HorzScrollPos;
              for (int index = 0; index < columnIndex; ++index)
                location.X += this._Columns[index].Width;
              return new Rectangle(location.X, location.Y, this.NodeColumnWidth(node, columnIndex), nodeHeight);
            default:
              return Rectangle.Empty;
          }
        }
        else
        {
          location.Y += nodeHeight;
          if (location.Y > this.ClientSize.Height)
            break;
        }
      }
      return Rectangle.Empty;
    }

    protected bool CheckRectangleContains(int nodeX, int nodeY, int x, int y, int nodeHeight)
    {
      nodeX += 2;
      return x >= nodeX && x <= nodeX + this._CheckSize && y >= nodeY && y <= nodeY + nodeHeight;
    }

    protected bool PlusMinusRectangleContains(int nodeX, int nodeY, int x, int y, int nodeHeight)
    {
      int num = this._PlusMinusSize + 2;
      nodeX -= this._Indent - (this._Indent - num) / 2;
      return x >= nodeX && x <= nodeX + num && y >= nodeY && y <= nodeY + nodeHeight;
    }

    public NodeHitTest HitTest(int x, int y, out Node hitNode, out int columnIndex) => this.HitTest(x, y, out hitNode, out columnIndex, out Point _);

    public NodeHitTest HitTest(
      int x,
      int y,
      out Node hitNode,
      out int columnIndex,
      out Point nodeCoordinatePoint)
    {
      hitNode = (Node) null;
      nodeCoordinatePoint = Point.Empty;
      columnIndex = 0;
      if (!this.ClientRectangle.Contains(x, y))
        return NodeHitTest.Nowhere;
      x += this.HorzScrollPos;
      Node firstVisible;
      int clientOffset;
      for (this.GetFirstVisible(out firstVisible, out clientOffset, out int _); firstVisible != null; firstVisible = this.NextVisible(firstVisible))
      {
        int nodeHeight = this.GetNodeHeight(firstVisible);
        if (y - clientOffset < nodeHeight)
        {
          hitNode = firstVisible;
          int nodeX = firstVisible.Level * this._Indent;
          if (!this.ShowButtons)
            nodeX -= this._Indent;
          if (x < nodeX)
            return this.ShowButtons && firstVisible.HasChildren && this.PlusMinusRectangleContains(nodeX, clientOffset, x, y, nodeHeight) ? NodeHitTest.PlusMinus : NodeHitTest.Nowhere;
          if (firstVisible.HasCheck)
          {
            if (this.CheckRectangleContains(nodeX, clientOffset, x, y, nodeHeight))
              return NodeHitTest.Check;
            nodeX += this._CheckSize + 4;
          }
          Size size = this.NodeCaptionSize(firstVisible);
          if (firstVisible.HasImage)
            nodeX += firstVisible.Image.Width;
          if (x < nodeX)
            return NodeHitTest.Icon;
          if (x < nodeX + 2)
            return NodeHitTest.Nowhere;
          nodeCoordinatePoint = new Point(x - nodeX, y - clientOffset);
          if (x < nodeX + 2 + size.Width)
          {
            columnIndex = 0;
            return NodeHitTest.Caption;
          }
          if (this.HaveColumns)
          {
            if (x >= 0)
            {
              for (int index = 0; index < this._Columns.Count; ++index)
              {
                TreeColumn column = this._Columns[index];
                if (x < column.Width)
                {
                  columnIndex = index;
                  return NodeHitTest.Item;
                }
                x -= column.Width;
              }
            }
            columnIndex = -1;
            return NodeHitTest.Nowhere;
          }
          columnIndex = -1;
          return NodeHitTest.Nowhere;
        }
        clientOffset += nodeHeight;
        if (clientOffset >= this.ClientSize.Height)
          break;
      }
      return NodeHitTest.Nowhere;
    }

    protected void InvalidateSelected()
    {
      if (this.Updating || !this.IsHandleCreated)
        return;
      foreach (Node key in (IEnumerable) this._SelectedNodes.Keys)
        this.Invalidate(this.NodeRectangle(key, NodeHitTest.Nowhere));
    }

    public void InvalidateNode(Node node)
    {
      if (this.Updating || !this.IsHandleCreated)
        return;
      this.Invalidate(this.NodeRectangle(node, NodeHitTest.Nowhere));
    }

    public void InvalidateFromNode(Node node)
    {
      if (this.Updating || !this.IsHandleCreated)
        return;
      Rectangle rectangle = this.NodeRectangle(node, NodeHitTest.Nowhere);
      this.Invalidate(new Rectangle(0, rectangle.Top, this.Width, this.Height - rectangle.Top));
    }

    public event NodeEventHandler NodeSelected;

    public event NodeEventHandler NodeDeselected;

    public event CancelNodeEventHandler FocusedNodeChanging;

    public event NodeEventHandler FocusedNodeChanged;

    public event CancelNodeEventHandler NodeSelectionChanging;

    public event NodeEventHandler NodeSelectionChanged;

    public event CancelNodeEventHandler NodeEditing;

    public event NodeTextEventHandler NodeEdited;

    public event CancelNodeEventHandler NodeCheckStateChanging;

    public event NodeEventHandler NodeCheckStateChanged;

    public event CancelNodeEventHandler NodeExpandedChanging;

    public event NodeEventHandler NodeExpandedChanged;

    public event NodeEventHandler NodeAdded;

    public event NodeEventHandler NodeRemoved;

    public event NodeClickEventHandler NodeClick;

    public event NodeClickEventHandler NodeDoubleClick;

    public event HeaderClickEventHandler HeaderClick;

    public event TreeColumnEventHandler ColumnResized;

    public event EventHandler ScrollPositionChanged;

    public event NodeEventHandler NodeTextChanged;

    public event NodeTextEventHandler NodeTextChanging;

    public event NodeItemEventHandler NodeItemTextChanged;

    public event NodeItemEventHandler NodeItemAdded;

    protected virtual void OnNodeSelected(NodeEventArgs e)
    {
      if (this.NodeSelected == null)
        return;
      this.NodeSelected((object) this, e);
    }

    protected virtual void OnNodeDeselected(NodeEventArgs e)
    {
      if (this.NodeDeselected == null)
        return;
      this.NodeDeselected((object) this, e);
    }

    protected virtual void OnFocusedNodeChanging(CancelNodeEventArgs e)
    {
      if (this.FocusedNodeChanging == null)
        return;
      this.FocusedNodeChanging((object) this, e);
    }

    protected virtual void OnFocusedNodeChanged(NodeEventArgs e)
    {
      if (this.FocusedNodeChanged == null)
        return;
      this.FocusedNodeChanged((object) this, e);
    }

    protected virtual void OnNodeSelectionChanging(CancelNodeEventArgs e)
    {
      if (this.NodeSelectionChanging == null)
        return;
      this.NodeSelectionChanging((object) this, e);
    }

    protected virtual void OnNodeSelectionChanged(NodeEventArgs e)
    {
      if (this.NodeSelectionChanged == null)
        return;
      this.NodeSelectionChanged((object) this, e);
    }

    protected virtual void OnNodeEditing(CancelNodeEventArgs e)
    {
      if (this.NodeEditing == null)
        return;
      this.NodeEditing((object) this, e);
    }

    protected virtual void OnNodeEdited(NodeTextEventArgs e)
    {
      if (this.NodeEdited == null)
        return;
      this.NodeEdited((object) this, e);
    }

    protected virtual void OnNodeCheckStateChanging(CancelNodeEventArgs e)
    {
      if (this.NodeCheckStateChanging == null)
        return;
      this.NodeCheckStateChanging((object) this, e);
    }

    protected virtual void OnNodeCheckStateChanged(NodeEventArgs e)
    {
      if (this.NodeCheckStateChanged == null)
        return;
      this.NodeCheckStateChanged((object) this, e);
    }

    protected virtual void OnNodeExpandedChanging(CancelNodeEventArgs e)
    {
      if (this.NodeExpandedChanging == null)
        return;
      this.NodeExpandedChanging((object) this, e);
    }

    protected virtual void OnNodeExpandedChanged(NodeEventArgs e)
    {
      if (this.NodeExpandedChanged == null)
        return;
      this.NodeExpandedChanged((object) this, e);
    }

    protected virtual void OnNodeAdded(NodeEventArgs e)
    {
      if (this.NodeAdded == null)
        return;
      this.NodeAdded((object) this, e);
    }

    protected virtual void OnNodeRemoved(NodeEventArgs e)
    {
      if (this.NodeRemoved == null)
        return;
      this.NodeRemoved((object) this, e);
    }

    protected virtual void OnNodeClick(NodeClickEventArgs e)
    {
      if (this.NodeClick == null)
        return;
      this.NodeClick((object) this, e);
    }

    protected virtual void OnNodeDoubleClick(NodeClickEventArgs e)
    {
      if (this.NodeDoubleClick == null)
        return;
      this.NodeDoubleClick((object) this, e);
    }

    protected virtual void OnColumnResized(TreeColumnEventArgs e)
    {
      if (this.ColumnResized == null)
        return;
      this.ColumnResized((object) this, e);
    }

    protected virtual void OnColumnMouseResized(TreeColumnEventArgs e) => this.OnColumnResized(e);

    protected virtual void OnScrollPositionChanged(EventArgs e)
    {
      if (this.ScrollPositionChanged == null)
        return;
      this.ScrollPositionChanged((object) this, e);
    }

    protected virtual void OnNodeTextChanged(NodeEventArgs e)
    {
      if (this.NodeTextChanged == null)
        return;
      this.NodeTextChanged((object) this, e);
    }

    protected virtual void OnNodeTextChanging(NodeTextEventArgs e)
    {
      if (this.NodeTextChanging == null)
        return;
      this.NodeTextChanging((object) this, e);
    }

    protected virtual void OnNodeItemTextChanged(NodeItemEventArgs e)
    {
      if (this.NodeItemTextChanged == null)
        return;
      this.NodeItemTextChanged((object) this, e);
    }

    protected virtual void OnNodeItemAdded(NodeItemEventArgs e)
    {
      if (this.NodeItemAdded == null)
        return;
      this.NodeItemAdded((object) this, e);
    }

    internal bool CanSelectionChange(Node n)
    {
      CancelNodeEventArgs e = new CancelNodeEventArgs(n);
      this.OnNodeSelectionChanging(e);
      return !e.Cancel;
    }

    internal void SelectedChanged(Node n)
    {
      if (n.Selected)
      {
        if (!this.MultiSelect)
          this.ClearSelected();
        this._SelectedNodes[(object) n] = (object) null;
        this.OnNodeSelected(new NodeEventArgs(n));
      }
      else if (this._SelectedNodes.ContainsKey((object) n))
      {
        this._SelectedNodes.Remove((object) n);
        this.OnNodeDeselected(new NodeEventArgs(n));
      }
      this.UpdateHostedControlColors(n, this.ContainsFocus);
      this.OnNodeSelectionChanged(new NodeEventArgs(n));
    }

    public void UpdateHostedControlTabIndicies()
    {
      Node firstChild = this._Root.FirstChild;
      int num = 0;
      while (firstChild != null)
      {
        if (firstChild.HostedControl != null)
          firstChild.HostedControl.TabIndex = num;
        ++num;
      }
    }

    public event CancelNodeEventHandler NodeHostedControlUpdateColors;

    protected virtual void OnNodeHostedControlUpdateColors(CancelNodeEventArgs e)
    {
      if (this.NodeHostedControlUpdateColors == null)
        return;
      this.NodeHostedControlUpdateColors((object) this, e);
    }

    public void UpdateAllHostedControlColors()
    {
      bool containsFocus = this.ContainsFocus;
      for (Node node = this._Root.FirstChild; node != null; node = this.NextVisible(node))
      {
        if (node.HostedControl != null)
          this.UpdateHostedControlColors(node, containsFocus);
      }
    }

    public void UpdateSelectedHostedControlColors(bool focused)
    {
      foreach (Node key in (IEnumerable) this._SelectedNodes.Keys)
      {
        if (key.HostedControl != null)
          this.UpdateHostedControlColors(key, focused);
      }
    }

    public virtual void UpdateHostedControlColors(Node n, bool focused)
    {
      if (n.HostedControl == null)
        return;
      Color nodeBackColor = this.GetNodeBackColor(n, focused);
      Color nodeTextColor = this.GetNodeTextColor(n, focused, 0);
      if (nodeBackColor == n.HostedControl.BackColor && nodeTextColor == n.HostedControl.ForeColor)
        return;
      CancelNodeEventArgs e = new CancelNodeEventArgs(n);
      this.OnNodeHostedControlUpdateColors(e);
      if (e.Cancel)
        return;
      n.SetHostedControlColors(focused, nodeBackColor, nodeTextColor);
    }

    public void SelectNode(Node n)
    {
      if (n == null)
        return;
      if (this.MultiSelect && (Control.ModifierKeys & Keys.Shift) == Keys.Shift)
      {
        if (this._SelectionAnchor != null)
        {
          Node selectionAnchor = this._SelectionAnchor;
          this.ClearSelectedNodes();
          Node node1;
          Node node2;
          if (selectionAnchor.OverallIndex < n.OverallIndex)
          {
            node1 = selectionAnchor;
            node2 = n;
          }
          else
          {
            node1 = n;
            node2 = selectionAnchor;
          }
          for (; node1 != null && node1 != node2; node1 = this.Next(node1))
            node1.Selected = true;
          node2.Selected = true;
        }
        else
        {
          this._SelectionAnchor = n;
          n.Selected = true;
        }
      }
      else if (this.MultiSelect && (Control.ModifierKeys & Keys.Control) == Keys.Control)
      {
        n.Selected = !n.Selected;
      }
      else
      {
        if (n.Selected)
          return;
        this.ClearSelected();
        n.Selected = true;
        this._SelectionAnchor = n;
      }
    }

    protected void ClearSelectedNodes()
    {
      foreach (Node node in new ArrayList(this._SelectedNodes.Keys))
        node.Selected = false;
    }

    public void ClearSelected()
    {
      this._SelectionAnchor = (Node) null;
      this.ClearSelectedNodes();
    }

    public void ClearSelected(NodeCollection nodes)
    {
      if (nodes == null)
        return;
      ArrayList arrayList = new ArrayList(nodes.Owner.TotalChildCount);
      arrayList.AddRange((ICollection) nodes);
      for (int index = 0; index < arrayList.Count; ++index)
      {
        Node node = (Node) arrayList[index];
        if (node == this._SelectionAnchor)
          this._SelectionAnchor = (Node) null;
        node.Selected = false;
        arrayList.AddRange((ICollection) node.Children);
      }
    }

    public void SelectNodes(Rectangle r)
    {
      Node node = this._Root.FirstChild;
      int num = -this.VertScrollPos;
      using (Graphics graphics = this.CreateGraphics())
      {
        for (; node != null; node = this.NextVisible(node))
        {
          int nodeHeight = this.GetNodeHeight(node);
          if (num > r.Bottom)
            break;
          int x = node.Level * this._Indent;
          Size size = this.NodeCaptionSize(graphics, node);
          size.Width += (node.HasImage ? node.Image.Width : 0) + (node.HasCheck ? this._CheckSize + 4 : 0);
          int y = num + (nodeHeight - size.Height) / 2;
          if (new Rectangle(x, y, size.Width, size.Height).IntersectsWith(r))
            node.Selected = true;
          num += nodeHeight;
        }
      }
    }

    internal bool CanCheckStateChange(Node n)
    {
      CancelNodeEventArgs e = new CancelNodeEventArgs(n);
      this.OnNodeCheckStateChanging(e);
      return !e.Cancel;
    }

    internal void CheckStateChanged(Node n) => this.OnNodeCheckStateChanged(new NodeEventArgs(n));

    protected void ToggleSelectedChecks()
    {
      CheckState checkState = CheckState.Unchecked;
      bool flag = false;
      foreach (Node key in (IEnumerable) this._SelectedNodes.Keys)
      {
        if (!flag)
        {
          this.CheckNode(key);
          checkState = key.CheckState;
          flag = true;
        }
        else
          key.CheckState = checkState;
      }
    }

    public void CheckNode(Node n)
    {
      if (n == null)
        return;
      n.CheckState = n.CheckState == CheckState.Unchecked ? CheckState.Checked : CheckState.Unchecked;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      Point nodeCoordinatePoint = Point.Empty;
      if (e.Button == MouseButtons.Left)
      {
        this._MouseDownAt = new Point(e.X, e.Y);
        this.Focus();
        this._MouseHit = this.HitTest(e.X, e.Y, out this._MouseNode, out this._MouseCol, out nodeCoordinatePoint);
        switch (this._MouseHit)
        {
          case NodeHitTest.Nowhere:
          case NodeHitTest.Item:
            if (this.FullRowSelect && this._MouseNode != null)
            {
              this.SelectNode(this._MouseNode);
              this._MouseNode.Focused = true;
              if (this.AutoCheck && this._MouseNode.HasCheck)
                this.CheckNode(this._MouseNode);
            }
            else
            {
              this.FocusedNode = (Node) null;
              this._SelectionAnchor = (Node) null;
              if (!this.MultiSelect || (Control.ModifierKeys & Keys.Control) == Keys.None)
                this.ClearSelected();
            }
            if (this.MultiSelect && this.AllowDragSelect)
            {
              this._DragStart = new Point(e.X, e.Y);
              this._DragRect = new Rectangle(e.X, e.Y, 0, 0);
              this._DragSelect = true;
              break;
            }
            break;
          case NodeHitTest.PlusMinus:
            this.SelectNode(this._MouseNode);
            this._MouseNode.Expanded = !this._MouseNode.Expanded;
            this._MouseNode.Focused = true;
            break;
          case NodeHitTest.Icon:
            this.SelectNode(this._MouseNode);
            this._MouseNode.Focused = true;
            break;
          case NodeHitTest.Caption:
            if (this._MouseNode == this.FocusedNode && this._MouseNode.Selected)
            {
              if (this._AutoEdit && e.Clicks == 1)
              {
                NativeMethods.SetTimer(this.Handle, 1, (uint) SystemInformation.DoubleClickTime, IntPtr.Zero);
                break;
              }
              NativeMethods.KillTimer(this.Handle, 1);
              break;
            }
            this.SelectNode(this._MouseNode);
            this._MouseNode.Focused = true;
            break;
          case NodeHitTest.Check:
            this.SelectNode(this._MouseNode);
            this._MouseNode.Focused = true;
            this.CheckNode(this._MouseNode);
            this.InvalidateHotCheck();
            break;
        }
      }
      else if (e.Button == MouseButtons.Right && this.RightClickSelect)
      {
        this._MouseDownAt = new Point(e.X, e.Y);
        this.Select();
        this._MouseHit = this.HitTest(e.X, e.Y, out this._MouseNode, out this._MouseCol, out nodeCoordinatePoint);
        switch (this._MouseHit)
        {
          case NodeHitTest.Nowhere:
            if (this.FullRowSelect && this._MouseNode != null)
            {
              this.SelectNode(this._MouseNode);
              this._MouseNode.Focused = true;
              break;
            }
            this.FocusedNode = (Node) null;
            if (!this.MultiSelect || (Control.ModifierKeys & Keys.Control) == Keys.None)
            {
              this.ClearSelected();
              break;
            }
            break;
          case NodeHitTest.PlusMinus:
          case NodeHitTest.Icon:
          case NodeHitTest.Caption:
          case NodeHitTest.Check:
          case NodeHitTest.Item:
            this.SelectNode(this._MouseNode);
            this._MouseNode.Focused = true;
            break;
        }
      }
      if (this._MouseNode != null && nodeCoordinatePoint != Point.Empty)
        this._MouseNode.HitNodeContents(new MouseEventArgs(e.Button, e.Clicks, nodeCoordinatePoint.X, nodeCoordinatePoint.Y, e.Delta));
      base.OnMouseDown(e);
    }

    protected override void OnClick(EventArgs e)
    {
      base.OnClick(e);
      if (this._MouseNode == null)
        return;
      if ((this._MouseHit == NodeHitTest.Caption || this._MouseHit == NodeHitTest.Icon) && this.AutoCheck && this._MouseNode.HasCheck)
        this.CheckNode(this._MouseNode);
      this.OnNodeClick(new NodeClickEventArgs(this._MouseNode, this._MouseCol, this._MouseHit));
    }

    protected override void OnDoubleClick(EventArgs e)
    {
      base.OnDoubleClick(e);
      NativeMethods.KillTimer(this.Handle, 1);
      if (this._MouseNode != null)
      {
        if (this._MouseNode.HasChildren && (this._MouseHit == NodeHitTest.Caption || this._MouseHit == NodeHitTest.Icon || this._MouseHit == NodeHitTest.Nowhere && this.FullRowSelect))
          this._MouseNode.Expanded = !this._MouseNode.Expanded;
        this.OnNodeDoubleClick(new NodeClickEventArgs(this._MouseNode, this._MouseCol, this._MouseHit));
      }
      this._MouseHit = NodeHitTest.Nowhere;
    }

    protected void InvalidateHotNode()
    {
      if (this.Updating || this._HotNode == null)
        return;
      if (this._HotColumn > 0)
        this.Invalidate(this.NodeRectangle(this._HotNode, NodeHitTest.Item, this._HotColumn));
      else
        this.Invalidate(this.NodeRectangle(this._HotNode, NodeHitTest.Caption));
    }

    protected void SetHotNode(Node node, int column)
    {
      if (node == this._HotNode && column == this._HotColumn)
        return;
      this.InvalidateHotNode();
      this._HotNode = node;
      this._HotColumn = column;
      this.InvalidateHotNode();
    }

    protected Node HotNode => this._HotNode;

    protected int HotColumn => this._HotColumn;

    internal Node CurrentHotNode => this._HotNode;

    protected void InvalidateHotCheck()
    {
      if (this.Updating || this._HotCheck == null)
        return;
      this.Invalidate(this.NodeRectangle(this._HotNode, NodeHitTest.Check));
    }

    protected void SetHotCheck(Node node)
    {
      if (node == this._HotCheck)
        return;
      this.InvalidateHotCheck();
      this._HotCheck = node;
      this.InvalidateHotCheck();
    }

    protected Node HotCheck => this._HotCheck;

    protected override void OnMouseMove(MouseEventArgs e)
    {
      if (e.Button != MouseButtons.None)
        NativeMethods.KillTimer(this.Handle, 1);
      if (this._DragSelect)
      {
        using (this.CreateGraphics())
        {
          this.ClearSelected();
          this.Invalidate(this._DragRect);
          this._DragRect = new Rectangle(Math.Min(e.X, this._DragStart.X), Math.Min(e.Y, this._DragStart.Y), Math.Abs(e.X - this._DragStart.X), Math.Abs(e.Y - this._DragStart.Y));
          this.SelectNodes(this._DragRect);
          this.Invalidate(this._DragRect);
          this.Update();
        }
      }
      else
        this.UpdateHotNode();
      base.OnMouseMove(e);
    }

    protected void UpdateHotNode()
    {
      if (this.Updating)
        return;
      Node hitNode = (Node) null;
      Node node = (Node) null;
      int columnIndex = -1;
      if (this.HotTrack && Control.MouseButtons == MouseButtons.None)
      {
        Point client = this.PointToClient(Cursor.Position);
        NodeHitTest nodeHitTest = this.HitTest(client.X, client.Y, out hitNode, out columnIndex, out Point _);
        if (nodeHitTest == NodeHitTest.Check && this._ThemedCheckBoxes != null)
          node = hitNode;
        if (columnIndex == 0 && nodeHitTest != NodeHitTest.Caption)
          hitNode = (Node) null;
      }
      else if (this._ThemedCheckBoxes != null)
      {
        Point client = this.PointToClient(Cursor.Position);
        if (this.HitTest(client.X, client.Y, out hitNode, out columnIndex, out Point _) == NodeHitTest.Check && this._ThemedCheckBoxes != null)
          node = hitNode;
        hitNode = (Node) null;
      }
      this.SetHotNode(hitNode, columnIndex);
      this.SetHotCheck(node);
    }

    protected void CancelRubberband()
    {
      if (this._DragSelect)
        this.Invalidate(this._DragRect);
      this._DragSelect = false;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      this.CancelRubberband();
      this.InvalidateHotCheck();
      base.OnMouseUp(e);
    }

    protected override bool IsInputKey(Keys keyData)
    {
      switch (keyData)
      {
        case Keys.Left:
        case Keys.Up:
        case Keys.Right:
        case Keys.Down:
        case Keys.Up | Keys.Shift:
        case Keys.Down | Keys.Shift:
        case Keys.Up | Keys.Control:
        case Keys.Down | Keys.Control:
          return true;
        default:
          return base.IsInputKey(keyData);
      }
    }

    private Node LastVisible
    {
      get
      {
        Node lastVisible = this._Root.LastChild;
        for (Node node = lastVisible; node != null; node = node.LastChild)
        {
          lastVisible = node;
          if (!node.Expanded)
            break;
        }
        return lastVisible;
      }
    }

    private bool FindNextSelectableControl(
      Node withinNode,
      bool mustContainFocus,
      bool forward,
      out Control controlToFocus)
    {
      controlToFocus = (Control) null;
      if (withinNode == null)
        return false;
      Control hostedControl = withinNode.HostedControl;
      if (hostedControl == null || mustContainFocus && !hostedControl.ContainsFocus)
        return false;
      Control ctl = Control.FromHandle(NativeMethods.GetFocus());
      if (hostedControl.Controls.Count > 0)
      {
        Control nextControl = hostedControl.GetNextControl(ctl, forward);
        if (nextControl != hostedControl)
          controlToFocus = nextControl;
      }
      else if (ctl != hostedControl)
        controlToFocus = hostedControl;
      return controlToFocus != null;
    }

    protected Node FindNextNodeWithControl(
      Node current,
      bool forward,
      out Control controlToFocus)
    {
      if (this.FindNextSelectableControl(current, true, forward, out controlToFocus))
        return current;
      if (forward)
      {
        for (Node nextNodeWithControl = this.NextVisible(current); nextNodeWithControl != null; nextNodeWithControl = this.NextVisible(nextNodeWithControl))
        {
          if (this.FindNextSelectableControl(nextNodeWithControl, false, forward, out controlToFocus))
            return nextNodeWithControl;
        }
        return (Node) null;
      }
      for (Node nextNodeWithControl = this.PreviousVisible(current); nextNodeWithControl != null; nextNodeWithControl = this.PreviousVisible(nextNodeWithControl))
      {
        if (this.FindNextSelectableControl(nextNodeWithControl, false, forward, out controlToFocus))
          return nextNodeWithControl;
      }
      return (Node) null;
    }

    protected override void Select(bool directed, bool forward)
    {
      if (!forward && this.ContainsFocus)
      {
        if (this.Parent != null)
        {
          this.Parent.SelectNextControl((Control) this, false, true, true, false);
          this.FocusedNode = (Node) null;
        }
        else
          this.SelectNextControl((Control) null, forward, true, true, false);
      }
      else
      {
        Control controlToFocus;
        Node nextNodeWithControl = this.FindNextNodeWithControl((Node) null, forward, out controlToFocus);
        if (nextNodeWithControl == null)
        {
          base.Select(directed, forward);
        }
        else
        {
          this.ClearSelected();
          this.SelectNode(nextNodeWithControl);
          this.FocusedNode = nextNodeWithControl;
          if (controlToFocus != null && controlToFocus.Focus())
            return;
          this.Focus();
        }
      }
    }

    protected override void OnLeave(EventArgs e)
    {
      this.InvalidateSelected();
      this.UpdateSelectedHostedControlColors(false);
      base.OnLeave(e);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
      if (!this.Focused)
      {
        switch (msg.Msg)
        {
          case 256:
            if (this.IsEditing)
            {
              switch (keyData)
              {
                case Keys.Tab:
                case Keys.Return:
                  this.CommitEdit();
                  if (keyData == Keys.Tab)
                    return base.ProcessCmdKey(ref msg, keyData);
                  break;
                case Keys.Escape:
                  this.CancelEdit();
                  break;
                default:
                  return base.ProcessCmdKey(ref msg, keyData);
              }
            }
            else
            {
              Node n = (Node) null;
              switch (keyData)
              {
                case Keys.Escape:
                  if (n != null)
                  {
                    this.SelectNode(n);
                    this.FocusedNode = n;
                    if (this.FocusedNode.HostedControl == null || !this.FocusedNode.HostedControl.ContainsFocus)
                    {
                      this.Focus();
                      break;
                    }
                    break;
                  }
                  this.Focus();
                  if (this.FocusedNode != null)
                  {
                    this.FocusedNode.GiveControlFocus(true);
                    break;
                  }
                  break;
                case Keys.End:
                  int height1 = this._VirtualArea.Height;
                  Size clientSize = this.ClientSize;
                  int height2 = clientSize.Height;
                  if (height1 > height2)
                  {
                    int height3 = this._VirtualArea.Height;
                    clientSize = this.ClientSize;
                    int height4 = clientSize.Height;
                    this.ScrollTo(height3 - height4);
                  }
                  n = this.LastVisible;
                  goto case Keys.Escape;
                case Keys.Home:
                  if (this._VirtualArea.Height > this.ClientSize.Height)
                    this.ScrollTo(0);
                  n = this._Root.FirstChild;
                  goto case Keys.Escape;
                case Keys.Left:
                  n = this.HandleLeftArrowKey();
                  goto case Keys.Escape;
                case Keys.Up:
                  n = this.HandleUpArrowKey();
                  goto case Keys.Escape;
                case Keys.Right:
                  n = this.HandleRightArrowKey();
                  goto case Keys.Escape;
                case Keys.Down:
                  n = this.HandleDownArrowKey();
                  goto case Keys.Escape;
                case Keys.Up | Keys.Control:
                  n = this.HandleCtrlUpArrowKey();
                  goto case Keys.Escape;
                case Keys.Down | Keys.Control:
                  n = this.HandleCtrlDownArrowKey();
                  goto case Keys.Escape;
                default:
                  return base.ProcessCmdKey(ref msg, keyData);
              }
            }
            return true;
          case 257:
          case 258:
            switch (keyData)
            {
              case Keys.Return:
                if (this.IsEditing)
                  return true;
                break;
              case Keys.Escape:
              case Keys.Left:
              case Keys.Up:
              case Keys.Right:
              case Keys.Down:
              case Keys.Up | Keys.Control:
              case Keys.Down | Keys.Control:
                return true;
            }
            break;
        }
      }
      return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override bool ProcessDialogKey(Keys keyData)
    {
      Control controlToFocus = (Control) null;
      Node node;
      switch (keyData)
      {
        case Keys.Tab:
          node = this.FindNextNodeWithControl(this.FocusedNode, true, out controlToFocus);
          if (node == null)
            return base.ProcessDialogKey(keyData);
          this.ClearSelected();
          break;
        case Keys.Left:
          node = this.HandleLeftArrowKey();
          break;
        case Keys.Up:
          node = this.HandleUpArrowKey();
          break;
        case Keys.Right:
          node = this.HandleRightArrowKey();
          break;
        case Keys.Down:
          node = this.HandleDownArrowKey();
          break;
        case Keys.Tab | Keys.Shift:
          node = this.FindNextNodeWithControl(this.FocusedNode, false, out controlToFocus);
          if (node == null)
            return base.ProcessDialogKey(keyData);
          this.ClearSelected();
          break;
        case Keys.Up | Keys.Control:
          node = this.HandleCtrlUpArrowKey();
          break;
        case Keys.Down | Keys.Control:
          node = this.HandleCtrlDownArrowKey();
          break;
        default:
          return base.ProcessDialogKey(keyData);
      }
      if (node != null)
      {
        this.SelectNode(node);
        if (controlToFocus != null)
        {
          this.FocusedNode = node;
          this.ScrollInView(node, false);
          this.Update();
          if (!controlToFocus.Focus())
            return base.ProcessDialogKey(keyData);
        }
        else
        {
          this.Focus();
          this.FocusedNode = node;
        }
      }
      return true;
    }

    protected override void OnEnter(EventArgs e)
    {
      if (this.FocusedNode != null && this.FocusedNode.HostedControl != null)
        this.FocusedNode.GiveControlFocus(true);
      this.UpdateSelectedHostedControlColors(true);
      base.OnEnter(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
      Node firstVisible = (Node) null;
      int visibleIndex;
      switch (e.KeyCode)
      {
        case Keys.Escape:
          this.CancelRubberband();
          break;
        case Keys.Space:
          this.ToggleSelectedChecks();
          break;
        case Keys.Prior:
          if (this.FocusedNode != this._Root.FirstChild)
          {
            this.ScrollBy(-this.ClientSize.Height);
            int clientOffset;
            this.GetFirstVisible(out firstVisible, out clientOffset, out visibleIndex);
            this.ScrollBy(clientOffset);
            break;
          }
          break;
        case Keys.Next:
          Size clientSize1 = this.ClientSize;
          this.ScrollBy(clientSize1.Height);
          int vertScrollPos = this.VertScrollPos;
          int height1 = this._VirtualArea.Height;
          clientSize1 = this.ClientSize;
          int height2 = clientSize1.Height;
          int num = height1 - height2 - 1;
          if (vertScrollPos == num)
          {
            firstVisible = this.LastVisible;
            break;
          }
          int clientOffset1;
          this.GetFirstVisible(out firstVisible, out clientOffset1, out visibleIndex);
          this.ScrollBy(clientOffset1);
          break;
        case Keys.End:
          firstVisible = this.LastVisible;
          int height3 = this._VirtualArea.Height;
          Size clientSize2 = this.ClientSize;
          int height4 = clientSize2.Height;
          if (height3 > height4)
          {
            int height5 = this._VirtualArea.Height;
            clientSize2 = this.ClientSize;
            int height6 = clientSize2.Height;
            this.ScrollTo(height5 - height6);
            break;
          }
          break;
        case Keys.Home:
          firstVisible = this._Root.FirstChild;
          if (this._VirtualArea.Height > this.ClientSize.Height)
          {
            this.ScrollTo(0);
            break;
          }
          break;
        case Keys.Left:
          firstVisible = this.HandleLeftArrowKey();
          break;
        case Keys.Up:
          firstVisible = !e.Control ? this.HandleUpArrowKey() : this.HandleCtrlUpArrowKey();
          break;
        case Keys.Right:
          firstVisible = this.HandleRightArrowKey();
          break;
        case Keys.Down:
          firstVisible = !e.Control ? this.HandleDownArrowKey() : this.HandleCtrlDownArrowKey();
          break;
        case Keys.Multiply:
          if (this.FocusedNode == this._Root.FirstChild)
          {
            this.ExpandAll();
            break;
          }
          if (this.FocusedNode != null)
          {
            this.SetExpanded(this.FocusedNode, true, true);
            break;
          }
          break;
        case Keys.Add:
          if (this.FocusedNode != null)
          {
            this.FocusedNode.Expanded = true;
            break;
          }
          break;
        case Keys.Subtract:
          if (this.FocusedNode != null)
          {
            this.FocusedNode.Expanded = false;
            break;
          }
          break;
        case Keys.Divide:
          if (this.FocusedNode == this._Root.FirstChild)
          {
            this.CollapseAll();
            break;
          }
          if (this.FocusedNode != null)
          {
            this.SetExpanded(this.FocusedNode, false, true);
            break;
          }
          break;
        case Keys.F2:
          this.EditNode(this.FocusedNode);
          break;
      }
      if (firstVisible != null)
      {
        this.SelectNode(firstVisible);
        this.FocusedNode = firstVisible;
      }
      else
        base.OnKeyDown(e);
    }

    protected virtual Node HandleUpArrowKey() => this.FocusedNode == null ? this._Root.FirstChild : this.PreviousVisible(this.FocusedNode);

    protected virtual Node HandleDownArrowKey() => this.FocusedNode == null ? this._Root.FirstChild : this.NextVisible(this.FocusedNode);

    protected virtual Node HandleCtrlUpArrowKey() => this.FocusedNode == null ? this._Root.FirstChild : this.FocusedNode.PreviousSibling;

    protected virtual Node HandleCtrlDownArrowKey() => this.FocusedNode == null ? this._Root.FirstChild : this.FocusedNode.NextSibling;

    protected virtual Node HandleLeftArrowKey()
    {
      if (this.FocusedNode == null)
        return this._Root.FirstChild;
      if (this.FocusedNode.HasChildren && this.FocusedNode.Expanded)
      {
        this.FocusedNode.Expanded = false;
      }
      else
      {
        if (this.FocusedNode.Parent != this._Root)
          return this.FocusedNode.Parent;
        if (this.FocusedNode != this._Root.FirstChild)
          return this.FocusedNode.PreviousSibling;
      }
      return (Node) null;
    }

    protected virtual Node HandleRightArrowKey()
    {
      if (this.FocusedNode == null)
        return this._Root.FirstChild;
      if (!this.FocusedNode.HasChildren || this.FocusedNode.Expanded)
        return this.NextVisible(this.FocusedNode);
      this.FocusedNode.Expanded = true;
      return (Node) null;
    }

    internal void PerformNodeRemoved(Node n)
    {
      this.BeginUpdate();
      try
      {
        if (n == this._FirstVisible || this._FirstVisible != null && this.NodeVisible(n) && n.OverallIndex < this._FirstVisible.OverallIndex)
        {
          this._FirstVisible = (Node) null;
          this.FirstVisibleChanged();
        }
        this.NotifyNodeAndChildrenRemoved(n);
        if (this._FirstVisible == n)
        {
          this._FirstVisible = (Node) null;
          this.FirstVisibleChanged();
        }
      }
      finally
      {
        this.EndUpdate();
      }
      this.OnNodeRemoved(new NodeEventArgs(n));
    }

    internal void NotifyNodeAndChildrenRemoved(Node n)
    {
      Queue queue = new Queue();
      queue.Enqueue((object) n);
      while (queue.Count > 0)
      {
        Node node = (Node) queue.Dequeue();
        this.PerformNodeControlRemoved(node);
        this._SelectedNodes.Remove((object) node);
        if (this._EditingNode == node)
          this.CancelEdit();
        if (this._FocusedNode == node)
          this.FocusedNode = (Node) null;
        if (this._HotNode == node)
          this._HotNode = (Node) null;
        if (this._MouseNode == node)
          this._MouseNode = (Node) null;
        foreach (Node child in (IEnumerable) node.Children)
          queue.Enqueue((object) child);
      }
    }

    internal void PerformNodeAdded(Node n)
    {
      this.FirstVisibleChanged();
      this.PerformNodeControlAdded(n);
      int level = n.Level;
      for (Node node = this.NextVisible(n); node != null && node.Level > level; node = this.NextVisible(node))
        this.PerformNodeControlAdded(node);
      this.OnNodeAdded(new NodeEventArgs(n));
    }

    internal void PerformNodeControlAdded(Node n)
    {
      if (!this.NodeVisible(n))
        return;
      if (n.HostedControl != null)
      {
        if (n.ResizeControl)
        {
          int width = Math.Max(this._VirtualArea.Width, this.ClientSize.Width);
          n.HostedControl.SetBounds(0, 0, width, 0, BoundsSpecified.Width);
        }
        this.Controls.Add(n.HostedControl);
      }
      this.UpdateVirtualArea();
    }

    internal void PerformNodeControlRemoved(Node n)
    {
      if (n.HostedControl != null && this.Controls.Contains(n.HostedControl))
        this.Controls.Remove(n.HostedControl);
      this.UpdateVirtualArea();
    }

    internal bool CanFocusedNodeChange(Node n)
    {
      CancelNodeEventArgs e = new CancelNodeEventArgs(n);
      this.OnFocusedNodeChanging(e);
      return !e.Cancel;
    }

    internal void PerformNodeItemTextChanged(Node n, int itemIndex) => this.OnNodeItemTextChanged(new NodeItemEventArgs(n, itemIndex));

    internal void PerformNodeItemAdded(Node n, int itemIndex) => this.OnNodeItemAdded(new NodeItemEventArgs(n, itemIndex));

    internal void PerformNodeTextChanged(Node n) => this.OnNodeTextChanged(new NodeEventArgs(n));

    internal void PerformNodeTextChanging(Node n, ref string newText)
    {
      NodeTextEventArgs e = new NodeTextEventArgs(n, newText);
      this.OnNodeTextChanging(e);
      newText = e.NewText;
    }

    public void FirstVisibleChanged() => this._RecalcFirstVisible = true;

    public void GetFirstVisible(out Node firstVisible, out int clientOffset, out int visibleIndex)
    {
      if (this._RecalcFirstVisible || this._FirstVisible == null)
      {
        this.FindNodeAndOffset(this._Root.FirstChild, 0, 0, this.VertScrollPos, out this._FirstVisible, out this._FirstVisibleClientOffset, out this._FirstVisibleIndex);
        this._FirstVisibleClientOffset -= this.VertScrollPos;
        this._RecalcFirstVisible = false;
      }
      firstVisible = this._FirstVisible;
      clientOffset = this._FirstVisibleClientOffset;
      visibleIndex = this._FirstVisibleIndex;
    }

    public int GetVisibleIndex(Node node)
    {
      Node firstVisible;
      int clientOffset;
      int visibleIndex;
      for (this.GetFirstVisible(out firstVisible, out clientOffset, out visibleIndex); firstVisible != null && clientOffset < this.ClientSize.Height; firstVisible = this.NextVisible(firstVisible))
      {
        if (firstVisible == node)
          return visibleIndex;
        ++visibleIndex;
        clientOffset += this.GetNodeHeight(firstVisible);
      }
      return node.VisibleIndex;
    }

    private int GetExpandedChildrenHeights(Node n)
    {
      if (n == null)
        return 0;
      return !this.VariableNodeHeights ? n.VisibleChildCount * this.NodeHeight : n.VisibleChildHeight;
    }

    private void FindNodeAndOffset(
      Node startNode,
      int startIndex,
      int startOffset,
      int targetOffset,
      out Node foundNode,
      out int foundOffset,
      out int foundIndex)
    {
      foundNode = (Node) null;
      foundOffset = -1;
      foundIndex = 0;
      if (startNode == null)
        return;
      if (startOffset == targetOffset)
      {
        foundNode = startNode;
        foundOffset = startOffset;
        foundIndex = startIndex;
      }
      else if (startOffset < targetOffset)
        this.FindNextNodeAndOffset(startNode, startIndex, startOffset, targetOffset, out foundNode, out foundOffset, out foundIndex);
      else
        this.FindPrevNodeAndOffset(startNode, startIndex, startOffset, targetOffset, out foundNode, out foundOffset, out foundIndex);
    }

    private void FindNextNodeAndOffset(
      Node startNode,
      int startIndex,
      int startOffset,
      int targetOffset,
      out Node foundNode,
      out int foundOffset,
      out int foundIndex)
    {
      foundNode = startNode;
      foundOffset = startOffset;
      foundIndex = startIndex;
      for (int nodeHeight = this.GetNodeHeight(foundNode); foundOffset <= targetOffset - nodeHeight && foundNode != null; nodeHeight = this.GetNodeHeight(foundNode))
      {
        int num = nodeHeight + this.GetExpandedChildrenHeights(foundNode);
        if (num + foundOffset > targetOffset)
        {
          if (!foundNode.Expanded)
            break;
          foundOffset += nodeHeight;
          foundNode = foundNode.FirstChild;
          ++foundIndex;
        }
        else
        {
          foundOffset += num;
          foundIndex += foundNode.VisibleChildCount + 1;
          while (foundNode.NextSibling == null && foundNode.Parent != null)
            foundNode = foundNode.Parent;
          foundNode = foundNode.NextSibling;
        }
      }
    }

    private void FindPrevNodeAndOffset(
      Node startNode,
      int startIndex,
      int startOffset,
      int targetOffset,
      out Node foundNode,
      out int foundOffset,
      out int foundIndex)
    {
      Node node = startNode;
      int startOffset1 = startOffset;
      int startIndex1 = startIndex;
      while (startOffset1 >= targetOffset && node != null)
      {
        bool isFirst = node.IsFirst;
        node = this.PreviousNearestRelative(node);
        startOffset1 -= this.GetNodeHeight(node) + (isFirst ? 0 : this.GetExpandedChildrenHeights(node));
        startIndex1 -= 1 + (isFirst ? 0 : node.VisibleChildCount);
      }
      this.FindNextNodeAndOffset(node, startIndex1, startOffset1, targetOffset, out foundNode, out foundOffset, out foundIndex);
    }

    protected override void OnBackColorChanged(EventArgs e)
    {
      this.Invalidate();
      this.UpdateAllHostedControlColors();
      base.OnBackColorChanged(e);
    }

    protected SolidBrush DefaultNodeBackBrush
    {
      get
      {
        if (this._DefaultNodeBackBrush == null)
          this._DefaultNodeBackBrush = new SolidBrush(this.BackColor);
        return this._DefaultNodeBackBrush;
      }
    }

    protected void DisposeNodeBackBrush()
    {
      if (this._DefaultNodeBackBrush == null)
        return;
      this._DefaultNodeBackBrush.Dispose();
      this._DefaultNodeBackBrush = (SolidBrush) null;
    }

    protected Color GetNodeBackColor(Node n, bool focused)
    {
      if (n.Selected)
      {
        if (focused)
          return SystemColors.Highlight;
        if (!this.HideSelection)
          return SystemColors.InactiveCaption;
      }
      return this.BackColor;
    }

    protected Brush GetNodeBackBrush(Node n, int column)
    {
      this.DefaultNodeBackBrush.Color = this.GetNodeBackColor(n, this.ContainsFocus);
      NodeBrushEventArgs e = new NodeBrushEventArgs(n, column, (Brush) this.DefaultNodeBackBrush);
      this.OnNodeBackBrush(e);
      return e.Brush;
    }

    public event NodeBrushEventHandler NodeBackBrush;

    protected virtual void OnNodeBackBrush(NodeBrushEventArgs e)
    {
      if (this.NodeBackBrush == null)
        return;
      this.NodeBackBrush((object) this, e);
    }

    protected SolidBrush DefaultNodeRowBrush
    {
      get
      {
        if (this._DefaultNodeRowBrush == null)
          this._DefaultNodeRowBrush = new SolidBrush(this.BackColor);
        return this._DefaultNodeRowBrush;
      }
    }

    protected void DisposeNodeRowBrush()
    {
      if (this._DefaultNodeRowBrush == null)
        return;
      this._DefaultNodeRowBrush.Dispose();
      this._DefaultNodeRowBrush = (SolidBrush) null;
    }

    protected Brush GetNodeRowBrush(Node n, int column)
    {
      this.DefaultNodeRowBrush.Color = this.BackColor;
      NodeBrushEventArgs e = new NodeBrushEventArgs(n, column, (Brush) this.DefaultNodeRowBrush);
      this.OnNodeRowBrush(e);
      return e.Brush;
    }

    public event NodeBrushEventHandler NodeRowBrush;

    protected virtual void OnNodeRowBrush(NodeBrushEventArgs e)
    {
      if (this.NodeRowBrush == null)
        return;
      this.NodeRowBrush((object) this, e);
    }

    protected override void OnForeColorChanged(EventArgs e)
    {
      this.Invalidate();
      this.UpdateAllHostedControlColors();
      base.OnForeColorChanged(e);
    }

    protected SolidBrush DefaultNodeTextBrush
    {
      get
      {
        if (this._DefaultNodeTextBrush == null)
          this._DefaultNodeTextBrush = new SolidBrush(this.ForeColor);
        return this._DefaultNodeTextBrush;
      }
    }

    protected void DisposeNodeTextBrush()
    {
      if (this._DefaultNodeTextBrush == null)
        return;
      this._DefaultNodeTextBrush.Dispose();
      this._DefaultNodeTextBrush = (SolidBrush) null;
    }

    protected Color GetNodeTextColor(Node n, bool focused, int column)
    {
      if (n.IsHot && column == this._HotColumn)
        return SystemColors.HotTrack;
      if (n.Selected && (column == 0 || this.FullRowSelect))
      {
        if (focused)
          return SystemColors.HighlightText;
        if (!this.HideSelection)
          return SystemColors.InactiveCaptionText;
      }
      return this.ForeColor;
    }

    protected Brush GetNodeTextBrush(Node n, int column)
    {
      this.DefaultNodeTextBrush.Color = this.GetNodeTextColor(n, this.ContainsFocus, column);
      NodeBrushEventArgs e = new NodeBrushEventArgs(n, column, (Brush) this.DefaultNodeTextBrush);
      this.OnNodeTextBrush(e);
      return e.Brush;
    }

    public event NodeBrushEventHandler NodeTextBrush;

    protected virtual void OnNodeTextBrush(NodeBrushEventArgs e)
    {
      if (this.NodeTextBrush == null)
        return;
      this.NodeTextBrush((object) this, e);
    }

    protected override void OnFontChanged(EventArgs e)
    {
      this.DisposeNodeHotFont();
      this._Root.ClearCaptionWidth(true);
      base.OnFontChanged(e);
    }

    protected Font DefaultNodeHotFont
    {
      get
      {
        if (this._DefaultNodeHotFont == null)
          this._DefaultNodeHotFont = new Font(this.Font.FontFamily, this.Font.Size, this.Font.Style | FontStyle.Underline);
        return this._DefaultNodeHotFont;
      }
    }

    protected void DisposeNodeHotFont()
    {
      if (this._DefaultNodeHotFont == null)
        return;
      this._DefaultNodeHotFont.Dispose();
      this._DefaultNodeHotFont = (Font) null;
    }

    protected Font GetNodeFont(Node n, int column)
    {
      NodeFontEventArgs e = new NodeFontEventArgs(n, column, column != this.HotColumn || !n.IsHot ? this.Font : this.DefaultNodeHotFont);
      this.OnNodeFont(e);
      return e.Font;
    }

    public event NodeFontEventHandler NodeFont;

    protected virtual void OnNodeFont(NodeFontEventArgs e)
    {
      if (this.NodeFont == null)
        return;
      this.NodeFont((object) this, e);
    }

    protected StringFormat DefaultNodeFormat
    {
      get
      {
        if (this._DefaultNodeFormat == null)
        {
          this._DefaultNodeFormat = new StringFormat(StringFormat.GenericTypographic);
          this._DefaultNodeFormat.LineAlignment = StringAlignment.Center;
          this._DefaultNodeFormat.Trimming = StringTrimming.EllipsisCharacter;
          this._DefaultNodeFormat.FormatFlags |= StringFormatFlags.FitBlackBox | StringFormatFlags.LineLimit;
        }
        return this._DefaultNodeFormat;
      }
    }

    protected StringFormat DefaultNodeFormatLeft
    {
      get
      {
        if (this._DefaultNodeFormatLeft == null)
        {
          this._DefaultNodeFormatLeft = new StringFormat(this.DefaultNodeFormat);
          this._DefaultNodeFormatLeft.Alignment = StringAlignment.Near;
        }
        return this._DefaultNodeFormatLeft;
      }
    }

    protected StringFormat DefaultNodeFormatRight
    {
      get
      {
        if (this._DefaultNodeFormatRight == null)
        {
          this._DefaultNodeFormatRight = new StringFormat(this.DefaultNodeFormat);
          this._DefaultNodeFormatRight.Alignment = StringAlignment.Far;
        }
        return this._DefaultNodeFormatRight;
      }
    }

    protected StringFormat DefaultNodeFormatCenter
    {
      get
      {
        if (this._DefaultNodeFormatCenter == null)
        {
          this._DefaultNodeFormatCenter = new StringFormat(this.DefaultNodeFormat);
          this._DefaultNodeFormatCenter.Alignment = StringAlignment.Center;
        }
        return this._DefaultNodeFormatCenter;
      }
    }

    protected void DisposeNodeFormat()
    {
      if (this._DefaultNodeFormat != null)
      {
        this._DefaultNodeFormat.Dispose();
        this._DefaultNodeFormat = (StringFormat) null;
      }
      if (this._DefaultNodeFormatLeft != null)
      {
        this._DefaultNodeFormatLeft.Dispose();
        this._DefaultNodeFormatLeft = (StringFormat) null;
      }
      if (this._DefaultNodeFormatRight != null)
      {
        this._DefaultNodeFormatRight.Dispose();
        this._DefaultNodeFormatRight = (StringFormat) null;
      }
      if (this._DefaultNodeFormatCenter == null)
        return;
      this._DefaultNodeFormatCenter.Dispose();
      this._DefaultNodeFormatCenter = (StringFormat) null;
    }

    protected StringFormat GetNodeFormat(Node n, int column)
    {
      StringFormat format = this.DefaultNodeFormat;
      if (this.Columns.Count > column)
      {
        if (this.Columns[column].Alignment == StringAlignment.Near)
          format = this.DefaultNodeFormatLeft;
        else if (this.Columns[column].Alignment == StringAlignment.Far)
          format = this.DefaultNodeFormatRight;
        else if (this.Columns[column].Alignment == StringAlignment.Center)
          format = this.DefaultNodeFormatCenter;
      }
      format.Trimming = !this._ColumnsVisible || column >= this._Columns.Count ? StringTrimming.EllipsisCharacter : this._Columns[column].Trimming;
      NodeFormatEventArgs e = new NodeFormatEventArgs(n, column, format);
      this.OnNodeFormat(e);
      return e.Format;
    }

    public event NodeFormatEventHandler NodeFormat;

    protected virtual void OnNodeFormat(NodeFormatEventArgs e)
    {
      if (this.NodeFormat == null)
        return;
      this.NodeFormat((object) this, e);
    }

    public event NodeButtonStateEventHandler NodeButtonState;

    protected ButtonState GetNodeButtonState(Node n, int column)
    {
      ButtonState bs = ButtonState.Flat;
      CheckState checkState = n.CheckState;
      CheckStyle checkStyle = n.Parent.CheckStyle;
      if (checkState == CheckState.Indeterminate && checkStyle != CheckStyle.TriState)
        checkState = CheckState.Checked;
      switch (checkState)
      {
        case CheckState.Checked:
          bs |= ButtonState.Checked;
          break;
        case CheckState.Indeterminate:
          bs |= ButtonState.Checked | ButtonState.Inactive;
          break;
      }
      NodeButtonStateEventArgs e = new NodeButtonStateEventArgs(n, column, bs);
      if (this.NodeButtonState != null)
        this.NodeButtonState((object) this, e);
      return e.ButtonState;
    }

    protected ThemedCheckBoxRenderer.Style GetCheckBoxStyle(Node n)
    {
      if (n != this.HotCheck)
        return ThemedCheckBoxRenderer.Style.Normal;
      return Control.MouseButtons == MouseButtons.Left ? ThemedCheckBoxRenderer.Style.Pressed : ThemedCheckBoxRenderer.Style.Hot;
    }

    protected virtual void PaintPlusMinus(PaintNodeEventArgs e, int maxX)
    {
      int x = e.Origin.X + this._HalfIndent - this._HalfPlusMinusSize;
      if (x < maxX)
      {
        int nodeHeight = this.GetNodeHeight(e.Node);
        int halfNodeHeight = this.GetHalfNodeHeight(e.Node);
        if (this.ShowButtons && e.Node.HasChildren)
        {
          int num = e.Origin.Y + halfNodeHeight - this._HalfPlusMinusSize;
          if (this.ShowLines)
          {
            if (e.Node != this._Root.FirstChild)
              e.Graphics.DrawLine(e.LinesPen, x + this._HalfPlusMinusSize, e.Origin.Y, x + this._HalfPlusMinusSize, num);
            e.Graphics.DrawLine(e.LinesPen, x + this._PlusMinusSize, num + this._HalfPlusMinusSize, e.Origin.X + this._Indent, num + this._HalfPlusMinusSize);
            if (!e.Node.IsLast)
              e.Graphics.DrawLine(e.LinesPen, x + this._HalfPlusMinusSize, num + this._PlusMinusSize, x + this._HalfPlusMinusSize, e.Origin.Y + nodeHeight);
          }
          e.Graphics.DrawRectangle(SystemPens.ControlDark, x, num, this._PlusMinusSize, this._PlusMinusSize);
          Pen pen = SystemPens.ControlText;
          if (this.FullRowSelect && e.Node.Selected && this.ContainsFocus)
            pen = SystemPens.HighlightText;
          e.Graphics.DrawLine(pen, x + this._PlusMinusMargin, num + this._HalfPlusMinusSize, x + this._PlusMinusSize - this._PlusMinusMargin, num + this._HalfPlusMinusSize);
          if (!e.Node.Expanded)
            e.Graphics.DrawLine(pen, x + this._HalfPlusMinusSize, num + this._PlusMinusMargin, x + this._HalfPlusMinusSize, num + this._PlusMinusSize - this._PlusMinusMargin);
        }
        else if (this.ShowLines && (e.Node.Parent != this._Root || this.ShowButtons))
        {
          if (!this.ShowButtons)
            e.Origin.X -= this.Indent;
          if (e.Node != this._Root.FirstChild)
          {
            if (e.Node.IsLast)
              e.Graphics.DrawLine(e.LinesPen, e.Origin.X + this._HalfIndent, e.Origin.Y, e.Origin.X + this._HalfIndent, e.Origin.Y + halfNodeHeight);
            else
              e.Graphics.DrawLine(e.LinesPen, e.Origin.X + this._HalfIndent, e.Origin.Y, e.Origin.X + this._HalfIndent, e.Origin.Y + nodeHeight);
          }
          else if (this._Root.Children.Count > 1)
            e.Graphics.DrawLine(e.LinesPen, e.Origin.X + this._HalfIndent, e.Origin.Y + halfNodeHeight, e.Origin.X + this._HalfIndent, e.Origin.Y + nodeHeight);
          e.Graphics.DrawLine(e.LinesPen, e.Origin.X + this._HalfIndent, e.Origin.Y + halfNodeHeight, e.Origin.X + this._Indent, e.Origin.Y + halfNodeHeight);
          if (!this.ShowButtons)
            e.Origin.X += this._Indent;
        }
      }
      if (!this.ShowButtons)
        return;
      e.Origin.X += this._Indent;
    }

    protected virtual void PaintLines(PaintNodeEventArgs e, int maxX)
    {
      if (!this.ShowLines)
        return;
      Node parent = e.Node.Parent;
      int num = e.Origin.X - this._Indent + this._HalfIndent;
      if (!this.ShowButtons)
        num -= this._Indent;
      for (; parent != null; parent = parent.Parent)
      {
        if (!parent.IsLast && num < maxX)
          e.Graphics.DrawLine(e.LinesPen, num, e.Origin.Y, num, e.Origin.Y + this.GetNodeHeight(e.Node));
        num -= this._Indent;
      }
    }

    public event PaintNodeEventHandler PaintCheckBox;

    protected virtual void PaintCheck(PaintNodeEventArgs e, int maxX)
    {
      if (e.Node.Parent == null || e.Node.Parent.CheckStyle == CheckStyle.None)
        return;
      int y = e.Origin.Y + (this.GetNodeHeight(e.Node) - this._CheckSize) / 2;
      int x = e.Origin.X + 2;
      Rectangle rectangle = new Rectangle(x, y, this._CheckSize, this._CheckSize);
      if (x < maxX)
      {
        PaintNodeEventArgs e1 = new PaintNodeEventArgs(e.Graphics, rectangle, new Point(x, y), e.Node, e.LinesPen, e.OriginInTree, e.RowRect);
        if (this.PaintCheckBox != null)
          this.PaintCheckBox((object) this, e1);
        if (e1.PerformDefaultPaint)
        {
          CheckStyle checkStyle = e.Node.Parent.CheckStyle;
          if (this._ThemedCheckBoxes != null)
          {
            ThemedCheckBoxRenderer.Style checkBoxStyle = this.GetCheckBoxStyle(e.Node);
            if (checkStyle == CheckStyle.Radio)
              this._ThemedCheckBoxes.DrawRadioButton(e.Graphics, rectangle, checkBoxStyle, e.Node.CheckState);
            else
              this._ThemedCheckBoxes.DrawCheckBox(e.Graphics, rectangle, checkBoxStyle, e.Node.CheckState);
          }
          else
          {
            ButtonState nodeButtonState = this.GetNodeButtonState(e.Node, 0);
            if (checkStyle == CheckStyle.Radio)
              ControlPaint.DrawRadioButton(e.Graphics, rectangle, nodeButtonState);
            else
              ControlPaint.DrawCheckBox(e.Graphics, rectangle, nodeButtonState);
          }
        }
      }
      e.Origin.X += this._CheckSize + 4;
    }

    private int PaintImageCentered(Graphics g, int index, Image image, Rectangle destRect)
    {
      if (image != null)
      {
        int width1 = image.Width;
        int height1 = image.Height;
        int width2 = destRect.Width;
        int height2 = destRect.Height;
        g.DrawImage(image, new Rectangle(destRect.X, destRect.Y + (height2 - height1) / 2, Math.Min(width2, width1), Math.Min(height2, height1)), 0, 0, Math.Min(width2, width1), Math.Min(height2, height1), GraphicsUnit.Pixel);
        return width1;
      }
      if (index < 0 || this._Images == null)
        return 0;
      Size imageSize = this._Images.ImageSize;
      int width3 = imageSize.Width;
      imageSize = this._Images.ImageSize;
      int height3 = imageSize.Height;
      int width4 = destRect.Width;
      int height4 = destRect.Height;
      if (width4 < width3 || height4 < height3)
      {
        g.DrawImage(this._Images.Images[index], destRect, 0, (height4 - height3) / 2, width4, height4, GraphicsUnit.Pixel);
      }
      else
      {
        ImageList images = this._Images;
        Graphics g1 = g;
        int x = destRect.X;
        int y = destRect.Y + (height4 - height3) / 2;
        imageSize = this._Images.ImageSize;
        int width5 = imageSize.Width;
        imageSize = this._Images.ImageSize;
        int height5 = imageSize.Height;
        int index1 = index;
        images.Draw(g1, x, y, width5, height5, index1);
      }
      return width3;
    }

    private int PaintNodeImageCentered(Graphics g, Node n, int column, Rectangle destRect)
    {
      if (column == 0)
        return this.PaintImageCentered(g, n.ImageIndex, n.Image, destRect);
      NodeItem nodeItem = n.Items[column - 1];
      return this.PaintImageCentered(g, nodeItem.ImageIndex, nodeItem.Image, destRect);
    }

    protected virtual void PaintText(
      PaintNodeEventArgs e,
      Brush textBrush,
      Font f,
      SizeF size,
      StringFormat fmt,
      Rectangle RowRect)
    {
      e.Graphics.DrawString(e.Node.Text, f, textBrush, new RectangleF((float) (e.Origin.X + this._TextMargin), (float) e.Origin.Y, size.Width + 1f, (float) (RowRect.Height - 1)), fmt);
    }

    protected virtual void PaintBackground(
      PaintNodeEventArgs e,
      Rectangle RowRect,
      int firstColMaxX,
      Brush back,
      Brush row)
    {
      if (this.FullRowSelect && e.Node.Selected)
        e.Graphics.FillRectangle(back, RowRect);
      else if (this.ExtendTextIntoEmptyColumns)
        e.Graphics.FillRectangle(row, RowRect);
      else
        e.Graphics.FillRectangle(row, RowRect.Left, RowRect.Top, firstColMaxX - RowRect.Left, RowRect.Height);
    }

    protected virtual void PaintFocus(
      PaintNodeEventArgs e,
      SizeF size,
      Rectangle RowRect,
      Rectangle CaptionRect)
    {
      if (!this.ContainsFocus || !e.Node.Focused)
        return;
      Rectangle rectangle;
      if (this.FullRowSelect)
      {
        rectangle = RowRect;
      }
      else
      {
        if (e.Node.HostedControl != null || (double) size.Width <= 0.0)
          return;
        rectangle = CaptionRect;
      }
      if (rectangle.Height < 2 || rectangle.Width < 2)
        return;
      int num = this.NodeColumnWidth(e.Node, 0);
      bool flag = !this._FullRowSelect && this._ColumnsVisible && rectangle.Right >= num;
      if (flag)
        e.Graphics.SetClip(new Rectangle(RowRect.Left, RowRect.Top, num - RowRect.Left, RowRect.Height));
      try
      {
        using (Pen focusPen = this.CreateFocusPen(e.Node.Selected))
          e.Graphics.DrawRectangle(focusPen, rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1);
      }
      finally
      {
        if (flag)
          e.Graphics.ResetClip();
      }
    }

    private Pen CreateFocusPen(bool selected)
    {
      Color color = selected ? SystemColors.Highlight : SystemColors.Window;
      Color backColor = Color.Transparent;
      Color foreColor = Color.Black;
      if ((double) color.GetBrightness() <= 0.5)
      {
        backColor = foreColor;
        foreColor = Color.FromArgb((int) color.A, (int) ~color.R, (int) ~color.G, (int) ~color.B);
      }
      using (HatchBrush hatchBrush = new HatchBrush(HatchStyle.Percent50, foreColor, backColor))
        return new Pen((Brush) hatchBrush, 1f);
    }

    public event PaintNodeEventHandler PaintNode;

    public event PaintNodeEventHandler AfterPaintNode;

    protected bool ItemIsEmpty(Node node, int itemIndex)
    {
      if (node.Items.Count <= itemIndex)
        return true;
      return node.Items[itemIndex].Text == "" && node.Items[itemIndex].Image == null && node.Items[itemIndex].ImageIndex < 0;
    }

    public int NodeColumnWidth(Node node, int columnIndex)
    {
      if (!this._ColumnsVisible)
        return Math.Max(this._VirtualArea.Width, this.ClientSize.Width);
      if (!this.ExtendTextIntoEmptyColumns || columnIndex != node.Items.Count)
        return this._Columns[columnIndex].Width;
      int num = 0;
      for (int index = 0; index < columnIndex; ++index)
        num += this._Columns[index].Width;
      return Math.Max(this._VirtualArea.Width, this.ClientSize.Width) - num;
    }

    protected virtual void OnPaintNode(PaintNodeEventArgs e)
    {
      if (this.PaintNode != null)
      {
        this.PaintNode((object) this, e);
        if (!e.PerformDefaultPaint)
          return;
      }
      int nodeHeight = this.GetNodeHeight(e.Node);
      int width1 = this._VirtualArea.Width;
      Size clientSize = this.ClientSize;
      int width2 = clientSize.Width;
      int width3 = Math.Max(width1, width2);
      Rectangle RowRect = new Rectangle(-this.HorzScrollPos, e.Origin.Y, width3, this.HorizontalGridLines ? nodeHeight - 1 : nodeHeight);
      Brush nodeBackBrush1 = this.GetNodeBackBrush(e.Node, 0);
      Brush nodeRowBrush1 = this.GetNodeRowBrush(e.Node, 0);
      Brush nodeTextBrush = this.GetNodeTextBrush(e.Node, 0);
      int num1 = this.HaveColumns ? -this.HorzScrollPos + this._Columns[0].Width : width3;
      Font nodeFont = this.GetNodeFont(e.Node, 0);
      StringFormat nodeFormat = this.GetNodeFormat(e.Node, 0);
      this.PaintBackground(e, RowRect, num1, nodeBackBrush1, nodeRowBrush1);
      this.PaintLines(e, num1);
      this.PaintPlusMinus(e, num1);
      this.PaintCheck(e, num1);
      e.Origin.X += this.PaintNodeImageCentered(e.Graphics, e.Node, 0, new Rectangle(e.Origin.X, e.Origin.Y, num1 - e.Origin.X, nodeHeight));
      SizeF size1 = e.Graphics.MeasureString(e.Node.Text, nodeFont, new PointF(0.0f, 0.0f), nodeFormat);
      if (this.HaveColumns)
        size1.Width = Math.Max(0.0f, Math.Min(size1.Width, (float) (-this.HorzScrollPos + this.NodeColumnWidth(e.Node, 0) - e.Origin.X - this._DoubleTextMargin)));
      Size size2 = Size.Ceiling(size1);
      size2.Height -= 4;
      Rectangle rectangle = new Rectangle(e.Origin.X, e.Origin.Y + (nodeHeight - (size2.Height + this._DoubleTextMargin)) / 2, size2.Width + this._DoubleTextMargin, size2.Height + this._DoubleTextMargin);
      Rectangle contents;
      ref Rectangle local = ref contents;
      int x = e.Origin.X;
      int y = e.Origin.Y;
      clientSize = this.ClientSize;
      int width4 = clientSize.Width - e.Origin.X;
      int height = nodeHeight;
      local = new Rectangle(x, y, width4, height);
      NodePaintingTools npt = new NodePaintingTools(e.Graphics, contents, nodeBackBrush1, nodeRowBrush1, nodeTextBrush, nodeFormat, nodeFont);
      e.Node.PaintNodeContents(npt);
      if (npt.PerformDefaultPaint)
      {
        if (!this.FullRowSelect)
          e.Graphics.FillRectangle(nodeBackBrush1, rectangle);
        if (e.Node.HostedControl == null)
          this.PaintText(e, nodeTextBrush, nodeFont, size1, nodeFormat, RowRect);
      }
      if (this.HaveColumns)
      {
        int num2 = -this.HorzScrollPos + this._Columns[0].Width - 1;
        RectangleF[] rectangleFArray = new RectangleF[this.Columns.Count];
        for (int index = 1; index < this._Columns.Count && (!this.ExtendTextIntoEmptyColumns || index - 1 < e.Node.Items.Count); ++index)
        {
          Brush nodeBackBrush2 = this.GetNodeBackBrush(e.Node, index);
          Brush nodeRowBrush2 = this.GetNodeRowBrush(e.Node, index);
          if (this._VerticalGridLines)
          {
            e.Graphics.DrawLine(SystemPens.Control, num2, RowRect.Top, num2, RowRect.Bottom);
          }
          else
          {
            using (Pen pen = new Pen(nodeRowBrush2))
              e.Graphics.DrawLine(pen, num2, RowRect.Top, num2, RowRect.Bottom);
          }
          TreeColumn column = this._Columns[index];
          e.Graphics.FillRectangle(!this.FullRowSelect || !e.Node.Selected ? nodeRowBrush2 : nodeBackBrush2, num2 + 1, RowRect.Top, this.NodeColumnWidth(e.Node, index) - 1, RowRect.Height);
          if (index - 1 < e.Node.Items.Count)
          {
            NodeItem nodeItem = e.Node.Items[index - 1];
            RectangleF rectangleF = new RectangleF((float) (num2 + 1 + this._TextMargin), (float) RowRect.Top, (float) (this.NodeColumnWidth(e.Node, index) - this._DoubleTextMargin), (float) RowRect.Bottom);
            int num3 = this.PaintNodeImageCentered(e.Graphics, e.Node, index, new Rectangle(num2 + 3, RowRect.Top, column.Width - 3, RowRect.Height));
            rectangleF.X += (float) num3;
            rectangleF.Width -= (float) num3;
            if ((double) rectangleF.Width > 1.0)
            {
              --rectangleF.Height;
              rectangleFArray[index] = rectangleF;
            }
          }
          num2 += column.Width;
        }
        for (int column = 1; column < this._Columns.Count; ++column)
        {
          if ((double) rectangleFArray[column].Width > 1.0)
            e.Graphics.DrawString(e.Node.Items[column - 1].Text, this.GetNodeFont(e.Node, column), this.GetNodeTextBrush(e.Node, column), rectangleFArray[column], this.GetNodeFormat(e.Node, column));
        }
        if (!this.FullRowSelect)
          this.DefaultNodeBackBrush.Color = this.BackColor;
        if (!this.ExtendTextIntoEmptyColumns)
        {
          if (this._VerticalGridLines)
          {
            e.Graphics.DrawLine(SystemPens.Control, num2, RowRect.Top, num2, RowRect.Bottom);
            e.Graphics.FillRectangle((Brush) this.DefaultNodeBackBrush, num2 + 1, RowRect.Top, RowRect.Width - num2 - 1, RowRect.Height);
          }
          else
            e.Graphics.FillRectangle((Brush) this.DefaultNodeBackBrush, num2, RowRect.Top, RowRect.Width - num2, RowRect.Height);
        }
      }
      this.PaintFocus(e, size1, RowRect, rectangle);
      if (this.AfterPaintNode == null)
        return;
      this.AfterPaintNode((object) this, e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
      e.Graphics.RenderingOrigin = new Point(-this.HorzScrollPos, -this.VertScrollPos);
      if (this.BackgroundImage == null)
        return;
      using (TextureBrush textureBrush = new TextureBrush(this.BackgroundImage))
      {
        textureBrush.TranslateTransform((float) -this.HorzScrollPos, (float) -this.VertScrollPos);
        textureBrush.WrapMode = WrapMode.Tile;
        e.Graphics.FillRectangle((Brush) textureBrush, this.ClientRectangle);
      }
    }

    private void CreateRowGraphics(int nodeHeight)
    {
      if (this.LastRowGraphicsHeight >= nodeHeight && this.RowGraphics != null)
        return;
      this.DisposeRowCache();
      if (this._VariableNodeHeights)
        nodeHeight = Math.Max(64, nodeHeight);
      this.LastRowGraphicsHeight = nodeHeight;
      this._RowBitmap = new Bitmap((int) ((double) this.ClientSize.Width * 1.5), nodeHeight);
      this.RowGraphics = Graphics.FromImage((Image) this._RowBitmap);
    }

    protected void DisposeRowCache()
    {
      if (this.RowGraphics != null)
      {
        this.RowGraphics.Dispose();
        this.RowGraphics = (Graphics) null;
      }
      if (this._RowBitmap == null)
        return;
      this._RowBitmap.Dispose();
      this._RowBitmap = (Bitmap) null;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      Point point = new Point(-this.HorzScrollPos, 0);
      using (Brush brush = (Brush) new HatchBrush(this.LineHatchStyle, this.LineForeColor, this.LineBackColor))
      {
        using (Pen linesPen = new Pen(brush))
        {
          Node firstVisible;
          int clientOffset;
          this.GetFirstVisible(out firstVisible, out clientOffset, out int _);
          point.Y = clientOffset;
          int nodeHeight = this.GetNodeHeight(firstVisible);
          Rectangle rect = new Rectangle(0, clientOffset, this.ClientSize.Width, nodeHeight);
          while (firstVisible != null)
          {
            Size clientSize;
            if (nodeHeight > 0 && e.ClipRectangle.IntersectsWith(rect))
            {
              this.CreateRowGraphics(nodeHeight);
              point.X = -this.HorzScrollPos + (firstVisible.Level - 1) * this.Indent;
              this.RowGraphics.RenderingOrigin = new Point(-this.HorzScrollPos, -this.VertScrollPos + point.Y);
              PaintNodeEventArgs e1 = new PaintNodeEventArgs(this.RowGraphics, e.ClipRectangle, new Point(point.X, 0), firstVisible, linesPen, new Point(point.X, point.Y), new Rectangle(0, 0, rect.Width, rect.Height));
              if (this._HorizontalGridLines)
              {
                Graphics rowGraphics = this.RowGraphics;
                Pen control = SystemPens.Control;
                int y1 = nodeHeight - 1;
                clientSize = this.ClientSize;
                int width = clientSize.Width;
                int y2 = nodeHeight - 1;
                rowGraphics.DrawLine(control, 0, y1, width, y2);
              }
              else
              {
                using (Pen pen1 = new Pen(SystemBrushes.Window))
                {
                  Graphics rowGraphics = this.RowGraphics;
                  Pen pen2 = pen1;
                  int y1 = nodeHeight - 1;
                  clientSize = this.ClientSize;
                  int width = clientSize.Width;
                  int y2 = nodeHeight - 1;
                  rowGraphics.DrawLine(pen2, 0, y1, width, y2);
                }
              }
              this.OnPaintNode(e1);
              Graphics graphics = e.Graphics;
              Bitmap rowBitmap = this._RowBitmap;
              int y = point.Y;
              clientSize = this.ClientSize;
              int width1 = clientSize.Width;
              int height = nodeHeight;
              Rectangle destRect = new Rectangle(0, y, width1, height);
              clientSize = this.ClientSize;
              int width2 = clientSize.Width;
              int srcHeight = nodeHeight;
              graphics.DrawImage((Image) rowBitmap, destRect, 0, 0, width2, srcHeight, GraphicsUnit.Pixel);
            }
            point.Y += nodeHeight;
            rect.Offset(0, nodeHeight);
            int y3 = point.Y;
            clientSize = this.ClientSize;
            int height1 = clientSize.Height;
            if (y3 <= height1)
            {
              firstVisible = this.NextVisible(firstVisible);
              if (this.VariableNodeHeights)
                rect.Height = nodeHeight = this.GetNodeHeight(firstVisible);
            }
            else
              break;
          }
        }
      }
      int y4 = point.Y;
      Size clientSize1 = this.ClientSize;
      int height2 = clientSize1.Height;
      if (y4 < height2)
      {
        using (Brush brush1 = (Brush) new SolidBrush(this.BackColor))
        {
          Graphics graphics = e.Graphics;
          Brush brush2 = brush1;
          int y5 = point.Y;
          clientSize1 = this.ClientSize;
          int width = clientSize1.Width;
          clientSize1 = this.ClientSize;
          int height3 = clientSize1.Height - point.Y;
          graphics.FillRectangle(brush2, 0, y5, width, height3);
        }
      }
      if (!this._DragSelect)
        return;
      ControlPaint.DrawFocusRectangle(e.Graphics, this._DragRect, this.BackColor, this.ForeColor);
    }

    public void BeginUpdate() => ++this.UpdateCount;

    public void EndUpdate()
    {
      --this.UpdateCount;
      if (this.UpdateCount != 0 || !this.IsHandleCreated)
        return;
      this.Invalidate();
      this.UpdateVirtualArea();
      this.UpdateHotNode();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
      base.OnHandleCreated(e);
      this._Header.OnVisibleChanged();
      if (!this.Updating)
      {
        if (this._ColumnsVisible)
          this._Header.Invalidate((TreeColumn) null);
        this.Invalidate();
      }
      this.UpdateVirtualArea();
      this.UpdateHotNode();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public bool Updating => this.UpdateCount > 0;

    protected override void OnResize(EventArgs e)
    {
      base.OnResize(e);
      if (!this.IsHandleCreated)
        return;
      if (this.FullRowSelect && !this.Updating)
        this.InvalidateNode(this.FocusedNode);
      if (this._RowBitmap != null && this.ClientSize.Width > this._RowBitmap.Width)
        this.DisposeRowCache();
      this.UpdateVirtualArea();
    }

    protected override void OnMouseWheel(MouseEventArgs e) => this.ScrollBy(-e.Delta);

    protected int VertScrollPos => this.IsHandleCreated ? NativeMethods.GetScrollPos(this.Handle, 1) : 0;

    protected int HorzScrollPos => this.IsHandleCreated ? NativeMethods.GetScrollPos(this.Handle, 0) : 0;

    public void ScrollHBy(int deltaX)
    {
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
      int horzScrollPos = this.HorzScrollPos;
      int pos = Math.Max(Math.Min(horzScrollPos + deltaX, lpsi.nMax - this.ClientSize.Width), lpsi.nMin);
      if (pos == horzScrollPos)
        return;
      this.ScrollHTo(pos);
    }

    public void ScrollBy(int deltaY)
    {
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
      int vertScrollPos = this.VertScrollPos;
      int pos = Math.Max(Math.Min(vertScrollPos + deltaY, lpsi.nMax - this.ClientSize.Height), lpsi.nMin);
      if (pos == vertScrollPos)
        return;
      this.ScrollTo(pos);
    }

    public void ScrollHTo(int pos)
    {
      if (pos < 0)
        return;
      int horzScrollPos = this.HorzScrollPos;
      if (horzScrollPos == pos)
        return;
      if (this._DragSelect)
      {
        this.Invalidate(this._DragRect);
        this._DragStart.Offset(horzScrollPos - pos, 0);
      }
      NativeMethods.RECT prcUpdate = new NativeMethods.RECT();
      NativeMethods.SetScrollPos(this.Handle, 0, pos, true);
      NativeMethods.ScrollWindowEx(this.Handle, horzScrollPos - pos, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref prcUpdate, 1);
      this.Invalidate(NativeMethods.RECT.ToRectangle(prcUpdate), true);
      if (this._DragSelect)
      {
        Point client = this.PointToClient(Control.MousePosition);
        this.OnMouseMove(new MouseEventArgs(Control.MouseButtons, 0, client.X, client.Y, 0));
        this.Invalidate(this._DragRect);
      }
      if (this.HaveColumns)
        this._Header.Invalidate((TreeColumn) null);
      if (this.FullRowSelect)
        this.InvalidateNode(this.FocusedNode);
      this.OnScrollPositionChanged(EventArgs.Empty);
    }

    public void ScrollTo(int pos)
    {
      int vertScrollPos = this.VertScrollPos;
      if (vertScrollPos == pos)
        return;
      int val2 = Math.Max(this._VirtualArea.Height - this.ClientSize.Height, 0);
      pos = Math.Max(pos, 0);
      pos = Math.Min(pos, val2);
      if (this._DragSelect)
      {
        this.Invalidate(this._DragRect);
        this._DragStart.Offset(0, vertScrollPos - pos);
      }
      if (!this._RecalcFirstVisible)
      {
        if (pos == 0)
        {
          this._FirstVisible = this._Root.FirstChild;
          this._FirstVisibleClientOffset = 0;
          this._FirstVisibleIndex = 0;
        }
        else
        {
          Node startNode = this._FirstVisible == null ? this.Nodes[0] : this._FirstVisible;
          int startOffset = this._FirstVisible == null ? 0 : this._FirstVisibleClientOffset + vertScrollPos;
          int startIndex = this._FirstVisible == null ? 0 : this._FirstVisibleIndex;
          this.FindNodeAndOffset(startNode, startIndex, startOffset, pos, out this._FirstVisible, out this._FirstVisibleClientOffset, out this._FirstVisibleIndex);
          this._FirstVisibleClientOffset -= pos;
        }
      }
      int dy = vertScrollPos - pos;
      NativeMethods.RECT prcUpdate = new NativeMethods.RECT();
      NativeMethods.ScrollWindowEx(this.Handle, 0, dy, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, ref prcUpdate, 1);
      this.Invalidate(NativeMethods.RECT.ToRectangle(prcUpdate), true);
      NativeMethods.SetScrollPos(this.Handle, 1, pos, true);
      if (this._DragSelect)
      {
        Point client = this.PointToClient(Control.MousePosition);
        this.OnMouseMove(new MouseEventArgs(Control.MouseButtons, 0, client.X, client.Y, 0));
        this.Invalidate(this._DragRect);
      }
      this.UpdateHotNode();
      this.OnScrollPositionChanged(EventArgs.Empty);
    }

    protected void ScrollHInView(Node node, bool showChildren)
    {
      int deltaX = -this.HorzScrollPos + node.Level * this.Indent;
      Size size = this.NodeCaptionSize(node);
      int num1 = deltaX + (node.HasImage ? node.Image.Width : 0) + (node.HasCheck ? this._CheckSize + 4 : 0) + size.Width;
      if (deltaX < 0)
      {
        this.ScrollHBy(deltaX);
      }
      else
      {
        int num2 = num1;
        Size clientSize = this.ClientSize;
        int width1 = clientSize.Width;
        if (num2 <= width1)
          return;
        int num3 = num1;
        clientSize = this.ClientSize;
        int width2 = clientSize.Width;
        this.ScrollHBy(num3 - width2);
      }
    }

    public void ScrollInView(Node node, bool showChildren)
    {
      if (node == null || this.Updating || !this.IsHandleCreated)
        return;
      int num1 = -this.VertScrollPos;
      bool flag1 = node.HasChildren && node.Expanded && showChildren;
      Node firstVisible;
      int clientOffset;
      this.GetFirstVisible(out firstVisible, out clientOffset, out int _);
      int overallIndex = firstVisible.OverallIndex;
      bool flag2 = node.OverallIndex > overallIndex;
      try
      {
        int num2 = clientOffset;
        Node node1 = firstVisible;
        while (node1 != null)
        {
          int nodeHeight = this.GetNodeHeight(node1);
          if (node == node1)
          {
            if (num2 < 0)
            {
              this.ScrollTo(this.VertScrollPos + num2);
              break;
            }
            if (num2 + nodeHeight <= this.ClientSize.Height && !flag1)
              break;
            if (flag1)
            {
              int num3 = nodeHeight + node.VisibleChildHeight;
              Size clientSize = this.ClientSize;
              int height1 = clientSize.Height;
              if (num3 > height1)
              {
                this.ScrollTo(this.VertScrollPos + num2);
                break;
              }
              int num4 = num2 + nodeHeight + node.VisibleChildHeight;
              clientSize = this.ClientSize;
              int height2 = clientSize.Height;
              if (num4 <= height2)
                break;
              int num5 = this.VertScrollPos + num2;
              clientSize = this.ClientSize;
              int num6 = clientSize.Height - nodeHeight - node.VisibleChildHeight;
              this.ScrollTo(num5 - num6);
              break;
            }
            this.ScrollTo(this.VertScrollPos + (num2 + nodeHeight - this.ClientSize.Height));
            break;
          }
          if (flag2)
          {
            num2 += nodeHeight;
            node1 = this.NextVisible(node1);
          }
          else
          {
            node1 = this.PreviousVisible(node1);
            num2 -= this.GetNodeHeight(node1);
          }
        }
      }
      finally
      {
        this.ScrollHInView(node, showChildren);
      }
    }

    protected internal int HorzScrollHeight => !this.HorzScrollbarShowing ? 0 : SystemInformation.HorizontalScrollBarHeight;

    protected internal int VertScrollWidth => !this.VertScrollbarShowing ? 0 : SystemInformation.VerticalScrollBarWidth;

    protected bool HorzScrollbarShowing
    {
      get
      {
        if (!this.IsHandleCreated)
          return false;
        NativeMethods.RECT lpRect;
        NativeMethods.GetClientRect(this.Handle, out lpRect);
        return this._VirtualArea.Width > lpRect.right - lpRect.left;
      }
    }

    protected bool VertScrollbarShowing
    {
      get
      {
        if (!this.IsHandleCreated)
          return false;
        NativeMethods.RECT lpRect;
        NativeMethods.GetClientRect(this.Handle, out lpRect);
        return this._VirtualArea.Height > lpRect.bottom - lpRect.top;
      }
    }

    protected void UpdateScrollbars()
    {
      if (!this.IsHandleCreated)
        return;
      NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
      lpsi.fMask = 1U;
      Size clientSize = this.ClientSize;
      int height = clientSize.Height;
      NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
      if (lpsi.nMax != this._VirtualArea.Height || (long) lpsi.nPage != (long) height)
      {
        lpsi = new NativeMethods.SCROLLINFO(0, this._VirtualArea.Height, height);
        NativeMethods.SetScrollInfo(this.Handle, 1, ref lpsi, true);
      }
      clientSize = this.ClientSize;
      int width = clientSize.Width;
      NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
      if (lpsi.nMax == this._VirtualArea.Width && (long) lpsi.nPage == (long) width)
        return;
      lpsi = new NativeMethods.SCROLLINFO(0, this._VirtualArea.Width, width);
      NativeMethods.SetScrollInfo(this.Handle, 0, ref lpsi, true);
    }

    protected virtual void OnThumbTrackChanged()
    {
    }

    protected bool Thumbtrack
    {
      get => this._Thumbtrack;
      set
      {
        if (this._Thumbtrack == value)
          return;
        this._Thumbtrack = value;
        this.OnThumbTrackChanged();
      }
    }

    protected override void WndProc(ref Message m)
    {
      switch (m.Msg)
      {
        case 7:
        case 8:
          this.InvalidateSelected();
          this.CancelRubberband();
          this.UpdateSelectedHostedControlColors(m.Msg == 7);
          this.Update();
          base.WndProc(ref m);
          break;
        case 31:
        case 533:
          this.CancelRubberband();
          this.Update();
          base.WndProc(ref m);
          break;
        case 275:
          if (m.WParam == (IntPtr) 1 && this._MouseNode != null)
          {
            NativeMethods.KillTimer(this.Handle, 1);
            if (this._MouseNode == this._FocusedNode)
              this.EditNode(this._MouseNode);
          }
          base.WndProc(ref m);
          break;
        case 276:
          this.CommitEdit();
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              this.ScrollHBy(-this.Indent);
              break;
            case 1:
              this.ScrollHBy(this.Indent);
              break;
            case 2:
              this.ScrollHBy(-this.ClientSize.Width);
              break;
            case 3:
              this.ScrollHBy(this.ClientSize.Width);
              break;
            case 4:
              this._Thumbtrack = false;
              if (!this._TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
                this.ScrollHTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 5:
              this.Thumbtrack = true;
              if (this._TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 0, ref lpsi);
                this.ScrollHTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 8:
              this.Thumbtrack = false;
              break;
          }
          m.Result = IntPtr.Zero;
          break;
        case 277:
          this.CommitEdit();
          int clientOffset;
          int visibleIndex;
          switch ((int) m.WParam & (int) ushort.MaxValue)
          {
            case 0:
              Node firstVisible1;
              this.GetFirstVisible(out firstVisible1, out clientOffset, out visibleIndex);
              this.ScrollBy(-this.GetNodeHeight(this.PreviousVisible(firstVisible1)));
              break;
            case 1:
              Node firstVisible2;
              this.GetFirstVisible(out firstVisible2, out clientOffset, out visibleIndex);
              this.ScrollBy(this.GetNodeHeight(firstVisible2));
              break;
            case 2:
              this.ScrollBy(-this.ClientSize.Height);
              break;
            case 3:
              this.ScrollBy(this.ClientSize.Height);
              break;
            case 4:
              this.Thumbtrack = false;
              if (!this._TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
                this.ScrollTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 5:
              this.Thumbtrack = true;
              if (this._TrackScrollbars)
              {
                NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, 0, 0);
                lpsi.fMask = 16U;
                NativeMethods.GetScrollInfo(this.Handle, 1, ref lpsi);
                this.ScrollTo(lpsi.nTrackPos);
                break;
              }
              break;
            case 8:
              this.Thumbtrack = false;
              break;
          }
          m.Result = IntPtr.Zero;
          break;
        case 794:
          this.CreateThemedRenderers();
          this._Header.Invalidate((TreeColumn) null);
          break;
        default:
          base.WndProc(ref m);
          break;
      }
      if (!this.ColumnsVisible)
        return;
      this.Header.HandleMessage(ref m);
    }

    internal void ExpandedChanged(Node n)
    {
      if (!this.Updating)
        this.UpdateHotNode();
      if (!this.ExpandingNodes)
      {
        bool expanded = n.Expanded;
        this.BeginUpdate();
        try
        {
          ArrayList arrayList = new ArrayList();
          arrayList.AddRange((ICollection) n.Children);
          for (int index = 0; index < arrayList.Count; ++index)
          {
            Node n1 = (Node) arrayList[index];
            if (expanded)
              this.PerformNodeControlAdded(n1);
            else
              this.PerformNodeControlRemoved(n1);
            if (n1.Expanded)
              arrayList.AddRange((ICollection) n1.Children);
          }
        }
        finally
        {
          this.EndUpdate();
        }
      }
      this.OnNodeExpandedChanged(new NodeEventArgs(n));
    }

    internal bool CanExpandChange(Node n)
    {
      if (n == this._Root)
        return false;
      CancelNodeEventArgs e = new CancelNodeEventArgs(n);
      this.OnNodeExpandedChanging(e);
      return !e.Cancel;
    }

    public void SetExpanded(Node node, bool expanded, bool setChildren)
    {
      if (node == null || !node.HasChildren)
        return;
      this.ExpandingNodes = true;
      this.BeginUpdate();
      try
      {
        node.Expanded = expanded;
        if (!setChildren)
          return;
        ArrayList arrayList = new ArrayList(node.TotalChildCount);
        int index = 0;
        arrayList.Add((object) node);
        for (; index < arrayList.Count; ++index)
        {
          Node n = (Node) arrayList[index];
          if (index > 0)
          {
            if (expanded)
              this.PerformNodeControlAdded(n);
            else
              this.PerformNodeControlRemoved(n);
          }
          if (n.HasChildren)
          {
            n.Expanded = expanded;
            arrayList.AddRange((ICollection) n.Children);
          }
        }
      }
      finally
      {
        this.EndUpdate();
        this.ExpandingNodes = false;
      }
    }

    public void ExpandAll() => this.SetExpanded(this._Root, true, true);

    public void Expand(Node node, bool expandChildren) => this.SetExpanded(node, true, expandChildren);

    public void CollapseAll() => this.SetExpanded(this._Root, false, true);

    public void Collapse(Node node, bool collapseChildren) => this.SetExpanded(node, false, collapseChildren);

    public void ExpandToNode(Node node)
    {
      if (node == null || node.Parent == null)
        return;
      for (Node parent = node.Parent; parent.Parent != null; parent = parent.Parent)
        parent.Expanded = true;
    }

    public bool NodeVisible(Node node)
    {
      if (node == null)
        return false;
      for (; node.Parent != null; node = node.Parent)
      {
        if (!node.Parent.Expanded)
          return false;
      }
      return true;
    }

    public Node NextVisible(Node node)
    {
      if (node == null)
        return this._Root.FirstChild;
      if (node.Expanded && node.Children.Count > 0)
        return node.FirstChild;
      if (node == this._Root.LastChild)
        return (Node) null;
      if (!node.IsLast)
        return node.NextSibling;
      for (; node.Parent != null; node = node.Parent)
      {
        if (!node.IsLast)
          return node.NextSibling;
      }
      return (Node) null;
    }

    public Node PreviousVisible(Node node)
    {
      if (node == this._Root.FirstChild)
        return (Node) null;
      if (node != null && node.IsFirst)
        return node.Parent;
      Node node1 = node != null ? node.PreviousSibling : this._Root.LastChild;
      while (node1 != null && node1.Expanded && node1.HasChildren)
        node1 = node1.LastChild;
      return node1;
    }

    public Node PreviousNearestRelative(Node node)
    {
      if (node == this._Root.FirstChild)
        return (Node) null;
      return node.IsFirst ? node.Parent : node.PreviousSibling;
    }

    public Node Next(Node node)
    {
      if (node.Children.Count > 0)
        return node.FirstChild;
      if (node.Parent == this._Root && node.IsLast)
        return (Node) null;
      if (!node.IsLast)
        return node.NextSibling;
      while (node.Parent != this._Root && node.IsLast)
        node = node.Parent;
      return node.NextSibling;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Obsolete("HeaderVisible has been changed to ColumnsVisible.", true)]
    [Browsable(false)]
    public bool HeaderVisible
    {
      get => this.ColumnsVisible;
      set => this.ColumnsVisible = value;
    }

    [DefaultValue(false)]
    public bool ColumnsVisible
    {
      get => this._ColumnsVisible;
      set
      {
        if (value == this._ColumnsVisible)
          return;
        this._ColumnsVisible = value;
        if (!this.IsHandleCreated)
          return;
        this._Header.OnVisibleChanged();
        if (this.Updating)
          return;
        if (this._ColumnsVisible)
          this._Header.Invalidate((TreeColumn) null);
        this.Invalidate();
      }
    }

    public bool ColumnsSizable
    {
      get => this._ColumnsSizable;
      set => this._ColumnsSizable = value;
    }

    internal TreeBase.HeaderControl Header => this._Header;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public TreeColumnCollection Columns => this._Columns;

    internal void ColumnWidthChanging(TreeColumn column, ref int newWidth)
    {
      TreeColumnResizingEventArgs e = new TreeColumnResizingEventArgs(column, newWidth);
      this.OnColumnResizing(e);
      newWidth = e.NewWidth;
    }

    public event TreeColumnResizingEventHandler ColumnResizing;

    protected virtual void OnColumnResizing(TreeColumnResizingEventArgs e)
    {
      if (this.ColumnResizing == null)
        return;
      this.ColumnResizing((object) this, e);
    }

    internal void ColumnWidthChanged(TreeColumn column)
    {
      Rectangle rc = new Rectangle(-this.HorzScrollPos, 0, 0, this.ClientSize.Height);
      bool flag = false;
      foreach (TreeColumn column1 in (CollectionBase) this._Columns)
      {
        if (column1 != column)
        {
          if (!flag)
            rc.Offset(column1.Width, 0);
        }
        else
          break;
      }
      rc.Width = this.ClientSize.Width - rc.X;
      if (!this.Updating)
        this.Invalidate(rc);
      this.UpdateVirtualArea();
      this.OnColumnResized(new TreeColumnEventArgs(column));
    }

    protected bool HaveColumns => this._ColumnsVisible && this._Columns.Count > 0;

    public int GetNodeCaptionOrigin(Node n) => n == null ? 0 : (n.Level - (this._ShowButtons ? 0 : 1)) * this.Indent + (n.HasImage ? n.Image.Width : 0) + (n.HasCheck ? this._CheckSize + 4 : 0);

    protected int CalculateVirtualWidthNoControls(out bool needVScroll)
    {
      int val1 = 0;
      bool haveColumns = this.HaveColumns;
      if (haveColumns)
      {
        foreach (TreeColumn column in (CollectionBase) this._Columns)
          val1 += column.Width;
      }
      Node node = this._Root.FirstChild;
      int num1 = 0;
      int num2 = this.ClientHeight(true);
      needVScroll = false;
      for (; node != null; node = this.NextVisible(node))
      {
        num1 += node.Height;
        needVScroll = needVScroll || num1 > num2 - this.HorzScrollHeight;
        if (!haveColumns || !needVScroll)
        {
          if (!haveColumns)
          {
            if (node.HostedControl != null)
            {
              if (!node.ResizeControl)
                val1 = Math.Max(val1, this.GetNodeCaptionOrigin(node) + node.HostedControl.Width);
            }
            else
              val1 = Math.Max(val1, this.GetNodeCaptionOrigin(node) + node.CaptionWidth);
          }
        }
        else
          break;
      }
      return val1;
    }

    protected int ClientWidth(bool includeScrollbar)
    {
      int num = includeScrollbar ? SystemInformation.VerticalScrollBarWidth : 0;
      switch (this.BorderStyle)
      {
        case BorderStyle.FixedSingle:
          return this.Width - 2 * SystemInformation.BorderSize.Width - num;
        case BorderStyle.Fixed3D:
          return this.Width - 2 * SystemInformation.Border3DSize.Width - num;
        default:
          return this.Width - num;
      }
    }

    protected int ClientHeight(bool includeScrollbar)
    {
      int num = includeScrollbar ? SystemInformation.HorizontalScrollBarHeight : 0;
      switch (this.BorderStyle)
      {
        case BorderStyle.FixedSingle:
          return this.Height - 2 * SystemInformation.BorderSize.Height - num;
        case BorderStyle.Fixed3D:
          return this.Height - 2 * SystemInformation.Border3DSize.Height - num;
        default:
          return this.Height - num;
      }
    }

    public Size VirtualArea => this._VirtualArea;

    protected internal void UpdateVirtualArea()
    {
      if (this.Updating)
        return;
      if (this.InUpdateVirtualArea)
      {
        this.NeedToUpdateVirtualArea = true;
      }
      else
      {
        this.NeedToUpdateVirtualArea = false;
        this.InUpdateVirtualArea = true;
        try
        {
          this.SuspendLayout();
          try
          {
            bool needVScroll;
            Size empty1 = Size.Empty with
            {
              Width = this.CalculateVirtualWidthNoControls(out needVScroll)
            };
            int num1 = this.ClientWidth(needVScroll);
            int num2 = Math.Max(empty1.Width, num1);
            Rectangle empty2 = Rectangle.Empty;
            Node node = this._Root.FirstChild;
            int num3 = 0;
            int vertScrollPos = this.VertScrollPos;
            int horzScrollPos = this.HorzScrollPos;
            ArrayList arrayList = new ArrayList();
            int num4 = 0;
            Node firstVisible;
            int clientOffset;
            this.GetFirstVisible(out firstVisible, out clientOffset, out int _);
            for (; node != null; node = this.NextVisible(node))
            {
              if (node == firstVisible)
                num4 = num3;
              if (node.HostedControl != null)
              {
                int nodeCaptionOrigin = this.GetNodeCaptionOrigin(node);
                int top = num3 - vertScrollPos;
                if (node.ResizeControl)
                {
                  node.UpdateTree = false;
                  try
                  {
                    node.SetHostedControlBounds(0, 0, num2 - nodeCaptionOrigin, 0, BoundsSpecified.Width);
                  }
                  finally
                  {
                    node.UpdateTree = true;
                  }
                }
                arrayList.Add((object) new TreeBase.NodePositionInfo(node, nodeCaptionOrigin - horzScrollPos, top));
              }
              num3 += node.Height;
            }
            empty1.Height = num3;
            int pos1 = horzScrollPos;
            if (empty1.Width > num1 && empty1.Width - pos1 < num1)
            {
              pos1 = empty1.Width - num1;
              this.Invalidate();
            }
            else if (pos1 >= 0 && empty1.Width <= num1)
            {
              pos1 = 0;
              this.Invalidate();
            }
            int deltaX = horzScrollPos - pos1;
            NativeMethods.SCROLLINFO lpsi;
            if (this.IsHandleCreated)
            {
              lpsi = new NativeMethods.SCROLLINFO(0, empty1.Width - 1, num1);
              NativeMethods.SetScrollInfo(this.Handle, 0, ref lpsi, true);
              this.ScrollHTo(pos1);
            }
            Size clientSize = this.ClientSize;
            int height1 = clientSize.Height;
            int pos2 = num4 - clientOffset;
            if (empty1.Height > height1 && empty1.Height - pos2 < height1)
            {
              pos2 = empty1.Height - height1;
              this.Invalidate();
            }
            else if (pos2 >= 0 && empty1.Height <= height1)
            {
              pos2 = 0;
              this.Invalidate();
            }
            int deltaY = vertScrollPos - pos2;
            if (deltaY != 0)
              this.FirstVisibleChanged();
            if (this.IsHandleCreated)
            {
              ref NativeMethods.SCROLLINFO local = ref lpsi;
              int max = empty1.Height - 1;
              clientSize = this.ClientSize;
              int height2 = clientSize.Height;
              local = new NativeMethods.SCROLLINFO(0, max, height2);
              NativeMethods.SetScrollInfo(this.Handle, 1, ref lpsi, true);
              this.ScrollTo(pos2);
            }
            foreach (TreeBase.NodePositionInfo nodePositionInfo in arrayList)
              nodePositionInfo.Apply(deltaX, deltaY);
            this._VirtualArea = empty1;
          }
          finally
          {
            this.ResumeLayout(false);
          }
        }
        finally
        {
          this.InUpdateVirtualArea = false;
        }
        if (!this.NeedToUpdateVirtualArea || !this.IsHandleCreated)
          return;
        this.BeginInvoke((Delegate) new MethodInvoker(this.UpdateVirtualArea), new object[0]);
      }
    }

    protected internal void UpdateNodeHeight(Node changingNode, int delta)
    {
      Node node = this._Root.FirstChild;
      int num = this.ClientHeight(this.HorzScrollbarShowing);
      if (this.VertScrollbarShowing != this._VirtualArea.Height + delta > num)
      {
        this.UpdateVirtualArea();
      }
      else
      {
        bool flag = false;
        for (; node != null; node = this.NextVisible(node))
        {
          if (flag && node.HostedControl != null)
            node.SetHostedControlBounds(0, node.HostedControl.Top + delta, 0, 0, BoundsSpecified.Y);
          if (node == changingNode)
            flag = true;
        }
        this._VirtualArea.Height += delta;
        NativeMethods.SCROLLINFO lpsi = new NativeMethods.SCROLLINFO(0, this._VirtualArea.Height - 1, this.ClientSize.Height);
        NativeMethods.SetScrollInfo(this.Handle, 1, ref lpsi, true);
      }
    }

    protected void SetHostedControlLocations()
    {
      Node node = this._Root.FirstChild;
      int y = -this.VertScrollPos;
      int num = -this.HorzScrollPos;
      for (; node != null; node = this.NextVisible(node))
      {
        if (node.HostedControl != null)
        {
          int x = this.GetNodeCaptionOrigin(node) + num;
          node.SetHostedControlBounds(x, y, 0, 0, BoundsSpecified.Location);
        }
        y += node.Height;
      }
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public IEnumerable AllNodes => (IEnumerable) new NodeEnumerator(this._Root, false);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public IEnumerable VisibleNodes => (IEnumerable) new NodeEnumerator(this._Root, true);

    internal class HeaderControl
    {
      private TreeBase _Owner;
      private TreeBase.HeaderControl.CaptureWnd _Capture;
      private Rectangle _HeaderRect;
      private TreeColumn _Resizing = (TreeColumn) null;
      private int _ResizingWidth = 0;
      private Point _ResizeStart = Point.Empty;

      public HeaderControl(TreeBase owner) => this._Owner = owner;

      public void OnVisibleChanged() => NativeMethods.SetWindowPos(this._Owner.Handle, (IntPtr) 0, 0, 0, 0, 0, 567U);

      public void Invalidate(TreeColumn column)
      {
        if (this._Owner.Parent == null || !this._Owner.IsHandleCreated)
          return;
        uint flags = 1025;
        this.UpdateHeaderRect();
        Point screen1 = this._Owner.PointToScreen(Point.Empty);
        Point screen2 = this._Owner.Parent.PointToScreen(this._Owner.Location);
        screen1.Offset(-screen2.X, -screen2.Y);
        IntPtr rectRgn = NativeMethods.CreateRectRgn(this._HeaderRect.Left - screen1.X, this._HeaderRect.Top - screen1.Y, this._HeaderRect.Right - screen1.X, this._HeaderRect.Bottom - screen1.Y);
        try
        {
          NativeMethods.RedrawWindow(this._Owner.Handle, IntPtr.Zero, rectRgn, flags);
        }
        finally
        {
          NativeMethods.DeleteObject(rectRgn);
        }
      }

      private bool MouseInHeader(out Point where)
      {
        where = this._Owner.PointToClient(Control.MousePosition);
        where.Y += this._HeaderRect.Height;
        return this._HeaderRect.Contains(where);
      }

      private TreeBase.HeaderControl.ColumnHitTest HitTest(
        out Point where,
        out TreeColumn which)
      {
        which = (TreeColumn) null;
        if (!this.MouseInHeader(out where))
          return TreeBase.HeaderControl.ColumnHitTest.Nowhere;
        int num = where.X + this._Owner.HorzScrollPos;
        foreach (TreeColumn column in (CollectionBase) this._Owner.Columns)
        {
          if (num >= column.Width - 2 && num <= column.Width + 2)
          {
            which = column;
            return TreeBase.HeaderControl.ColumnHitTest.Resize;
          }
          if (num <= column.Width)
          {
            which = column;
            return TreeBase.HeaderControl.ColumnHitTest.Column;
          }
          num -= column.Width;
        }
        return TreeBase.HeaderControl.ColumnHitTest.Nowhere;
      }

      public Rectangle HeaderRect => this._HeaderRect;

      private void UpdateHeaderRect()
      {
        NativeMethods.RECT lpRect = new NativeMethods.RECT();
        NativeMethods.GetWindowRect(this._Owner.Handle, out lpRect);
        this._HeaderRect = lpRect.ToRectangle();
        this._HeaderRect.Offset(-this._HeaderRect.X, -this._HeaderRect.Y);
        if (this._Owner.BorderStyle == BorderStyle.FixedSingle)
        {
          ref Rectangle local = ref this._HeaderRect;
          Size borderSize = SystemInformation.BorderSize;
          int width = borderSize.Width;
          borderSize = SystemInformation.BorderSize;
          int height = borderSize.Height;
          local.Offset(width, height);
          this._HeaderRect.Width -= 2 * SystemInformation.BorderSize.Width;
        }
        else if (this._Owner.BorderStyle == BorderStyle.Fixed3D)
        {
          ref Rectangle local = ref this._HeaderRect;
          Size border3Dsize = SystemInformation.Border3DSize;
          int width = border3Dsize.Width;
          border3Dsize = SystemInformation.Border3DSize;
          int height = border3Dsize.Height;
          local.Offset(width, height);
          this._HeaderRect.Width -= 2 * SystemInformation.Border3DSize.Width;
        }
        if (this._Owner._ThemedHeader == null)
          this._HeaderRect.Height = 17;
        else
          this._HeaderRect.Height = this._Owner._ThemedHeader.MinimumHeight;
      }

      public void HandleMessage(ref Message m)
      {
        Point where1;
        switch (m.Msg)
        {
          case 31:
            this.StopSizing();
            break;
          case 32:
            if (!this._Owner._ColumnsSizable || this._Resizing == null && this.HitTest(out where1, out TreeColumn _) != TreeBase.HeaderControl.ColumnHitTest.Resize)
              break;
            Cursor.Current = Cursors.VSplit;
            m.Result = (IntPtr) 1;
            break;
          case 131:
            NativeMethods.NCCalcSizeParams lparam = (NativeMethods.NCCalcSizeParams) m.GetLParam(typeof (NativeMethods.NCCalcSizeParams));
            if (this._Owner._ThemedHeader == null)
              lparam.rgrc0.top += 17;
            else
              lparam.rgrc0.top += this._Owner._ThemedHeader.MinimumHeight;
            Marshal.StructureToPtr((object) lparam, m.LParam, true);
            break;
          case 132:
            if (!this.MouseInHeader(out where1))
              break;
            m.Result = (IntPtr) 18;
            break;
          case 133:
            IntPtr windowDc = NativeMethods.GetWindowDC(this._Owner.Handle);
            try
            {
              using (Graphics graphics = Graphics.FromHdc(windowDc))
              {
                GraphicsState gstate = graphics.Save();
                this.UpdateHeaderRect();
                graphics.IntersectClip(this._HeaderRect);
                ThemedHeaderRenderer themedHeader = this._Owner._ThemedHeader;
                bool flag = themedHeader == null;
                if (flag)
                  ControlPaint.DrawBorder3D(graphics, this._HeaderRect, Border3DStyle.RaisedInner, Border3DSide.Top | Border3DSide.Bottom);
                Rectangle rectangle = new Rectangle(this._HeaderRect.Location, this._HeaderRect.Size);
                if (flag)
                {
                  rectangle.Inflate(0, -1);
                  graphics.FillRectangle(SystemBrushes.Control, rectangle);
                }
                rectangle.X -= this._Owner.HorzScrollPos;
                using (StringFormat format = new StringFormat(StringFormat.GenericTypographic))
                {
                  format.LineAlignment = StringAlignment.Center;
                  foreach (TreeColumn column in (CollectionBase) this._Owner.Columns)
                  {
                    rectangle.Width = column.Width;
                    if (!flag)
                      themedHeader.DrawHeader(graphics, rectangle, ThemedHeaderRenderer.Style.Normal);
                    else
                      ControlPaint.DrawBorder3D(graphics, rectangle, Border3DStyle.RaisedInner, Border3DSide.Left | Border3DSide.Right);
                    rectangle.Inflate(-2, 0);
                    if (rectangle.Width > 1)
                    {
                      format.Alignment = column.Alignment;
                      format.Trimming = column.Trimming;
                      graphics.DrawString(column.Text, this._Owner.Font, SystemBrushes.ControlText, new RectangleF((float) rectangle.Left, (float) rectangle.Top, (float) rectangle.Width, (float) rectangle.Height), format);
                    }
                    rectangle.X += column.Width - 2;
                  }
                  if (flag)
                    ControlPaint.DrawBorder3D(graphics, rectangle, Border3DStyle.RaisedInner, Border3DSide.Left);
                }
                if (!flag)
                  themedHeader.DrawHeader(graphics, new Rectangle(rectangle.Left, rectangle.Top, this._HeaderRect.Width + this._Owner.HorzScrollPos, this._HeaderRect.Height), ThemedHeaderRenderer.Style.Normal);
                graphics.Restore(gstate);
                break;
              }
            }
            finally
            {
              NativeMethods.ReleaseDC(this._Owner.Handle, windowDc);
            }
          case 160:
          case 512:
            if (this._Resizing == null)
              break;
            Point where2;
            this.MouseInHeader(out where2);
            this._Resizing.Width = this._ResizingWidth + (where2.X - this._ResizeStart.X);
            break;
          case 161:
            Point where3;
            TreeColumn which;
            TreeBase.HeaderControl.ColumnHitTest columnHitTest = this.HitTest(out where3, out which);
            if (this._Owner._ColumnsSizable && columnHitTest == TreeBase.HeaderControl.ColumnHitTest.Resize)
            {
              this._Resizing = which;
              this._Capture = new TreeBase.HeaderControl.CaptureWnd(this);
              this._ResizingWidth = which.Width;
              this._ResizeStart = where3;
            }
            else if (columnHitTest == TreeBase.HeaderControl.ColumnHitTest.Column && this._Owner.HeaderClick != null)
              this._Owner.HeaderClick((object) this._Owner, new HeaderClickEventArgs(this._Owner.Columns.IndexOf(which)));
            m.Result = IntPtr.Zero;
            break;
          case 162:
          case 514:
            this.StopSizing();
            break;
          case 533:
            if (this._Capture == null || !(m.LParam != this._Capture.Handle))
              break;
            this.StopSizing();
            break;
        }
      }

      public void StopSizing()
      {
        if (this._Capture != null)
        {
          this._Capture.DestroyHandle();
          this._Capture = (TreeBase.HeaderControl.CaptureWnd) null;
          this._Owner.OnColumnMouseResized(new TreeColumnEventArgs(this._Resizing));
        }
        this._Resizing = (TreeColumn) null;
      }

      public TreeColumn ResizingColumn => this._Resizing;

      private class CaptureWnd : NativeWindow
      {
        private TreeBase.HeaderControl _Header;

        public CaptureWnd(TreeBase.HeaderControl header)
        {
          this._Header = header;
          this.CreateHandle(new CreateParams());
          TreeBase.HeaderControl.CaptureWnd.SetCapture(this.Handle);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SetCapture(IntPtr hwnd);

        protected override void WndProc(ref Message m)
        {
          base.WndProc(ref m);
          this._Header.HandleMessage(ref m);
        }
      }

      private enum ColumnHitTest
      {
        Nowhere,
        Column,
        Resize,
      }
    }

    private class NodePositionInfo
    {
      public Node Node;
      public int Left;
      public int Top;

      public NodePositionInfo(Node n, int left, int top)
      {
        this.Node = n;
        this.Left = left;
        this.Top = top;
      }

      public void Apply(int deltaX, int deltaY) => this.Node.SetHostedControlBounds(this.Left + deltaX, this.Top + deltaY, 0, 0, BoundsSpecified.Location);
    }
  }
}
