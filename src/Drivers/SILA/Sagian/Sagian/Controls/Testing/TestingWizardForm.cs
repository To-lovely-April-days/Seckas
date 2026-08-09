
// Type: Sagian.Controls.Testing.TestingWizardForm




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingWizardForm : Form
  {
    private IContainer components;
    private Panel pnlVerify;
    private Panel pnlBottom;
    private Button btnNext;
    private ToolButton btnFail;
    private ContextMenu ctxFail;
    private MenuItem miFailStep;
    private MenuItem miFailPlan;
    private Button btnBack;
    private Label lblStatus;
    private Panel panel1;
    private Panel panel2;
    private Label lblVerify;
    private TreeBase verifyTree;
    private RichTextBox tbStepText;
    private Panel pnlComment;
    private TextBox tbComment;
    private Panel pnlCommentHeader;
    private Label lblComment;
    private ToolButton btnPinComment;
    private TextBox tbShortComment;
    private ImageList pinImages;
    private Panel pnlFailureInfo;
    private PictureBox pbFailureImage;
    private Label lblResult;
    private BorderPanel borderPanel1;
    private PictureBox pbSuccessImage;
    private Panel pnlMain;
    private DripDropPanel ddpanelStepList;
    private Panel pnlStepList;
    private AutoSizeToolBar stepListToolbar;
    private TreeBase stepList;
    private ImageList stepListImages;
    private ToolBarButton tbViewStep;
    private Button btnUnFail;
    private Splitter splitter1;
    private Panel panel3;
    private Label lblRunningTime;
    private Button btnPause;
    private Timer runningTimer;
    private ImageList toolbarImages;
    private SaveFileDialog saveStateDialog;
    private SaveFileDialog saveXmlDialog;
    private AutoSizeToolBar toolbar;
    private ToolBarButton tbExportResults;
    private ToolBarButton tbSaveState;
    private Splitter splitter2;
    private ToolBarButton tbViewInstructions;
    private Panel pnlRerun;
    private Button btnRerun;
    private Panel pnlText;
    private TestingWizardPlan _Plan;
    private TestPlanStep CurrentStep;
    private bool SplitterIsMoving = false;
    private bool IsPaused = false;
    private bool PanelExpandedChanging = false;

    public TestingWizardForm()
    {
      this.InitializeComponent();
      this.UpdatePinButton();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (TestingWizardForm));
      this.pnlText = new Panel();
      this.tbStepText = new RichTextBox();
      this.pnlRerun = new Panel();
      this.btnRerun = new Button();
      this.pnlVerify = new Panel();
      this.verifyTree = new TreeBase();
      this.lblVerify = new Label();
      this.pnlBottom = new Panel();
      this.panel2 = new Panel();
      this.lblStatus = new Label();
      this.panel3 = new Panel();
      this.btnPause = new Button();
      this.lblRunningTime = new Label();
      this.panel1 = new Panel();
      this.btnNext = new Button();
      this.btnBack = new Button();
      this.btnFail = new ToolButton();
      this.ctxFail = new ContextMenu();
      this.miFailStep = new MenuItem();
      this.miFailPlan = new MenuItem();
      this.pnlComment = new Panel();
      this.tbComment = new TextBox();
      this.pnlCommentHeader = new Panel();
      this.tbShortComment = new TextBox();
      this.lblComment = new Label();
      this.btnPinComment = new ToolButton();
      this.pinImages = new ImageList(this.components);
      this.pnlFailureInfo = new Panel();
      this.btnUnFail = new Button();
      this.pbSuccessImage = new PictureBox();
      this.lblResult = new Label();
      this.pbFailureImage = new PictureBox();
      this.borderPanel1 = new BorderPanel();
      this.pnlMain = new Panel();
      this.splitter2 = new Splitter();
      this.toolbar = new AutoSizeToolBar();
      this.tbExportResults = new ToolBarButton();
      this.tbSaveState = new ToolBarButton();
      this.tbViewInstructions = new ToolBarButton();
      this.toolbarImages = new ImageList(this.components);
      this.ddpanelStepList = new DripDropPanel();
      this.pnlStepList = new Panel();
      this.stepList = new TreeBase();
      this.stepListImages = new ImageList(this.components);
      this.stepListToolbar = new AutoSizeToolBar();
      this.tbViewStep = new ToolBarButton();
      this.splitter1 = new Splitter();
      this.runningTimer = new Timer(this.components);
      this.saveStateDialog = new SaveFileDialog();
      this.saveXmlDialog = new SaveFileDialog();
      this.pnlText.SuspendLayout();
      this.pnlRerun.SuspendLayout();
      this.pnlVerify.SuspendLayout();
      this.verifyTree.BeginInit();
      this.pnlBottom.SuspendLayout();
      this.panel2.SuspendLayout();
      this.panel3.SuspendLayout();
      this.panel1.SuspendLayout();
      this.pnlComment.SuspendLayout();
      this.pnlCommentHeader.SuspendLayout();
      this.pnlFailureInfo.SuspendLayout();
      this.pnlMain.SuspendLayout();
      this.toolbar.BeginInit();
      this.ddpanelStepList.BeginInit();
      this.ddpanelStepList.SuspendLayout();
      this.pnlStepList.SuspendLayout();
      this.stepList.BeginInit();
      this.stepListToolbar.BeginInit();
      this.SuspendLayout();
      this.pnlText.Controls.Add((Control) this.tbStepText);
      this.pnlText.Controls.Add((Control) this.pnlRerun);
      this.pnlText.Dock = DockStyle.Top;
      this.pnlText.DockPadding.All = 8;
      this.pnlText.Location = new Point(0, 54);
      this.pnlText.Name = "pnlText";
      this.pnlText.Size = new Size(624, 164);
      this.pnlText.TabIndex = 0;
      this.pnlText.Visible = false;
      this.tbStepText.BackColor = SystemColors.Control;
      this.tbStepText.BorderStyle = BorderStyle.None;
      this.tbStepText.Dock = DockStyle.Fill;
      this.tbStepText.Font = new Font("Tahoma", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.tbStepText.Location = new Point(8, 8);
      this.tbStepText.Name = "tbStepText";
      this.tbStepText.ReadOnly = true;
      this.tbStepText.Size = new Size(608, 108);
      this.tbStepText.TabIndex = 0;
      this.tbStepText.Text = "Step Text Goes Here";
      this.tbStepText.LinkClicked += new LinkClickedEventHandler(this.tbStepText_LinkClicked);
      this.pnlRerun.Controls.Add((Control) this.btnRerun);
      this.pnlRerun.Dock = DockStyle.Bottom;
      this.pnlRerun.Location = new Point(8, 116);
      this.pnlRerun.Name = "pnlRerun";
      this.pnlRerun.Size = new Size(608, 40);
      this.pnlRerun.TabIndex = 1;
      this.btnRerun.Anchor = AnchorStyles.Top;
      this.btnRerun.Image = (Image) resourceManager.GetObject("btnRerun.Image");
      this.btnRerun.ImageAlign = ContentAlignment.MiddleLeft;
      this.btnRerun.Location = new Point(226, 4);
      this.btnRerun.Name = "btnRerun";
      this.btnRerun.Size = new Size(160, 32);
      this.btnRerun.TabIndex = 2;
      this.btnRerun.Text = "Run this step again";
      this.btnRerun.Click += new EventHandler(this.btnRerun_Click);
      this.pnlVerify.Controls.Add((Control) this.verifyTree);
      this.pnlVerify.Controls.Add((Control) this.lblVerify);
      this.pnlVerify.Dock = DockStyle.Fill;
      this.pnlVerify.Location = new Point(0, 246);
      this.pnlVerify.Name = "pnlVerify";
      this.pnlVerify.Size = new Size(624, 89);
      this.pnlVerify.TabIndex = 1;
      this.pnlVerify.Visible = false;
      this.verifyTree.AutoCheck = true;
      this.verifyTree.AutoEdit = false;
      this.verifyTree.BackColor = SystemColors.Info;
      this.verifyTree.Dock = DockStyle.Fill;
      this.verifyTree.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.verifyTree.ForeColor = SystemColors.InfoText;
      this.verifyTree.FullRowSelect = true;
      this.verifyTree.HorizontalGridLines = true;
      this.verifyTree.Location = new Point(0, 19);
      this.verifyTree.Name = "verifyTree";
      this.verifyTree.ReadOnly = true;
      this.verifyTree.ShowButtons = false;
      this.verifyTree.ShowLines = false;
      this.verifyTree.Size = new Size(624, 70);
      this.verifyTree.TabIndex = 1;
      this.verifyTree.Text = "treeBase1";
      this.verifyTree.NodeCheckStateChanged += new NodeEventHandler(this.verifyTree_NodeCheckStateChanged);
      this.lblVerify.BackColor = SystemColors.ControlDarkDark;
      this.lblVerify.Dock = DockStyle.Top;
      this.lblVerify.ForeColor = SystemColors.ControlLightLight;
      this.lblVerify.Location = new Point(0, 0);
      this.lblVerify.Name = "lblVerify";
      this.lblVerify.Size = new Size(624, 19);
      this.lblVerify.TabIndex = 0;
      this.lblVerify.Text = "Once you have completed the step, verify that the following are true:";
      this.lblVerify.TextAlign = ContentAlignment.MiddleLeft;
      this.pnlBottom.Controls.Add((Control) this.panel2);
      this.pnlBottom.Controls.Add((Control) this.panel3);
      this.pnlBottom.Controls.Add((Control) this.panel1);
      this.pnlBottom.Dock = DockStyle.Bottom;
      this.pnlBottom.Location = new Point(0, 335);
      this.pnlBottom.Name = "pnlBottom";
      this.pnlBottom.Size = new Size(624, 56);
      this.pnlBottom.TabIndex = 2;
      this.panel2.Controls.Add((Control) this.lblStatus);
      this.panel2.Dock = DockStyle.Fill;
      this.panel2.DockPadding.All = 4;
      this.panel2.Location = new Point(104, 0);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(224, 56);
      this.panel2.TabIndex = 5;
      this.lblStatus.Dock = DockStyle.Fill;
      this.lblStatus.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.lblStatus.Location = new Point(4, 4);
      this.lblStatus.Name = "lblStatus";
      this.lblStatus.Size = new Size(216, 48);
      this.lblStatus.TabIndex = 3;
      this.lblStatus.Text = "Click the Next button once you have completed this step.";
      this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
      this.panel3.Controls.Add((Control) this.btnPause);
      this.panel3.Controls.Add((Control) this.lblRunningTime);
      this.panel3.Dock = DockStyle.Left;
      this.panel3.Location = new Point(0, 0);
      this.panel3.Name = "panel3";
      this.panel3.Size = new Size(104, 56);
      this.panel3.TabIndex = 6;
      this.btnPause.FlatStyle = FlatStyle.Flat;
      this.btnPause.Location = new Point(5, 26);
      this.btnPause.Name = "btnPause";
      this.btnPause.Size = new Size(94, 23);
      this.btnPause.TabIndex = 1;
      this.btnPause.Text = "Pause";
      this.btnPause.Click += new EventHandler(this.btnPause_Click);
      this.lblRunningTime.Dock = DockStyle.Top;
      this.lblRunningTime.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.lblRunningTime.Location = new Point(0, 0);
      this.lblRunningTime.Name = "lblRunningTime";
      this.lblRunningTime.Size = new Size(104, 24);
      this.lblRunningTime.TabIndex = 0;
      this.lblRunningTime.Text = "00:00";
      this.lblRunningTime.TextAlign = ContentAlignment.MiddleCenter;
      this.panel1.Controls.Add((Control) this.btnNext);
      this.panel1.Controls.Add((Control) this.btnBack);
      this.panel1.Controls.Add((Control) this.btnFail);
      this.panel1.Dock = DockStyle.Right;
      this.panel1.Location = new Point(328, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(296, 56);
      this.panel1.TabIndex = 4;
      this.btnNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnNext.FlatStyle = FlatStyle.Flat;
      this.btnNext.Image = (Image) resourceManager.GetObject("btnNext.Image");
      this.btnNext.ImageAlign = ContentAlignment.MiddleRight;
      this.btnNext.Location = new Point(200, 8);
      this.btnNext.Name = "btnNext";
      this.btnNext.Size = new Size(88, 36);
      this.btnNext.TabIndex = 0;
      this.btnNext.Text = "Next";
      this.btnNext.Click += new EventHandler(this.btnNext_Click);
      this.btnBack.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnBack.FlatStyle = FlatStyle.Flat;
      this.btnBack.Image = (Image) resourceManager.GetObject("btnBack.Image");
      this.btnBack.ImageAlign = ContentAlignment.MiddleLeft;
      this.btnBack.Location = new Point(104, 8);
      this.btnBack.Name = "btnBack";
      this.btnBack.Size = new Size(88, 36);
      this.btnBack.TabIndex = 2;
      this.btnBack.Text = "Back";
      this.btnBack.Click += new EventHandler(this.btnBack_Click);
      this.btnFail.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.btnFail.DropDownArrow = true;
      this.btnFail.DropDownArrowWidth = 12;
      this.btnFail.DropDownMenu = this.ctxFail;
      this.btnFail.Image = (Image) resourceManager.GetObject("btnFail.Image");
      this.btnFail.ImageAlign = ContentAlignment.MiddleLeft;
      this.btnFail.Location = new Point(4, 8);
      this.btnFail.MouseInControl = false;
      this.btnFail.Name = "btnFail";
      this.btnFail.Size = new Size(92, 36);
      this.btnFail.TabIndex = 1;
      this.btnFail.Text = "Fail";
      this.btnFail.Click += new EventHandler(this.btnFail_Click);
      this.ctxFail.MenuItems.AddRange(new MenuItem[2]
      {
        this.miFailStep,
        this.miFailPlan
      });
      this.miFailStep.Index = 0;
      this.miFailStep.Text = "Fail this step";
      this.miFailStep.Click += new EventHandler(this.miFailStep_Click);
      this.miFailPlan.Index = 1;
      this.miFailPlan.Text = "Fail entire plan (and abort)";
      this.miFailPlan.Click += new EventHandler(this.miFailPlan_Click);
      this.pnlComment.Controls.Add((Control) this.tbComment);
      this.pnlComment.Dock = DockStyle.Fill;
      this.pnlComment.Location = new Point(0, 246);
      this.pnlComment.Name = "pnlComment";
      this.pnlComment.Size = new Size(624, 89);
      this.pnlComment.TabIndex = 3;
      this.pnlComment.Visible = false;
      this.tbComment.AutoSize = false;
      this.tbComment.BorderStyle = BorderStyle.FixedSingle;
      this.tbComment.Dock = DockStyle.Fill;
      this.tbComment.Location = new Point(0, 0);
      this.tbComment.Multiline = true;
      this.tbComment.Name = "tbComment";
      this.tbComment.ScrollBars = ScrollBars.Vertical;
      this.tbComment.Size = new Size(624, 89);
      this.tbComment.TabIndex = 1;
      this.tbComment.Text = "";
      this.tbComment.TextChanged += new EventHandler(this.tbComment_TextChanged);
      this.pnlCommentHeader.Controls.Add((Control) this.tbShortComment);
      this.pnlCommentHeader.Controls.Add((Control) this.lblComment);
      this.pnlCommentHeader.Controls.Add((Control) this.btnPinComment);
      this.pnlCommentHeader.Dock = DockStyle.Top;
      this.pnlCommentHeader.Location = new Point(0, 223);
      this.pnlCommentHeader.Name = "pnlCommentHeader";
      this.pnlCommentHeader.Size = new Size(624, 23);
      this.pnlCommentHeader.TabIndex = 4;
      this.tbShortComment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
      this.tbShortComment.AutoSize = false;
      this.tbShortComment.BorderStyle = BorderStyle.FixedSingle;
      this.tbShortComment.Location = new Point(72, 0);
      this.tbShortComment.Multiline = true;
      this.tbShortComment.Name = "tbShortComment";
      this.tbShortComment.Size = new Size(520, 23);
      this.tbShortComment.TabIndex = 5;
      this.tbShortComment.Text = "";
      this.tbShortComment.TextChanged += new EventHandler(this.tbShortComment_TextChanged);
      this.lblComment.BackColor = SystemColors.ControlDark;
      this.lblComment.Dock = DockStyle.Fill;
      this.lblComment.ForeColor = SystemColors.ControlLightLight;
      this.lblComment.Location = new Point(0, 0);
      this.lblComment.Name = "lblComment";
      this.lblComment.Size = new Size(592, 23);
      this.lblComment.TabIndex = 3;
      this.lblComment.Text = "Comment:";
      this.lblComment.TextAlign = ContentAlignment.MiddleLeft;
      this.btnPinComment.BackColor = SystemColors.ControlDark;
      this.btnPinComment.Dock = DockStyle.Right;
      this.btnPinComment.ImageIndex = 0;
      this.btnPinComment.ImageList = this.pinImages;
      this.btnPinComment.Location = new Point(592, 0);
      this.btnPinComment.MouseInControl = false;
      this.btnPinComment.Name = "btnPinComment";
      this.btnPinComment.Size = new Size(32, 23);
      this.btnPinComment.TabIndex = 4;
      this.btnPinComment.Click += new EventHandler(this.btnPinComment_Click);
      this.pinImages.ImageSize = new Size(16, 16);
      this.pinImages.ImageStream = (ImageListStreamer) resourceManager.GetObject("pinImages.ImageStream");
      this.pinImages.TransparentColor = Color.Transparent;
      this.pnlFailureInfo.Controls.Add((Control) this.btnUnFail);
      this.pnlFailureInfo.Controls.Add((Control) this.pbSuccessImage);
      this.pnlFailureInfo.Controls.Add((Control) this.lblResult);
      this.pnlFailureInfo.Controls.Add((Control) this.pbFailureImage);
      this.pnlFailureInfo.Controls.Add((Control) this.borderPanel1);
      this.pnlFailureInfo.Dock = DockStyle.Top;
      this.pnlFailureInfo.Location = new Point(0, 22);
      this.pnlFailureInfo.Name = "pnlFailureInfo";
      this.pnlFailureInfo.Size = new Size(624, 32);
      this.pnlFailureInfo.TabIndex = 5;
      this.pnlFailureInfo.Visible = false;
      this.btnUnFail.FlatStyle = FlatStyle.Flat;
      this.btnUnFail.Location = new Point(302, 3);
      this.btnUnFail.Name = "btnUnFail";
      this.btnUnFail.Size = new Size(104, 23);
      this.btnUnFail.TabIndex = 4;
      this.btnUnFail.Text = "Un-Fail this step";
      this.btnUnFail.Click += new EventHandler(this.btnUnFail_Click);
      this.pbSuccessImage.Image = (Image) resourceManager.GetObject("pbSuccessImage.Image");
      this.pbSuccessImage.Location = new Point(9, 7);
      this.pbSuccessImage.Name = "pbSuccessImage";
      this.pbSuccessImage.Size = new Size(20, 20);
      this.pbSuccessImage.SizeMode = PictureBoxSizeMode.CenterImage;
      this.pbSuccessImage.TabIndex = 3;
      this.pbSuccessImage.TabStop = false;
      this.lblResult.AutoSize = true;
      this.lblResult.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.lblResult.Location = new Point(32, 8);
      this.lblResult.Name = "lblResult";
      this.lblResult.Size = new Size(271, 19);
      this.lblResult.TabIndex = 1;
      this.lblResult.Text = "This step has already been executed (failed).";
      this.pbFailureImage.Image = (Image) resourceManager.GetObject("pbFailureImage.Image");
      this.pbFailureImage.Location = new Point(9, 7);
      this.pbFailureImage.Name = "pbFailureImage";
      this.pbFailureImage.Size = new Size(20, 20);
      this.pbFailureImage.SizeMode = PictureBoxSizeMode.CenterImage;
      this.pbFailureImage.TabIndex = 0;
      this.pbFailureImage.TabStop = false;
      this.borderPanel1.BackColor = SystemColors.ControlDark;
      this.borderPanel1.Border3DStyle = Border3DStyle.Etched;
      this.borderPanel1.Dock = DockStyle.Bottom;
      this.borderPanel1.Location = new Point(0, 28);
      this.borderPanel1.Name = "borderPanel1";
      this.borderPanel1.Size = new Size(624, 4);
      this.borderPanel1.TabIndex = 2;
      this.borderPanel1.Text = "borderPanel1";
      this.pnlMain.Controls.Add((Control) this.pnlComment);
      this.pnlMain.Controls.Add((Control) this.pnlVerify);
      this.pnlMain.Controls.Add((Control) this.pnlCommentHeader);
      this.pnlMain.Controls.Add((Control) this.splitter2);
      this.pnlMain.Controls.Add((Control) this.pnlText);
      this.pnlMain.Controls.Add((Control) this.pnlBottom);
      this.pnlMain.Controls.Add((Control) this.pnlFailureInfo);
      this.pnlMain.Controls.Add((Control) this.toolbar);
      this.pnlMain.Dock = DockStyle.Fill;
      this.pnlMain.Location = new Point(0, 0);
      this.pnlMain.Name = "pnlMain";
      this.pnlMain.Size = new Size(624, 391);
      this.pnlMain.TabIndex = 6;
      this.splitter2.BackColor = SystemColors.Control;
      this.splitter2.Dock = DockStyle.Top;
      this.splitter2.Location = new Point(0, 218);
      this.splitter2.Name = "splitter2";
      this.splitter2.Size = new Size(624, 5);
      this.splitter2.TabIndex = 13;
      this.splitter2.TabStop = false;
      this.splitter2.MouseEnter += new EventHandler(this.splitter_MouseEnter);
      this.splitter2.MouseLeave += new EventHandler(this.splitter_MouseLeave);
      this.toolbar.Appearance = ToolBarAppearance.Flat;
      this.toolbar.Buttons.AddRange(new ToolBarButton[3]
      {
        this.tbExportResults,
        this.tbSaveState,
        this.tbViewInstructions
      });
      this.toolbar.Divider = false;
      this.toolbar.DoubleBuffered = false;
      this.toolbar.DropDownArrows = true;
      this.toolbar.ImageList = this.toolbarImages;
      this.toolbar.Location = new Point(0, 0);
      this.toolbar.Name = "toolbar";
      this.toolbar.ShowToolTips = true;
      this.toolbar.Size = new Size(624, 22);
      this.toolbar.TabIndex = 10;
      this.toolbar.TextAlign = ToolBarTextAlign.Right;
      this.toolbar.ButtonClick += new ToolBarButtonClickEventHandler(this.toolbar_ButtonClick);
      this.tbExportResults.ImageIndex = 1;
      this.tbExportResults.Text = "Save Results";
      this.tbExportResults.ToolTipText = "Save test plan results";
      this.tbSaveState.ImageIndex = 2;
      this.tbSaveState.Text = "Save State";
      this.tbSaveState.ToolTipText = "Save Test Plan State";
      this.tbViewInstructions.ImageIndex = 4;
      this.tbViewInstructions.Text = "View Test Instructions";
      this.tbViewInstructions.Visible = false;
      this.toolbarImages.ImageSize = new Size(16, 16);
      this.toolbarImages.ImageStream = (ImageListStreamer) resourceManager.GetObject("toolbarImages.ImageStream");
      this.toolbarImages.TransparentColor = Color.Transparent;
      this.ddpanelStepList.Controls.Add((Control) this.pnlStepList);
      this.ddpanelStepList.Dock = DockStyle.Bottom;
      this.ddpanelStepList.ExpandedSize = 250;
      this.ddpanelStepList.IsCollapsed = true;
      this.ddpanelStepList.Location = new Point(0, 391);
      this.ddpanelStepList.Name = "ddpanelStepList";
      this.ddpanelStepList.Size = new Size(624, 19);
      this.ddpanelStepList.TabIndex = 1;
      this.ddpanelStepList.Text = "Step List";
      this.ddpanelStepList.Collapsed += new EventHandler(this.ddpanelStepList_Collapsed);
      this.ddpanelStepList.Collapsing += new CancelEventHandler(this.ddpanelStepList_Collapsing);
      this.ddpanelStepList.SizeChanged += new EventHandler(this.ddpanelStepList_SizeChanged);
      this.ddpanelStepList.Expanding += new CancelEventHandler(this.ddpanelStepList_Expanding);
      this.ddpanelStepList.Expanded += new EventHandler(this.ddpanelStepList_Expanded);
      this.pnlStepList.Controls.Add((Control) this.stepList);
      this.pnlStepList.Controls.Add((Control) this.stepListToolbar);
      this.pnlStepList.Dock = DockStyle.Fill;
      this.pnlStepList.Location = new Point(0, 19);
      this.pnlStepList.Name = "pnlStepList";
      this.pnlStepList.Size = new Size(624, 0);
      this.pnlStepList.TabIndex = 0;
      this.stepList.AutoEdit = false;
      this.stepList.Dock = DockStyle.Fill;
      this.stepList.FullRowSelect = true;
      this.stepList.HorizontalGridLines = true;
      this.stepList.Images = this.stepListImages;
      this.stepList.Location = new Point(0, 22);
      this.stepList.Name = "stepList";
      this.stepList.NodeHeight = 20;
      this.stepList.ReadOnly = true;
      this.stepList.ShowLines = false;
      this.stepList.Size = new Size(624, 0);
      this.stepList.TabIndex = 0;
      this.stepList.Text = "treeBase1";
      this.stepList.VariableNodeHeights = true;
      this.stepList.NodeExpandedChanged += new NodeEventHandler(this.stepList_NodeExpandedChanged);
      this.stepList.NodeSelectionChanged += new NodeEventHandler(this.stepList_NodeSelectionChanged);
      this.stepList.DoubleClick += new EventHandler(this.stepList_DoubleClick);
      this.stepListImages.ImageSize = new Size(16, 16);
      this.stepListImages.ImageStream = (ImageListStreamer) resourceManager.GetObject("stepListImages.ImageStream");
      this.stepListImages.TransparentColor = Color.Transparent;
      this.stepListToolbar.Appearance = ToolBarAppearance.Flat;
      this.stepListToolbar.Buttons.AddRange(new ToolBarButton[1]
      {
        this.tbViewStep
      });
      this.stepListToolbar.Divider = false;
      this.stepListToolbar.DoubleBuffered = false;
      this.stepListToolbar.DropDownArrows = true;
      this.stepListToolbar.ImageList = this.stepListImages;
      this.stepListToolbar.Location = new Point(0, 0);
      this.stepListToolbar.Name = "stepListToolbar";
      this.stepListToolbar.ShowToolTips = true;
      this.stepListToolbar.Size = new Size(624, 22);
      this.stepListToolbar.TabIndex = 1;
      this.stepListToolbar.TextAlign = ToolBarTextAlign.Right;
      this.stepListToolbar.ButtonClick += new ToolBarButtonClickEventHandler(this.stepListToolbar_ButtonClick);
      this.tbViewStep.ImageIndex = 0;
      this.tbViewStep.Text = "View Selected Step";
      this.tbViewStep.ToolTipText = "Go to the selected step";
      this.splitter1.BackColor = SystemColors.Control;
      this.splitter1.Dock = DockStyle.Bottom;
      this.splitter1.Location = new Point(0, 386);
      this.splitter1.Name = "splitter1";
      this.splitter1.Size = new Size(624, 5);
      this.splitter1.TabIndex = 7;
      this.splitter1.TabStop = false;
      this.splitter1.SplitterMoved += new SplitterEventHandler(this.splitter1_SplitterMoved);
      this.splitter1.MouseEnter += new EventHandler(this.splitter_MouseEnter);
      this.splitter1.SplitterMoving += new SplitterEventHandler(this.splitter1_SplitterMoving);
      this.splitter1.MouseLeave += new EventHandler(this.splitter_MouseLeave);
      this.runningTimer.Enabled = true;
      this.runningTimer.Interval = 1000;
      this.runningTimer.Tick += new EventHandler(this.runningTimer_Tick);
      this.saveStateDialog.Filter = "Test Plan State Files (*.tps)|*.tps|All Files (*.*)|*.*";
      this.saveXmlDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
      this.AutoScaleBaseSize = new Size(5, 14);
      this.ClientSize = new Size(624, 410);
      this.Controls.Add((Control) this.splitter1);
      this.Controls.Add((Control) this.pnlMain);
      this.Controls.Add((Control) this.ddpanelStepList);
      this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.Icon = (Icon) resourceManager.GetObject("$this.Icon");
      this.MinimumSize = new Size(0, 250);
      this.Name = nameof (TestingWizardForm);
      this.Text = nameof (TestingWizardForm);
      this.pnlText.ResumeLayout(false);
      this.pnlRerun.ResumeLayout(false);
      this.pnlVerify.ResumeLayout(false);
      this.verifyTree.EndInit();
      this.pnlBottom.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.panel3.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.pnlComment.ResumeLayout(false);
      this.pnlCommentHeader.ResumeLayout(false);
      this.pnlFailureInfo.ResumeLayout(false);
      this.pnlMain.ResumeLayout(false);
      this.toolbar.EndInit();
      this.ddpanelStepList.EndInit();
      this.ddpanelStepList.ResumeLayout(false);
      this.pnlStepList.ResumeLayout(false);
      this.stepList.EndInit();
      this.stepListToolbar.EndInit();
      this.ResumeLayout(false);
    }

    public TestingWizardPlan Plan => this._Plan;

    public event EventHandler NextClicked;

    public event EventHandler BackClicked;

    public event EventHandler FailPlan;

    public event EventHandler FailStep;

    public event EventHandler UnFailStep;

    public event StepEventHandler JumpToStep;

    public event CommentChangedEventHandler CommentChanged;

    public event RequestExecutionTimeEventHandler RequestExecutionTime;

    public event EventHandler Pause;

    public event EventHandler Resume;

    public event SaveFileEventHandler SaveResults;

    public event SaveFileEventHandler SaveState;

    public event EventHandler RerunClicked;

    protected virtual void OnRerunClicked(EventArgs e)
    {
      if (this.RerunClicked == null)
        return;
      this.RerunClicked((object) this, e);
    }

    protected virtual void OnNextClicked(EventArgs e)
    {
      if (this.NextClicked == null)
        return;
      this.NextClicked((object) this, e);
    }

    protected virtual void OnBackClicked(EventArgs e)
    {
      if (this.BackClicked == null)
        return;
      this.BackClicked((object) this, e);
    }

    protected virtual void OnFailPlan(EventArgs e)
    {
      if (this.FailPlan == null)
        return;
      this.FailPlan((object) this, e);
    }

    protected virtual void OnFailStep(EventArgs e)
    {
      if (this.FailStep == null)
        return;
      this.FailStep((object) this, e);
    }

    protected virtual void OnCommentChanged(CommentChangedEventArgs e)
    {
      if (this.CommentChanged == null)
        return;
      this.CommentChanged((object) this, e);
    }

    protected virtual void OnJumpToStep(StepEventArgs e)
    {
      if (this.JumpToStep == null)
        return;
      this.JumpToStep((object) this, e);
    }

    protected virtual void OnUnfailStep(EventArgs e)
    {
      if (this.UnFailStep == null)
        return;
      this.UnFailStep((object) this, e);
    }

    protected virtual void OnRequestExecutionTime(RequestExecutionTimeEventArgs e)
    {
      if (this.RequestExecutionTime == null)
        return;
      this.RequestExecutionTime((object) this, e);
    }

    protected virtual void OnPause(EventArgs e)
    {
      if (this.Pause == null)
        return;
      this.Pause((object) this, e);
    }

    protected virtual void OnResume(EventArgs e)
    {
      if (this.Resume == null)
        return;
      this.Resume((object) this, e);
    }

    protected virtual void OnSaveResults(SaveFileEventArgs e)
    {
      if (this.SaveResults == null)
        return;
      this.SaveResults((object) this, e);
    }

    protected virtual void OnSaveState(SaveFileEventArgs e)
    {
      if (this.SaveState == null)
        return;
      this.SaveState((object) this, e);
    }

    public void ShowStep(
      TestingWizard wizard,
      TestPlanStep step,
      string planName,
      int currentStepNumber,
      int totalStepCount,
      bool finalStep)
    {
      this.verifyTree.Nodes.Clear();
      this.verifyTree.Nodes.Owner.CheckStyle = CheckStyle.Simple;
      switch (step)
      {
        case InteractiveStep _:
          this.ShowInteractiveStep(wizard, (InteractiveStep) step, planName, currentStepNumber, totalStepCount, finalStep);
          break;
        case CodeStep _:
          this.ShowCodeStep(wizard, (CodeStep) step, planName, currentStepNumber, totalStepCount, finalStep);
          break;
      }
      this.tbComment.Text = step.Comment;
      this.btnBack.Enabled = currentStepNumber > 1;
      this.Text = string.Format("{0}", (object) planName);
      this.UpdateFailureInfo();
      this.PopulateStepList();
      this.UpdatePinButton();
      this.UpdateState();
    }

    private void ShowCodeStep(
      TestingWizard wizard,
      CodeStep step,
      string planName,
      int currentStepNumber,
      int totalStepCount,
      bool finalStep)
    {
      this.Activate();
      this.CurrentStep = (TestPlanStep) step;
      this.pnlText.Visible = true;
      this.tbStepText.Text = string.Format("{0} {1}: ", step is AssertStep ? (object) "ASSERT" : (object) "CODE", step.Passed ? (object) "STEP" : (object) "STEP FAILED") + step.StepDescription;
      this.pnlVerify.Visible = false;
      this.pnlComment.Visible = true;
      if (step.Section != null)
        step.Section.Expanded = true;
      if (finalStep)
        this.btnNext.Text = "Finish";
      else
        this.btnNext.Text = "Next";
      this.lblStatus.Text = "";
      if (!finalStep)
        return;
      this.lblStatus.Text = "Click the Finish button to finish the plan.";
    }

    private void ShowInteractiveStep(
      TestingWizard wizard,
      InteractiveStep step,
      string planName,
      int currentStepNumber,
      int totalStepCount,
      bool finalStep)
    {
      this.Activate();
      this.CurrentStep = (TestPlanStep) step;
      this.pnlText.Visible = step.Text.Trim() != string.Empty;
      step.PreProcess(wizard, this.Plan);
      this.tbStepText.Rtf = TestingWizardForm.WrapRtf(step.FormattedContent.GetRtf());
      this.pnlVerify.Visible = step.VerifyList.Count > 0;
      this.pnlComment.Visible = !this.pnlVerify.Visible;
      foreach (VerifyItem verify in (CollectionBase) step.VerifyList)
        this.verifyTree.Nodes.Add(new Node(this.verifyTree)
        {
          Text = verify.ToString(),
          CheckState = verify.Finished ? CheckState.Checked : CheckState.Unchecked,
          Tag = (object) verify
        });
      if (step.Section != null)
        step.Section.Expanded = true;
      if (finalStep)
        this.btnNext.Text = "Finish";
      else
        this.btnNext.Text = "Next";
      this.lblStatus.Text = "Click the Next button once you have completed this step.";
      if (this.pnlText.Visible)
      {
        this.lblVerify.Text = "Once you have completed the step, verify that the following are true:";
      }
      else
      {
        this.lblVerify.Text = "Verify that the following are true:";
        if (this.pnlVerify.Visible)
          this.lblStatus.Text = "Click the Next button once you have verified the above items.";
      }
      if (!finalStep)
        return;
      this.lblStatus.Text = "Click the Finish button to finish the plan.";
    }

    private void UpdateFailureInfo()
    {
      if (this.CurrentStep.Passed)
      {
        this.lblResult.Text = "This step has already been executed (passed).";
        this.pbFailureImage.Visible = false;
        this.pbSuccessImage.Visible = true;
      }
      else
      {
        this.lblResult.Text = "This step has already been executed (failed).";
        this.pbFailureImage.Visible = true;
        this.pbSuccessImage.Visible = false;
      }
      this.btnUnFail.Visible = !this.CurrentStep.Passed && this.CurrentStep is InteractiveStep;
      this.pnlFailureInfo.Visible = this.CurrentStep.HasRun || !this.CurrentStep.Passed;
      this.lblStatus.Visible = !this.CurrentStep.HasRun;
      this.pnlRerun.Visible = !this.CurrentStep.Passed && this.CurrentStep.HasRun && !(this.CurrentStep is InteractiveStep);
    }

    private void UpdatePinButton()
    {
      if (this.pnlComment.Visible)
        this.btnPinComment.Image = this.pinImages.Images[1];
      else
        this.btnPinComment.Image = this.pinImages.Images[0];
      this.tbShortComment.Visible = !this.pnlComment.Visible;
    }

    private void PopulateStepList()
    {
      this.stepList.BeginUpdate();
      try
      {
        this.stepList.Nodes.Clear();
        this.AddCollectionToList(this.Plan.Setup, this.stepList.Nodes.Owner, "Setup ");
        if (this.HasSingleSection(this.Plan.Steps))
          this.AddCollectionToList(((TestSection) this.Plan.Steps[0]).Steps, this.stepList.Nodes.Owner, string.Empty);
        else
          this.AddCollectionToList(this.Plan.Steps, this.stepList.Nodes.Owner, string.Empty);
      }
      finally
      {
        this.stepList.EndUpdate();
      }
    }

    public bool HasSingleSection(StepCollection steps) => steps.Count == 1 && steps[0] is TestSection;

    private void AddEntryToList(
      StepEntry entry,
      Node parent,
      string stepIndexPrefix,
      ref int stepIndex)
    {
      switch (entry)
      {
        case InteractiveStep _:
          this.AddStepToList((InteractiveStep) entry, parent, (object) string.Format("{0}{1}", (object) stepIndexPrefix, (object) stepIndex));
          ++stepIndex;
          break;
        case TestSection _:
          TestSection testSection = (TestSection) entry;
          Node node = new Node(this.stepList);
          node.Text = testSection.SectionName;
          node.Tag = (object) testSection;
          this.AddCollectionToList(testSection.Steps, node, string.Format("{0}{1}.", (object) stepIndexPrefix, (object) stepIndex));
          parent.Children.Add(node);
          node.Expanded = testSection.Expanded;
          ++stepIndex;
          break;
      }
    }

    private void AddCollectionToList(StepCollection steps, Node parent, string prefix)
    {
      int stepIndex = 1;
      foreach (StepEntry step in (CollectionBase) steps)
        this.AddEntryToList(step, parent, prefix, ref stepIndex);
    }

    private void AddStepToList(InteractiveStep step, Node parent, object stepIndex)
    {
      InteractiveStep interactiveStep = step;
      Node node = new Node(this.stepList);
      node.Text = string.Format("{0}. {1}", stepIndex, (object) interactiveStep.FormattedContent.GetPlainText());
      node.Tag = (object) step;
      if (interactiveStep.HasRun)
        node.ImageIndex = interactiveStep.Passed ? 1 : 2;
      parent.Children.Add(node);
      if (step != this.CurrentStep)
        return;
      node.Selected = true;
    }

    private void ViewSelectedStep()
    {
      if (this.stepList.SelectedNode == null || !(this.stepList.SelectedNode.Tag is TestPlanStep))
        return;
      this.OnJumpToStep(new StepEventArgs((TestPlanStep) this.stepList.SelectedNode.Tag));
    }

    public void UpdateState()
    {
      this.UpdatePinButton();
      this.UpdateFailureInfo();
      this.PopulateStepList();
      this.btnPause.Text = this.IsPaused ? "Resume" : "Pause";
      this.btnPause.BackColor = this.IsPaused ? Color.Yellow : SystemColors.Control;
      this.splitter1.Visible = !this.ddpanelStepList.IsCollapsed;
      this.toolbar.SendToBack();
      this.tbViewInstructions.Visible = this.Plan.TestInstructions != null;
    }

    public void SetPause(bool pause)
    {
      this.IsPaused = pause;
      this.UpdateState();
    }

    public static TestingWizardForm Create(TestingWizardPlan plan)
    {
      TestingWizardForm testingWizardForm = new TestingWizardForm();
      testingWizardForm._Plan = plan;
      testingWizardForm.PopulateStepList();
      return testingWizardForm;
    }

    private static string WrapRtf(string rtf)
    {
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.Append("{\\rtf1\\ansi\\ansicpg1252\\deff0\\deflang1033\r\n");
      stringBuilder.Append("\\viewkind4\\uc1\\pard\\f0\\fs20\r\n");
      stringBuilder.Append(rtf);
      stringBuilder.Append("}\r\n");
      return stringBuilder.ToString();
    }

    private void btnPinComment_Click(object sender, EventArgs e)
    {
      this.pnlComment.Visible = !this.pnlComment.Visible;
      this.UpdatePinButton();
    }

    private void btnBack_Click(object sender, EventArgs e) => this.OnBackClicked(e);

    private void btnNext_Click(object sender, EventArgs e) => this.OnNextClicked(e);

    private void miFailStep_Click(object sender, EventArgs e) => this.OnFailStep(e);

    private void btnUnFail_Click(object sender, EventArgs e) => this.OnUnfailStep(e);

    private void miFailPlan_Click(object sender, EventArgs e)
    {
      if (MessageBox.Show((IWin32Window) this, "Are you sure you want to abort the plan?", "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        return;
      this.OnFailPlan(e);
      this.UpdateFailureInfo();
    }

    private void btnFail_Click(object sender, EventArgs e) => this.ctxFail.Show((Control) this.btnFail, new Point(0, this.btnFail.Height));

    private void tbShortComment_TextChanged(object sender, EventArgs e)
    {
      if (!(this.tbComment.Text != this.tbShortComment.Text))
        return;
      this.tbComment.Text = this.tbShortComment.Text;
    }

    private void tbComment_TextChanged(object sender, EventArgs e)
    {
      if (this.tbComment.Text != this.tbShortComment.Text)
        this.tbShortComment.Text = this.tbComment.Text;
      this.OnCommentChanged(new CommentChangedEventArgs(this.tbComment.Text));
    }

    private void stepList_NodeSelectionChanged(object sender, NodeEventArgs e)
    {
    }

    private void stepListToolbar_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
    {
      if (e.Button != this.tbViewStep)
        return;
      this.ViewSelectedStep();
    }

    private void stepList_DoubleClick(object sender, EventArgs e) => this.ViewSelectedStep();

    private void ddpanelStepList_SizeChanged(object sender, EventArgs e)
    {
      int num = this.Height - this.ClientSize.Height;
      if (!this.PanelExpandedChanging || this.SplitterIsMoving)
        return;
      this.Height = this.ddpanelStepList.Height + this.pnlMain.Height + num;
    }

    private void splitter1_SplitterMoving(object sender, SplitterEventArgs e) => this.SplitterIsMoving = true;

    private void splitter1_SplitterMoved(object sender, SplitterEventArgs e) => this.SplitterIsMoving = false;

    private void stepList_NodeExpandedChanged(object sender, NodeEventArgs e)
    {
      if (!(e.Node.Tag is TestSection))
        return;
      ((TestSection) e.Node.Tag).Expanded = e.Node.Expanded;
    }

    private void runningTimer_Tick(object sender, EventArgs e)
    {
      RequestExecutionTimeEventArgs e1 = new RequestExecutionTimeEventArgs(this.Plan);
      this.OnRequestExecutionTime(e1);
      this.lblRunningTime.Text = string.Format("{0:0}h {1:00}m", (object) Math.Floor(e1.Time.TotalHours), (object) e1.Time.Minutes);
    }

    private void btnPause_Click(object sender, EventArgs e)
    {
      if (this.IsPaused)
        this.OnResume(EventArgs.Empty);
      else
        this.OnPause(EventArgs.Empty);
    }

    private void verifyTree_NodeCheckStateChanged(object sender, NodeEventArgs e)
    {
      if (e.Node.Tag == null || !(e.Node.Tag is VerifyItem))
        return;
      ((VerifyItem) e.Node.Tag).Finished = e.Node.CheckState == CheckState.Checked;
    }

    private void toolbar_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
    {
      if (e.Button == this.tbExportResults)
      {
        if (this.saveXmlDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
          return;
        this.OnSaveResults(new SaveFileEventArgs(this.saveXmlDialog.FileName));
      }
      else if (e.Button == this.tbSaveState)
      {
        if (this.saveStateDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
          return;
        this.OnSaveState(new SaveFileEventArgs(this.saveStateDialog.FileName));
      }
      else
      {
        if (e.Button != this.tbViewInstructions || this.Plan.TestInstructions == null)
          return;
        RichTextForm.ShowReadOnlyRTF((IWin32Window) this, "Test Instructions", TestingWizardForm.WrapRtf(this.Plan.TestInstructions.GetRtf()));
      }
    }

    private void ddpanelStepList_Collapsing(object sender, CancelEventArgs e) => this.PanelExpandedChanging = true;

    private void ddpanelStepList_Collapsed(object sender, EventArgs e)
    {
      this.PanelExpandedChanging = false;
      this.splitter1.Visible = false;
    }

    private void ddpanelStepList_Expanding(object sender, CancelEventArgs e) => this.PanelExpandedChanging = true;

    private void ddpanelStepList_Expanded(object sender, EventArgs e)
    {
      this.PanelExpandedChanging = false;
      this.splitter1.Visible = true;
    }

    private void tbStepText_LinkClicked(object sender, LinkClickedEventArgs e)
    {
      try
      {
        Process.Start(e.LinkText);
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show((IWin32Window) this, ex.Message, e.LinkText, MessageBoxButtons.OK, MessageBoxIcon.Hand);
      }
    }

    private void btnRerun_Click(object sender, EventArgs e) => this.OnRerunClicked(e);

    private void splitter_MouseEnter(object sender, EventArgs e) => ((Control) sender).BackColor = SystemColors.ControlDarkDark;

    private void splitter_MouseLeave(object sender, EventArgs e) => ((Control) sender).BackColor = SystemColors.Control;

    public delegate void ShowStepHandler(
      TestingWizard wizard,
      TestPlanStep step,
      string planName,
      int currentStepNumber,
      int totalStepCount,
      bool finalStep);
  }
}
