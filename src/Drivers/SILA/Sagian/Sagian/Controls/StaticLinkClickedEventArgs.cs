
// Type: Sagian.Controls.StaticLinkClickedEventArgs




using Sagian.TestingFramework;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class StaticLinkClickedEventArgs
  {
    private LinkNavigatorHelper.LinkEntry _Link;

    internal StaticLinkClickedEventArgs(LinkNavigatorHelper.LinkEntry link) => this._Link = link;

    public string Text => this._Link.Text;

    public Font Font => this._Link.Font;

    public Color Color => this._Link.Color;

    public int StartIndex => this._Link.StartIndex;

    internal LinkNavigatorHelper.LinkEntry LinkEntry => this._Link;
  }
}
