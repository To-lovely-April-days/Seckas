
// Type: Sagian.Controls.UpdateEventArgs




using Sagian.TestingFramework;
using System;
using System.Drawing;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class UpdateEventArgs : EventArgs
  {
    private bool _Enabled;
    private WizardLinkImage _LinkImage;
    private string _Text;
    private WizardPage _TargetPage;
    private ContentAlignment _ImageAlign;
    private int _BackCount;
    private bool _GoBack;
    private bool _Visible;

    public UpdateEventArgs(
      bool enabled,
      WizardPage targetPage,
      bool goBack,
      WizardLinkImage linkImage,
      ContentAlignment imageAlign,
      string text,
      bool visible)
    {
      this._Enabled = enabled;
      this._TargetPage = targetPage;
      this._GoBack = goBack;
      this._LinkImage = linkImage;
      this._ImageAlign = imageAlign;
      this._Text = text;
      this._BackCount = goBack ? 1 : 0;
      this._Visible = visible;
    }

    public void ApplyToButton(ToolButton btn)
    {
      if (this._Text != btn.Text)
        btn.Text = this._Text;
      if (this._Visible != btn.Visible)
        btn.Visible = this._Visible;
      if (this._Enabled != btn.Enabled)
        btn.Enabled = this._Enabled;
      object obj = this._GoBack ? (object) this._BackCount : (object) this._TargetPage;
      if (obj != btn.Tag)
        btn.Tag = obj;
      int linkImage = (int) this._LinkImage;
      if (linkImage != btn.ImageIndex)
        btn.ImageIndex = linkImage;
      if (this._ImageAlign == btn.ImageAlign)
        return;
      btn.ImageAlign = this._ImageAlign;
    }

    public bool Enabled
    {
      get => this._Enabled;
      set => this._Enabled = value;
    }

    public WizardLinkImage LinkImage
    {
      get => this._LinkImage;
      set => this._LinkImage = value;
    }

    public ContentAlignment ImageAlign
    {
      get => this._ImageAlign;
      set => this._ImageAlign = value;
    }

    public string Text
    {
      get => this._Text;
      set => this._Text = value;
    }

    public WizardPage TargetPage
    {
      get => this._TargetPage;
      set => this._TargetPage = value;
    }

    public bool GoBack
    {
      get => this._GoBack;
      set => this._GoBack = value;
    }

    public int BackCount
    {
      get => this._BackCount;
      set => this._BackCount = value;
    }

    public bool Visible
    {
      get => this._Visible;
      set => this._Visible = value;
    }
  }
}
