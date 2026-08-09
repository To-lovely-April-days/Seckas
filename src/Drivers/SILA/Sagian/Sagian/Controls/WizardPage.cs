
// Type: Sagian.Controls.WizardPage




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [ToolboxBitmap(typeof (WizardPage), "Wizard.WizardPage.bmp")]
  [Designer(typeof (WizardPage.WizardPageDesigner))]
  [Owner("Nate Terpstra")]
  public class WizardPage : Form
  {
    private Container components = (Container) null;
    private PageLinkCollection _pageLinks;
    private WizardBase _owner;
    private Workflow _workflow;
    private Image _image;
    private Color _pageHeaderBackColor;
    private Color _pageLinkForeColor = Color.Empty;
    private Color _pageLinkTraversedColor = Color.Empty;
    private string _DefaultText = (string) null;
    private ScrollableControl.DockPaddingEdges _DefaultPadding = (ScrollableControl.DockPaddingEdges) null;

    public WizardPage()
    {
      this.InitializeComponent();
      this.TopLevel = false;
      this.Visible = true;
      this._pageHeaderBackColor = Color.Empty;
      this._pageLinks = this.CreatePageLinksInstance();
      this.InitializePage();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        if (this.Wizard != null)
          this.Wizard.Pages.Remove(this);
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.AutoScaleBaseSize = new Size(5, 14);
      this.ClientSize = new Size(292, 273);
      this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
      this.FormBorderStyle = FormBorderStyle.None;
      this.Name = nameof (WizardPage);
      this.ShowInTaskbar = false;
    }

    protected void LinkChanged(object sender, PageLinkEventArgs e)
    {
      if (this.Wizard == null || this.Wizard.ActivePage != this)
        return;
      this.Wizard.UpdateNextPageControl(this);
    }

    protected void LinkTraversed(object sender, PageLinkEventArgs e)
    {
      this.OnLinkTraverse(e);
      if (this._owner == null)
        return;
      this._owner.Traverse(e.Link.TargetPage, false);
    }

    protected virtual void OnLinkTraverse(PageLinkEventArgs e)
    {
      if (this.LinkTraverse == null)
        return;
      this.LinkTraverse((object) this, e);
    }

    internal void SetDefaultText(string text) => this._DefaultText = text;

    internal void SetDefaultPadding(ScrollableControl.DockPaddingEdges padding) => this._DefaultPadding = padding;

    protected internal virtual PageLinkCollection CreatePageLinksInstance() => new PageLinkCollection(new PageLinkEventHandler(this.LinkChanged), new PageLinkEventHandler(this.LinkTraversed));

    protected virtual void InitializePage()
    {
    }

    public bool PerformCanDisplay(CanDisplayEventArgs e)
    {
      this.OnCanDisplay(e);
      return e.CanDisplay;
    }

    protected internal virtual void OnCanDisplay(CanDisplayEventArgs e)
    {
      if (this.DesignMode || this.CanDisplay == null)
        return;
      this.CanDisplay((object) this, e);
    }

    protected internal virtual void OnPageDisplaying(CancelEventArgs e)
    {
      if (this.DesignMode || this.PageDisplaying == null)
        return;
      this.PageDisplaying((object) this, e);
    }

    protected internal virtual void OnPageDisplayed(EventArgs e)
    {
      if (this.DesignMode || this.PageDisplayed == null)
        return;
      this.PageDisplayed((object) this, e);
    }

    protected internal virtual void OnPageHiding(CancelEventArgs e)
    {
      if (this.DesignMode || this.PageHiding == null)
        return;
      this.PageHiding((object) this, e);
    }

    protected internal virtual void OnPageHidden(EventArgs e)
    {
      if (this.DesignMode || this.PageHidden == null)
        return;
      this.PageHidden((object) this, e);
    }

    protected internal Workflow Workflow
    {
      get => this._workflow;
      set
      {
        if (object.ReferenceEquals((object) this._workflow, (object) value))
          return;
        this._workflow = value;
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public WizardBase Wizard
    {
      get => this._owner;
      set
      {
        if (value == this._owner)
          return;
        if (this._owner != null && this._owner.Pages.IndexOf(this) >= 0)
          this._owner.Controls.Remove((Control) this);
        this._owner = value;
        if (this._owner == null || this._owner.Pages.IndexOf(this) >= 0)
          return;
        this._owner.Controls.Add((Control) this);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PageLinkCollection PageLinks => this._pageLinks;

    [Category("Colors")]
    public Color PageLinkForeColor
    {
      get => this._pageLinkForeColor;
      set
      {
        if (!(value != this._pageLinkForeColor))
          return;
        this._pageLinkForeColor = value;
        if (this._owner == null || this._owner.ActivePage != this)
          return;
        this._owner.UpdateNextPageControl(this);
      }
    }

    public bool ShouldSerializePageLinkForeColor() => this._pageLinkForeColor != Color.Empty;

    [Category("Colors")]
    public Color PageLinkTraversedColor
    {
      get => this._pageLinkTraversedColor;
      set
      {
        if (!(value != this._pageLinkTraversedColor))
          return;
        this._pageLinkTraversedColor = value;
        if (this._owner == null || this._owner.ActivePage != this)
          return;
        this._owner.UpdateNextPageControl(this);
      }
    }

    public bool ShouldSerializePageLinkTraversedColor() => this._pageLinkTraversedColor != Color.Empty;

    public event CancelEventHandler PageDisplaying;

    public event EventHandler PageDisplayed;

    public event CancelEventHandler PageHiding;

    public event EventHandler PageHidden;

    public event PageLinkEventHandler LinkTraverse;

    public event WizardPage.CanDisplayEventHandler CanDisplay;

    public event WizardBase.CanPageChangeEventHandler CanChange;

    [Browsable(false)]
    public int Index
    {
      get => this._owner != null ? this._owner.Pages.IndexOf(this) : -1;
      set
      {
        if (this._owner == null)
          return;
        this._owner.Pages.Move(this, value);
      }
    }

    public bool ShouldSerializeIndex() => false;

    [DefaultValue(null)]
    public Image Image
    {
      get => this._image;
      set
      {
        this._image = value;
        if (this._owner == null || !object.ReferenceEquals((object) this._owner.ActivePage, (object) this))
          return;
        this._owner.UpdatePageInfo();
      }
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
        if (this._owner == null)
          return;
        this._owner.UpdatePageInfo();
      }
    }

    public bool ShouldSerializePageHeaderBackColor() => this._pageHeaderBackColor != Color.Empty;

    protected override void OnTextChanged(EventArgs e)
    {
      if (this._owner != null)
      {
        this._owner.UpdatePageInfo();
        this._owner.UpdateNextPageControl(this._owner.ActivePage);
      }
      base.OnTextChanged(e);
    }

    public new string Text
    {
      get => base.Text;
      set => base.Text = value;
    }

    public new bool ShouldSerializeText() => this._DefaultText != this.Text;

    public new ScrollableControl.DockPaddingEdges DockPadding => base.DockPadding;

    public bool ShouldSerializeDockPadding() => !this.DockPadding.Equals((object) this._DefaultPadding);

    protected virtual bool OnCanChange(PageChangeEventArgs e) => this.DesignMode || this.CanChange == null || this.CanChange((object) this, e);

    public bool DoCanChange(WizardPage nextPage, bool goingBack) => this.OnCanChange(new PageChangeEventArgs(this, nextPage, goingBack));

    public void PerformHidden() => this.OnPageHidden(EventArgs.Empty);

    public bool PerformPageHiding()
    {
      CancelEventArgs e = new CancelEventArgs();
      this.OnPageHiding(e);
      return !e.Cancel;
    }

    public delegate void CanDisplayEventHandler(object sender, CanDisplayEventArgs e);

    public class WizardPageDesigner : ParentControlDesigner
    {
      public override void Initialize(IComponent component)
      {
        base.Initialize(component);
        WizardPage control = (WizardPage) this.Control;
        control.SetDefaultPadding((ScrollableControl.DockPaddingEdges) ((ICloneable) control.DockPadding).Clone());
        control.SetDefaultText(control.Text);
      }

      public void OnAddPageLink(object sender, EventArgs e)
      {
        IComponentChangeService service = (IComponentChangeService) this.GetService(typeof (IComponentChangeService));
        service.OnComponentChanging((object) this.Control, (MemberDescriptor) null);
        ((WizardPage) this.Control).PageLinks.Add(new PageLink());
        service.OnComponentChanged((object) this.Control, (MemberDescriptor) null, (object) null, (object) null);
      }

      protected override void PostFilterProperties(IDictionary properties)
      {
        properties.Remove((object) "AutoScale");
        properties.Remove((object) "AutoScaleBaseSize");
        properties.Remove((object) "Position");
        properties.Remove((object) "ClientSize");
        properties.Remove((object) "Size");
        properties.Remove((object) "Dock");
        properties.Remove((object) "Opacity");
        properties.Remove((object) "TopLevel");
        properties.Remove((object) "FormBorderStyle");
        properties.Remove((object) "ShowInTaskbar");
        properties.Remove((object) "MaximumSize");
        properties.Remove((object) "MinimumSize");
        properties.Remove((object) "ControlBox");
        properties.Remove((object) "HelpButton");
        properties.Remove((object) "Icon");
        properties.Remove((object) "IsMdiContainer");
        properties.Remove((object) "MaximizeBox");
        properties.Remove((object) "Menu");
        properties.Remove((object) "MinimizeBox");
        properties.Remove((object) "SizeGripStyle");
        properties.Remove((object) "TopMost");
        properties.Remove((object) "AcceptButton");
        properties.Remove((object) "CancelButton");
        properties.Remove((object) "StartPosition");
        properties.Remove((object) "WindowState");
        properties.Remove((object) "AutoScroll");
        properties.Remove((object) "AutoScrollMargin");
        properties.Remove((object) "AutoScrollMinSize");
        base.PostFilterProperties(properties);
      }

      public override DesignerVerbCollection Verbs => new DesignerVerbCollection()
      {
        new DesignerVerb("Add Page Link", new EventHandler(this.OnAddPageLink))
      };
    }
  }
}
