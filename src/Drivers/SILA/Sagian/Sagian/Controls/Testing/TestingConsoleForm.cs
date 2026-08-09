
// Type: Sagian.Controls.Testing.TestingConsoleForm




using Sagian.TestingFramework;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace Sagian.Controls.Testing
{
  [Owner("Chris Frolik")]
  public class TestingConsoleForm : Form
  {
    private ImageList imageList1;
    private ToolBarButton tbOpenPlan;
    private ToolBarButton tbLoadState;
    private AutoSizeToolBar toolbar;
    private OpenFileDialog openXmlDialog;
    private OpenFileDialog openStateDialog;
    private IContainer components;
    private TestingWizard _TestingWizard;
    private object[] _Context = new object[0];
    private StringCollection _Assemblies = new StringCollection();

    public TestingConsoleForm() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.DisposeActiveWizard();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (TestingConsoleForm));
      this.toolbar = new AutoSizeToolBar();
      this.tbOpenPlan = new ToolBarButton();
      this.tbLoadState = new ToolBarButton();
      this.imageList1 = new ImageList(this.components);
      this.openXmlDialog = new OpenFileDialog();
      this.openStateDialog = new OpenFileDialog();
      this.toolbar.BeginInit();
      this.SuspendLayout();
      this.toolbar.Appearance = ToolBarAppearance.Flat;
      this.toolbar.Buttons.AddRange(new ToolBarButton[2]
      {
        this.tbOpenPlan,
        this.tbLoadState
      });
      this.toolbar.Divider = false;
      this.toolbar.Dock = DockStyle.Fill;
      this.toolbar.DoubleBuffered = false;
      this.toolbar.DropDownArrows = true;
      this.toolbar.ImageList = this.imageList1;
      this.toolbar.Location = new Point(0, 0);
      this.toolbar.Name = "toolbar";
      this.toolbar.ShowToolTips = true;
      this.toolbar.Size = new Size(258, 22);
      this.toolbar.TabIndex = 0;
      this.toolbar.TextAlign = ToolBarTextAlign.Right;
      this.toolbar.ButtonClick += new ToolBarButtonClickEventHandler(this.toolbar_ButtonClick);
      this.tbOpenPlan.ImageIndex = 0;
      this.tbOpenPlan.Text = "Open Test Plan";
      this.tbOpenPlan.ToolTipText = "Open and run an XML test plan file";
      this.tbLoadState.ImageIndex = 3;
      this.tbLoadState.Text = "Load State";
      this.tbLoadState.ToolTipText = "Load a state from disk";
      this.imageList1.ImageSize = new Size(16, 16);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Transparent;
      this.openXmlDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
      this.openStateDialog.Filter = "Test Plan State Files (*.tps)|*.tps|All Files (*.*)|*.*";
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(258, 26);
      this.Controls.Add((Control) this.toolbar);
      this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
      this.Icon = (Icon) resourceManager.GetObject("$this.Icon");
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (TestingConsoleForm);
      this.Text = "Test Plan";
      this.Closing += new CancelEventHandler(this.TestingConsoleForm_Closing);
      this.Load += new EventHandler(this.MainForm_Load);
      this.toolbar.EndInit();
      this.ResumeLayout(false);
    }

    public TestingWizard TestingWizard
    {
      get => this._TestingWizard;
      set => this._TestingWizard = value;
    }

    public object[] Context
    {
      get => this._Context;
      set => this._Context = value;
    }

    public StringCollection Assemblies => this._Assemblies;

    public bool RequestCloseActivePlan() => this.TestingWizard == null || !this.TestingWizard.PlanIsOpen || this.TestingWizard.RequestClose();

    public void OpenAndRunPlan()
    {
      if (this.openXmlDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
        return;
      this.OpenAndRunPlan(this.openXmlDialog.FileName);
    }

    public void LoadState()
    {
      if (this.openStateDialog.ShowDialog((IWin32Window) this) != DialogResult.OK)
        return;
      this.LoadState(this.openStateDialog.FileName);
    }

    public void OpenAndRunPlan(string filename)
    {
      if (!this.OpenPlan(filename))
        return;
      this.RunPlan();
    }

    public bool OpenPlan(string filename)
    {
      this.DisposeActiveWizard();
      this.UpdateState();
      try
      {
        TestingWizardPlan plan = TestingWizardXML.LoadFromFile(filename).Parse();
        foreach (string assembly in this.Assemblies)
          plan.Context.Assemblies.Add(assembly);
        this.TestingWizard = new TestingWizard(plan);
        this.TestingWizard.OwnerForm = (Form) this;
        this.UpdateState();
        return true;
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show((IWin32Window) this, ex.Message, "Can't load XML file", MessageBoxButtons.OK, MessageBoxIcon.Hand);
        return false;
      }
      finally
      {
        this.UpdateState();
      }
    }

    public bool RunPlan()
    {
      this.VerifyPlanExistence();
      try
      {
        TestingErrorCollection errors = new TestingErrorCollection();
        if (!this.TestingWizard.InitializeContext(errors, this.Context))
        {
          using (TestingErrorForm testingErrorForm = TestingErrorForm.Create(errors))
          {
            int num = (int) testingErrorForm.ShowDialog((IWin32Window) this);
          }
          return false;
        }
        this.TestingWizard.RunPlan();
        return true;
      }
      finally
      {
        this.UpdateState();
      }
    }

    public void LoadState(string filename)
    {
      this.DisposeActiveWizard();
      try
      {
        using (Stream serializationStream = (Stream) File.OpenRead(filename))
          this.TestingWizard = (TestingWizard) new BinaryFormatter().Deserialize(serializationStream);
        TestingErrorCollection errors = new TestingErrorCollection();
        if (this.TestingWizard.RestartFromPreviousState(errors, this.Context))
          return;
        using (TestingErrorForm testingErrorForm = TestingErrorForm.Create(errors))
        {
          int num = (int) testingErrorForm.ShowDialog((IWin32Window) this);
        }
        this.DisposeActiveWizard();
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show((IWin32Window) this, ex.Message, "Can't load state", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      }
      finally
      {
        this.UpdateState();
      }
    }

    private void UpdateState()
    {
      if (this.TestingWizard != null && this.TestingWizard.Plan != null)
        this.Text = string.Format("Test Protocol - {0}", (object) this.TestingWizard.Plan.PlanInfo.Title);
      else
        this.Text = "Test Protocol";
    }

    private void VerifyPlanExistence()
    {
      if (this.TestingWizard == null)
        throw new Exception("Can't ExportResults: No test plan is loaded");
    }

    private void DisposeActiveWizard()
    {
      if (this.TestingWizard == null)
        return;
      this.TestingWizard.Dispose();
      this.TestingWizard = (TestingWizard) null;
    }

    private void toolbar_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
    {
      if (e.Button == this.tbOpenPlan)
      {
        this.OpenAndRunPlan();
      }
      else
      {
        if (e.Button != this.tbLoadState)
          return;
        this.LoadState();
      }
    }

    private void MainForm_Load(object sender, EventArgs e) => this.UpdateState();

    private void TestingConsoleForm_Closing(object sender, CancelEventArgs e)
    {
      if (this.TestingWizard == null || !this.TestingWizard.PlanIsOpen || MessageBox.Show((IWin32Window) this, "You currently have a test plan open.  If you quit now, the results will not be saved.  Are you sure you want to quit?", "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
        return;
      e.Cancel = true;
    }
  }
}
