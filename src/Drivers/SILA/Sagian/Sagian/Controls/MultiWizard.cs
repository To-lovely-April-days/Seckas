
// Type: Sagian.Controls.MultiWizard




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Designer(typeof (MultiWizard.MultiWizardDesigner))]
  [Owner("Nate Terpstra")]
  public class MultiWizard : WizardBase
  {
    private DripDropContainer ddcSections;
    private IContainer components = (IContainer) null;
    private PageLinkCollection _links;
    private Panel pnlNavButtons;
    private PageLink _activeLink = (PageLink) null;
    private PageLink _traversingLink = (PageLink) null;
    private ToolButton backButton;
    private ToolButton nextButton;
    private ToolButton cancelButton;
    private Hashtable _linkCtrl = new Hashtable();
    private bool _skipDisabled = false;
    private bool _SkipNullHeaders = false;
    private bool _showBackNext = true;
    private bool _autoExpand = false;
    private int _activeLinkImageIndex = -1;
    private ArrayList _linkHistory = new ArrayList();
    private string _FinishText = nameof (Finish);
    private string _NextText = "Next";
    private string _CancelText = "Cancel";
    private Panel nonSectionedLinks;
    private bool _NextBecomesFinish = true;
    private bool _NextEnabled = true;
    private bool _CancelVisible = false;
    private bool _CancelEnabled = true;
    private Color _pageFooterBackColor;
    private bool _syncFooterBackColorWithPrimaryColor = true;
    private bool nextClicking = false;
    private bool _skipHiding = false;

    public MultiWizard()
    {
      this._links = new PageLinkCollection(new PageLinkEventHandler(this.LinkChanged), new PageLinkEventHandler(this.LinkTraverse));
      this.InitializeComponent();
      this.nextButton.ImageIndex = 0;
      this.SetBackButton(this.backButton);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing && this.components != null)
        this.components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      ResourceManager resourceManager = new ResourceManager(typeof (MultiWizard));
      this.ddcSections = new DripDropContainer();
      this.pnlNavButtons = new Panel();
      this.backButton = new ToolButton();
      this.nextButton = new ToolButton();
      this.cancelButton = new ToolButton();
      this.nonSectionedLinks = new Panel();
      this.buttonPanel.SuspendLayout();
      this.pagePanel.SuspendLayout();
      this.pageHeaderPanel.SuspendLayout();
      this.navPanel.SuspendLayout();
      ((ISupportInitialize) this.frameworkBugFixer).BeginInit();
      this.ddcSections.BeginInit();
      this.pnlNavButtons.SuspendLayout();
      this.BeginInit();
      this.SuspendLayout();
      this.pagePanel.Controls.AddRange(new Control[1]
      {
        (Control) this.pnlNavButtons
      });
      this.navImages.ImageStream = (ImageListStreamer) resourceManager.GetObject("navImages.ImageStream");
      this.navPanel.Controls.AddRange(new Control[2]
      {
        (Control) this.ddcSections,
        (Control) this.nonSectionedLinks
      });
      this.ddcSections.AnimatePanels = false;
      this.ddcSections.Dock = DockStyle.Fill;
      this.ddcSections.Name = "ddcSections";
      this.ddcSections.Size = new Size(168, 270);
      this.ddcSections.TabIndex = 0;
      this.pnlNavButtons.BackColor = Color.SteelBlue;
      this.pnlNavButtons.Controls.AddRange(new Control[3]
      {
        (Control) this.cancelButton,
        (Control) this.backButton,
        (Control) this.nextButton
      });
      this.pnlNavButtons.Dock = DockStyle.Bottom;
      this.pnlNavButtons.ForeColor = SystemColors.HighlightText;
      this.pnlNavButtons.Location = new Point(0, 355);
      this.pnlNavButtons.Name = "pnlNavButtons";
      this.pnlNavButtons.Size = new Size(382, 21);
      this.pnlNavButtons.TabIndex = 4;
      this.cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.cancelButton.BackColor = SystemColors.ControlDark;
      this.cancelButton.Location = new Point(61, 1);
      this.cancelButton.Name = "cancelButton";
      this.cancelButton.Size = new Size(100, 19);
      this.cancelButton.TabIndex = 1;
      this.cancelButton.Text = "Cancel";
      this.cancelButton.Click += new EventHandler(this.CancelButtonClick);
      this.backButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.backButton.BackColor = SystemColors.ControlDark;
      this.backButton.DropDownArrow = true;
      this.backButton.Location = new Point(171, 1);
      this.backButton.Name = "backButton";
      this.backButton.Size = new Size(100, 19);
      this.backButton.TabIndex = 2;
      this.nextButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
      this.nextButton.BackColor = SystemColors.ControlDark;
      this.nextButton.Image = (Image) resourceManager.GetObject("nextButton.Image");
      this.nextButton.ImageAlign = ContentAlignment.MiddleRight;
      this.nextButton.ImageIndex = 0;
      this.nextButton.ImageList = this.navImages;
      this.nextButton.Location = new Point(281, 1);
      this.nextButton.Margin = 4;
      this.nextButton.Name = "nextButton";
      this.nextButton.Size = new Size(100, 19);
      this.nextButton.TabIndex = 3;
      this.nextButton.Text = "Next";
      this.nextButton.Click += new EventHandler(this.NextButtonClick);
      this.nonSectionedLinks.Dock = DockStyle.Top;
      this.nonSectionedLinks.Name = "nonSectionedLinks";
      this.nonSectionedLinks.Size = new Size(168, 0);
      this.nonSectionedLinks.TabIndex = 1;
      this.Controls.AddRange(new Control[2]
      {
        (Control) this.buttonPanel,
        (Control) this.pagePanel
      });
      this.Name = nameof (MultiWizard);
      this.buttonPanel.ResumeLayout(false);
      this.pagePanel.ResumeLayout(false);
      this.pageHeaderPanel.ResumeLayout(false);
      this.navPanel.ResumeLayout(false);
      ((ISupportInitialize) this.frameworkBugFixer).EndInit();
      this.ddcSections.EndInit();
      this.pnlNavButtons.ResumeLayout(false);
      this.EndInit();
      this.ResumeLayout(false);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public PageLinkCollection Links => this._links;

    [DefaultValue(DripDropPanelLayout.Fill)]
    [Description("Position of the link area in the wizard.")]
    [Category("Appearance")]
    public DripDropPanelLayout LinkLayout
    {
      get => this.ddcSections.DripDropPanelLayout;
      set
      {
        this.ddcSections.DripDropPanelLayout = value;
        if (this.Initializing)
          return;
        this.UpdatePageButtons();
      }
    }

    [DefaultValue(true)]
    public bool AnimateLinkPanels
    {
      get => this.ddcSections.AnimatePanels;
      set => this.ddcSections.AnimatePanels = value;
    }

    public event EventHandler Finish;

    public event CancelEventHandler NextClick;

    public event UpdateEventHandler NextUpdate;

    public event UpdateEventHandler CancelUpdate;

    public event EventHandler CancelClick;

    protected override WizardPage DefaultStartPage
    {
      get
      {
        WizardPage defaultStartPage = (WizardPage) null;
        foreach (PageLink link in (CollectionBase) this._links)
        {
          if (link.TargetPage != null)
          {
            defaultStartPage = link.TargetPage;
            break;
          }
        }
        return defaultStartPage;
      }
    }

    [Description("Skips over disabled links when using Next/Back traversal.")]
    [DefaultValue(false)]
    [Category("Behavior")]
    public bool SkipDisabled
    {
      get => this._skipDisabled;
      set => this._skipDisabled = value;
    }

    [Category("Behavior")]
    [Description("Skips over header links that have a null TargetPage when using Next/Back traversal.")]
    [DefaultValue(false)]
    public bool SkipNullHeaders
    {
      get => this._SkipNullHeaders;
      set => this._SkipNullHeaders = value;
    }

    [Description("Sets whether the Back/Next/Finish buttons are visible.")]
    [DefaultValue(true)]
    [Category("Appearance")]
    public bool ShowBackNext
    {
      get => this._showBackNext;
      set
      {
        this._showBackNext = value;
        this.pnlNavButtons.Visible = value;
      }
    }

    [Description("Auto-expand link groups on mouse hover.")]
    [Category("Behavior")]
    [DefaultValue(false)]
    public bool AutoExpandLinkGroups
    {
      get => this._autoExpand;
      set
      {
        this._autoExpand = value;
        foreach (DripDropPanel control in this.ddcSections.Controls)
          control.AutoExpand = value;
      }
    }

    [Description("Image index for the active page link.")]
    [Category("Appearance")]
    [DefaultValue(-1)]
    public int ActiveLinkImageIndex
    {
      get => this._activeLinkImageIndex;
      set
      {
        if (value == this._activeLinkImageIndex)
          return;
        this._activeLinkImageIndex = value;
        if (this._activeLink == null)
          return;
        this.UpdateNextPageControl(this.ActivePage, this._activeLink);
      }
    }

    [Category("Colors")]
    public Color PageFooterBackColor
    {
      get => this._syncFooterBackColorWithPrimaryColor ? this.PrimaryColor : this._pageFooterBackColor;
      set
      {
        if (!(value != this._pageFooterBackColor))
          return;
        this._syncFooterBackColorWithPrimaryColor = false;
        this._pageFooterBackColor = value;
        if (this.Initializing)
          return;
        this.OnColorsChanged();
      }
    }

    public bool ShouldSerializePageFooterBackColor() => !this._syncFooterBackColorWithPrimaryColor;

    [Browsable(false)]
    public PageLink[] LinkHistory
    {
      get
      {
        PageLink[] linkHistory = new PageLink[this._linkHistory.Count];
        for (int index = 0; index < this._linkHistory.Count; ++index)
          linkHistory[index] = (PageLink) this._linkHistory[this._linkHistory.Count - index - 1];
        return linkHistory;
      }
      set
      {
        this.ClearHistory();
        for (int index = 0; index < value.GetLength(0); ++index)
        {
          PageLink pageLink = value[index];
          if (!this.DesignMode)
            pageLink.HasTraversed = true;
          if (pageLink.TargetPage != null)
            this.OnHistoryAdd(new PageEventArgs(pageLink.TargetPage));
        }
        this.OnHistoryChanged();
      }
    }

    public bool ShouldSerializeLinkHistory() => false;

    [DefaultValue(true)]
    [Category("Navigation")]
    public bool CancelEnabled
    {
      get => this._CancelEnabled;
      set
      {
        this._CancelEnabled = value;
        this.UpdateCancelButton();
      }
    }

    [DefaultValue(false)]
    [Category("Navigation")]
    public bool CancelVisible
    {
      get => this._CancelVisible;
      set
      {
        this._CancelVisible = value;
        this.UpdateCancelButton();
      }
    }

    [DefaultValue(true)]
    [Category("Navigation")]
    public bool NextEnabled
    {
      get => this._NextEnabled;
      set
      {
        this._NextEnabled = value;
        this.UpdateNextButton();
      }
    }

    [DefaultValue("Cancel")]
    [Category("Navigation")]
    public string CancelText
    {
      get => this._CancelText;
      set
      {
        if (!(value != this._CancelText))
          return;
        this._CancelText = value;
        this.UpdateCancelButton();
      }
    }

    [Category("Navigation")]
    [DefaultValue("Next")]
    public string NextText
    {
      get => this._NextText;
      set
      {
        if (!(value != this._NextText))
          return;
        this._NextText = value;
        this.UpdateNextButton();
      }
    }

    [Category("Navigation")]
    [DefaultValue("Finish")]
    public string FinishText
    {
      get => this._FinishText;
      set
      {
        if (!(value != this._FinishText))
          return;
        this._FinishText = value;
        this.UpdateNextButton();
      }
    }

    [DefaultValue(true)]
    [Category("Wizard")]
    public bool NextBecomesFinish
    {
      get => this._NextBecomesFinish;
      set
      {
        this._NextBecomesFinish = value;
        this.UpdateNextButton();
      }
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public WizardPage NextPage
    {
      get
      {
        int nextLinkIndex = this.FindNextLinkIndex();
        if (nextLinkIndex < 0 || nextLinkIndex >= this._links.Count)
          return (WizardPage) null;
        PageLink link = this._links[nextLinkIndex];
        return this.NullLinkIsStartPage && link.TargetPage == null ? this.StartPage : link.TargetPage;
      }
    }

    public override void EndInit()
    {
      base.EndInit();
      this.UpdatePageButtons();
      this.ddcSections.AnimatePanels = true;
    }

    private void LinkChanged(object sender, PageLinkEventArgs e)
    {
      if (this.Initializing)
        return;
      this.UpdatePageButtons();
      if (this._links.Contains(this._activeLink))
        return;
      this.UpdateActiveLink(this.ActivePage);
    }

    private void LinkTraverse(object sender, PageLinkEventArgs e) => this.FollowLink(e.Link);

    public void MakeLinkVisible(PageLink link)
    {
      if (link == null || !this._linkCtrl.ContainsKey((object) link))
        return;
      object obj = this._linkCtrl[(object) link];
      (!(obj is ToolButton toolButton) ? obj as DripDropPanel : toolButton.Parent as DripDropPanel)?.Expand();
    }

    protected override bool IsActiveLink(PageLink link) => link == this._activeLink;

    private void FollowLink(PageLink link)
    {
      this._traversingLink = link;
      try
      {
        if (link.TargetPage != null || this.NullLinkIsStartPage)
        {
          bool goingBack = this._links.IndexOf(link) < this._links.IndexOf(this._activeLink);
          if (!this.Traverse(link.TargetPage, goingBack))
            return;
          link.HasTraversed = true;
          this._activeLink = link;
          this.MakeLinkVisible(this._activeLink);
        }
        else
          this.UpdateNextPageControl(this.ActivePage);
      }
      finally
      {
        this._traversingLink = (PageLink) null;
      }
    }

    protected bool CanNextClick()
    {
      CancelEventArgs e = new CancelEventArgs();
      this.OnNextClick(e);
      return !e.Cancel;
    }

    protected bool IsLinkTraversable(PageLink link)
    {
      if (this.NullLinkIsStartPage)
        return link.Visible && (!this._skipDisabled || link.Enabled) && link.TargetPage != null;
      if (!link.Visible || this._skipDisabled && !link.Enabled)
        return false;
      return !this._SkipNullHeaders || !link.IsSectionHeader || link.TargetPage != null;
    }

    protected int FindNextLinkIndex()
    {
      int num = this._links.IndexOf(this._activeLink);
      if (num < 0)
        num = this._links.IndexOfPage(this.ActivePage);
      int Index = num + 1;
      while (Index < this._links.Count && !this.IsLinkTraversable(this._links[Index]))
        ++Index;
      return Index;
    }

    private void CancelButtonClick(object sender, EventArgs e) => this.OnCancelClick(e);

    private void NextButtonClick(object sender, EventArgs e)
    {
      if (this.nextClicking || !this.CanNextClick())
        return;
      this.nextClicking = true;
      try
      {
        if (!this.PerformPageHiding(this.ActivePage))
          return;
        int nextLinkIndex = this.FindNextLinkIndex();
        this._skipHiding = true;
        try
        {
          if (nextLinkIndex == this._links.Count)
          {
            if (!this.CanChange((WizardPage) null))
              return;
            this.OnFinish(EventArgs.Empty);
          }
          else
            this._links[nextLinkIndex].Traverse();
        }
        finally
        {
          this._skipHiding = false;
        }
      }
      finally
      {
        this.nextClicking = false;
      }
    }

    protected override void OnPageHiding(PageCancelEventArgs e)
    {
      if (this._skipHiding)
        return;
      base.OnPageHiding(e);
    }

    private void DoTraverse(object sender, EventArgs e)
    {
      if (!(((Control) sender).Tag is PageLink tag))
        return;
      tag.Traverse();
    }

    private void SectionClick(object sender, EventArgs e)
    {
      if (!(((Control) sender).Tag is PageLink tag) || this.SkipNullHeaders && tag.TargetPage == null)
        return;
      tag.Traverse();
    }

    protected override void OnColorsChanged()
    {
      this.backButton.BackColor = this.AccentColor;
      this.nextButton.BackColor = this.AccentColor;
      this.cancelButton.BackColor = this.AccentColor;
      this.pnlNavButtons.BackColor = this.PageFooterBackColor;
      foreach (WizardPage page in (CollectionBase) this.Pages)
      {
        if (this.PageForeColorSet)
          page.ForeColor = this.PageForeColor;
        if (this.PageBackColorSet)
          page.BackColor = this.PageBackColor;
      }
      Hashtable hashtable = new Hashtable();
      foreach (DictionaryEntry dictionaryEntry in (Hashtable) this._linkCtrl.Clone())
      {
        if (dictionaryEntry.Value is DripDropPanel dripDropPanel)
          dripDropPanel.HeaderBackColor = this.AccentColor;
        else
          this.SetButtonPropertiesFromPageLink((ToolButton) dictionaryEntry.Value, (PageLink) dictionaryEntry.Key);
      }
    }

    protected override void OnUpdateLinks()
    {
      base.OnUpdateLinks();
      this.PerformLinkUpdate(this._links);
      this.UpdateNextButton();
      this.UpdateCancelButton();
    }

    protected override bool ShouldClearHistory()
    {
      if (!this.ClearHistoryOnReturn || this._traversingLink == null)
        return false;
      if (this.NullLinkIsStartPage && (this._traversingLink.TargetPage == null || this._traversingLink.TargetPage == this.StartPage))
        return true;
      return !this.NullLinkIsStartPage && this._traversingLink.TargetPage == this.StartPage;
    }

    public override void UpdateNextPageControl(WizardPage currentPage)
    {
      foreach (PageLink link in (CollectionBase) this._links)
        this.UpdateNextPageControl(currentPage, link);
    }

    public void UpdateNextPageControl(WizardPage currentPage, PageLink updateLink)
    {
      if (updateLink == null || !this._linkCtrl.ContainsKey((object) updateLink))
        return;
      switch (this._linkCtrl[(object) updateLink])
      {
        case ToolButton btn:
          this.SetButtonPropertiesFromPageLink(btn, updateLink);
          if (btn.Parent == null)
            break;
          btn.Width = btn.Parent.Width;
          break;
        case DripDropPanel dripDropPanel:
          dripDropPanel.Text = this.LinkText(updateLink);
          dripDropPanel.ForeColor = this.LinkForeColor(updateLink);
          dripDropPanel.Enabled = updateLink.Enabled;
          dripDropPanel.Visible = updateLink.Visible;
          break;
      }
    }

    private void HideUnusedButtons(Control parent, int count, int height)
    {
      for (int index = count; index < parent.Controls.Count; ++index)
        parent.Controls[index].Visible = false;
      if (parent is DripDropPanel dripDropPanel)
        dripDropPanel.ExpandedSize = height;
      else
        parent.Height = height;
    }

    private void HideUnusedPanels(int count)
    {
      for (int index = count; index < this.ddcSections.DripDropPanels.Count; ++index)
        ((Control) this.ddcSections.DripDropPanels[index]).Visible = false;
    }

    private DripDropPanel Panels(int index)
    {
      DripDropPanel dripDropPanel;
      if (index >= this.ddcSections.DripDropPanels.Count)
      {
        dripDropPanel = new DripDropPanel();
        this.TipManager.SetToolTip((Control) dripDropPanel, "No information available.");
        dripDropPanel.Width = this.ddcSections.Width;
        dripDropPanel.IsCollapsed = true;
        dripDropPanel.AutoExpand = this._autoExpand;
        dripDropPanel.ExpandedSize = dripDropPanel.HeaderSize;
        this.ddcSections.Controls.Add((Control) dripDropPanel);
        dripDropPanel.HeaderClick += new EventHandler(this.SectionClick);
      }
      else
        dripDropPanel = (DripDropPanel) this.ddcSections.DripDropPanels[index];
      dripDropPanel.HeaderBackColor = this.AccentColor;
      dripDropPanel.Visible = true;
      return dripDropPanel;
    }

    internal ToolButton Buttons(Control parent, int index)
    {
      DripDropPanel dripDropPanel = parent as DripDropPanel;
      if (parent == null || index < 0)
        return (ToolButton) null;
      ToolButton toolButton;
      if (index >= parent.Controls.Count)
      {
        toolButton = new ToolButton();
        toolButton.Left = 0;
        toolButton.Width = parent.Width;
        toolButton.Height = 19;
        toolButton.Top = index * 20 + (dripDropPanel != null ? dripDropPanel.HeaderSize + 1 : 0);
        toolButton.ForeColor = this.LabelColor;
        parent.Controls.Add((Control) toolButton);
        toolButton.Margin = 4;
        toolButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        toolButton.Click += new EventHandler(this.DoTraverse);
      }
      else
        toolButton = (ToolButton) parent.Controls[index];
      toolButton.Visible = true;
      return toolButton;
    }

    protected override void SetButtonPropertiesFromPageLink(ToolButton btn, PageLink link)
    {
      base.SetButtonPropertiesFromPageLink(btn, link);
      if (this.LinkImages == null && link.TargetPage != null)
      {
        if (link.TargetPage == this.ActivePage)
          btn.ImageIndex = 0;
        else
          btn.ImageIndex = -1;
      }
      this._linkCtrl[(object) link] = (object) btn;
    }

    protected virtual void SetPanelPropertiesFromPageLink(DripDropPanel pnl, PageLink link)
    {
      pnl.Text = this.LinkText(link);
      pnl.ForeColor = this.LinkForeColor(link);
      pnl.Enabled = link.Enabled;
      pnl.Visible = link.Visible;
      if (pnl.Tag != null && pnl.Tag != link)
      {
        bool animatePanels = this.ddcSections.AnimatePanels;
        this.ddcSections.AnimatePanels = false;
        try
        {
          pnl.IsCollapsed = true;
        }
        finally
        {
          this.ddcSections.AnimatePanels = animatePanels;
        }
      }
      pnl.Tag = (object) link;
      this._linkCtrl[(object) link] = (object) pnl;
    }

    private void UpdatePageColor(WizardPage p)
    {
      p.ForeColor = this.PageForeColor;
      p.BackColor = this.PageBackColor;
    }

    private void UpdatePageButtons()
    {
      Control parent = (Control) this.nonSectionedLinks;
      int num1 = 0;
      int num2 = 0;
      int height = 0;
      this.ddcSections.SuspendLayout();
      try
      {
        this._linkCtrl.Clear();
        foreach (PageLink link in (CollectionBase) this._links)
        {
          if (link.IsSectionHeader)
          {
            if (parent != null)
              this.HideUnusedButtons(parent, num2, height);
            DripDropPanel pnl;
            parent = (Control) (pnl = this.Panels(num1));
            height = pnl.HeaderSize + 1;
            ++num1;
            num2 = 0;
            this.SetPanelPropertiesFromPageLink(pnl, link);
          }
          else
          {
            ToolButton btn = this.Buttons(parent, num2);
            ++num2;
            this.SetButtonPropertiesFromPageLink(btn, link);
            btn.Top = height;
            if (link.Visible)
              height += btn.Height + 1;
          }
        }
        if (parent != null)
          this.HideUnusedButtons(parent, num2, height);
        this.HideUnusedPanels(num1);
      }
      finally
      {
        this.ddcSections.ResumeLayout(true);
      }
    }

    protected virtual void OnFinish(EventArgs e)
    {
      if (this.Finish == null)
        return;
      this.Finish((object) this, e);
    }

    protected override int GetLinkImageIndex(PageLink link) => this.LinkImages != null && link == this._activeLink ? this._activeLinkImageIndex : base.GetLinkImageIndex(link);

    public override void ClearHistory()
    {
      foreach (PageLink updateLink in this._linkHistory)
      {
        updateLink.HasTraversed = false;
        this.UpdateNextPageControl(this.ActivePage, updateLink);
      }
      this._linkHistory.Clear();
      base.ClearHistory();
    }

    public void ClearTraversed()
    {
      foreach (PageLink link in (CollectionBase) this._links)
      {
        link.HasTraversed = false;
        this.UpdateNextPageControl(this.ActivePage, link);
      }
    }

    protected virtual void OnNextClick(CancelEventArgs e)
    {
      if (this.NextClick == null)
        return;
      this.NextClick((object) this, e);
    }

    protected virtual void OnCancelClick(EventArgs e)
    {
      if (this.CancelClick == null)
        return;
      this.CancelClick((object) this, e);
    }

    protected override void OnCreateControl()
    {
      base.OnCreateControl();
      this.UpdatePageButtons();
      this.ddcSections.DoLayout();
      this.MakeLinkVisible(this._activeLink);
    }

    protected override void OnHistoryAdd(PageEventArgs e)
    {
      int Index = this._links.IndexOfPage(e.Page);
      if (Index >= 0)
      {
        PageLink link = this._links[Index];
        if (!this.DesignMode)
          link.HasTraversed = true;
        this._linkHistory.Insert(0, (object) link);
        this.UpdateNextPageControl(this.ActivePage, link);
      }
      base.OnHistoryAdd(e);
    }

    protected override void OnHistoryRemove(PageEventArgs e)
    {
      if (this._linkHistory.Count > 0)
        this._linkHistory.RemoveAt(0);
      base.OnHistoryRemove(e);
    }

    protected override void OnPageInserted(PageEventArgs e)
    {
      base.OnPageInserted(e);
      if (this.Initializing)
        return;
      this.UpdatePageButtons();
      this.UpdatePageColor(e.Page);
    }

    protected override void OnPageRemoved(PageEventArgs e)
    {
      base.OnPageRemoved(e);
      while (this._links.LinkExists(e.Page))
        this._links.RemoveAt(this._links.IndexOfPage(e.Page));
      if (this.Initializing)
        return;
      this.UpdatePageButtons();
    }

    protected override bool GoBackCore(int numberOfPages)
    {
      PageLink pageLink = (PageLink) null;
      if (this._linkHistory.Count >= numberOfPages)
        pageLink = (PageLink) this._linkHistory[numberOfPages - 1];
      bool flag = base.GoBackCore(numberOfPages);
      if (flag && this._activeLink != null && pageLink != null)
      {
        PageLink activeLink = this._activeLink;
        this._activeLink = pageLink;
        this.MakeLinkVisible(this._activeLink);
        this.UpdateNextButton();
        this.UpdateCancelButton();
        this.UpdateNextPageControl(this.ActivePage, activeLink);
        this.UpdateNextPageControl(this.ActivePage, this._activeLink);
      }
      return flag;
    }

    protected virtual void OnNextUpdate(UpdateEventArgs e)
    {
      if (this.NextUpdate == null)
        return;
      this.NextUpdate((object) this, e);
    }

    protected virtual void OnCancelUpdate(UpdateEventArgs e)
    {
      if (this.CancelUpdate == null)
        return;
      this.CancelUpdate((object) this, e);
    }

    protected void UpdateNextButton()
    {
      if (this.Initializing)
        return;
      UpdateEventArgs e = new UpdateEventArgs(this._NextEnabled, (WizardPage) null, false, WizardLinkImage.NextArrow, ContentAlignment.MiddleRight, this._NextText, true);
      if (this.FindNextLinkIndex() != this._links.Count)
        e.TargetPage = this.NextPage;
      else if (this._NextBecomesFinish)
      {
        e.Text = this._FinishText;
        e.LinkImage = WizardLinkImage.None;
      }
      this.OnNextUpdate(e);
      e.ApplyToButton(this.nextButton);
    }

    protected void UpdateCancelButton()
    {
      int num = this.pnlNavButtons.Width - 101;
      if (this.nextButton.Visible)
        num -= 110;
      if (this.backButton.Visible)
        num -= 110;
      this.cancelButton.Left = num;
      UpdateEventArgs e = new UpdateEventArgs(this._CancelEnabled, (WizardPage) null, false, WizardLinkImage.None, ContentAlignment.MiddleCenter, this._CancelText, this._CancelVisible);
      this.OnCancelUpdate(e);
      e.ApplyToButton(this.cancelButton);
    }

    protected void UpdateActiveLink(WizardPage page)
    {
      int Index = this._links.IndexOfPage(page);
      if (Index >= 0 && Index < this._links.Count)
        this._activeLink = this._links[Index];
      else if (Index < 0 && this.NullLinkIsStartPage && page == this.StartPage && this._links.Count > 0 && this._links[0].TargetPage == null)
        this._activeLink = this._links[0];
      this.MakeLinkVisible(this._activeLink);
    }

    protected override void OnActivePageChanged(PageChangeEventArgs e)
    {
      base.OnActivePageChanged(e);
      this.UpdateActiveLink(e.CurrentPage);
      if (!this.DesignMode && this._activeLink != null)
        this._activeLink.HasTraversed = true;
      this.UpdateNextButton();
      this.UpdateCancelButton();
      this.UpdateNextPageControl(e.CurrentPage);
    }

    public class MultiWizardDesigner : WizardBase.WizardBaseDesigner
    {
      protected override bool GetHitTest(Point point)
      {
        MultiWizard control1 = (MultiWizard) this.Control;
        if (control1.nonSectionedLinks.ClientRectangle.Contains(control1.nonSectionedLinks.PointToClient(point)) || control1.nextButton.ClientRectangle.Contains(control1.nextButton.PointToClient(point)))
          return true;
        foreach (DripDropPanel control2 in control1.ddcSections.Controls)
        {
          Rectangle rectangle = control2.HeaderRectangle;
          if (rectangle.Contains(control2.PointToClient(point)))
            return true;
          foreach (ToolButton control3 in control2.Controls)
          {
            rectangle = control3.ClientRectangle;
            if (rectangle.Contains(control3.PointToClient(point)))
              return true;
          }
        }
        return base.GetHitTest(point);
      }
    }
  }
}
