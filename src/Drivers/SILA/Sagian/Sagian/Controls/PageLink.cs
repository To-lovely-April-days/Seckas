
// Type: Sagian.Controls.PageLink




using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [TypeConverter(typeof (PageLink.PageLinkConverter))]
  [Sagian.TestingFramework.Owner("Nate Terpstra")]
  public class PageLink
  {
    private PageLinkCollection _owner;
    private WizardPage _targetPage;
    private bool _enabled;
    private string _caption;
    private bool _visible;
    private Color _color;
    private bool _traversed;
    private Color _traversedColor = Color.Empty;
    private bool _isSection;
    private int _traversedImageIndex = -1;
    private int _imageIndex = -1;
    private object _Tag;

    public PageLink()
    {
      this._enabled = true;
      this._visible = true;
      this._traversed = false;
      this._color = Color.Empty;
    }

    public PageLink(WizardPage targetPage)
      : this()
    {
      this._targetPage = targetPage;
    }

    public PageLink(WizardPage targetPage, bool enabled, string caption, bool visible)
    {
      this._targetPage = targetPage;
      this._enabled = enabled;
      this._caption = caption;
      this._visible = visible;
    }

    public PageLink(
      WizardPage targetPage,
      bool enabled,
      string caption,
      bool visible,
      Color color)
    {
      this._targetPage = targetPage;
      this._enabled = enabled;
      this._caption = caption;
      this._visible = visible;
      this._color = color;
    }

    public PageLink(
      WizardPage targetPage,
      bool enabled,
      string caption,
      bool visible,
      Color foreColor,
      Color traversedColor,
      bool isSectionHeader)
      : this(targetPage, enabled, caption, visible, foreColor)
    {
      this._traversedColor = traversedColor;
      this._isSection = isSectionHeader;
    }

    public PageLink Clone() => (PageLink) this.MemberwiseClone();

    protected internal PageLinkCollection Owner
    {
      get => this._owner;
      set
      {
        if (value == this._owner)
          return;
        this.Changed();
        this._owner = value;
        this.Changed();
      }
    }

    protected internal int Index => this.Owner != null ? this.Owner.IndexOf(this) : -1;

    [DefaultValue(null)]
    public WizardPage TargetPage
    {
      get => this._targetPage;
      set
      {
        if (value == this._targetPage)
          return;
        this._targetPage = value;
        this.Changed();
      }
    }

    [DefaultValue(true)]
    public bool Enabled
    {
      get => this._enabled;
      set
      {
        if (value == this._enabled)
          return;
        this._enabled = value;
        this.Changed();
      }
    }

    [DefaultValue(null)]
    public string Caption
    {
      get => this._caption;
      set
      {
        if (!(value != this._caption))
          return;
        this._caption = value;
        this.Changed();
      }
    }

    [DefaultValue(true)]
    public bool Visible
    {
      get => this._visible;
      set
      {
        if (value == this._visible)
          return;
        this._visible = value;
        this.Changed();
      }
    }

    [Category("Colors")]
    public Color ForeColor
    {
      get => this._color;
      set
      {
        if (!(value != this._color))
          return;
        this._color = value;
        this.Changed();
      }
    }

    public bool ShouldSerializeForeColor() => this._color != Color.Empty;

    [Description("The color to display the link when it has been traversed.")]
    [Category("Colors")]
    public Color TraversedColor
    {
      get => this._traversedColor;
      set
      {
        if (!(value != this._traversedColor))
          return;
        this._traversedColor = value;
        this.Changed();
      }
    }

    public bool ShouldSerializeTraversedColor() => this._traversedColor != Color.Empty;

    [DefaultValue(false)]
    [Description("If true, link acts as the beginning of a link group.")]
    [Category("Link")]
    public bool IsSectionHeader
    {
      get => this._isSection;
      set
      {
        if (value == this._isSection)
          return;
        this._isSection = value;
        this.Changed();
      }
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool HasTraversed
    {
      get => this._traversed;
      set
      {
        if (value == this._traversed)
          return;
        this._traversed = value;
        this.Changed();
      }
    }

    public bool ShouldSerializeHasTraversed() => false;

    [DefaultValue(-1)]
    [Description("The image to display with the link.")]
    [Category("Appearance")]
    public int ImageIndex
    {
      get => this._imageIndex;
      set
      {
        if (value == this._imageIndex)
          return;
        this._imageIndex = value;
        this.Changed();
      }
    }

    [Category("Appearance")]
    [Description("The image to display with the link after traversal.")]
    [DefaultValue(-1)]
    public int TraversedImageIndex
    {
      get => this._traversedImageIndex;
      set
      {
        if (value == this._traversedImageIndex)
          return;
        this._traversedImageIndex = value;
        this.Changed();
      }
    }

    [TypeConverter(typeof (StringConverter))]
    [DefaultValue(null)]
    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    protected void Changed()
    {
      if (this.Owner == null)
        return;
      this.Owner.OnChanged(this);
    }

    public bool Traverse()
    {
      if (this.Owner == null)
        return false;
      this.Owner.OnTraverse(this);
      return true;
    }

    internal class PageLinkConverter : TypeConverter
    {
      public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => destinationType == typeof (InstanceDescriptor) || base.CanConvertTo(context, destinationType);

      public override object ConvertTo(
        ITypeDescriptorContext context,
        CultureInfo culture,
        object value,
        Type destinationType)
      {
        if (destinationType == typeof (InstanceDescriptor))
        {
          ConstructorInfo constructor = typeof (PageLink).GetConstructor(new Type[0]);
          try
          {
            return (object) new InstanceDescriptor((MemberInfo) constructor, (ICollection) new object[0], false);
          }
          catch (Exception ex)
          {
            int num = (int) MessageBox.Show(ex.ToString());
          }
        }
        return base.ConvertTo(context, culture, value, destinationType);
      }
    }
  }
}
