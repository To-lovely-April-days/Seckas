
// Type: Sagian.Controls.ErrorTaskList




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ErrorTaskList : Form
  {
    private const int IMGINDEX_ERROR = 0;
    private const int IMGINDEX_WARNING = 1;
    private const int IMGINDEX_INFORMATION = 2;
    private Label label1;
    private FrameworkBugFixer frameworkBugFixer1;
    private BorderPanel errorTab;
    private Panel deadPanel;
    private BorderPanel borderPanel1;
    private Label label2;
    private ImageList imageList1;
    private ActionQueue actionQueue1;
    private ControlAnimator controlAnimator1;
    private TreeBase errorList;
    private ImageList errorIcons;
    private IContainer components;
    private bool ShouldExpandWhenUpdateDone = false;
    private bool _Expanded = false;
    private bool _HoldExpanded = false;
    private int saveHeight;
    private Control _LockToControl;
    private LocationSniffer _Sniffer;
    private bool _Animate = true;
    private ValidationErrorManager _Manager;
    private bool _AutoExpandOnFirstError = true;
    private bool OwnerIsActive = true;

    public ErrorTaskList(ValidationErrorManager manager)
    {
      this.InitializeComponent();
      this.Sniffer = new LocationSniffer((Control) null);
      this.Sniffer.Activated += new EventHandler(this.ControlActivated);
      this.Sniffer.Deactivated += new EventHandler(this.ControlDeactivated);
      this.saveHeight = this.Height;
      this._Manager = manager;
      this.HookManagerEvents();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.UnhookManagerEvents();
        this._Animate = false;
        if (this.components != null)
          this.components.Dispose();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (ErrorTaskList));
      TreeColumn treeColumn1 = new TreeColumn();
      TreeColumn treeColumn2 = new TreeColumn();
      this.deadPanel = new Panel();
      this.errorTab = new BorderPanel();
      this.label1 = new Label();
      this.imageList1 = new ImageList(this.components);
      this.frameworkBugFixer1 = new FrameworkBugFixer(this.components);
      this.borderPanel1 = new BorderPanel();
      this.label2 = new Label();
      this.actionQueue1 = new ActionQueue(this.components);
      this.controlAnimator1 = new ControlAnimator(this.components);
      this.errorList = new TreeBase();
      this.errorIcons = new ImageList(this.components);
      this.deadPanel.SuspendLayout();
      this.errorTab.SuspendLayout();
      ((ISupportInitialize) this.frameworkBugFixer1).BeginInit();
      this.borderPanel1.SuspendLayout();
      this.errorList.BeginInit();
      this.SuspendLayout();
      this.deadPanel.Controls.Add((Control) this.errorTab);
      this.deadPanel.Dock = DockStyle.Bottom;
      this.deadPanel.Location = new Point(0, 164);
      this.deadPanel.Name = "deadPanel";
      this.deadPanel.Size = new Size(480, 28);
      this.deadPanel.TabIndex = 1;
      this.errorTab.Border3DStyle = Border3DStyle.Flat;
      this.errorTab.Controls.Add((Control) this.label1);
      this.errorTab.DockPadding.All = 4;
      this.errorTab.Location = new Point(0, -1);
      this.errorTab.Name = "errorTab";
      this.errorTab.Size = new Size(66, 29);
      this.errorTab.TabIndex = 1;
      this.errorTab.Text = "borderPanel1";
      this.label1.Dock = DockStyle.Fill;
      this.label1.ImageAlign = ContentAlignment.MiddleLeft;
      this.label1.ImageIndex = 0;
      this.label1.ImageList = this.imageList1;
      this.label1.Location = new Point(4, 4);
      this.label1.Name = "label1";
      this.label1.Size = new Size(56, 19);
      this.label1.TabIndex = 0;
      this.label1.Text = "Errors";
      this.label1.TextAlign = ContentAlignment.MiddleRight;
      this.label1.Click += new EventHandler(this.label1_Click);
      this.label1.MouseHover += new EventHandler(this.label1_Click);
      this.imageList1.ImageSize = new Size(16, 16);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Magenta;
      this.frameworkBugFixer1.RootControl = (Control) this;
      this.borderPanel1.Border3DStyle = Border3DStyle.Flat;
      this.borderPanel1.Controls.Add((Control) this.errorList);
      this.borderPanel1.Controls.Add((Control) this.label2);
      this.borderPanel1.Dock = DockStyle.Fill;
      this.borderPanel1.Location = new Point(0, 0);
      this.borderPanel1.Name = "borderPanel1";
      this.borderPanel1.Size = new Size(480, 164);
      this.borderPanel1.TabIndex = 3;
      this.borderPanel1.Text = "borderPanel1";
      this.label2.BackColor = SystemColors.ActiveCaption;
      this.label2.Dock = DockStyle.Top;
      this.label2.ForeColor = SystemColors.ActiveCaptionText;
      this.label2.Location = new Point(0, 0);
      this.label2.Name = "label2";
      this.label2.Size = new Size(478, 19);
      this.label2.TabIndex = 2;
      this.label2.Text = " Errors";
      this.label2.TextAlign = ContentAlignment.MiddleLeft;
      this.controlAnimator1.Control = (Control) this;
      this.controlAnimator1.Duration = TimeSpan.Parse("00:00:00.1500000");
      this.errorList.AutoEdit = false;
      treeColumn1.Text = "";
      treeColumn1.Width = 16;
      treeColumn2.Text = "Description";
      treeColumn2.Width = 400;
      this.errorList.Columns.AddRange(new TreeColumn[2]
      {
        treeColumn1,
        treeColumn2
      });
      this.errorList.ColumnsVisible = true;
      this.errorList.Dock = DockStyle.Fill;
      this.errorList.FullRowSelect = true;
      this.errorList.HorizontalGridLines = true;
      this.errorList.Images = this.errorIcons;
      this.errorList.Location = new Point(0, 19);
      this.errorList.Name = "errorList";
      this.errorList.ReadOnly = true;
      this.errorList.ShowButtons = false;
      this.errorList.ShowLines = false;
      this.errorList.Size = new Size(478, 143);
      this.errorList.TabIndex = 3;
      this.errorList.Text = "treeBase1";
      this.errorList.VerticalGridLines = true;
      this.errorList.DoubleClick += new EventHandler(this.errorList_DoubleClick);
      this.errorList.MouseLeave += new EventHandler(this.errorList_MouseLeave);
      this.errorList.Click += new EventHandler(this.errorList_Click);
      this.errorIcons.ImageSize = new Size(16, 16);
      this.errorIcons.ImageStream = (ImageListStreamer) resourceManager.GetObject("errorIcons.ImageStream");
      this.errorIcons.TransparentColor = Color.Transparent;
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(480, 192);
      this.ControlBox = false;
      this.Controls.Add((Control) this.borderPanel1);
      this.Controls.Add((Control) this.deadPanel);
      this.Font = new Font("Tahoma", 8f);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (ErrorTaskList);
      this.ShowInTaskbar = false;
      this.TopMost = true;
      this.deadPanel.ResumeLayout(false);
      this.errorTab.ResumeLayout(false);
      ((ISupportInitialize) this.frameworkBugFixer1).EndInit();
      this.borderPanel1.ResumeLayout(false);
      this.errorList.EndInit();
      this.ResumeLayout(false);
    }

    public int TabHeight
    {
      get => this.deadPanel.Height;
      set => this.deadPanel.Height = value;
    }

    public bool Expanded
    {
      get => this._Expanded;
      set
      {
        if (value == this._Expanded)
          return;
        this._Expanded = value;
        this._HoldExpanded = false;
        this.UpdateLocation();
      }
    }

    public Control LockToControl
    {
      get => this._LockToControl;
      set
      {
        if (value == this._LockToControl)
          return;
        if (this._LockToControl != null)
        {
          this.UnhookLocationChangeEvents(this._LockToControl);
          if (this._LockToControl.FindForm() != null)
            this._LockToControl.FindForm().Closed -= new EventHandler(this.OnFormClosed);
        }
        this._LockToControl = value;
        this.Sniffer.ControlToSniff = value;
        if (this._LockToControl != null)
        {
          this.HookLocationChangeEvents(this._LockToControl);
          if (this._LockToControl.FindForm() != null)
            this._LockToControl.FindForm().Closed += new EventHandler(this.OnFormClosed);
        }
        this.UpdateLocation();
      }
    }

    protected LocationSniffer Sniffer
    {
      get => this._Sniffer;
      set => this._Sniffer = value;
    }

    [DefaultValue(true)]
    public bool Animate
    {
      get => this._Animate;
      set => this._Animate = value;
    }

    public Rectangle ExpandedBounds
    {
      get
      {
        if (this._LockToControl == null)
          return Rectangle.Empty;
        int saveHeight = this.saveHeight;
        Control lockToControl = this._LockToControl;
        Rectangle displayRectangle = this._LockToControl.DisplayRectangle;
        int left = displayRectangle.Left;
        displayRectangle = this._LockToControl.DisplayRectangle;
        int bottom = displayRectangle.Bottom;
        Point p = new Point(left, bottom);
        Point screen = lockToControl.PointToScreen(p);
        return new Rectangle(screen.X, screen.Y - saveHeight, this._LockToControl.DisplayRectangle.Width, saveHeight);
      }
    }

    public Rectangle CollapsedBounds
    {
      get
      {
        if (this._LockToControl == null)
          return Rectangle.Empty;
        int height = this.errorTab.Height - 1;
        Control lockToControl = this._LockToControl;
        Rectangle displayRectangle = this._LockToControl.DisplayRectangle;
        int left = displayRectangle.Left;
        displayRectangle = this._LockToControl.DisplayRectangle;
        int bottom = displayRectangle.Bottom;
        Point p = new Point(left, bottom);
        Point screen = lockToControl.PointToScreen(p);
        return new Rectangle(screen.X, screen.Y - height, this._LockToControl.DisplayRectangle.Width, height);
      }
    }

    public ValidationErrorManager Manager => this._Manager;

    public bool AutoExpandOnFirstError
    {
      get => this._AutoExpandOnFirstError;
      set => this._AutoExpandOnFirstError = value;
    }

    protected override void SetBoundsCore(
      int left,
      int top,
      int width,
      int height,
      BoundsSpecified specified)
    {
      Size size = this.Size;
      base.SetBoundsCore(left, top, width, height, specified);
      if (!this.Visible || this.Region != null && !(this.Size != size))
        return;
      Region region1 = new Region();
      Region region2 = this.Region;
      region1.MakeInfinite();
      region1.Exclude(new Rectangle(this.errorTab.Right, this.deadPanel.Top, this.deadPanel.Width - this.errorTab.Width, this.deadPanel.Height));
      this.Region = region1;
      region2?.Dispose();
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
      base.OnVisibleChanged(e);
      this.UpdateLocation();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
      Console.WriteLine(e.KeyCode.ToString());
      base.OnKeyDown(e);
    }

    protected override bool ProcessDialogKey(Keys keyData) => (keyData & Keys.Alt) != Keys.None && (keyData & Keys.F4) != Keys.None || base.ProcessDialogKey(keyData);

    public void Expand()
    {
      if (!this.Animate || !this.Visible)
      {
        this.Expanded = true;
      }
      else
      {
        this.actionQueue1.Enqueue((ActionQueue.Action) this.controlAnimator1.CreateAction(this.ExpandedBounds, ControlAnimator.AnimationType.Height | ControlAnimator.AnimationType.Y));
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.SetPropertyAction(this.GetType().GetProperty("Expanded"), (object) this, (object) true));
      }
    }

    public void Collapse()
    {
      if (!this.Animate || !this.Visible)
      {
        this.Expanded = false;
      }
      else
      {
        this.actionQueue1.Enqueue((ActionQueue.Action) this.controlAnimator1.CreateAction(this.CollapsedBounds, ControlAnimator.AnimationType.Height | ControlAnimator.AnimationType.Y));
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.SetPropertyAction(this.GetType().GetProperty("Expanded"), (object) this, (object) false));
      }
    }

    protected void UpdateLocation()
    {
      if (this._LockToControl == null)
      {
        this.Hide();
      }
      else
      {
        int num = this._Expanded ? this.saveHeight : this.errorTab.Height - 1;
        Control lockToControl = this._LockToControl;
        int left = this._LockToControl.DisplayRectangle.Left;
        Rectangle displayRectangle = this._LockToControl.DisplayRectangle;
        int bottom = displayRectangle.Bottom;
        Point p = new Point(left, bottom);
        Point screen = lockToControl.PointToScreen(p);
        Rectangle rectangle;
        ref Rectangle local = ref rectangle;
        int x = screen.X;
        int y = screen.Y - num;
        displayRectangle = this._LockToControl.DisplayRectangle;
        int width = displayRectangle.Width;
        int height = num;
        local = new Rectangle(x, y, width, height);
        this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.FireEventAction((Delegate) new ErrorTaskList.SetBoundsHandler(this.DoSetBounds), new object[1]
        {
          (object) rectangle
        }));
      }
    }

    private void DoSetBounds(Rectangle rect) => this.SetBounds(rect.X, rect.Y, rect.Width, rect.Height, BoundsSpecified.All);

    private void HookLocationChangeEvents(Control ctrl)
    {
      ctrl.SizeChanged += new EventHandler(this.ControlLocationChanged);
      ctrl.LocationChanged += new EventHandler(this.ControlLocationChanged);
      ctrl.ParentChanged += new EventHandler(this.ControlParentChanged);
      if (ctrl.Parent == null)
        return;
      this.HookLocationChangeEvents(ctrl.Parent);
    }

    private void UnhookLocationChangeEvents(Control ctrl)
    {
      ctrl.SizeChanged -= new EventHandler(this.ControlLocationChanged);
      ctrl.LocationChanged -= new EventHandler(this.ControlLocationChanged);
      ctrl.ParentChanged -= new EventHandler(this.ControlParentChanged);
      if (ctrl.Parent == null)
        return;
      this.UnhookLocationChangeEvents(ctrl.Parent);
    }

    private void ControlParentChanged(object sender, EventArgs e)
    {
      this.UnhookLocationChangeEvents(this.LockToControl);
      this.HookLocationChangeEvents(this.LockToControl);
    }

    private void HookManagerEvents()
    {
      this.Manager.ErrorAdded += new ValidationErrorEventHandler(this.OnErrorAdded);
      this.Manager.ErrorRemoved += new ValidationErrorEventHandler(this.OnErrorRemoved);
      this.Manager.ErrorsCleared += new EventHandler(this.OnErrorsCleared);
      this.Manager.ErrorCollectionChanged += new EventHandler(this.OnErrorCollectionChanged);
      this.Manager.UpdateFinished += new EventHandler(this.OnUpdateFinished);
    }

    private void UnhookManagerEvents()
    {
      this.Manager.ErrorAdded -= new ValidationErrorEventHandler(this.OnErrorAdded);
      this.Manager.ErrorRemoved -= new ValidationErrorEventHandler(this.OnErrorRemoved);
      this.Manager.ErrorsCleared -= new EventHandler(this.OnErrorsCleared);
      this.Manager.ErrorCollectionChanged -= new EventHandler(this.OnErrorCollectionChanged);
      this.Manager.UpdateFinished -= new EventHandler(this.OnUpdateFinished);
    }

    private void RefreshErrorList()
    {
      this.errorList.Nodes.Clear();
      foreach (ValidationError error in (CollectionBase) this.Manager.Errors)
      {
        Node node = new Node(this.errorList);
        node.Text = string.Empty;
        node.Items.Add(error.Description);
        node.Tag = (object) error;
        switch (error.ErrorType)
        {
          case ValidationErrorType.Error:
            node.ImageIndex = 0;
            break;
          case ValidationErrorType.Warning:
            node.ImageIndex = 1;
            break;
          case ValidationErrorType.Information:
            node.ImageIndex = 2;
            break;
        }
        this.errorList.Nodes.Add(node);
      }
    }

    private void MakeVisible(bool visible)
    {
      if (!visible)
      {
        this.Hide();
      }
      else
      {
        if (!this.OwnerIsActive)
          return;
        this.Show();
      }
    }

    private void label1_Click(object sender, EventArgs e)
    {
      if (!this.Expanded)
        this.Expand();
      else
        this.Collapse();
    }

    private void errorList_MouseLeave(object sender, EventArgs e)
    {
      if (this._HoldExpanded)
        return;
      this.actionQueue1.Enqueue((ActionQueue.Action) new ActionQueue.PauseAction(TimeSpan.FromMilliseconds(500.0)));
      this.Collapse();
    }

    private void errorList_Click(object sender, EventArgs e) => this._HoldExpanded = true;

    private void errorList_DoubleClick(object sender, EventArgs e)
    {
      if (this.errorList.SelectedNodeCount != 1 || !(this.errorList.SelectedNode.Tag is ValidationError tag))
        return;
      this.Manager.ShowContext(tag);
    }

    private void ControlActivated(object sender, EventArgs e)
    {
      this.OwnerIsActive = true;
      this.MakeVisible(this.Manager.Errors.Count > 0);
      this.Collapse();
    }

    private void ControlDeactivated(object sender, EventArgs e)
    {
      this.OwnerIsActive = false;
      this.MakeVisible(false);
      this.Collapse();
    }

    private void ControlLocationChanged(object sender, EventArgs e) => this.UpdateLocation();

    private void OnErrorAdded(object sender, ValidationErrorEventArgs e)
    {
      if (!this.Manager.IsUpdating)
      {
        this.MakeVisible(true);
        this.RefreshErrorList();
      }
      if (this.Manager.Errors.Count != 1 || !this.AutoExpandOnFirstError)
        return;
      if (this.Manager.IsUpdating)
        this.ShouldExpandWhenUpdateDone = true;
      else
        this.Expand();
    }

    private void OnErrorRemoved(object sender, ValidationErrorEventArgs e)
    {
      if (this.Manager.IsUpdating)
        return;
      this.MakeVisible(this.Manager.Errors.Count > 0);
      this.RefreshErrorList();
    }

    private void OnErrorsCleared(object sender, EventArgs e)
    {
      this.MakeVisible(false);
      this.RefreshErrorList();
    }

    private void OnErrorCollectionChanged(object sender, EventArgs e)
    {
      if (this.Manager.IsUpdating)
        return;
      this.MakeVisible(this.Manager.Errors.Count > 0);
      this.RefreshErrorList();
    }

    private void OnUpdateFinished(object sender, EventArgs e)
    {
      this.MakeVisible(this.Manager.Errors.Count > 0);
      this.RefreshErrorList();
      if (this.ShouldExpandWhenUpdateDone)
        this.Expand();
      this.ShouldExpandWhenUpdateDone = false;
    }

    private void OnFormClosed(object sender, EventArgs e)
    {
      this.LockToControl = (Control) null;
      this.UnhookManagerEvents();
    }

    private delegate void SetBoundsHandler(Rectangle rect);
  }
}
