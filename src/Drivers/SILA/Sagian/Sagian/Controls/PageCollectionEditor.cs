
// Type: Sagian.Controls.PageCollectionEditor




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  internal class PageCollectionEditor : Form
  {
    private ListViewEx listView1;
    private ColumnHeader columnHeader1;
    private ColumnHeader columnHeader2;
    private OpenFileDialog openFileDialog1;
    private ListViewEx listView2;
    private ColumnHeader columnHeader3;
    private Button btnBrowse;
    private Button btnAdd;
    private Panel panel1;
    private Panel panel2;
    private Panel panel5;
    private ImageList imageList1;
    private Button btnMoveDown;
    private Button btnMoveUp;
    private Splitter splitter1;
    private FrameworkBugFixer frameworkBugFixer1;
    private DialogButtonManager dialogButtonManager1;
    private Button btnRemove;
    private Button btnOK;
    private Button btnCancel;
    private CheckBox workflowLinks;
    private CheckBox multiLinks;
    private Panel pnlLinks;
    private ColumnHeader columnHeader4;
    private ColumnHeader columnHeader5;
    private IContainer components;
    private WizardBase _Wizard;
    private WizardBase.WizardPageCollection _pages;
    private IDesignerHost _host;
    private static Type _WizardPageType = typeof (WizardPage);
    private Hashtable classInfo = new Hashtable();

    public PageCollectionEditor() => this.InitializeComponent();

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.components = (IContainer) new Container();
      ResourceManager resourceManager = new ResourceManager(typeof (PageCollectionEditor));
      DialogButton dialogButton1 = new DialogButton();
      DialogButton dialogButton2 = new DialogButton();
      this.btnOK = new Button();
      this.btnCancel = new Button();
      this.listView1 = new ListViewEx();
      this.columnHeader1 = new ColumnHeader();
      this.columnHeader2 = new ColumnHeader();
      this.btnBrowse = new Button();
      this.openFileDialog1 = new OpenFileDialog();
      this.btnAdd = new Button();
      this.listView2 = new ListViewEx();
      this.columnHeader3 = new ColumnHeader();
      this.columnHeader4 = new ColumnHeader();
      this.columnHeader5 = new ColumnHeader();
      this.workflowLinks = new CheckBox();
      this.panel1 = new Panel();
      this.panel2 = new Panel();
      this.panel5 = new Panel();
      this.btnRemove = new Button();
      this.btnMoveDown = new Button();
      this.imageList1 = new ImageList(this.components);
      this.btnMoveUp = new Button();
      this.splitter1 = new Splitter();
      this.frameworkBugFixer1 = new FrameworkBugFixer(this.components);
      this.dialogButtonManager1 = new DialogButtonManager(this.components);
      this.pnlLinks = new Panel();
      this.multiLinks = new CheckBox();
      this.listView1.BeginInit();
      this.listView2.BeginInit();
      this.panel1.SuspendLayout();
      this.panel2.SuspendLayout();
      this.panel5.SuspendLayout();
      ((ISupportInitialize) this.frameworkBugFixer1).BeginInit();
      ((ISupportInitialize) this.dialogButtonManager1).BeginInit();
      this.pnlLinks.SuspendLayout();
      this.SuspendLayout();
      this.btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
      this.btnOK.DialogResult = DialogResult.OK;
      this.btnOK.Location = new Point(317, 386);
      this.btnOK.Name = "btnOK";
      this.btnOK.TabIndex = 14;
      this.btnOK.Text = "OK";
      this.btnOK.Click += new EventHandler(this.btnOK_Click);
      this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
      this.btnCancel.DialogResult = DialogResult.Cancel;
      this.btnCancel.Location = new Point(397, 386);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.TabIndex = 15;
      this.btnCancel.Text = "Cancel";
      this.listView1.Columns.AddRange(new ColumnHeader[2]
      {
        this.columnHeader1,
        this.columnHeader2
      });
      this.listView1.Dock = DockStyle.Fill;
      this.listView1.HideSelection = false;
      this.listView1.Name = "listView1";
      this.listView1.Size = new Size(595, 160);
      this.listView1.Sorting = SortOrder.Ascending;
      this.listView1.TabIndex = 0;
      this.listView1.View = View.Details;
      this.listView1.SelectedIndexChanged += new EventHandler(this.listView1_SelectedIndexChanged);
      this.columnHeader1.Text = "Type";
      this.columnHeader1.Width = 170;
      this.columnHeader2.Text = "Assembly";
      this.columnHeader2.Width = 421;
      this.btnBrowse.Location = new Point(8, 0);
      this.btnBrowse.Name = "btnBrowse";
      this.btnBrowse.TabIndex = 3;
      this.btnBrowse.Text = "&Browse...";
      this.btnBrowse.Click += new EventHandler(this.btnBrowse_Click);
      this.openFileDialog1.DefaultExt = "dll";
      this.openFileDialog1.Filter = ".NET Assemblies (*.dll, *.exe)|*.dll;*.exe";
      this.openFileDialog1.Title = "Add Assembly reference";
      this.btnAdd.Enabled = false;
      this.btnAdd.Location = new Point(8, 31);
      this.btnAdd.Name = "btnAdd";
      this.btnAdd.TabIndex = 5;
      this.btnAdd.Text = "&Select";
      this.btnAdd.Click += new EventHandler(this.btnAdd_Click);
      this.listView2.Columns.AddRange(new ColumnHeader[3]
      {
        this.columnHeader3,
        this.columnHeader4,
        this.columnHeader5
      });
      this.listView2.Dock = DockStyle.Fill;
      this.listView2.HideSelection = false;
      this.listView2.Location = new Point(8, 176);
      this.listView2.Name = "listView2";
      this.listView2.Size = new Size(595, 172);
      this.listView2.TabIndex = 6;
      this.listView2.View = View.Details;
      this.listView2.SelectedIndexChanged += new EventHandler(this.listView2_SelectedIndexChanged);
      this.columnHeader3.Text = "Type";
      this.columnHeader3.Width = 170;
      this.columnHeader4.Text = "Name";
      this.columnHeader4.Width = 170;
      this.columnHeader5.Text = "Text";
      this.columnHeader5.Width = 251;
      this.workflowLinks.Checked = true;
      this.workflowLinks.CheckState = CheckState.Checked;
      this.workflowLinks.Location = new Point(0, 8);
      this.workflowLinks.Name = "workflowLinks";
      this.workflowLinks.Size = new Size(184, 21);
      this.workflowLinks.TabIndex = 7;
      this.workflowLinks.Text = "Make simple pass workflow links";
      this.panel1.Controls.AddRange(new Control[2]
      {
        (Control) this.listView1,
        (Control) this.panel2
      });
      this.panel1.Dock = DockStyle.Top;
      this.panel1.Location = new Point(8, 8);
      this.panel1.Name = "panel1";
      this.panel1.Size = new Size(679, 160);
      this.panel1.TabIndex = 8;
      this.panel2.Controls.AddRange(new Control[2]
      {
        (Control) this.btnBrowse,
        (Control) this.btnAdd
      });
      this.panel2.Dock = DockStyle.Right;
      this.panel2.Location = new Point(595, 0);
      this.panel2.Name = "panel2";
      this.panel2.Size = new Size(84, 160);
      this.panel2.TabIndex = 0;
      this.panel5.Controls.AddRange(new Control[3]
      {
        (Control) this.btnRemove,
        (Control) this.btnMoveDown,
        (Control) this.btnMoveUp
      });
      this.panel5.Dock = DockStyle.Right;
      this.panel5.Location = new Point(603, 176);
      this.panel5.Name = "panel5";
      this.panel5.Size = new Size(84, 172);
      this.panel5.TabIndex = 12;
      this.btnRemove.Enabled = false;
      this.btnRemove.Location = new Point(8, 0);
      this.btnRemove.Name = "btnRemove";
      this.btnRemove.TabIndex = 6;
      this.btnRemove.Text = "&Remove";
      this.btnRemove.Click += new EventHandler(this.btnRemove_Click);
      this.btnMoveDown.Enabled = false;
      this.btnMoveDown.Image = (Image) resourceManager.GetObject("btnMoveDown.Image");
      this.btnMoveDown.ImageIndex = 1;
      this.btnMoveDown.ImageList = this.imageList1;
      this.btnMoveDown.Location = new Point(8, 61);
      this.btnMoveDown.Name = "btnMoveDown";
      this.btnMoveDown.Size = new Size(24, 23);
      this.btnMoveDown.TabIndex = 1;
      this.btnMoveDown.Click += new EventHandler(this.btnMoveDown_Click);
      this.imageList1.ColorDepth = ColorDepth.Depth8Bit;
      this.imageList1.ImageSize = new Size(8, 8);
      this.imageList1.ImageStream = (ImageListStreamer) resourceManager.GetObject("imageList1.ImageStream");
      this.imageList1.TransparentColor = Color.Fuchsia;
      this.btnMoveUp.Enabled = false;
      this.btnMoveUp.Image = (Image) resourceManager.GetObject("btnMoveUp.Image");
      this.btnMoveUp.ImageIndex = 0;
      this.btnMoveUp.ImageList = this.imageList1;
      this.btnMoveUp.Location = new Point(8, 31);
      this.btnMoveUp.Name = "btnMoveUp";
      this.btnMoveUp.Size = new Size(24, 23);
      this.btnMoveUp.TabIndex = 0;
      this.btnMoveUp.Click += new EventHandler(this.btnMoveUp_Click);
      this.splitter1.Dock = DockStyle.Top;
      this.splitter1.Location = new Point(8, 168);
      this.splitter1.MinExtra = 84;
      this.splitter1.MinSize = 54;
      this.splitter1.Name = "splitter1";
      this.splitter1.Size = new Size(679, 8);
      this.splitter1.TabIndex = 6;
      this.splitter1.TabStop = false;
      this.frameworkBugFixer1.RootControl = (Control) this;
      dialogButton1.Button = this.btnOK;
      dialogButton2.Button = this.btnCancel;
      this.dialogButtonManager1.Buttons.AddRange(new DialogButton[2]
      {
        dialogButton1,
        dialogButton2
      });
      this.pnlLinks.Controls.AddRange(new Control[2]
      {
        (Control) this.workflowLinks,
        (Control) this.multiLinks
      });
      this.pnlLinks.Dock = DockStyle.Bottom;
      this.pnlLinks.Location = new Point(8, 348);
      this.pnlLinks.Name = "pnlLinks";
      this.pnlLinks.Size = new Size(679, 30);
      this.pnlLinks.TabIndex = 13;
      this.multiLinks.Checked = true;
      this.multiLinks.CheckState = CheckState.Checked;
      this.multiLinks.Location = new Point(0, 8);
      this.multiLinks.Name = "multiLinks";
      this.multiLinks.Size = new Size(227, 21);
      this.multiLinks.TabIndex = 8;
      this.multiLinks.Text = "Create page links in wizard for new pages";
      this.AutoScale = false;
      this.AutoScaleBaseSize = new Size(5, 13);
      this.ClientSize = new Size(695, 417);
      this.ControlBox = false;
      this.Controls.AddRange(new Control[7]
      {
        (Control) this.btnOK,
        (Control) this.btnCancel,
        (Control) this.listView2,
        (Control) this.panel5,
        (Control) this.splitter1,
        (Control) this.panel1,
        (Control) this.pnlLinks
      });
      this.DockPadding.Bottom = 39;
      this.DockPadding.Left = 8;
      this.DockPadding.Right = 8;
      this.DockPadding.Top = 8;
      this.Font = new Font("Tahoma", 8f);
      this.KeyPreview = true;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = nameof (PageCollectionEditor);
      this.ShowInTaskbar = false;
      this.SizeGripStyle = SizeGripStyle.Hide;
      this.StartPosition = FormStartPosition.CenterParent;
      this.Text = "Page Collection Editor";
      this.SizeChanged += new EventHandler(this.PageCollectionEditor_SizeChanged);
      this.KeyPress += new KeyPressEventHandler(this.WorkflowEditor_KeyPress);
      this.Load += new EventHandler(this.PageCollectionEditor_Load);
      this.listView1.EndInit();
      this.listView2.EndInit();
      this.panel1.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.panel5.ResumeLayout(false);
      ((ISupportInitialize) this.frameworkBugFixer1).EndInit();
      ((ISupportInitialize) this.dialogButtonManager1).EndInit();
      this.pnlLinks.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    internal WizardBase Wizard
    {
      get => this._Wizard;
      set
      {
        this._Wizard = value;
        if (value != null)
          this.Pages = this._Wizard.Pages;
        else
          this.Pages = (WizardBase.WizardPageCollection) null;
      }
    }

    internal WizardBase.WizardPageCollection Pages
    {
      get => this._pages;
      set
      {
        this._pages = value;
        this.PopulatePages(this._pages);
        this.Text = "Editing Page Collection";
      }
    }

    internal IDesignerHost DesignerHost
    {
      get => this._host;
      set
      {
        if (value == null)
          return;
        this._host = value;
      }
    }

    internal PageCollectionEditor(WizardBase wizard, IDesignerHost host)
      : this()
    {
      this.Wizard = wizard;
      this.multiLinks.Visible = this.Wizard is MultiWizard;
      this.workflowLinks.Visible = this.Wizard is WorkflowWizard;
      this.pnlLinks.Visible = this.Wizard is MultiWizard || this.Wizard is WorkflowWizard;
      this.DesignerHost = host;
      int num = (int) this.ShowDialog();
    }

    internal void PopulatePages(WizardBase.WizardPageCollection pages)
    {
      this.listView2.Items.Clear();
      foreach (WizardPage page in (CollectionBase) pages)
      {
        this.AddWizardPageType(page.GetType());
        ListViewItem listViewItem = this.listView2.Items.Add(page.GetType().FullName);
        listViewItem.Tag = (object) page;
        listViewItem.SubItems.Add(page.Name);
        listViewItem.SubItems.Add(page.Text);
      }
    }

    internal void AddWizardPageType(Type t)
    {
      if (!t.IsSubclassOf(PageCollectionEditor._WizardPageType) || this.classInfo.Contains((object) t.FullName))
        return;
      ListViewItem listViewItem = this.listView1.Items.Add(t.FullName);
      listViewItem.SubItems.Add(t.Assembly.FullName);
      listViewItem.Tag = (object) t;
      this.classInfo[(object) t.FullName] = (object) null;
    }

    internal void UpdateClasses(Assembly a)
    {
      try
      {
        foreach (Type type in a.GetTypes())
          this.AddWizardPageType(type);
      }
      catch (Exception ex)
      {
      }
    }

    internal void UpdateClasses()
    {
      foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        this.UpdateClasses(assembly);
      if (this.listView1.Items.Count > 0)
        this.listView1.Items[0].Selected = true;
      else
        this.listView1_SelectedIndexChanged((object) null, EventArgs.Empty);
    }

    private void btnBrowse_Click(object sender, EventArgs e)
    {
      if (this.openFileDialog1.ShowDialog() != DialogResult.OK)
        return;
      this.UpdateClasses(Assembly.Load(Path.GetFileNameWithoutExtension(this.openFileDialog1.FileName)));
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
      if (this.listView1.SelectedItems.Count == 0)
        return;
      foreach (ListViewItem selectedItem in this.listView1.SelectedItems)
        this.listView2.Items.Add(selectedItem.Text).Tag = selectedItem.Tag;
    }

    private void CleanDeadLinks(PageLinkCollection links)
    {
      foreach (PageLink pageLink in new ArrayList((ICollection) links))
      {
        if (pageLink.TargetPage != null && !this._pages.Contains(pageLink.TargetPage))
        {
          pageLink.Caption = pageLink.TargetPage.Text;
          pageLink.TargetPage = (WizardPage) null;
        }
      }
    }

    private void btnOK_Click(object sender, EventArgs e)
    {
      if (this._pages == null)
        return;
      if (this._host == null)
        return;
      try
      {
        ArrayList arrayList = new ArrayList((ICollection) this._pages);
        this._pages.BeginUpdate();
        try
        {
          this._pages.Clear();
          foreach (ListViewItem listViewItem in this.listView2.Items)
          {
            if (listViewItem.Tag != null)
            {
              if (listViewItem.Tag is Type)
                this._pages.Add((WizardPage) this._host.CreateComponent((Type) listViewItem.Tag));
              else if (listViewItem.Tag is WizardPage)
              {
                arrayList.Remove(listViewItem.Tag);
                this._pages.Add((WizardPage) listViewItem.Tag);
              }
            }
          }
          foreach (WizardPage wizardPage in arrayList)
          {
            if (wizardPage != null)
              this._host.DestroyComponent((IComponent) wizardPage);
          }
          if (this._pages.Count > 0)
          {
            if (this.multiLinks.Visible && this.multiLinks.Checked)
            {
              MultiWizard wizard = this.Wizard as MultiWizard;
              foreach (WizardPage page in (CollectionBase) this._pages)
              {
                if (!wizard.Links.LinkExists(page))
                  wizard.Links.AddLinkTo(page);
              }
            }
            else if (this.workflowLinks.Visible && this.workflowLinks.Checked)
            {
              WizardPage wizardPage = this._pages[0];
              for (int Index = 1; Index < this._pages.Count; ++Index)
              {
                WizardPage page = this._pages[Index];
                if (!wizardPage.PageLinks.LinkExists(page))
                  wizardPage.PageLinks.AddLinkTo(page);
                wizardPage = page;
              }
            }
          }
          if (this.Wizard is MultiWizard wizard1)
            this.CleanDeadLinks(wizard1.Links);
          foreach (WizardPage page in (CollectionBase) this._pages)
            this.CleanDeadLinks(page.PageLinks);
        }
        finally
        {
          this._pages.EndUpdate();
        }
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show(ex.ToString());
      }
    }

    private void listView1_SelectedIndexChanged(object sender, EventArgs e) => this.btnAdd.Enabled = this.listView1.SelectedItems.Count > 0;

    private void WorkflowEditor_KeyPress(object sender, KeyPressEventArgs e)
    {
      switch (e.KeyChar)
      {
        case '\r':
          this.btnOK.PerformClick();
          break;
        case '\u001B':
          this.btnCancel.PerformClick();
          break;
      }
    }

    private void listView2_SelectedIndexChanged(object sender, EventArgs e)
    {
      bool flag = this.listView2.SelectedItems.Count > 0;
      this.btnRemove.Enabled = flag;
      this.btnMoveDown.Enabled = flag;
      this.btnMoveUp.Enabled = flag;
      if (!flag)
        return;
      ListViewItem selectedItem = this.listView2.SelectedItems[0];
    }

    private void btnMoveUp_Click(object sender, EventArgs e)
    {
      try
      {
        if (this.listView2.SelectedItems.Count != 1)
          return;
        ListViewItem selectedItem = this.listView2.SelectedItems[0];
        int index = selectedItem.Index - 1;
        if (index < 0)
          return;
        this.listView2.Items.RemoveAt(index + 1);
        this.listView2.Items.Insert(index, selectedItem);
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show(ex.ToString());
      }
    }

    private void btnMoveDown_Click(object sender, EventArgs e)
    {
      try
      {
        if (this.listView2.SelectedItems.Count != 1)
          return;
        ListViewItem selectedItem = this.listView2.SelectedItems[0];
        int index = selectedItem.Index + 1;
        if (index == this._pages.Count)
          return;
        this.listView2.Items.RemoveAt(index - 1);
        this.listView2.Items.Insert(index, selectedItem);
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show(ex.ToString());
      }
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
      if (this.listView2.SelectedItems.Count == 0)
        return;
      foreach (ListViewItem listViewItem in new ArrayList((ICollection) this.listView2.SelectedItems))
        listViewItem.Remove();
    }

    private void PageCollectionEditor_Load(object sender, EventArgs e) => this.MinimumSize = new Size((this.multiLinks.Visible ? this.multiLinks.Width : 0) + (this.workflowLinks.Visible ? this.workflowLinks.Width : 0) + this.panel2.Width + this.DockPadding.Left + this.DockPadding.Right + 24 + SystemInformation.Border3DSize.Width * 2, (this.pnlLinks.Visible ? this.pnlLinks.Height : 0) + this.btnAdd.Bottom + this.btnMoveDown.Bottom + this.splitter1.Height + 4 + this.DockPadding.Top + this.DockPadding.Bottom + SystemInformation.CaptionHeight + SystemInformation.Border3DSize.Height * 2);

    private void PageCollectionEditor_SizeChanged(object sender, EventArgs e)
    {
      if (this.listView2.Height >= this.btnMoveDown.Bottom)
        return;
      this.panel1.Height += this.listView2.Height - this.btnMoveDown.Bottom;
    }

    internal class PageCollectionUIEditor : UITypeEditor
    {
      internal void SetEditorProps(
        WizardBase.WizardPageCollection pages,
        PageCollectionEditor pce,
        IDesignerHost host)
      {
        pce.Pages = pages;
        pce.DesignerHost = host;
        pce.UpdateClasses();
      }

      public override object EditValue(
        ITypeDescriptorContext context,
        IServiceProvider provider,
        object value)
      {
        if (context == null || context.Instance == null || provider == null)
          return value;
        IWindowsFormsEditorService service1 = (IWindowsFormsEditorService) provider.GetService(typeof (IWindowsFormsEditorService));
        if (service1 != null)
        {
          PageCollectionEditor collectionEditor = new PageCollectionEditor();
          IDesignerHost service2 = (IDesignerHost) provider.GetService(typeof (IDesignerHost));
          WizardBase.WizardPageCollection pages = (WizardBase.WizardPageCollection) null;
          if (context.Instance is Workflow)
          {
            int num = (int) MessageBox.Show("Editing workflow");
            pages = ((Workflow) context.Instance).Pages;
          }
          else if (context.Instance is WizardBase)
          {
            int num = (int) MessageBox.Show("Editing wizard");
            pages = ((WizardBase) context.Instance).Pages;
          }
          else
          {
            int num1 = (int) MessageBox.Show(string.Format("Editing {0}", (object) context.Instance.GetType().FullName));
          }
          this.SetEditorProps(pages, collectionEditor, service2);
          int num2 = (int) service1.ShowDialog((Form) collectionEditor);
        }
        return value;
      }

      public override UITypeEditorEditStyle GetEditStyle(
        ITypeDescriptorContext context)
      {
        return context != null && context.Instance != null ? UITypeEditorEditStyle.Modal : base.GetEditStyle(context);
      }
    }
  }
}
