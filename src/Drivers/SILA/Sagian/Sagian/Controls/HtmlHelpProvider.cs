
// Type: Sagian.Controls.HtmlHelpProvider




using Sagian.TestingFramework;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [ProvideProperty("HelpTopic", typeof (Control))]
  [Owner("Nate Terpstra")]
  public class HtmlHelpProvider : Component, IExtenderProvider
  {
    private string _HelpNamespace;
    private Hashtable _Topics = new Hashtable();

    public HtmlHelpProvider()
      : this((IContainer) null)
    {
    }

    public HtmlHelpProvider(IContainer container)
    {
      container?.Add((IComponent) this);
      this._Topics = new Hashtable();
    }

    protected override void Dispose(bool disposing)
    {
      if (!disposing)
        return;
      this.Clear();
    }

    public void Clear()
    {
      foreach (Control key in (IEnumerable) this._Topics.Keys)
        this.UnhookControl(key);
    }

    private void PerformHelpRequested(object sender, HelpEventArgs e) => e.Handled = this.PerformShowHelp((Control) sender);

    public bool PerformShowHelp(Control helpControl)
    {
      HtmlHelpEventArgs e = new HtmlHelpEventArgs(helpControl, this.GetHelpTopic(helpControl), HelpNavigator.Topic, (object) null);
      this.OnShowHelp(e);
      if (e.Cancel)
        return false;
      if (e.LookupTopic && e.HelpControl != helpControl)
        e.HelpTopic = this.GetHelpTopic(e.HelpControl);
      if (e.Command == HelpNavigator.TableOfContents)
        Help.ShowHelp(e.HelpControl, this.HelpNamespace, HelpNavigator.TableOfContents);
      else if (e.Command == HelpNavigator.Topic)
        NativeMethods.HtmlHelp(e.HelpControl != null ? e.HelpControl.TopLevelControl.Handle : NativeMethods.GetDesktopWindow(), this.HelpNamespace, 15, e.HelpTopic);
      else
        Help.ShowHelp(e.HelpControl, this.HelpNamespace, e.Command, e.HelpParam);
      return true;
    }

    protected virtual void OnShowHelp(HtmlHelpEventArgs e)
    {
      if (this.ShowHelp == null)
        return;
      this.ShowHelp((object) this, e);
    }

    public bool CanExtend(object value) => value is Control;

    private void HookControl(Control c)
    {
      if (this.DesignMode)
        return;
      c.HelpRequested += new HelpEventHandler(this.PerformHelpRequested);
    }

    private void UnhookControl(Control c) => c.HelpRequested -= new HelpEventHandler(this.PerformHelpRequested);

    public void SetHelpTopic(Control control, int helpTopicIndex)
    {
      if (helpTopicIndex >= 0)
      {
        this.HookControl(control);
        this._Topics[(object) control] = (object) helpTopicIndex;
      }
      else
      {
        if (!this._Topics.Contains((object) control))
          return;
        this._Topics.Remove((object) control);
        this.UnhookControl(control);
      }
    }

    [DefaultValue(-1)]
    public int GetHelpTopic(Control control) => control != null && this._Topics.Contains((object) control) ? (int) this._Topics[(object) control] : -1;

    public event HtmlHelpEventHandler ShowHelp;

    public string HelpNamespace
    {
      get => this._HelpNamespace;
      set => this._HelpNamespace = value;
    }
  }
}
