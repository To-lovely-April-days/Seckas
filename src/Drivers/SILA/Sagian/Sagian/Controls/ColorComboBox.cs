
// Type: Sagian.Controls.ColorComboBox




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ColorComboBox : ComboBox
  {
    private int CustomIndex;
    private static ColorDialog ColorSelectDialog;
    private int _UpdateCount = 0;
    private bool IsPopulated = false;
    private static bool inDialog = false;

    static ColorComboBox()
    {
      ColorComboBox.ColorSelectDialog = new ColorDialog();
      ColorComboBox.ColorSelectDialog.FullOpen = true;
    }

    public ColorComboBox()
    {
      this.DropDownStyle = ComboBoxStyle.DropDownList;
      this.DrawMode = DrawMode.OwnerDrawFixed;
      if (this.DesignMode || this.IsPopulated)
        return;
      this.Populate();
    }

    public void BeginUpdateContents() => ++this._UpdateCount;

    public void EndUpateContents() => --this._UpdateCount;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsUpdating => this._UpdateCount > 0;

    protected bool ShouldSerializeItems() => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new ComboBoxStyle DropDownStyle
    {
      get => base.DropDownStyle;
      set => base.DropDownStyle = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public new DrawMode DrawMode
    {
      get => base.DrawMode;
      set => base.DrawMode = value;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string Text
    {
      get => base.Text;
      set => base.Text = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public new ComboBox.ObjectCollection Items => base.Items;

    public Color SelectedColor
    {
      get => this.SelectedItem == null ? Color.Empty : (Color) this.SelectedItem;
      set
      {
        this.BeginUpdateContents();
        try
        {
          if (this.SelectedItem != null && !((Color) this.SelectedItem != value))
            return;
          int num = this.Items.IndexOf((object) value);
          if (num >= 0)
          {
            this.SelectedIndex = num;
          }
          else
          {
            this.Items[this.CustomIndex] = (object) value;
            this.SelectedIndex = this.CustomIndex;
            this.Invalidate();
          }
        }
        finally
        {
          this.EndUpateContents();
        }
      }
    }

    public void Populate()
    {
      this.BeginUpdateContents();
      try
      {
        this.Items.Clear();
        ArrayList arrayList = new ArrayList();
        foreach (PropertyInfo property in typeof (Color).GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty))
          arrayList.Add(property.GetValue((object) null, new object[0]));
        arrayList.Sort((IComparer) new ColorComboBox.ColorComparer());
        this.CustomIndex = arrayList.Count;
        foreach (Color color in arrayList)
          this.Items.Add((object) color);
        this.Items.Add((object) Color.FromArgb(1, 1, 1));
      }
      finally
      {
        this.EndUpateContents();
        this.IsPopulated = true;
      }
    }

    private void InitializeComponent()
    {
      this.DrawMode = DrawMode.OwnerDrawFixed;
      this.DropDownStyle = ComboBoxStyle.DropDownList;
      this.MaxDropDownItems = 16;
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
      if (e.Index < 0)
        return;
      Rectangle bounds1 = e.Bounds;
      using (Brush brush = (Brush) new SolidBrush(e.BackColor))
        e.Graphics.FillRectangle(brush, bounds1);
      bounds1.Inflate(-3, -3);
      bounds1.Width = 21;
      Color color = (Color) this.Items[e.Index];
      using (Brush brush = (Brush) new SolidBrush(color))
        e.Graphics.FillRectangle(brush, bounds1);
      --bounds1.Height;
      e.Graphics.DrawRectangle(Pens.Black, bounds1);
      RectangleF bounds2 = (RectangleF) e.Bounds with
      {
        X = (float) (bounds1.Right + 3)
      };
      bounds2.Width -= (float) (bounds1.Width - 6);
      string s = color.Name;
      if (e.Index == this.CustomIndex)
        s = "Custom...";
      using (Brush brush = (Brush) new SolidBrush(e.ForeColor))
        e.Graphics.DrawString(s, e.Font, brush, bounds2);
      base.OnDrawItem(e);
    }

    private Color DoColorDialog()
    {
      if (!ColorComboBox.inDialog)
      {
        ColorComboBox.inDialog = true;
        try
        {
          if (this.SelectedIndex == this.CustomIndex)
          {
            ColorComboBox.ColorSelectDialog.Color = (Color) this.SelectedItem;
            if (ColorComboBox.ColorSelectDialog.ShowDialog() == DialogResult.OK)
              this.Items[this.CustomIndex] = (object) ColorComboBox.ColorSelectDialog.Color;
          }
        }
        finally
        {
          ColorComboBox.inDialog = false;
        }
      }
      return (Color) this.SelectedItem;
    }

    protected override void OnSelectedIndexChanged(EventArgs e)
    {
      if (!this.IsUpdating)
        this.DoColorDialog();
      base.OnSelectedIndexChanged(e);
    }

    private class ColorComparer : IComparer
    {
      public int Compare(object x, object y)
      {
        Color c1 = (Color) x;
        Color c2 = (Color) y;
        if ((int) c1.A != (int) c2.A)
          return (int) c1.A - (int) c2.A;
        int hue1;
        int lightness1;
        int saturation1;
        this.ToHLS(c1, out hue1, out lightness1, out saturation1);
        int hue2;
        int lightness2;
        int saturation2;
        this.ToHLS(c2, out hue2, out lightness2, out saturation2);
        if (hue1 != hue2)
          return hue1 - hue2;
        return lightness1 != lightness2 ? lightness1 - lightness2 : saturation1 - saturation2;
      }

      public void ToHLS(Color c, out int hue, out int lightness, out int saturation)
      {
        byte r = c.R;
        byte g = c.G;
        byte b = c.B;
        byte num1 = Math.Max(Math.Max(r, g), b);
        byte num2 = Math.Min(Math.Min(r, g), b);
        lightness = (((int) num1 + (int) num2) * 252 + (int) byte.MaxValue) / 510;
        if ((int) num1 == (int) num2)
        {
          saturation = 0;
          hue = -1;
        }
        else
        {
          saturation = lightness > 126 ? (((int) num1 - (int) num2) * 252 + (510 - (int) num1 - (int) num2) / 2) / (510 - (int) num1 - (int) num2) : (((int) num1 - (int) num2) * 252 + ((int) num1 + (int) num2) / 2) / ((int) num1 + (int) num2);
          byte num3 = (byte) ((((int) num1 - (int) r) * 42 + ((int) num1 - (int) num2) / 2) / ((int) num1 - (int) num2));
          byte num4 = (byte) ((((int) num1 - (int) g) * 42 + ((int) num1 - (int) num2) / 2) / ((int) num1 - (int) num2));
          byte num5 = (byte) ((((int) num1 - (int) b) * 42 + ((int) num1 - (int) num2) / 2) / ((int) num1 - (int) num2));
          hue = (int) r != (int) num1 ? ((int) g != (int) num1 ? 168 + (int) num4 - (int) num3 : 84 + (int) num3 - (int) num5) : (int) num5 - (int) num4;
          if (hue < 0)
            hue += 252;
          if (hue <= 252)
            return;
          hue -= 252;
        }
      }
    }
  }
}
