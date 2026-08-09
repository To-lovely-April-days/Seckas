
// Type: Sagian.Controls.Grid.CellFormat




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;

namespace Sagian.Controls.Grid
{
  [TypeConverter(typeof (ExpandableObjectConverter))]
  [Serializable]
  public class CellFormat : IDisposable
  {
    private CellTextFormatter _TextFormatter;
    private CellBackground _Background;
    private DisposableObjectOverride _Font;
    private CellVerticalAlignment _VerticalAlignment;
    private CellHorizontalAlignment _HorizontalAlignment;
    private Color _TextColor;
    private StringTrimming _Trimming;
    private CellBorder _Border;
    private bool _Enabled;
    private bool _Clickable;
    private bool _ReadOnly;
    private bool _AllowEnter;
    private CellAppearance _Appearance;
    private bool _WrapText;
    private Size _TextMargin;
    private CellImage _ImageInfo;
    private bool _ShouldCacheStringFormat = false;
    private StringFormat _StringFormat;

    public CellFormat() => this.SetPropertiesToDefaultValues();

    public event CellFormatChangedEventHandler Changed;

    public event CellFormatChangingEventHandler Changing;

    protected virtual void OnChanged(CellFormatChangedEventArgs e)
    {
      if (this.Changed == null)
        return;
      this.Changed((object) this, e);
    }

    protected virtual void OnChanging(CellFormatChangingEventArgs e)
    {
      if (this.Changing == null)
        return;
      this.Changing((object) this, e);
    }

    protected void OnChanged(string property, object newValue) => this.OnChanged(new CellFormatChangedEventArgs(this, property, newValue));

    protected bool CanChange(string property, object newValue)
    {
      CellFormatChangingEventArgs e = new CellFormatChangingEventArgs(this, property, newValue);
      this.OnChanging(e);
      return !e.Cancel;
    }

    public virtual CellFormat Copy() => new CellFormat()
    {
      Background = new CellBackground(this.Background),
      Font = this.Font,
      HorizontalAlignment = this.HorizontalAlignment,
      VerticalAlignment = this.VerticalAlignment,
      TextColor = this.TextColor,
      Trimming = this.Trimming,
      Border = this.Border.Copy(),
      Enabled = this.Enabled,
      Clickable = this.Clickable,
      ReadOnly = this.ReadOnly,
      Appearance = this.Appearance,
      WrapText = this.WrapText,
      TextMargin = this.TextMargin,
      TextFormatter = this.TextFormatter.Copy(),
      ImageInfo = this.ImageInfo.Copy()
    };

    protected void SetPropertiesToDefaultValues() => this.SetPropertiesToDefaultValues(CellFormatDefaults.Active);

    protected void SetPropertiesToDefaultValues(CellFormatDefaults defaults)
    {
      CellFormatDefaults.Push(defaults);
      try
      {
        this._Background = new CellBackground(defaults.Background);
        this._Font = new DisposableObjectOverride((IDisposable) defaults.Font, false);
        this._HorizontalAlignment = defaults.HorizontalAlignment;
        this._VerticalAlignment = defaults.VerticalAlignment;
        this._TextColor = defaults.TextColor;
        this._Trimming = defaults.Trimming;
        this._Border = new CellBorder();
        this._Enabled = defaults.Enabled;
        this._Clickable = defaults.Clickable;
        this._ReadOnly = defaults.ReadOnly;
        this._Appearance = defaults.Appearance;
        this._WrapText = defaults.WrapText;
        this._TextMargin = defaults.TextMargin;
        this._TextFormatter = CellTextFormatter.Default;
        this._ImageInfo = new CellImage();
        this.HookBorderEvents(this.Border);
        this.HookTextFormatterEvents(this.TextFormatter);
        this.HookBackgroundEvents(this.Background);
        this.HookImageInfoEvents(this.ImageInfo);
      }
      finally
      {
        CellFormatDefaults.Pop();
      }
    }

    private void HookBorderEvents(CellBorder border)
    {
      if (border == null)
        return;
      border.Changed += new EventHandler(this.OnBorderChanged);
    }

    private void UnhookBorderEvents(CellBorder border)
    {
      if (border == null)
        return;
      border.Changed -= new EventHandler(this.OnBorderChanged);
    }

    private void OnBorderChanged(object sender, EventArgs e) => this.OnChanged("Border", (object) this.Border);

    private void HookTextFormatterEvents(CellTextFormatter formatter)
    {
      if (formatter == null)
        return;
      formatter.Changed += new EventHandler(this.OnTextFormatterChanged);
    }

