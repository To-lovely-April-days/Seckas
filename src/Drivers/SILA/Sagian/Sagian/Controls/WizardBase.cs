
// Type: Sagian.Controls.WizardBase




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [ToolboxBitmap(typeof (WizardBase), "Wizard.WizardBase.bmp")]
  [Owner("Nate Terpstra")]
  [Designer(typeof (WizardBase.WizardBaseDesigner))]
  public class WizardBase : UserControlBase, ISupportInitialize
  {
    private IContainer components;
    protected internal BorderPanel buttonPanel;
    protected PictureBox picture;
    protected Panel buttonSpacerPanel;
    protected internal BorderPanel pageDockArea;
    protected Label currentScreenLabel;
    protected Panel pagePanel;
    protected ImageList navImages;
    protected Panel pageHeaderPanel;
    protected Panel navPanel;
    protected ToolButton _backButton;
    protected FrameworkBugFixer frameworkBugFixer;
    private ToolTipManager wizardTips;
    protected ContextMenu mnuHistoryList;
    protected Panel bottomSpacer;
    private Hashtable _pageReasons = new Hashtable();
    private bool _initializing = false;
    private WizardPage _activePage;
    private WizardPage _startPage;
    private bool _goingBack;
    private WizardBase.WizardPageCollection _pages;
    private bool _keepHistory = true;
    private Color _pageForeColor;
    private Color _pageBackColor;
    private Color _primaryColor;
    private Color _accentColor;
    private Color _labelColor;
    private Color _pageHeaderForeColor;
    private Color _pageHeaderBackColor;
    private GradientPainter _gradientPainter;
    private LeftRightAlignment _pageLinkAlignment;
    private Image _image;
    private int _buttonPanelWidth;
    protected ArrayList _history;
    private bool _backEnabled = true;
    private bool _backDropDown = true;
    private bool _nullLinkIsStart = true;
    private int _navPanelMargin = -1;
    private int _margin = 8;
    private int _insideMargin = 8;
    private bool _drawShadows = true;
    private ImageList _linkImages = (ImageList) null;
    private int _linkImageIndex = -1;
    private int _traversedLinkImageIndex = -1;
    private ContentAlignment _linkTextAlign = ContentAlignment.MiddleLeft;
    private ContentAlignment _linkImageAlign = ContentAlignment.MiddleRight;
    private int _linkTextMargin = 0;
    private int _linkMargin = 2;
    private int _linkHeight = 19;
    private bool _stretchImage = true;
    private bool _clearHistoryOnReturn = true;
    private string _BackText = "Back";
    private bool _ShowReasonToolTip = false;
    private bool _hookedIdle = false;
    private bool _pageForeColorSet = false;
    private bool _pageBackColorSet = false;
    private int _LinkAreaBottomMargin = 0;
    private Color _ActiveLinkForeColor;
    private Color _ActiveLinkBackColor;
    private IComponentChangeService _changes = (IComponentChangeService) null;
    private bool backClicking = false;

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (WizardBase));
      this.buttonPanel = new BorderPanel();
      this.navPanel = new Panel();
      this.picture = new PictureBox();
      this.buttonSpacerPanel = new Panel();
      this.mnuHistoryList = new ContextMenu();
      this.navImages = new ImageList(this.components);
      this.pageDockArea = new BorderPanel();
      this.currentScreenLabel = new Label();
      this.pagePanel = new Panel();
      this.pageHeaderPanel = new Panel();
      this.frameworkBugFixer = new FrameworkBugFixer(this.components);
      this.wizardTips = new ToolTipManager(this.components);
      this.bottomSpacer = new Panel();
      this.buttonPanel.SuspendLayout();
      this.pagePanel.SuspendLayout();
      this.pageHeaderPanel.SuspendLayout();
      ((ISupportInitialize) this.frameworkBugFixer).BeginInit();
      this.SuspendLayout();
      this.buttonPanel.BackColor = Color.SteelBlue;
      this.buttonPanel.Border3DStyle = Border3DStyle.Adjust;
      this.buttonPanel.Controls.AddRange(new Control[4]
      {
        (Control) this.navPanel,
        (Control) this.picture,
        (Control) this.buttonSpacerPanel,
        (Control) this.bottomSpacer
      });
      this.buttonPanel.DockPadding.All = 1;
      this.buttonPanel.ForeColor = SystemColors.HighlightText;
      this.buttonPanel.Location = new Point(8, 8);
      this.buttonPanel.Name = "buttonPanel";
      this.buttonPanel.Size = new Size(168, 376);
      this.buttonPanel.TabIndex = 2;
      this.buttonPanel.Text = "shadedPanel1";
      this.navPanel.Dock = DockStyle.Fill;
      this.navPanel.Location = new Point(1, 105);
      this.navPanel.Name = "navPanel";
      this.navPanel.Size = new Size(166, 270);
      this.navPanel.TabIndex = 2;
      this.picture.Dock = DockStyle.Top;
      this.picture.Location = new Point(1, 41);
      this.picture.Name = "picture";
      this.picture.Size = new Size(166, 64);
      this.picture.SizeMode = PictureBoxSizeMode.StretchImage;
      this.picture.TabIndex = 1;
      this.picture.TabStop = false;
      this.picture.Visible = false;
      this.buttonSpacerPanel.Dock = DockStyle.Top;
      this.buttonSpacerPanel.Location = new Point(1, 1);
      this.buttonSpacerPanel.Name = "buttonSpacerPanel";
      this.buttonSpacerPanel.Size = new Size(166, 40);
      this.buttonSpacerPanel.TabIndex = 0;
      this.navImages.ColorDepth = ColorDepth.Depth8Bit;
      this.navImages.ImageSize = new Size(8, 8);
      this.navImages.ImageStream = (ImageListStreamer) resourceManager.GetObject("navImages.ImageStream");
      this.navImages.TransparentColor = Color.Fuchsia;
      this.pageDockArea.Border3DStyle = Border3DStyle.RaisedInner;
      this.pageDockArea.Dock = DockStyle.Fill;
      this.pageDockArea.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.pageDockArea.Location = new Point(0, 40);
      this.pageDockArea.Name = "pageDockArea";
      this.pageDockArea.Size = new Size(392, 336);
      this.pageDockArea.TabIndex = 1;
      this.currentScreenLabel.BackColor = Color.SteelBlue;
      this.currentScreenLabel.Dock = DockStyle.Fill;
      this.currentScreenLabel.Font = new Font("Tahoma", 18f, FontStyle.Bold, GraphicsUnit.Point, (byte) 0);
      this.currentScreenLabel.ForeColor = SystemColors.HighlightText;
      this.currentScreenLabel.Location = new Point(4, 4);
      this.currentScreenLabel.Name = "currentScreenLabel";
      this.currentScreenLabel.Size = new Size(384, 32);
      this.currentScreenLabel.TabIndex = 0;
      this.currentScreenLabel.Text = "Welcome";
      this.currentScreenLabel.TextAlign = ContentAlignment.MiddleLeft;
      this.currentScreenLabel.UseMnemonic = false;
      this.pagePanel.Controls.AddRange(new Control[2]
      {
        (Control) this.pageDockArea,
        (Control) this.pageHeaderPanel
      });
      this.pagePanel.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.pagePanel.Location = new Point(184, 8);
      this.pagePanel.Name = "pagePanel";
      this.pagePanel.Size = new Size(392, 376);
      this.pagePanel.TabIndex = 3;
      this.pagePanel.Text = "shadedPanel2";
      this.pageHeaderPanel.BackColor = Color.SteelBlue;
      this.pageHeaderPanel.Controls.AddRange(new Control[1]
      {
        (Control) this.currentScreenLabel
      });
      this.pageHeaderPanel.Dock = DockStyle.Top;
      this.pageHeaderPanel.DockPadding.All = 4;
      this.pageHeaderPanel.Name = "pageHeaderPanel";
      this.pageHeaderPanel.Size = new Size(392, 40);
      this.pageHeaderPanel.TabIndex = 2;
      this.frameworkBugFixer.RootControl = (Control) this;
      this.wizardTips.Font = new Font("Tahoma", 8f);
      this.wizardTips.Style = ToolTipStyle.Balloon;
      this.wizardTips.ToolTip += new ToolTipEventHandler(this.wizardTips_ToolTip);
      this.bottomSpacer.Dock = DockStyle.Bottom;
      this.bottomSpacer.Location = new Point(1, 375);
      this.bottomSpacer.Name = "bottomSpacer";
      this.bottomSpacer.Size = new Size(166, 0);
      this.bottomSpacer.TabIndex = 3;
      this.Controls.AddRange(new Control[2]
      {
        (Control) this.pagePanel,
        (Control) this.buttonPanel
      });
      this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.Name = nameof (WizardBase);
      this.Size = new Size(584, 392);
      this.buttonPanel.ResumeLayout(false);
      this.pagePanel.ResumeLayout(false);
      this.pageHeaderPanel.ResumeLayout(false);
      ((ISupportInitialize) this.frameworkBugFixer).EndInit();
      this.ResumeLayout(false);
    }

    protected bool Initializing => this._initializing;

    public virtual void BeginInit() => this._initializing = true;

    public virtual void EndInit()
    {
      this._initializing = false;
      this.OnColorsChanged();
      this.ActivePage = this.StartPage;
    }

    public event WizardBase.PageChangeEventHandler ActivePageChanged;

    public event WizardBase.CanPageChangeEventHandler ActivePageChanging;

    public event CancelEventHandler BackClick;

    public event UpdateEventHandler BackUpdate;

    public WizardBase()
    {
      this._pages = new WizardBase.WizardPageCollection(new WizardBase.PageEventHandler(this.PagesPageInserted), new WizardBase.PageEventHandler(this.PagesPageRemoved));
      this._history = new ArrayList();
      this._primaryColor = Color.SteelBlue;
      this._accentColor = SystemColors.ControlDark;
      this._labelColor = SystemColors.HighlightText;
      this._pageBackColor = SystemColors.Control;
      this._pageForeColor = this._labelColor;
      this._pageHeaderBackColor = this._primaryColor;
      this._pageHeaderForeColor = this._labelColor;
      this._gradientPainter = new GradientPainter();
      this._pageLinkAlignment = LeftRightAlignment.Left;
      this._buttonPanelWidth = 170;
      this._ActiveLinkBackColor = Color.Empty;
      this._ActiveLinkForeColor = Color.Empty;
      this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
      this.InitializeComponent();
    }

    protected override Control.ControlCollection CreateControlsInstance() => (Control.ControlCollection) new WizardBase.WizardBaseControlCollection(this);

    protected override void OnLayout(LayoutEventArgs e)
    {
      base.OnLayout(e);
      this.DoLayout();
      if (this._hookedIdle)
        return;
      this.HookIdle();
    }

    protected override void OnSizeChanged(EventArgs e)
    {
      base.OnSizeChanged(e);
      this.InvalidateShadows();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
    }

    protected override void OnSystemColorsChanged(EventArgs e)
    {
      this._gradientPainter.InvalidateGradients();
      this.InvalidateShadows();
      base.OnSystemColorsChanged(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
      if (!this._drawShadows || this._margin == 0 && this._insideMargin == 0)
        base.OnPaintBackground(e);
      else if (this._margin != 0)
      {
        Rectangle bounds = this.buttonPanel.Bounds;
        bounds.Width += this._margin;
        bounds.Height += this._margin;
        this._gradientPainter.DrawGradientShadow(e.Graphics, bounds, Edges.BottomRight, this.BackColor, ControlPaint.DarkDark(this.BackColor), false, this._margin);
        e.Graphics.ExcludeClip(bounds);
        bounds = this.pagePanel.Bounds;
        bounds.Width += this._margin;
        bounds.Height += this._margin;
        this._gradientPainter.DrawGradientShadow(e.Graphics, bounds, Edges.BottomRight, this.BackColor, ControlPaint.DarkDark(this.BackColor), false, this._margin);
        e.Graphics.ExcludeClip(bounds);
        using (Brush brush = (Brush) new SolidBrush(this.BackColor))
          e.Graphics.FillRectangle(brush, this.ClientRectangle);
      }
      else
      {
        if (this._insideMargin == 0)
          return;
        if (this._pageLinkAlignment == LeftRightAlignment.Left)
        {
          Rectangle bounds = this.buttonPanel.Bounds;
          bounds.Width += this._insideMargin;
          this._gradientPainter.DrawGradientShadow(e.Graphics, bounds, Edges.Right, this.BackColor, ControlPaint.DarkDark(this.BackColor), false, this._insideMargin);
        }
        else
        {
          Rectangle bounds = this.buttonPanel.Bounds;
          bounds.X -= this._insideMargin;
          this._gradientPainter.DrawGradientShadow(e.Graphics, bounds, Edges.Right, this.BackColor, ControlPaint.DarkDark(this.BackColor), false, this._insideMargin);
        }
      }
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.UnhookIdle();
        this._gradientPainter.Dispose();
        if (this.components != null)
          this.components.Dispose();
      }
      base.Dispose(disposing);
    }

    protected void HookIdle()
    {
      if (!this.DesignMode)
      {
        if (this._hookedIdle)
          return;
        Application.Idle += new EventHandler(this.ApplicationIdle);
        this._hookedIdle = true;
      }
      else
        this.UnhookIdle();
    }

    protected void UnhookIdle()
    {
      if (!this._hookedIdle)
        return;
      Application.Idle -= new EventHandler(this.ApplicationIdle);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    [Category("Wizard")]
    public WizardBase.WizardPageCollection Pages => this._pages;

    protected virtual WizardPage DefaultStartPage => this._pages.Count > 0 ? this._pages[0] : (WizardPage) null;

    [Category("Wizard")]
    public virtual WizardPage StartPage
    {
      get => this._startPage == null ? this.DefaultStartPage : this._startPage;
      set
      {
        this._startPage = value;
        this.ActivePage = this.StartPage;
      }
    }

    [Category("Wizard")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WizardPage ActivePage
    {
      get => this._activePage;
      set
      {
        if (value == this._activePage || !this.PerformCanChange(value) || !this.PerformPageHiding(this._activePage) || !this.PerformPageDisplaying(value))
          return;
        WizardPage activePage = this._activePage;
        if (value != null)
        {
          if (!this._goingBack && this._keepHistory && this._activePage != null)
          {
            this.OnHistoryAdd(new PageEventArgs(this._activePage));
            this.OnHistoryChanged();
          }
          value.Visible = true;
        }
        if (activePage != null)
        {
          activePage.Visible = false;
          activePage.OnPageHidden(EventArgs.Empty);
        }
        this._activePage = value;
        if (this._activePage != null)
        {
          this._activePage.BringToFront();
          this._activePage.OnPageDisplayed(EventArgs.Empty);
        }
        this.DoActivePageChanged(activePage);
      }
    }

    [DefaultValue(null)]
    [Category("Appearance")]
    public Image Image
    {
      get => this._image;
      set
      {
        this._image = value;
        this.UpdatePageInfo();
      }
    }

    [Category("Wizard")]
    [DefaultValue(true)]
    public bool KeepHistory
    {
      get => this._keepHistory;
      set
      {
        if (value == this._keepHistory)
          return;
        this._keepHistory = value;
        this.ClearHistory();
      }
    }

    protected virtual void OnColorsChanged()
    {
    }

    [Category("Colors")]
    public Color PageForeColor
    {
      get => this._pageForeColorSet ? this._pageForeColor : this.ForeColor;
      set
      {
        if (!(value != this._pageForeColor))
          return;
        this._pageForeColorSet = true;
        this._pageForeColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    protected bool PageForeColorSet => this._pageForeColorSet;

    protected bool ShouldSerializePageForeColor() => this._pageForeColorSet && this.PageForeColor != this.ForeColor;

    [Category("Colors")]
    public Color PageBackColor
    {
      get => this._pageBackColorSet ? this._pageBackColor : this.BackColor;
      set
      {
        if (!(value != this._pageBackColor))
          return;
        this._pageBackColorSet = true;
        this._pageBackColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    protected bool PageBackColorSet => this._pageBackColorSet;

    protected bool ShouldSerializePageBackColor() => this._pageBackColorSet && this.PageBackColor != this.BackColor;

    [Category("Colors")]
    public Color PrimaryColor
    {
      get => this._primaryColor;
      set
      {
        if (!(value != this._primaryColor))
          return;
        this._primaryColor = value;
        this.buttonPanel.BackColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializePrimaryColor() => this._primaryColor != Color.SteelBlue;

    [Category("Colors")]
    public Color AccentColor
    {
      get => this._accentColor;
      set
      {
        if (!(value != this._accentColor))
          return;
        this._accentColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializeAccentColor() => this._accentColor != SystemColors.ControlDark;

    [Category("Colors")]
    public Color LabelColor
    {
      get => this._labelColor;
      set
      {
        if (!(value != this._labelColor))
          return;
        this._labelColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializeLabelColor() => this._labelColor != SystemColors.HighlightText;

    [Category("Colors")]
    public Color PageHeaderForeColor
    {
      get => this._pageHeaderForeColor;
      set
      {
        if (!(value != this._pageHeaderForeColor))
          return;
        this._pageHeaderForeColor = value;
        this.currentScreenLabel.ForeColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializePageHeaderForeColor() => this._pageHeaderForeColor != Color.SteelBlue;

    protected void UpdatePageHeaderBackColor()
    {
      Color color = this.ActivePage == null || !(this.ActivePage.PageHeaderBackColor != Color.Empty) ? this._pageHeaderBackColor : this.ActivePage.PageHeaderBackColor;
      this.currentScreenLabel.BackColor = color;
      this.pageHeaderPanel.BackColor = color;
    }

    [Category("Colors")]
    public Color PageHeaderBackColor
    {
      get => this._pageHeaderBackColor;
      set
      {
        if (!(value != this._pageHeaderBackColor))
          return;
        this._pageHeaderBackColor = value;
        if (this.Initializing)
          return;
        this.UpdatePageHeaderBackColor();
      }
    }

    public bool ShouldSerializePageHeaderBackColor() => this._pageHeaderBackColor != Color.SteelBlue;

    [Category("Layout")]
    [DefaultValue(LeftRightAlignment.Left)]
    [Description("The side of the wizard the link area resides.")]
    public LeftRightAlignment PageLinkAlignment
    {
      get => this._pageLinkAlignment;
      set
      {
        if (value == this._pageLinkAlignment)
          return;
        this._pageLinkAlignment = value;
        this.InvalidateShadows();
        this.DoLayout();
        this.InvalidateShadows();
      }
    }

    [Category("Layout")]
    [DefaultValue(170)]
    [Description("The width of the page link area in the wizard.")]
    public int PageLinkWidth
    {
      get => this._buttonPanelWidth;
      set
      {
        if (value == this.PageLinkWidth)
          return;
        this.InvalidateShadows();
        this._buttonPanelWidth = value;
        this.DoLayout();
        this.UpdateImageSize();
        this.InvalidateShadows();
      }
    }

    [DefaultValue(true)]
    [Category("Appearance")]
    [Description("Adds a dropdownmenu to the back button listing the visited pages.")]
    public bool DropDownHistory
    {
      get => this._backDropDown;
      set
      {
        this._backDropDown = value;
        if (this._backButton == null)
          return;
        this._backButton.DropDownArrow = value;
      }
    }

    [Description("Enables or disables the back button.")]
    [DefaultValue(true)]
    [Category("Wizard")]
    public bool BackEnabled
    {
      get => this._backEnabled;
      set
      {
        if (value == this._backEnabled)
          return;
        this._backEnabled = value;
        this.UpdateBackButton();
      }
    }

    [DefaultValue(true)]
    [Category("Wizard")]
    [Description("Sets the behavior for links with TargetPage == null.")]
    public bool NullLinkIsStartPage
    {
      get => this._nullLinkIsStart;
      set => this._nullLinkIsStart = value;
    }

    [DefaultValue(-1)]
    [Description("Sets the margin from the top of the link area to the image.")]
    [Category("Wizard")]
    public int LinkAreaTopMargin
    {
      get => this._navPanelMargin;
      set
      {
        this._navPanelMargin = value;
        if (this._navPanelMargin < 0)
          this.buttonSpacerPanel.Height = this.pageHeaderPanel.Height;
        else
          this.buttonSpacerPanel.Height = this._navPanelMargin;
      }
    }

    [Description("Sets the margin from the bottom of the link area to place links.")]
    [Category("Wizard")]
    [DefaultValue(0)]
    public int LinkAreaBottomMargin
    {
      get => this._LinkAreaBottomMargin;
      set
      {
        if (value < 0 || value == this._LinkAreaBottomMargin)
          return;
        this._LinkAreaBottomMargin = value;
        this.bottomSpacer.Height = this._LinkAreaBottomMargin;
      }
    }

    [Description("Sets the distance from the outside of the control to the link and page areas.")]
    [Category("Appearance")]
    [DefaultValue(8)]
    public int OutsideMargin
    {
      get => this._margin;
      set
      {
        if (value < 0 || value == this._margin)
          return;
        this.InvalidateShadows();
        this._margin = value;
        this.DoLayout();
        this.InvalidateShadows();
      }
    }

    [DefaultValue(8)]
    [Category("Appearance")]
    [Description("Sets the additional distance between the page and link areas.")]
    public int InsideMargin
    {
      get => this._insideMargin;
      set
      {
        if (value < 0 || value == this._insideMargin)
          return;
        this.InvalidateShadows();
        this._insideMargin = value;
        this.DoLayout();
        this.InvalidateShadows();
      }
    }

    [Category("Appearance")]
    [Description("Sets whether shadows are drawn around the page and link areas.")]
    [DefaultValue(true)]
    public bool DrawShadows
    {
      get => this._drawShadows;
      set
      {
        if (value == this._drawShadows)
          return;
        this._drawShadows = value;
        this.InvalidateShadows();
      }
    }

    [Description("Sets the 3-D border style of the page area.")]
    [DefaultValue(Border3DStyle.RaisedInner)]
    [Category("Appearance")]
    public Border3DStyle PageAreaBorder
    {
      get => this.pageDockArea.Border3DStyle;
      set => this.pageDockArea.Border3DStyle = value;
    }

    [Description("Sets the 3-D border style of the link area.")]
    [DefaultValue(Border3DStyle.Adjust)]
    [Category("Appearance")]
    public Border3DStyle LinkAreaBorder
    {
      get => this.buttonPanel.Border3DStyle;
      set => this.buttonPanel.Border3DStyle = value;
    }

    [Category("Appearance")]
    [DefaultValue(null)]
    [Description("Sets the image list to use to pull images for links.")]
    public ImageList LinkImages
    {
      get => this._linkImages;
      set
      {
        this._linkImages = value;
        if (this.Initializing)
          return;
        this.OnLinkImagesChanged();
      }
    }

    [Category("Appearance")]
    [DefaultValue(-1)]
    [Description("The default image to display for links.")]
    public int LinkImageIndex
    {
      get => this._linkImageIndex;
      set
      {
        this._linkImageIndex = value;
        if (this.Initializing)
          return;
        this.OnLinkImagesChanged();
      }
    }

    [DefaultValue(-1)]
    [Category("Appearance")]
    [Description("The default image to display for traversed links.")]
    public int TraversedLinkImageIndex
    {
      get => this._traversedLinkImageIndex;
      set
      {
        this._traversedLinkImageIndex = value;
        if (this.Initializing)
          return;
        this.OnLinkImagesChanged();
      }
    }

    [Category("Appearance")]
    [Description("The placement of text within links.")]
    [DefaultValue(ContentAlignment.MiddleLeft)]
    public ContentAlignment LinkTextAlignment
    {
      get => this._linkTextAlign;
      set
      {
        this._linkTextAlign = value;
        if (this.Initializing)
          return;
        this.UpdateNextPageControl(this.ActivePage);
      }
    }

    [Category("Appearance")]
    [DefaultValue(ContentAlignment.MiddleRight)]
    [Description("The placement of images within links.")]
    public ContentAlignment LinkImageAlignment
    {
      get => this._linkImageAlign;
      set
      {
        this._linkImageAlign = value;
        if (this.Initializing)
          return;
        this.UpdateNextPageControl(this.ActivePage);
      }
    }

    [DefaultValue(0)]
    [Description("The margin of text within links.")]
    [Category("Appearance")]
    public int LinkTextMargin
    {
      get => this._linkTextMargin;
      set
      {
        this._linkTextMargin = value;
        if (this.Initializing)
          return;
        this.UpdateNextPageControl(this.ActivePage);
      }
    }

    [Description("The outside margin of links.")]
    [DefaultValue(2)]
    [Category("Appearance")]
    public int LinkMargin
    {
      get => this._linkMargin;
      set
      {
        this._linkMargin = value;
        if (this.Initializing)
          return;
        this.UpdateNextPageControl(this.ActivePage);
      }
    }

    [Category("Appearance")]
    [DefaultValue(19)]
    [Description("The height of links.")]
    public int LinkHeight
    {
      get => this._linkHeight;
      set
      {
        this._linkHeight = value;
        if (this.Initializing)
          return;
        this.UpdateNextPageControl(this.ActivePage);
      }
    }

    [Description("The foreground color for the active link.")]
    [Category("Colors")]
    public Color ActiveLinkForeColor
    {
      get => this._ActiveLinkForeColor;
      set
      {
        if (!(value != this._ActiveLinkForeColor))
          return;
        this._ActiveLinkForeColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializeActiveLinkForeColor() => this._ActiveLinkForeColor != Color.Empty;

    [Description("The background color for the active link.")]
    [Category("Colors")]
    public Color ActiveLinkBackColor
    {
      get => this._ActiveLinkBackColor;
      set
      {
        if (!(value != this._ActiveLinkBackColor))
          return;
        this._ActiveLinkBackColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializeActiveLinkBackColor() => this._ActiveLinkBackColor != Color.Empty;

    [Description("Sets whether the image should be stretched. If it is stretched, it maintains aspect ratio. If not, it centers the image.")]
    [DefaultValue(true)]
    [Category("Appearance")]
    public bool StretchImage
    {
      get => this._stretchImage;
      set
      {
        if (value == this._stretchImage)
          return;
        this._stretchImage = value;
        this.picture.SizeMode = !this._stretchImage ? PictureBoxSizeMode.CenterImage : PictureBoxSizeMode.StretchImage;
        this.UpdateImageSize();
      }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public WizardPage[] History
    {
      get
      {
        WizardPage[] history = new WizardPage[this._history.Count];
        for (int index = 0; index < this._history.Count; ++index)
          history[index] = (WizardPage) this._history[this._history.Count - index - 1];
        return history;
      }
      set
      {
        this.ClearHistory();
        for (int index = 0; index < value.GetLength(0); ++index)
          this.OnHistoryAdd(new PageEventArgs(value[index]));
        this.OnHistoryChanged();
      }
    }

    public bool ShouldSerializeHistory() => false;

    [DefaultValue(true)]
    [Category("Behavior")]
    [Description("Clears the history whenever the start page is reached.")]
    public bool ClearHistoryOnReturn
    {
      get => this._clearHistoryOnReturn;
      set => this._clearHistoryOnReturn = value;
    }

    public override ISite Site
    {
      get => base.Site;
      set
      {
        base.Site = value;
        foreach (Component page in (CollectionBase) this._pages)
          page.Site = value;
        if (this._changes != null)
          this._changes.ComponentRemoved -= new ComponentEventHandler(this.ComponentRemoved);
        this._changes = (IComponentChangeService) this.GetService(typeof (IComponentChangeService));
        if (this._changes == null)
          return;
        this._changes.ComponentRemoved += new ComponentEventHandler(this.ComponentRemoved);
      }
    }

    private void ComponentRemoved(object sender, ComponentEventArgs e)
    {
      WizardPage component = e.Component as WizardPage;
      if (!this._pages.Contains(component))
        return;
      this._pages.Remove(component);
    }

    [DefaultValue("Back")]
    [Category("Navigation")]
    public string BackText
    {
      get => this._BackText;
      set
      {
        if (!(value != this._BackText))
          return;
        this._BackText = value;
        this.UpdateBackButton();
      }
    }

    [Description("Automatically show ToolTips for pages that specify a Reason during CanDisplay.")]
    [Category("Wizard")]
    [DefaultValue(false)]
    public bool ShowReasonToolTip
    {
      get => this._ShowReasonToolTip;
      set => this._ShowReasonToolTip = value;
    }

    protected void SelectActivePage() => ((ISelectionService) this.GetService(typeof (ISelectionService)))?.SetSelectedComponents((ICollection) new Control[1]
    {
      (Control) this.ActivePage
    });

    protected void ApplicationIdle(object sender, EventArgs e)
    {
      if (this._initializing)
        return;
      this.OnUpdateLinks();
    }

    private void PopulateHistoryMenu()
    {
      this.mnuHistoryList.MenuItems.Clear();
      Hashtable hashtable = new Hashtable();
      foreach (WizardPage key in this._history)
      {
        if (!hashtable.Contains((object) key))
        {
          this.mnuHistoryList.MenuItems.Add(key.Text, new EventHandler(this.HistoryClick));
          hashtable.Add((object) key, (object) null);
        }
      }
    }

    internal void SetBackButton(ToolButton btn)
    {
      if (this._backButton != null)
        this._backButton.Click -= new EventHandler(this.BackButtonClick);
      this._backButton = btn;
      this._backButton.DropDownMenu = this.mnuHistoryList;
      this._backButton.ForeColor = SystemColors.HighlightText;
      this._backButton.ImageAlign = ContentAlignment.MiddleLeft;
      this._backButton.ImageIndex = 1;
      this._backButton.ImageList = this.navImages;
      this._backButton.Margin = 4;
      this._backButton.Name = "_backButton";
      this._backButton.Visible = false;
      this._backButton.DropDownArrow = this._backDropDown;
      this.UpdateBackButton();
      this._backButton.Click += new EventHandler(this.BackButtonClick);
    }

    protected virtual void OnBackUpdate(UpdateEventArgs e)
    {
      if (this.BackUpdate == null)
        return;
      this.BackUpdate((object) this, e);
    }

    internal void UpdateBackButton()
    {
      if (this._backButton == null)
        return;
      UpdateEventArgs e = new UpdateEventArgs(this._backEnabled, (WizardPage) null, true, WizardLinkImage.BackArrow, ContentAlignment.MiddleLeft, this._BackText, this.KeepHistory && this._history.Count > 0);
      if (e.Visible)
        e.TargetPage = (WizardPage) this._history[0];
      this.OnBackUpdate(e);
      e.ApplyToButton(this._backButton);
    }

    protected virtual bool GoBackCore(int numberOfPages)
    {
      if (numberOfPages > this._history.Count)
        return false;
      this._goingBack = true;
      try
      {
        WizardPage objB = (WizardPage) this._history[numberOfPages - 1];
        this.ActivePage = objB;
        if (object.ReferenceEquals((object) this.ActivePage, (object) objB) && this._history.Count > 0)
        {
          for (int index = 0; index < numberOfPages; ++index)
            this.OnHistoryRemove(new PageEventArgs((WizardPage) this._history[0]));
          this.OnHistoryChanged();
        }
        this.SelectActivePage();
      }
      finally
      {
        this._goingBack = false;
      }
      return true;
    }

    protected string LinkText(PageLink link)
    {
      if (link.Caption != null)
        return link.Caption;
      return link.TargetPage != null ? link.TargetPage.Text : "Return";
    }

    protected virtual bool IsActiveLink(PageLink link) => link.TargetPage == this.ActivePage;

    protected Color LinkForeColor(PageLink link)
    {
      if (link.HasTraversed)
      {
        if (link.TraversedColor != Color.Empty)
          return link.ForeColor;
        if (link.TargetPage != null && link.TargetPage.PageLinkTraversedColor != Color.Empty)
          return link.TargetPage.PageLinkTraversedColor;
        return this.IsActiveLink(link) && this._ActiveLinkForeColor != Color.Empty ? this._ActiveLinkForeColor : this._labelColor;
      }
      if (link.ForeColor != Color.Empty)
        return link.ForeColor;
      if (link.TargetPage != null && link.TargetPage.PageLinkForeColor != Color.Empty)
        return link.TargetPage.PageLinkForeColor;
      return this.IsActiveLink(link) && this._ActiveLinkForeColor != Color.Empty ? this._ActiveLinkForeColor : this._labelColor;
    }

    protected virtual int GetLinkImageIndex(PageLink link) => this._linkImages != null ? (link.HasTraversed ? (link.TraversedImageIndex < 0 ? this._traversedLinkImageIndex : link.TraversedImageIndex) : (link.ImageIndex < 0 ? this._linkImageIndex : link.ImageIndex)) : (link.TargetPage != null ? 0 : 2);

    protected virtual void SetButtonPropertiesFromPageLink(ToolButton btn, PageLink link)
    {
      if (btn == null)
        return;
      if (this._linkImages != null)
        btn.ImageList = this._linkImages;
      else
        btn.ImageList = this.navImages;
      this.wizardTips.SetToolTip((Control) btn, "No information available.");
      btn.Enabled = link.Enabled;
      btn.Visible = link.Visible;
      btn.ForeColor = this.LinkForeColor(link);
      btn.Margin = this._linkMargin;
      btn.TextMargin = this._linkTextMargin;
      btn.Height = this._linkHeight;
      if (link.TargetPage != null)
      {
        btn.Text = this.LinkText(link);
        if (this.IsActiveLink(link))
          btn.BackColor = this._ActiveLinkBackColor;
        else
          btn.BackColor = this.navPanel.BackColor;
      }
      else
      {
        btn.Text = "Return";
        btn.BackColor = this.AccentColor;
      }
      btn.ImageAlign = this._linkImageAlign;
      btn.TextAlign = this._linkTextAlign;
      btn.ImageIndex = this.GetLinkImageIndex(link);
      btn.Tag = (object) link;
    }

    protected bool PerformCanChange(WizardPage page) => this.CanChange(page);

    protected bool PerformPageHiding(WizardPage page)
    {
      PageCancelEventArgs e = new PageCancelEventArgs(page);
      this.OnPageHiding(e);
      return !e.Cancel;
    }

    protected bool PerformPageDisplaying(WizardPage page)
    {
      PageCancelEventArgs e = new PageCancelEventArgs(page);
      this.OnPageDisplaying(e);
      return !e.Cancel;
    }

    protected virtual void OnPageHiding(PageCancelEventArgs e)
    {
      if (e.Page == null)
        return;
      e.Page.OnPageHiding((CancelEventArgs) e);
    }

    protected virtual void OnPageDisplaying(PageCancelEventArgs e)
    {
      if (e.Page == null)
        return;
      e.Page.OnPageDisplaying((CancelEventArgs) e);
    }

    protected ToolTipManager TipManager => this.wizardTips;

    private void InvalidateShadows()
    {
      this.Invalidate(new Rectangle(this.buttonPanel.Right, 0, this._margin + this._insideMargin, this.buttonPanel.Height + this._margin));
      this.Invalidate(new Rectangle(this.buttonPanel.Left, this.buttonPanel.Bottom, this.buttonPanel.Width + this._margin + this._insideMargin, this._margin));
      this.Invalidate(new Rectangle(this.pagePanel.Right, 0, this._margin, this.pagePanel.Height + this._margin));
      this.Invalidate(new Rectangle(this.pagePanel.Left, this.pagePanel.Bottom, this.pagePanel.Width + this._margin, this._margin));
    }

    private void DoLayout()
    {
      switch (this._pageLinkAlignment)
      {
        case LeftRightAlignment.Left:
          this.buttonPanel.SetBounds(this._margin, this._margin, this._buttonPanelWidth, this.Height - this._margin * 2, BoundsSpecified.All);
          this.pagePanel.SetBounds(this._buttonPanelWidth + this._margin * 2 + this._insideMargin, this._margin, this.Width - this._buttonPanelWidth - this._margin * 3 - this._insideMargin, this.Height - this._margin * 2, BoundsSpecified.All);
          break;
        case LeftRightAlignment.Right:
          this.pagePanel.SetBounds(this._margin, this._margin, this.Width - this._buttonPanelWidth - this._margin * 3 - this._insideMargin, this.Height - this._margin * 2, BoundsSpecified.All);
          this.buttonPanel.SetBounds(this.pagePanel.Width + this._margin * 2 + this._insideMargin, this._margin, this._buttonPanelWidth, this.Height - this._margin * 2, BoundsSpecified.All);
          break;
      }
    }

    protected void DoActivePageChanged(WizardPage previousPage)
    {
      if (this.Disposing)
        return;
      this.UpdateNextPageControl(this._activePage);
      this.UpdatePageInfo();
      if (this.ActivePage != null)
      {
        if (this.ShouldClearHistory())
          this.ClearHistory();
        this.ActivePage.PageLinks.OnChanged((PageLink) null);
      }
      this.OnActivePageChanged(new PageChangeEventArgs(previousPage, this.ActivePage, this._goingBack));
    }

    protected void UpdateImageSize()
    {
      if (this.picture.Image == null || this.picture.Image.Height == 0 || this.picture.Image.Width == 0)
        return;
      if (this._stretchImage)
        this.picture.Height = (int) ((double) this.picture.Image.Height / (double) this.picture.Image.Width * (double) this.picture.Width);
      else
        this.picture.Height = this.picture.Image.Height;
    }

    public bool GoBack(int numberOfPages) => this.GoBackCore(numberOfPages);

    public bool CanChange(WizardPage targetPage)
    {
      if (this.Initializing || this.DesignMode)
        return true;
      if (targetPage != null)
      {
        CanDisplayEventArgs e = new CanDisplayEventArgs();
        targetPage.PerformCanDisplay(e);
        this._pageReasons[(object) targetPage] = (object) e.Reason;
        if (!e.CanDisplay || !e.IsVisible)
          return false;
      }
      bool flag = true;
      if (this.ActivePage != null)
        flag = this.ActivePage.DoCanChange(targetPage, this._goingBack);
      return flag && this.OnActivePageChanging(new PageChangeEventArgs(this.ActivePage, targetPage, this._goingBack));
    }

    public bool Traverse(WizardPage targetPage, bool goingBack)
    {
      this._goingBack = goingBack;
      if (targetPage == null && this._nullLinkIsStart)
        targetPage = this.StartPage;
      if (targetPage != null)
        this.ActivePage = targetPage;
      this._goingBack = false;
      return targetPage == this.ActivePage;
    }

    public virtual void ClearHistory()
    {
      this._history.Clear();
      this.OnHistoryChanged();
    }

    protected virtual bool ShouldClearHistory() => this._clearHistoryOnReturn && ((this.StartPage == null ? 0 : (object.ReferenceEquals((object) this.ActivePage, (object) this.StartPage) ? 1 : 0)) | (this.StartPage != null ? 0 : (object.ReferenceEquals((object) this.ActivePage, (object) this.Pages[0]) ? 1 : 0))) != 0;

    protected internal virtual void UpdatePageInfo()
    {
      if (this.ActivePage != null)
      {
        this.currentScreenLabel.Text = this.ActivePage.Text;
        this.picture.Image = this.ActivePage.Image == null ? this._image : this.ActivePage.Image;
      }
      else
      {
        this.currentScreenLabel.Text = "Welcome";
        this.picture.Image = this._image;
      }
      this.UpdateImageSize();
      this.picture.Visible = this.picture.Image != null;
      this.UpdatePageHeaderBackColor();
    }

    public virtual void UpdateNextPageControl(WizardPage currentPage)
    {
    }

    protected virtual void OnBackClick(CancelEventArgs e)
    {
      if (this.BackClick == null)
        return;
      this.BackClick((object) this, e);
    }

    protected virtual void OnModifyToolTip(ToolTipEventArgs e)
    {
    }

    protected Hashtable PageReasons => this._pageReasons;

    protected virtual void OnActivePageChanged(PageChangeEventArgs e)
    {
      this.PopulateHistoryMenu();
      this.UpdateBackButton();
      if (this.DesignMode || this.ActivePageChanged == null)
        return;
      this.ActivePageChanged((object) this, e);
    }

    protected virtual bool OnActivePageChanging(PageChangeEventArgs e) => this.DesignMode || this.ActivePageChanging == null || this.ActivePageChanging((object) this, e);

    protected virtual void OnHistoryChanged()
    {
      this.PopulateHistoryMenu();
      this.UpdateBackButton();
    }

    protected virtual void OnHistoryAdd(PageEventArgs e) => this._history.Insert(0, (object) e.Page);

    protected virtual void OnHistoryRemove(PageEventArgs e) => this._history.Remove((object) e.Page);

    protected virtual void OnPageInserted(PageEventArgs e)
    {
    }

    protected virtual void OnPageRemoved(PageEventArgs e)
    {
    }

    public void PerformUpdate() => this.OnUpdateLinks();

    protected virtual void OnUpdateLinks() => this.UpdateBackButton();

    protected void PerformLinkUpdate(PageLinkCollection links)
    {
      foreach (PageLink link in (CollectionBase) links)
      {
        if (link.TargetPage != null)
        {
          CanDisplayEventArgs e = new CanDisplayEventArgs();
          link.Enabled = link.TargetPage.PerformCanDisplay(e);
          link.Visible = e.IsVisible;
          this._pageReasons[(object) link.TargetPage] = (object) e.Reason;
        }
      }
    }

    protected virtual void OnLinkImagesChanged()
    {
    }

    protected bool CanBackClick()
    {
      CancelEventArgs e = new CancelEventArgs();
      this.OnBackClick(e);
      return !e.Cancel;
    }

    private void BackButtonClick(object sender, EventArgs e)
    {
      if (this.backClicking || !this.CanBackClick())
        return;
      this.backClicking = true;
      try
      {
        if (this._backButton.Tag is WizardPage)
          this.Traverse((WizardPage) this._backButton.Tag, false);
        else
          this.GoBack((int) this._backButton.Tag);
      }
      finally
      {
        this.backClicking = false;
      }
    }

    private void HistoryClick(object sender, EventArgs e) => this.GoBack(((MenuItem) sender).Index + 1);

    private void PagesPageInserted(object sender, PageEventArgs e)
    {
      if (e.Page != null)
      {
        e.Page.Wizard = this;
        e.Page.Dock = DockStyle.Fill;
        e.Page.Visible = false;
        this.pageDockArea.Controls.Add((Control) e.Page);
        if (this.DesignMode)
          this.ActivePage = e.Page;
      }
      this.OnPageInserted(e);
    }

    private void PagesPageRemoved(object sender, PageEventArgs e)
    {
      if (this.Disposing)
        return;
      if (e.Page != null)
      {
        e.Page.Wizard = (WizardBase) null;
        e.Page.Dock = DockStyle.None;
        if (e.Page == this._startPage)
          this._startPage = (WizardPage) null;
        if (e.Page == this.ActivePage)
          this.ActivePage = this.Disposing || this.StartPage == null ? (WizardPage) null : this.StartPage;
        else if (!this.Disposing)
          this.UpdateNextPageControl(this.ActivePage);
      }
      this.OnPageRemoved(e);
    }

    private void wizardTips_ToolTip(object sender, ToolTipEventArgs e)
    {
      if (!this._ShowReasonToolTip)
      {
        e.ToolTip = "";
      }
      else
      {
        e.Alignment = ContentAlignment.BottomLeft;
        e.ShowAtCursor = false;
        e.Location = new Point(e.Control.Width - 16, -1);
        e.ToolTip = !(e.Control.Tag is PageLink tag) || tag.TargetPage == null || !this._pageReasons.Contains((object) tag.TargetPage) ? "" : (string) this._pageReasons[(object) tag.TargetPage];
        this.OnModifyToolTip(e);
      }
    }

    public delegate void PageChangeEventHandler(object sender, PageChangeEventArgs e);

    public delegate bool CanPageChangeEventHandler(object sender, PageChangeEventArgs e);

    public delegate void PageEventHandler(object sender, PageEventArgs e);

    public class WizardPageCollection : CollectionBase
    {
      private int _updateCount = 0;

      public event WizardBase.PageEventHandler PageInserted;

      public event WizardBase.PageEventHandler PageRemoved;

      public WizardPageCollection(
        WizardBase.PageEventHandler pageInserted,
        WizardBase.PageEventHandler pageRemoved)
      {
        this.PageInserted += pageInserted;
        this.PageRemoved += pageRemoved;
      }

      public void BeginUpdate() => ++this._updateCount;

      public void EndUpdate()
      {
        if (this._updateCount <= 0)
          return;
        --this._updateCount;
      }

      public virtual void OnPageInserted(WizardPage page)
      {
        if (this._updateCount != 0 || this.PageInserted == null)
          return;
        this.PageInserted((object) this, new PageEventArgs(page));
      }

      public virtual void OnPageRemoved(WizardPage page)
      {
        if (this._updateCount != 0 || this.PageRemoved == null)
          return;
        this.PageRemoved((object) this, new PageEventArgs(page));
      }

      protected override void OnRemoveComplete(int index, object value)
      {
        base.OnRemoveComplete(index, value);
        this.OnPageRemoved((WizardPage) value);
      }

      protected override void OnInsertComplete(int index, object value)
      {
        base.OnInsertComplete(index, value);
        this.OnPageInserted((WizardPage) value);
      }

      protected override void OnValidate(object value)
      {
        if (!(value is WizardPage))
          throw new ArgumentException("Only objects of type WizardPage are allowed in this collection.", nameof (value));
      }

      public void SetPageLinkChain(WizardPage[] pageChain)
      {
        for (int index = 0; index < pageChain.Length - 1; ++index)
          pageChain[index].PageLinks.AddLinkTo(pageChain[index + 1]);
      }

      public bool Move(WizardPage page, int index)
      {
        int index1 = this.InnerList.IndexOf((object) page);
        if (index1 < 0 || index < 0 || index > this.InnerList.Count - 1)
          return false;
        if (index1 == index)
          return true;
        this.InnerList.RemoveAt(index1);
        if (index == this.InnerList.Count)
          this.InnerList.Add((object) page);
        else if (index > index1)
          this.InnerList.Insert(index - 1, (object) page);
        else
          this.InnerList.Insert(index, (object) page);
        return true;
      }

      public WizardPage this[int Index]
      {
        get => (WizardPage) this.InnerList[Index];
        set
        {
          this.InnerList[Index] = (object) value;
          this.OnPageInserted(value);
        }
      }

      public void AddRange(WizardPage[] pages)
      {
        foreach (WizardPage page in pages)
          this.Add(page);
      }

      public int Add(WizardPage value)
      {
        int num1 = this.InnerList.IndexOf((object) value);
        if (num1 >= 0)
          return num1;
        int num2 = this.InnerList.Add((object) value);
        this.OnPageInserted(value);
        return num2;
      }

      public void Remove(WizardPage value)
      {
        this.InnerList.Remove((object) value);
        this.OnPageRemoved(value);
      }

      public bool Contains(WizardPage value) => this.InnerList.Contains((object) value);

      public int IndexOf(WizardPage value) => this.InnerList.IndexOf((object) value);

      public void Insert(int index, WizardPage value)
      {
        if (this.InnerList.IndexOf((object) value) >= 0)
          this.InnerList.Remove((object) value);
        this.InnerList.Insert(index, (object) value);
        this.OnPageInserted(value);
      }
    }

    public class WizardBaseControlCollection : Control.ControlCollection
    {
      private WizardBase _owner;

      public WizardBaseControlCollection(WizardBase owner)
        : base((Control) owner)
      {
        this._owner = owner;
      }

      public override void Add(Control value)
      {
        if (value is WizardPage)
          this._owner.Pages.Add((WizardPage) value);
        else
          base.Add(value);
      }
    }

    public class WizardBaseDesigner : ControlDesigner
    {
      private bool _resizing;
      private int _resizeOffset;

      protected override bool GetHitTest(Point point)
      {
        WizardBase control = (WizardBase) this.Control;
        return control._backButton != null && control._backButton.Enabled && control._backButton.ClientRectangle.Contains(control._backButton.PointToClient(point)) || base.GetHitTest(point);
      }

      public void OnAddPage(object sender, EventArgs e)
      {
        WizardPage component = (WizardPage) ((IDesignerHost) this.GetService(typeof (IDesignerHost))).CreateComponent(typeof (WizardPage));
        component.Wizard = (WizardBase) this.Control;
        component.Text = component.Name;
        ((WizardBase) this.Control).SelectActivePage();
      }

      public void OnAddFromAssembly(object senter, EventArgs e)
      {
        PageCollectionEditor collectionEditor = new PageCollectionEditor((WizardBase) this.Control, (IDesignerHost) this.GetService(typeof (IDesignerHost)));
      }

      public override DesignerVerbCollection Verbs => new DesignerVerbCollection()
      {
        new DesignerVerb("Add Page", new EventHandler(this.OnAddPage)),
        new DesignerVerb("Add Page from Assembly...", new EventHandler(this.OnAddFromAssembly))
      };

      public override ICollection AssociatedComponents => (ICollection) new ArrayList((ICollection) ((WizardBase) this.Control)._pages);

      protected bool MouseCanResize(Point p, out int offset)
      {
        WizardBase control = (WizardBase) this.Control;
        offset = 0;
        switch (control.PageLinkAlignment)
        {
          case LeftRightAlignment.Left:
            if (p.X > control.buttonPanel.Right && p.X < control.pagePanel.Left)
            {
              offset = p.X - control.buttonPanel.Right;
              return true;
            }
            break;
          case LeftRightAlignment.Right:
            if (p.X > control.pagePanel.Right && p.X < control.buttonPanel.Left)
            {
              offset = p.X - control.pagePanel.Right;
              return true;
            }
            break;
        }
        return false;
      }

      protected override void OnMouseDragBegin(int x, int y)
      {
        this._resizing = this.MouseCanResize(this.Control.PointToClient(new Point(x, y)), out this._resizeOffset);
        if (this._resizing)
          return;
        base.OnMouseDragBegin(x, y);
      }

      protected override void OnMouseDragMove(int x, int y)
      {
        if (this._resizing)
        {
          WizardBase control = (WizardBase) this.Control;
          Point client = control.PointToClient(new Point(x, y));
          IComponentChangeService service = (IComponentChangeService) this.GetService(typeof (IComponentChangeService));
          PropertyDescriptor member = TypeDescriptor.GetProperties((object) control).Find("PageLinkWidth", false);
          int pageLinkWidth = control.PageLinkWidth;
          service.OnComponentChanging((object) control, (MemberDescriptor) member);
          try
          {
            switch (control.PageLinkAlignment)
            {
              case LeftRightAlignment.Left:
                control.PageLinkWidth = client.X - control.buttonPanel.Left - this._resizeOffset;
                break;
              case LeftRightAlignment.Right:
                control.PageLinkWidth = control.buttonPanel.Right - client.X - this._resizeOffset;
                break;
            }
            control.Update();
          }
          finally
          {
            service.OnComponentChanged((object) control, (MemberDescriptor) member, (object) pageLinkWidth, (object) control.PageLinkWidth);
          }
        }
        else
          base.OnMouseDragMove(x, y);
      }

      protected override void OnMouseDragEnd(bool cancel)
      {
        this._resizing = false;
        base.OnMouseDragEnd(cancel);
      }

      protected override void OnSetCursor()
      {
        WizardBase control = (WizardBase) this.Control;
        bool flag = this._resizing;
        if (!flag)
          flag = this.MouseCanResize(control.PointToClient(Cursor.Position), out int _);
        if (flag)
          Cursor.Current = Cursors.VSplit;
        else
          Cursor.Current = Cursors.Default;
      }
    }
  }
}
