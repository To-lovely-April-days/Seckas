
// Type: Sagian.Controls.DripDropContainer




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Designer(typeof (DripDropContainer.DripDropPanelControlDesigner))]
  [ToolboxBitmap(typeof (DripDropContainer), "Panels.DripDropContainer.bmp")]
  public class DripDropContainer : ContainerControlBase, ISupportInitialize
  {
    private Container components = (Container) null;
    private DripDropPanelLayout _buttonLayout = DripDropPanelLayout.Fill;
    private bool _disallowMultiple = true;
    private DripDropPanel _lastExpanded;
    private bool _initializing;
    private bool _AnimatePanels = true;
    protected static DripDropContainer.DripDropPanelComparer tabOrderComparer = new DripDropContainer.DripDropPanelComparer();

    public DripDropContainer()
    {
      this.InitializeComponent();
      DripDropPanel.Manager.AnimationStepBegin += new EventHandler(this.OnStepBegin);
      DripDropPanel.Manager.AnimationStepEnd += new EventHandler(this.OnStepEnd);
      this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        DripDropPanel.Manager.AnimationStepBegin -= new EventHandler(this.OnStepBegin);
        DripDropPanel.Manager.AnimationStepEnd -= new EventHandler(this.OnStepEnd);
        if (this.components != null)
          this.components.Dispose();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    public void BeginInit() => this._initializing = true;

    public void EndInit() => this._initializing = false;

    [DefaultValue(DripDropPanelLayout.Fill)]
    public DripDropPanelLayout DripDropPanelLayout
    {
      get => this._buttonLayout;
      set
      {
        if (value == this._buttonLayout)
          return;
        this._buttonLayout = value;
        if (this._initializing)
          return;
        this.DoLayout();
      }
    }

    [DefaultValue(true)]
    public bool AnimatePanels
    {
      get => this._AnimatePanels;
      set => this._AnimatePanels = value;
    }

    [DefaultValue(true)]
    public bool DisallowMultipleExpansion
    {
      get => this._disallowMultiple;
      set
      {
        if (value == this._disallowMultiple)
          return;
        this._disallowMultiple = value;
        if (this._initializing || !value)
          return;
        if (this.DesignMode || !this._AnimatePanels)
          this.CollapseOthers(this._lastExpanded);
        else
          this.OnExpanded(this._lastExpanded);
      }
    }

    [Browsable(false)]
    public ArrayList DripDropPanels
    {
      get
      {
        ArrayList dripDropPanels = new ArrayList((ICollection) this.Controls);
        dripDropPanels.Sort((IComparer) DripDropContainer.tabOrderComparer);
        return dripDropPanels;
      }
    }

    protected internal void CollapseOthers(DripDropPanel panel)
    {
      foreach (DripDropPanel control in this.Controls)
        control.IsCollapsed = control != panel;
    }

    private void OnStepBegin(object sender, EventArgs e) => this.SuspendLayout();

    private void OnStepEnd(object sender, EventArgs e) => this.ResumeLayout(true);

    protected internal void AdjustPanelSizes()
    {
      if (this._buttonLayout != DripDropPanelLayout.Fill)
        return;
      ArrayList arrayList = new ArrayList();
      int height1 = this.Height;
      foreach (DripDropPanel dripDropPanel in this.DripDropPanels)
      {
        if (dripDropPanel.IsAnimating || dripDropPanel.State == DripDropState.Collapsed)
          height1 -= dripDropPanel.Height;
        else
          arrayList.Add((object) dripDropPanel);
      }
      if (arrayList.Count == 0)
        return;
      bool flag = false;
      for (int index = 0; index < arrayList.Count; ++index)
      {
        DripDropPanel dripDropPanel = (DripDropPanel) arrayList[index];
        int num;
        if (index == arrayList.Count - 1 && dripDropPanel.State != DripDropState.Collapsed)
        {
          height1 = this.Height;
          foreach (DripDropPanel control in this.Controls)
          {
            if (control != dripDropPanel)
              height1 -= control.Height;
          }
          num = height1;
          flag = true;
        }
        else
          num = height1 / arrayList.Count;
        dripDropPanel.BeginUpdate();
        dripDropPanel.Height = num;
        dripDropPanel.EndUpdate();
      }
      if (flag || this._lastExpanded == null)
        return;
      int height2 = this.Height;
      DripDropPanel lastExpanded = this._lastExpanded;
      foreach (DripDropPanel control in this.Controls)
      {
        if (control != lastExpanded)
          height2 -= control.Height;
      }
      lastExpanded.BeginUpdate();
      lastExpanded.Height = height2;
      lastExpanded.EndUpdate();
    }

    public double DesiredPanelHeight(DripDropPanel panel)
    {
      if (this.DripDropPanelLayout != DripDropPanelLayout.Fill)
        return (double) panel.ExpandedSize;
      int height = this.ClientSize.Height;
      int count = this.Controls.Count;
      foreach (DripDropPanel control in this.Controls)
      {
        if (control.State == DripDropState.Collapsed || this.DisallowMultipleExpansion && control.State == DripDropState.Collapsing)
        {
          --count;
          height -= control.HeaderSize;
        }
      }
      return count == 0 ? (double) height + (double) panel.HeaderSize : (double) height / (double) count;
    }

    protected bool IsOnlyExpanded(DripDropPanel panel)
    {
      foreach (DripDropPanel control in this.Controls)
      {
        if (control != panel && !control.IsCollapsed)
          return false;
      }
      return true;
    }

    protected internal void OnExpanded(DripDropPanel panel)
    {
      if (!this.DisallowMultipleExpansion)
        return;
      this._lastExpanded = panel;
      foreach (DripDropPanel dripDropPanel in this.DripDropPanels)
        dripDropPanel.IsCollapsed = dripDropPanel != panel;
    }

    protected void UpdateDripDropPanelLayout()
    {
      if (this.DesignMode)
        return;
      this.SuspendLayout();
      ArrayList dripDropPanels = this.DripDropPanels;
      try
      {
        switch (this._buttonLayout)
        {
          case DripDropPanelLayout.Top:
          case DripDropPanelLayout.Fill:
            IEnumerator enumerator1 = dripDropPanels.GetEnumerator();
            try
            {
              while (enumerator1.MoveNext())
              {
                DripDropPanel current = (DripDropPanel) enumerator1.Current;
                current.Dock = DockStyle.Top;
                current.BringToFront();
              }
              break;
            }
            finally
            {
              if (enumerator1 is IDisposable disposable)
                disposable.Dispose();
            }
          case DripDropPanelLayout.Bottom:
            IEnumerator enumerator2 = dripDropPanels.GetEnumerator();
            try
            {
              while (enumerator2.MoveNext())
              {
                DripDropPanel current = (DripDropPanel) enumerator2.Current;
                current.Dock = DockStyle.Bottom;
                current.SendToBack();
              }
              break;
            }
            finally
            {
              if (enumerator2 is IDisposable disposable)
                disposable.Dispose();
            }
        }
      }
      finally
      {
        this.ResumeLayout(true);
      }
    }

    public void DoLayout()
    {
      this.SuspendLayout();
      try
      {
        this.UpdateDripDropPanelLayout();
      }
      finally
      {
        this.ResumeLayout(true);
      }
    }

    protected override void OnCreateControl()
    {
      base.OnCreateControl();
      this._initializing = true;
      try
      {
        if (this.Controls.Count > 0)
        {
          if (this.DisallowMultipleExpansion)
          {
            this._lastExpanded = (DripDropPanel) this.DripDropPanels[0];
            if (this.DisallowMultipleExpansion)
              this.CollapseOthers(this._lastExpanded);
          }
        }
      }
      finally
      {
        this._initializing = false;
      }
      this.DoLayout();
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
      if (!this._initializing)
      {
        foreach (DripDropPanel dripDropPanel in this.DripDropPanels)
          dripDropPanel.OnAnimate((object) this, new AnimateEventArgs(true));
        if (this.DripDropPanelLayout == DripDropPanelLayout.Fill)
          this.AdjustPanelSizes();
      }
      base.OnLayout(e);
    }

    protected override void OnControlAdded(ControlEventArgs e)
    {
      if (!(e.Control is DripDropPanel control))
        throw new ArgumentException("Only DripDropPanel controls allowed in this container.", "Control");
      if (this.DisallowMultipleExpansion)
      {
        if (this.Controls.Count == 1)
        {
          this._lastExpanded = control;
          control.ExpandImmediately();
        }
        else if (control != this._lastExpanded)
          control.CollapseImmediately();
      }
      this.DoLayout();
      base.OnControlAdded(e);
    }

    protected override void OnControlRemoved(ControlEventArgs e)
    {
      base.OnControlRemoved(e);
      if (e.Control as DripDropPanel == this._lastExpanded)
        this._lastExpanded = (DripDropPanel) null;
      this.DoLayout();
    }

    protected internal class DripDropPanelControlDesigner : ParentControlDesigner
    {
      public override bool CanParent(Control control) => control is DripDropPanel;

      public override bool CanParent(ControlDesigner controlDesigner) => controlDesigner.Control is DripDropPanel;
    }

    protected class DripDropPanelComparer : IComparer
    {
      public int Compare(object x, object y) => ((Control) x).TabIndex - ((Control) y).TabIndex;
    }
  }
}
