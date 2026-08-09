
// Type: Sagian.Controls.WorkflowWizard




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Designer(typeof (WorkflowWizard.WorkflowWizardDesigner))]
  public class WorkflowWizard : WizardBase
  {
    private IContainer components = (IContainer) null;
    private ToolButton backButton;
    private Label buttonHeader;
    private Panel linkPanel;
    internal ArrayList _buttons;

    public WorkflowWizard()
    {
      this.InitializeComponent();
      this._buttons = new ArrayList();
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
      ResourceManager resourceManager = new ResourceManager(typeof (WorkflowWizard));
      this.backButton = new ToolButton();
      this.buttonHeader = new Label();
      this.linkPanel = new Panel();
      this.buttonPanel.SuspendLayout();
      this.pagePanel.SuspendLayout();
      this.pageHeaderPanel.SuspendLayout();
      this.navPanel.SuspendLayout();
      this.SuspendLayout();
      this.buttonPanel.Size = new Size(170, 376);
      this.picture.Size = new Size(168, 64);
      this.buttonSpacerPanel.Size = new Size(168, 40);
      this.pageDockArea.Size = new Size(382, 336);
      this.currentScreenLabel.Size = new Size(374, 32);
      this.pagePanel.Location = new Point(194, 8);
      this.pagePanel.Size = new Size(382, 376);
      this.navImages.ImageStream = (ImageListStreamer) resourceManager.GetObject("navImages.ImageStream");
      this.pageHeaderPanel.Size = new Size(382, 40);
      this.navPanel.Controls.AddRange(new Control[3]
      {
        (Control) this.linkPanel,
        (Control) this.buttonHeader,
        (Control) this.backButton
      });
      this.navPanel.Size = new Size(168, 270);
      this.backButton.BackColor = SystemColors.ControlDark;
      this.backButton.Dock = DockStyle.Bottom;
      this.backButton.Location = new Point(0, 251);
      this.backButton.Name = "backButton";
      this.backButton.Size = new Size(168, 19);
      this.backButton.TabIndex = 2;
      this.buttonHeader.BackColor = SystemColors.ControlDark;
      this.buttonHeader.Dock = DockStyle.Top;
      this.buttonHeader.ForeColor = SystemColors.HighlightText;
      this.buttonHeader.Name = "buttonHeader";
      this.buttonHeader.Size = new Size(168, 18);
      this.buttonHeader.TabIndex = 4;
      this.buttonHeader.Text = "Welcome";
      this.buttonHeader.TextAlign = ContentAlignment.MiddleLeft;
      this.linkPanel.Dock = DockStyle.Fill;
      this.linkPanel.Location = new Point(0, 18);
      this.linkPanel.Name = "linkPanel";
      this.linkPanel.Size = new Size(168, 233);
      this.linkPanel.TabIndex = 5;
      this.Controls.AddRange(new Control[2]
      {
        (Control) this.buttonPanel,
        (Control) this.pagePanel
      });
      this.Name = nameof (WorkflowWizard);
      this.buttonPanel.ResumeLayout(false);
      this.pagePanel.ResumeLayout(false);
      this.pageHeaderPanel.ResumeLayout(false);
      this.navPanel.ResumeLayout(false);
      this.ResumeLayout(false);
    }

    protected void DoTraverse(object value, EventArgs e)
    {
      PageLink tag = (PageLink) ((Control) value).Tag;
      if (tag == null)
        return;
      tag.Traverse();
      this.SelectActivePage();
    }

    private void HideUnusedButtons(int Count)
    {
      for (int index = Count; index < this._buttons.Count; ++index)
      {
        ToolButton button = (ToolButton) this._buttons[index];
        button.Visible = false;
        button.Parent = (Control) null;
      }
    }

    protected override void OnActivePageChanged(PageChangeEventArgs e)
    {
      base.OnActivePageChanged(e);
      if (this.ActivePage != null)
        this.HideUnusedButtons(this.ActivePage.PageLinks.Count);
      else
        this.HideUnusedButtons(0);
    }

    protected override void OnColorsChanged()
    {
      this.buttonHeader.BackColor = this.AccentColor;
      this.backButton.BackColor = this.AccentColor;
      this.buttonHeader.ForeColor = this.LabelColor;
      this.backButton.ForeColor = this.LabelColor;
    }

    protected override void OnUpdateLinks() => this.PerformLinkUpdate(this.ActivePage.PageLinks);

    public override void UpdateNextPageControl(WizardPage currentPage)
    {
      foreach (PageLink pageLink in (CollectionBase) currentPage.PageLinks)
        this.UpdateNextPageControl(currentPage, pageLink);
    }

    public void UpdateNextPageControl(WizardPage currentPage, PageLink updateLink)
    {
      if (updateLink == null)
        return;
      ToolButton btn = this.Buttons(updateLink.Index);
      this.SetButtonPropertiesFromPageLink(btn, updateLink);
      if (!btn.Visible)
        return;
      int num = updateLink.Index * 20 + 1 + this.buttonHeader.Bottom;
      for (int Index = 0; Index < updateLink.Index; ++Index)
      {
        if (!currentPage.PageLinks[Index].Visible)
          num -= 20;
      }
      btn.Top = num;
    }

    protected internal override void UpdatePageInfo()
    {
      base.UpdatePageInfo();
      if (this.ActivePage != null)
        this.buttonHeader.Text = this.ActivePage.Text;
      else
        this.buttonHeader.Text = "Welcome";
    }

    internal ToolButton Buttons(int index)
    {
      if (index < 0)
        return (ToolButton) null;
      ToolButton toolButton;
      if (index >= this._buttons.Count)
      {
        toolButton = new ToolButton();
        toolButton.Height = 19;
        toolButton.TextAlign = ContentAlignment.MiddleLeft;
        toolButton.ForeColor = this.LabelColor;
        toolButton.Dock = DockStyle.Top;
        this.linkPanel.Controls.Add((Control) toolButton);
        toolButton.Margin = 4;
        toolButton.ImageList = this.navImages;
        toolButton.Click += new EventHandler(this.DoTraverse);
        this._buttons.Add((object) toolButton);
      }
      else
      {
        toolButton = (ToolButton) this._buttons[index];
        this.linkPanel.Controls.Add((Control) toolButton);
      }
      toolButton.Visible = true;
      return toolButton;
    }

    public class WorkflowWizardDesigner : WizardBase.WizardBaseDesigner
    {
      protected override bool GetHitTest(Point point)
      {
        WorkflowWizard control = (WorkflowWizard) this.Control;
        if (control.navPanel.ClientRectangle.Contains(control.navPanel.PointToClient(point)))
        {
          foreach (ToolButton button in control._buttons)
          {
            if (button.Visible && button.ClientRectangle.Contains(button.PointToClient(point)))
              return true;
          }
        }
        return base.GetHitTest(point);
      }
    }
  }
}
