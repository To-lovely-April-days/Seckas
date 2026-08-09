
// Type: Sagian.Controls.FrameworkBugFixer




using Microsoft.Win32;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [Owner("Jason Parkhurst")]
  public class FrameworkBugFixer : Component, ISupportInitialize
  {
    private Container components = (Container) null;
    private Control _RootControl;
    private static bool UpDownHasHandler = typeof (UpDownBase).GetMethod("UserPreferenceChanged", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) != null;
    private static FieldInfo RichText_CallbackField = typeof (RichTextBox).GetField("oleCallback", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    public FrameworkBugFixer(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
    }

    public FrameworkBugFixer() => this.InitializeComponent();

    private void InitializeComponent() => this.components = new Container();

    [Browsable(false)]
    public Control RootControl
    {
      get => this._RootControl;
      set
      {
        if (this._RootControl == value)
          return;
        if (this._RootControl != null)
          this.UnhookEvents();
        this._RootControl = value;
        if (this._RootControl == null)
          return;
        this.HookEvents();
      }
    }

    private void HookEvents()
    {
    }

    private void UnhookEvents()
    {
    }

    public override ISite Site
    {
      set
      {
        base.Site = value;
        if (!this.DesignMode)
          return;
        IDesignerHost service = (IDesignerHost) this.GetService(typeof (IDesignerHost));
        if (service == null)
          return;
        this._RootControl = service.RootComponent as Control;
      }
    }

    void ISupportInitialize.BeginInit()
    {
    }

    void ISupportInitialize.EndInit()
    {
      if (!this.DesignMode && this.Container.Components != null)
      {
        foreach (Component component in (ReadOnlyCollectionBase) this.Container.Components)
          FrameworkBugFixer.FixComponentInEndInit(component);
      }
      this.RootControl.HandleDestroyed += new EventHandler(this.RootControl_HandleDestroyed);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
        ControlUtils.VisitAllChildren(this.RootControl, new VisitControlHandler(FrameworkBugFixer.CleanupControl));
      base.Dispose(disposing);
    }

    public static void FixComponentInEndInit(Component component)
    {
    }

    public static void CleanupControl(Control control)
    {
      if (!(control is RichTextBox))
        return;
      FrameworkBugFixer.PrepareCleanupRichTextBox(control as RichTextBox);
    }

    private static void CleanupDuringHandleDestroyed(Control control)
    {
      switch (control)
      {
        case UpDownBase _:
          FrameworkBugFixer.CleanupUpDown(control as UpDownBase);
          break;
        case RichTextBox _:
          FrameworkBugFixer.CleanupRichTextBox(control as RichTextBox);
          break;
      }
    }

    [Obsolete("The image list doesn't need to be fixed in version 1.1 of the framework.")]
    public static void FixImageList(ImageList imageList)
    {
    }

    public static void CleanupUpDown(UpDownBase ctrl)
    {
      if (!FrameworkBugFixer.UpDownHasHandler)
        return;
      SystemEvents.UserPreferenceChanged -= (UserPreferenceChangedEventHandler) Delegate.CreateDelegate(typeof (UserPreferenceChangedEventHandler), (object) ctrl, "UserPreferenceChanged");
    }

    private static void PrepareCleanupRichTextBox(RichTextBox box) => box.HandleDestroyed += new EventHandler(FrameworkBugFixer.DoRichEditCleanup);

    private static void DoRichEditCleanup(object sender, EventArgs e) => FrameworkBugFixer.CleanupRichTextBox(sender as RichTextBox);

    public static void CleanupRichTextBox(RichTextBox box)
    {
      try
      {
        if (FrameworkBugFixer.RichText_CallbackField == null)
          return;
        object o = FrameworkBugFixer.RichText_CallbackField.GetValue((object) box);
        if (o != null)
        {
          IntPtr iunknownForObject = Marshal.GetIUnknownForObject(o);
          int num = 10;
          while (Marshal.Release(iunknownForObject) > 0 && --num > 0)
            ;
        }
        FrameworkBugFixer.RichText_CallbackField.SetValue((object) box, (object) null);
      }
      catch
      {
      }
    }

    private void RootControl_HandleDestroyed(object sender, EventArgs e) => ControlUtils.VisitAllChildren(this.RootControl, new VisitControlHandler(FrameworkBugFixer.CleanupDuringHandleDestroyed));
  }
}
