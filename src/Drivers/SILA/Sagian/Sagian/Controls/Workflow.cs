
// Type: Sagian.Controls.Workflow




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class Workflow : Component
  {
    private WizardBase.WizardPageCollection _pages;
    private WizardBase _wizard;
    private WizardPage _startPage;

    public Workflow() => this._pages = new WizardBase.WizardPageCollection(new WizardBase.PageEventHandler(this.PagesPageInserted), new WizardBase.PageEventHandler(this.PagesPageRemoved));

    public event WizardBase.PageChangeEventHandler ActivePageChanged;

    public event WizardBase.CanPageChangeEventHandler ActivePageChanging;

    public void OnPageChanged(PageChangeEventArgs e)
    {
      if (this.ActivePageChanged == null)
        return;
      this.ActivePageChanged((object) this, e);
    }

    public bool OnPageChanging(PageChangeEventArgs e) => this.ActivePageChanging == null || this.ActivePageChanging((object) this, e);

    private bool PageChanging(object sender, PageChangeEventArgs e) => this.OnPageChanging(e);

    private void PageChanged(object sender, PageChangeEventArgs e) => this.OnPageChanged(e);

    private void PagesPageInserted(object sender, PageEventArgs e)
    {
      if (this._wizard == null)
        return;
      this._wizard.Pages.Insert(e.Page.Index, e.Page);
    }

    private void PagesPageRemoved(object sender, PageEventArgs e)
    {
      if (this._wizard == null)
        return;
      this._wizard.Pages.Remove(e.Page);
    }

    private void UnhookWizard()
    {
      if (this._wizard == null)
        return;
      this._wizard.ActivePageChanged -= new WizardBase.PageChangeEventHandler(this.PageChanged);
      this._wizard.ActivePageChanging -= new WizardBase.CanPageChangeEventHandler(this.PageChanging);
      this._wizard.Pages.Clear();
    }

    private void HookWizard()
    {
      if (this._wizard == null)
        return;
      this._wizard.ActivePageChanged += new WizardBase.PageChangeEventHandler(this.PageChanged);
      this._wizard.ActivePageChanging += new WizardBase.CanPageChangeEventHandler(this.PageChanging);
      foreach (WizardPage page in (CollectionBase) this._pages)
        this._wizard.Pages.Add(page);
      if (this._startPage == null)
        return;
      this._wizard.StartPage = this._startPage;
      this._wizard.ActivePage = this._startPage;
    }

    [Editor(typeof (PageCollectionEditor.PageCollectionUIEditor), typeof (UITypeEditor))]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public WizardBase.WizardPageCollection Pages => this._pages;

    [DefaultValue(null)]
    public WizardPage StartPage
    {
      get => this._startPage;
      set => this._startPage = value;
    }

    [DefaultValue(null)]
    public WizardBase Wizard
    {
      get => this._wizard;
      set
      {
        if (object.ReferenceEquals((object) value, (object) this._wizard))
          return;
        this.UnhookWizard();
        this._wizard = value;
        this.HookWizard();
      }
    }
  }
}
