
// Type: Sagian.Controls.HtmlHelpEventArgs




using Sagian.TestingFramework;
using System.ComponentModel;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class HtmlHelpEventArgs : CancelEventArgs
  {
    private Control _HelpControl;
    private int _HelpTopic;
    private HelpNavigator _Command;
    private object _HelpParam;
    private bool _LookupTopic;

    public Control HelpControl
    {
      get => this._HelpControl;
      set => this._HelpControl = value;
    }

    public int HelpTopic
    {
      get => this._HelpTopic;
      set
      {
        if (value == this._HelpTopic)
          return;
        this._HelpTopic = value;
        if (this._HelpTopic >= 0)
          return;
        this._Command = HelpNavigator.TableOfContents;
      }
    }

    public HelpNavigator Command
    {
      get => this._Command;
      set => this._Command = value;
    }

    public object HelpParam
    {
      get => this._HelpParam;
      set => this._HelpParam = value;
    }

    public bool LookupTopic
    {
      get => this._LookupTopic;
      set => this._LookupTopic = value;
    }

    public HtmlHelpEventArgs(
      Control helpControl,
      int helpTopic,
      HelpNavigator command,
      object helpParam)
    {
      this._HelpControl = helpControl;
      this.HelpTopic = helpTopic;
      this._Command = command;
      this._HelpParam = helpParam;
      this._LookupTopic = true;
    }
  }
}