    private void UnhookTextFormatterEvents(CellTextFormatter formatter)
    {
      if (formatter == null)
        return;
      formatter.Changed -= new EventHandler(this.OnTextFormatterChanged);
    }

    private void OnTextFormatterChanged(object sender, EventArgs e) => this.OnChanged("TextFormatter", (object) this.TextFormatter);

    private void HookBackgroundEvents(CellBackground background)
    {
      if (background == null)
        return;
      background.Changed += new EventHandler(this.OnBackgroundChanged);
    }

    private void UnhookBackgroundEvents(CellBackground background)
    {
      if (background == null)
        return;
      background.Changed -= new EventHandler(this.OnBackgroundChanged);
    }

    private void OnBackgroundChanged(object sender, EventArgs e) => this.OnChanged("Background", (object) this.Background);

    private void HookImageInfoEvents(CellImage image)
    {
      if (image == null)
        return;
      image.Changed += new EventHandler(this.OnImageInfoChanged);
    }

    private void UnhookImageInfoEvents(CellImage image)
    {
      if (image == null)
        return;
      image.Changed -= new EventHandler(this.OnImageInfoChanged);
    }

    private void OnImageInfoChanged(object sender, EventArgs e) => this.OnChanged("ImageInfo", (object) this.ImageInfo);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellTextFormatter TextFormatter
    {
      get => this._TextFormatter;
      set
      {
        if (this._TextFormatter == value || !this.CanChange(nameof (TextFormatter), (object) value))
          return;
        this.UnhookTextFormatterEvents(this._TextFormatter);
        this._TextFormatter = value;
        this.HookTextFormatterEvents(this._TextFormatter);
        this.OnChanged(nameof (TextFormatter), (object) value);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellBackground Background
    {
      get => this._Background;
      set
      {
        if (this._Background == value || !this.CanChange(nameof (Background), (object) value))
          return;
        this.UnhookBackgroundEvents(this._Background);
        this._Background = value;
        this.HookBackgroundEvents(this._Background);
        this.OnChanged(nameof (Background), (object) value);
      }
    }

    public Font Font
    {
      get => (Font) this._Font.Object;
      set
      {
        if (this._Font.Object == value || !this.CanChange(nameof (Font), (object) value))
          return;
        this._Font.Object = (IDisposable) value;
        this.OnChanged(nameof (Font), (object) value);
      }
    }

    public bool ShouldDisposeFont
    {
      get => this._Font.ShouldDispose;
      set => this._Font.ShouldDispose = value;
    }

    public CellVerticalAlignment VerticalAlignment
    {
      get => this._VerticalAlignment;
      set
      {
        if (this._VerticalAlignment == value || !this.CanChange(nameof (VerticalAlignment), (object) value))
          return;
        this._VerticalAlignment = value;
        this.StringFormat = (StringFormat) null;
        this.OnChanged(nameof (VerticalAlignment), (object) value);
      }
    }

    public CellHorizontalAlignment HorizontalAlignment
    {
      get => this._HorizontalAlignment;
      set
      {
        if (this._HorizontalAlignment == value || !this.CanChange(nameof (HorizontalAlignment), (object) value))
          return;
        this._HorizontalAlignment = value;
        this.StringFormat = (StringFormat) null;
        this.OnChanged(nameof (HorizontalAlignment), (object) value);
      }
    }

    public Color TextColor
    {
      get => this._TextColor;
      set
      {
        if (!(this._TextColor != value) || !this.CanChange(nameof (TextColor), (object) value))
          return;
        this._TextColor = value;
        this.OnChanged(nameof (TextColor), (object) value);
      }
    }

    public StringTrimming Trimming
    {
      get => this._Trimming;
      set
      {
        if (this._Trimming == value || !this.CanChange(nameof (Trimming), (object) value))
          return;
        this._Trimming = value;
        this.StringFormat = (StringFormat) null;
        this.OnChanged(nameof (Trimming), (object) value);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellBorder Border
    {
      get => this._Border;
      set
      {
        if (this._Border == value || !this.CanChange(nameof (Border), (object) value))
          return;
        this.UnhookBorderEvents(this._Border);
        this._Border = value;
        this.HookBorderEvents(this._Border);
        this.OnChanged(nameof (Border), (object) value);
      }
    }

    public bool Enabled
    {
      get => this._Enabled;
      set
      {
        if (this._Enabled == value || !this.CanChange(nameof (Enabled), (object) value))
          return;
        this._Enabled = value;
        this.OnChanged(nameof (Enabled), (object) value);
      }
    }

    public bool Clickable
    {
      get => this._Clickable;
      set
      {
        if (this._Clickable == value || !this.CanChange(nameof (Clickable), (object) value))
          return;
        this._Clickable = value;
        this.OnChanged(nameof (Clickable), (object) value);
      }
    }

    public bool ReadOnly
    {
      get => this._ReadOnly;
      set
      {
        if (this._ReadOnly == value || !this.CanChange(nameof (ReadOnly), (object) value))
          return;
        this._ReadOnly = value;
        this.OnChanged(nameof (ReadOnly), (object) value);
      }
    }

    public bool AllowEnter
    {
      get => this._AllowEnter;
      set
      {
        if (this._AllowEnter == value || !this.CanChange(nameof (AllowEnter), (object) value))
          return;
        this._AllowEnter = value;
        this.OnChanged(nameof (AllowEnter), (object) value);
      }
    }

    public CellAppearance Appearance
    {
      get => this._Appearance;
      set
      {
        if (this._Appearance == value || !this.CanChange(nameof (Appearance), (object) value))
          return;
        this._Appearance = value;
        this.OnChanged(nameof (Appearance), (object) value);
      }
    }

    public bool WrapText
    {
      get => this._WrapText;
      set
      {
        if (this._WrapText == value || !this.CanChange(nameof (WrapText), (object) value))
          return;
        this._WrapText = value;
        this.StringFormat = (StringFormat) null;
        this.OnChanged(nameof (WrapText), (object) value);
      }
    }

    public Size TextMargin
    {
      get => this._TextMargin;
      set
      {
        if (!(this._TextMargin != value) || !this.CanChange(nameof (TextMargin), (object) value))
          return;
        this._TextMargin = value;
        this.StringFormat = (StringFormat) null;
        this.OnChanged(nameof (TextMargin), (object) value);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public CellImage ImageInfo
    {
      get => this._ImageInfo;
      set
      {
        if (this._ImageInfo == value || !this.CanChange(nameof (ImageInfo), (object) value))
          return;
        this.UnhookImageInfoEvents(this._ImageInfo);
        this._ImageInfo = value;
        this.HookImageInfoEvents(this._ImageInfo);
        this.OnChanged(nameof (ImageInfo), (object) value);
      }
    }

    public static StringAlignment CellHorizontalAlignmentToStringAlignment(
      CellHorizontalAlignment align)
    {
      switch (align)
      {
        case CellHorizontalAlignment.Left:
          return StringAlignment.Near;
        case CellHorizontalAlignment.Center:
          return StringAlignment.Center;
        case CellHorizontalAlignment.Right:
          return StringAlignment.Far;
        default:
          throw new ArgumentException("CellHorizontalAlignment.{0} does not map to a StringAlignment value", align.ToString());
      }
    }

    public static StringAlignment CellVerticalAlignmentToStringAlignment(
      CellVerticalAlignment align)
    {
      switch (align)
      {
        case CellVerticalAlignment.Top:
          return StringAlignment.Near;
        case CellVerticalAlignment.Center:
          return StringAlignment.Center;
        case CellVerticalAlignment.Bottom:
          return StringAlignment.Far;
        default:
          throw new ArgumentException("CellVerticalAlignment.{0} does not map to a StringAlignment value", align.ToString());
      }
    }

    public StringFormat BuildStringFormat()
    {
      StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
      stringFormat.Alignment = CellFormat.CellHorizontalAlignmentToStringAlignment(this.HorizontalAlignment);
      stringFormat.LineAlignment = CellFormat.CellVerticalAlignmentToStringAlignment(this.VerticalAlignment);
      if (!this.WrapText)
        stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
      stringFormat.Trimming = this.Trimming;
      return stringFormat;
    }

    public bool ShouldCacheStringFormat
    {
      get => this._ShouldCacheStringFormat;
      set => this._ShouldCacheStringFormat = value;
    }

    public StringFormat StringFormat
    {
      get
      {
        if (this._StringFormat == null)
          this._StringFormat = this.BuildStringFormat();
        return this._StringFormat;
      }
      set
      {
        if (this._StringFormat != null)
          this._StringFormat.Dispose();
        this._StringFormat = value;
      }
    }

    public void Dispose() => this._Font.Dispose();

    private class Testing : TestSet
    {
      private object NewProperyValue;
      private string PropertyName;
      private bool AllowPropertyChange;

      public void TestDefaults()
      {
        CellFormat cellFormat = new CellFormat();
        TestSet.Assert(cellFormat.AllowEnter == CellFormatDefaults.Active.AllowEnter);
        TestSet.Assert(cellFormat.Appearance == CellFormatDefaults.Active.Appearance);
        TestSet.Assert(cellFormat.Clickable == CellFormatDefaults.Active.Clickable);
        TestSet.Assert(cellFormat.Enabled == CellFormatDefaults.Active.Enabled);
        TestSet.Assert(cellFormat.Font == CellFormatDefaults.Active.Font);
        TestSet.Assert(cellFormat.HorizontalAlignment == CellFormatDefaults.Active.HorizontalAlignment);
        TestSet.Assert(cellFormat.ReadOnly == CellFormatDefaults.Active.ReadOnly);
        TestSet.Assert(cellFormat.TextColor == CellFormatDefaults.Active.TextColor);
        TestSet.Assert(cellFormat.Trimming == CellFormatDefaults.Active.Trimming);
        TestSet.Assert(cellFormat.VerticalAlignment == CellFormatDefaults.Active.VerticalAlignment);
        TestSet.Assert(cellFormat.WrapText == CellFormatDefaults.Active.WrapText);
        TestSet.Assert(cellFormat.TextMargin == CellFormatDefaults.Active.TextMargin);
      }

      public void TestPropertyReadWriteInvariance()
      {
        CellFormat format = new CellFormat();
        format.Changing += new CellFormatChangingEventHandler(this.format_Changing);
        format.Changed += new CellFormatChangedEventHandler(this.format_Changed);
        this.TestPropertyReadWriteInvariance(format, "AllowEnter", (object) !CellFormatDefaults.Active.AllowEnter);
        this.TestPropertyReadWriteInvariance(format, "Appearance", (object) CellAppearance.Sunken);
        this.TestPropertyReadWriteInvariance(format, "Background", (object) new CellBackground(Color.LemonChiffon));
        this.TestPropertyReadWriteInvariance(format, "Clickable", (object) !CellFormatDefaults.Active.Clickable);
        this.TestPropertyReadWriteInvariance(format, "Enabled", (object) !CellFormatDefaults.Active.Enabled);
        this.TestPropertyReadWriteInvariance(format, "Font", (object) new Font("Courier New", 12f));
        this.TestPropertyReadWriteInvariance(format, "HorizontalAlignment", (object) CellHorizontalAlignment.Right);
        this.TestPropertyReadWriteInvariance(format, "ReadOnly", (object) !CellFormatDefaults.Active.ReadOnly);
        this.TestPropertyReadWriteInvariance(format, "TextColor", (object) Color.Plum);
        this.TestPropertyReadWriteInvariance(format, "Trimming", (object) StringTrimming.EllipsisPath);
        this.TestPropertyReadWriteInvariance(format, "VerticalAlignment", (object) CellVerticalAlignment.Bottom);
        this.TestPropertyReadWriteInvariance(format, "WrapText", (object) !CellFormatDefaults.Active.WrapText);
        this.TestPropertyReadWriteInvariance(format, "TextMargin", (object) new Size(6, 7));
        this.TestPropertyReadWriteInvariance(format, "TextFormatter", (object) new CellTextFormatter());
      }

      private void TestPropertyReadWriteInvariance(
        CellFormat format,
        string property,
        object newValue)
      {
        this.PropertyName = property;
        this.NewProperyValue = newValue;
        PropertyInfo property1 = format.GetType().GetProperty(property);
        this.AllowPropertyChange = false;
        property1.SetValue((object) format, newValue, (object[]) null);
        TestSet.Assert(!property1.GetValue((object) format, (object[]) null).Equals(newValue));
        this.AllowPropertyChange = true;
        property1.SetValue((object) format, newValue, (object[]) null);
        TestSet.Assert(property1.GetValue((object) format, (object[]) null).Equals(newValue));
      }

      private void format_Changing(object sender, CellFormatChangingEventArgs args)
      {
        TestSet.Assert(args.Property == this.PropertyName);
        TestSet.Assert(args.NewValue.Equals(this.NewProperyValue));
        args.Cancel = !this.AllowPropertyChange;
      }

      private void format_Changed(object sender, CellFormatChangedEventArgs args)
      {
        TestSet.Assert(args.Property == this.PropertyName);
        TestSet.Assert(args.NewValue.Equals(this.NewProperyValue));
      }
    }
  }
}
