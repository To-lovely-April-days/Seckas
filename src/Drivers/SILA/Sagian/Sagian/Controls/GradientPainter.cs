
// Type: Sagian.Controls.GradientPainter




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class GradientPainter : IDisposable
  {
    private int FLevels;
    private Bitmap FGradientBmp;
    private Bitmap _vertBmp;
    private Bitmap _horzBmp;
    private Color FDarkColor;
    private Color FLightColor;
    private Color[] FGradientColors;
    private bool FInverted;
    private TextureBrush _horzBrush;
    private TextureBrush _vertBrush;

    public GradientPainter()
    {
      this.FDarkColor = SystemColors.ControlDarkDark;
      this.FLightColor = SystemColors.Control;
      this.FGradientBmp = (Bitmap) null;
      this._horzBmp = (Bitmap) null;
      this._vertBmp = (Bitmap) null;
      this.FLevels = -1;
      this.FGradientColors = (Color[]) null;
    }

    public void Dispose()
    {
      if (this.FGradientBmp != null)
        this.FGradientBmp.Dispose();
      if (this._vertBmp != null)
        this._vertBmp.Dispose();
      if (this._horzBmp != null)
        this._horzBmp.Dispose();
      if (this._horzBrush != null)
        this._horzBrush.Dispose();
      if (this._vertBrush == null)
        return;
      this._vertBrush.Dispose();
    }

    private void CreateBrushes()
    {
      if (this._horzBrush == null)
        this._horzBrush = new TextureBrush((Image) this._horzBmp);
      if (this._vertBrush != null)
        return;
      this._vertBrush = new TextureBrush((Image) this._vertBmp);
    }

    private void InitializeGradientBmp(int Levels)
    {
      if (this.FGradientBmp != null)
        this.FGradientBmp.Dispose();
      if (this._vertBmp != null)
        this._vertBmp.Dispose();
      if (this._horzBmp != null)
        this._horzBmp.Dispose();
      if (this._vertBrush != null)
      {
        this._vertBrush.Dispose();
        this._vertBrush = (TextureBrush) null;
      }
      if (this._horzBrush != null)
      {
        this._horzBrush.Dispose();
        this._horzBrush = (TextureBrush) null;
      }
      this.FGradientBmp = new Bitmap(Levels * 2 + 1, Levels * 2 + 1, PixelFormat.Format32bppArgb);
      this._horzBmp = new Bitmap(1, Levels, PixelFormat.Format32bppArgb);
      this._vertBmp = new Bitmap(Levels, 1, PixelFormat.Format32bppArgb);
      Graphics graphics1 = Graphics.FromImage((Image) this.FGradientBmp);
      Graphics graphics2 = Graphics.FromImage((Image) this._horzBmp);
      Graphics graphics3 = Graphics.FromImage((Image) this._vertBmp);
      SolidBrush solidBrush = new SolidBrush(this.FGradientColors[0]);
      Pen pen = new Pen(this.FLightColor);
      graphics1.Clear(this.FLightColor);
      graphics1.CompositingMode = CompositingMode.SourceCopy;
      for (int index = Levels - 1; index >= 0; --index)
      {
        solidBrush.Color = this.FGradientColors[Levels - index - 1];
        pen.Color = this.FGradientColors[Levels - index - 1];
        graphics1.FillEllipse((Brush) solidBrush, (float) ((double) Levels - (double) index - 2.0), (float) ((double) Levels - (double) index - 2.0), (float) (index * 2) + 1.6f, (float) (index * 2) + 1.6f);
        graphics2.DrawLine(pen, 0, index, 1, index);
        graphics3.DrawLine(pen, index, 0, index, 1);
      }
      solidBrush.Dispose();
      pen.Dispose();
      graphics2.Dispose();
      graphics3.Dispose();
      graphics1.Dispose();
      this.FLevels = Levels;
    }

    private void InitializeGradient(Color lightColor, Color darkColor, int levels, bool inverted)
    {
      if (levels == this.FLevels && darkColor == this.FDarkColor && lightColor == this.FLightColor && inverted == this.FInverted || levels == 0)
        return;
      if (levels != this.FLevels)
        this.FGradientColors = new Color[levels];
      this.FDarkColor = darkColor;
      this.FLightColor = lightColor;
      this.FInverted = inverted;
      int num1 = levels;
      byte r = darkColor.R;
      int num2 = (int) lightColor.R - (int) r;
      byte g = darkColor.G;
      int num3 = (int) lightColor.G - (int) g;
      byte b = darkColor.B;
      int num4 = (int) lightColor.B - (int) b;
      byte a = darkColor.A;
      int num5 = (int) lightColor.A - (int) a;
      double num6 = (double) levels / Math.Exp(1.0);
      double num7 = -Math.Exp((double) -num1 / num6) + 1.0;
      double num8 = (double) num2 / num7;
      double num9;
      double num10;
      if (num8 != 0.0)
      {
        num9 = (double) Math.Sign(num8);
        num10 = -Math.Log(Math.Abs(num8));
      }
      else
      {
        num9 = 1.0;
        num10 = 0.0;
      }
      double num11 = (double) r + num8;
      double num12 = (double) num3 / num7;
      double num13;
      double num14;
      if (num12 != 0.0)
      {
        num13 = (double) Math.Sign(num12);
        num14 = -Math.Log(Math.Abs(num12));
      }
      else
      {
        num13 = 1.0;
        num14 = 0.0;
      }
      double num15 = (double) g + num12;
      double num16 = (double) num4 / num7;
      double num17;
      double num18;
      if (num16 != 0.0)
      {
        num17 = (double) Math.Sign(num16);
        num18 = -Math.Log(Math.Abs(num16));
      }
      else
      {
        num17 = 1.0;
        num18 = 0.0;
      }
      double num19 = (double) b + num16;
      double num20 = (double) num5 / num7;
      double num21;
      double num22;
      if (num20 != 0.0)
      {
        num21 = (double) Math.Sign(num20);
        num22 = -Math.Log(Math.Abs(num20));
      }
      else
      {
        num21 = 1.0;
        num22 = 0.0;
      }
      double num23 = (double) a + num20;
      for (int index = 0; index < levels; ++index)
      {
        byte red = num2 == 0 ? (byte) (double) r : (byte) Math.Round(num11 - num9 * Math.Exp((double) -index / num6 - num10));
        byte green = num3 == 0 ? (byte) (double) g : (byte) Math.Round(num15 - num13 * Math.Exp((double) -index / num6 - num14));
        byte blue = num4 == 0 ? (byte) (double) b : (byte) Math.Round(num19 - num17 * Math.Exp((double) -index / num6 - num18));
        byte alpha = num5 == 0 ? (byte) (double) a : (byte) Math.Round(num23 - num21 * Math.Exp((double) -index / num6 - num22));
        if (inverted)
          this.FGradientColors[index] = Color.FromArgb((int) alpha, (int) red, (int) green, (int) blue);
        else
          this.FGradientColors[num1 - index - 1] = Color.FromArgb((int) alpha, (int) red, (int) green, (int) blue);
      }
      this.InitializeGradientBmp(levels);
    }

    private void DrawRoundedCorner(Graphics g, int Left, int Top, CornerType cornerType)
    {
      int srcX = 0;
      int srcY = 0;
      switch (cornerType)
      {
        case CornerType.UpperRight:
          srcX = this.FLevels - 1;
          break;
        case CornerType.LowerLeft:
          srcY = this.FLevels - 1;
          break;
        case CornerType.LowerRight:
          srcX = this.FLevels - 1;
          srcY = this.FLevels - 1;
          break;
      }
      Rectangle destRect = new Rectangle(Left, Top, this.FLevels, this.FLevels);
      g.DrawImage((Image) this.FGradientBmp, destRect, srcX, srcY, this.FLevels, this.FLevels, GraphicsUnit.Pixel);
    }

    private void DrawRoundedCorner(Graphics g, float Left, float Top, CornerType cornerType)
    {
      float x = 0.0f;
      float y = 0.0f;
      switch (cornerType)
      {
        case CornerType.UpperRight:
          x = (float) (this.FLevels - 1);
          break;
        case CornerType.LowerLeft:
          y = (float) (this.FLevels - 1);
          break;
        case CornerType.LowerRight:
          x = (float) (this.FLevels - 1);
          y = (float) (this.FLevels - 1);
          break;
      }
      RectangleF srcRect = new RectangleF(x, y, (float) this.FLevels, (float) this.FLevels);
      g.DrawImage((Image) this.FGradientBmp, Left, Top, srcRect, GraphicsUnit.Pixel);
    }

    public void AdjustRectForGradient(ref Rectangle r, Edges edges, int Levels)
    {
      if ((edges & Edges.Left) != (Edges) 0)
      {
        r.Offset(Levels, 0);
        r.Width -= Levels;
      }
      if ((edges & Edges.Top) != (Edges) 0)
      {
        r.Offset(0, Levels);
        r.Height -= Levels;
      }
      if ((edges & Edges.Right) != (Edges) 0)
        r.Width -= Levels;
      if ((edges & Edges.Bottom) == (Edges) 0)
        return;
      r.Height -= Levels;
    }

    public void AdjustRectForGradient(ref RectangleF r, Edges edges, int Levels)
    {
      if ((edges & Edges.Left) != (Edges) 0)
      {
        r.Offset((float) Levels, 0.0f);
        r.Width -= (float) Levels;
      }
      if ((edges & Edges.Top) != (Edges) 0)
      {
        r.Offset(0.0f, (float) Levels);
        r.Height -= (float) Levels;
      }
      if ((edges & Edges.Right) != (Edges) 0)
        r.Width -= (float) Levels;
      if ((edges & Edges.Bottom) == (Edges) 0)
        return;
      r.Height -= (float) Levels;
    }

    public void InvalidateGradients() => this.FLevels = -1;

    public void DrawGradientShadow(
      Graphics g,
      Rectangle r,
      Edges edges,
      Color LightColor,
      Color DarkColor,
      bool Inverted,
      int Levels)
    {
      this.DrawGradientShadow(g, new RectangleF((float) r.X, (float) r.Y, (float) r.Width, (float) r.Height), edges, LightColor, DarkColor, Inverted, Levels);
    }

    public void DrawGradientShadow(
      Graphics g,
      ref Rectangle r,
      Edges edges,
      Color LightColor,
      Color DarkColor,
      bool Inverted,
      int Levels)
    {
      this.DrawGradientShadow(g, r, edges, LightColor, DarkColor, Inverted, Levels);
      this.AdjustRectForGradient(ref r, edges, Levels);
    }

    public void DrawGradientShadow(
      Graphics g,
      RectangleF r,
      Edges edges,
      Color LightColor,
      Color DarkColor,
      bool Inverted,
      int Levels)
    {
      this.InitializeGradient(LightColor, DarkColor, Levels, Inverted);
      this.CreateBrushes();
      bool flag1 = (edges & Edges.Top) != (Edges) 0;
      bool flag2 = (edges & Edges.Left) != (Edges) 0;
      bool flag3 = (edges & Edges.Right) != (Edges) 0;
      bool flag4 = (edges & Edges.Bottom) != (Edges) 0;
      if (flag2)
      {
        this._vertBrush.TranslateTransform(r.Left, 0.0f);
        this._vertBrush.RotateTransform(180f);
        this._vertBrush.TranslateTransform(1f, 0.0f);
        g.FillRectangle((Brush) this._vertBrush, r.Left, r.Top + (float) Levels, (float) Levels, r.Height - (float) (2 * Levels));
        this._vertBrush.ResetTransform();
      }
      if (flag3)
      {
        this._vertBrush.TranslateTransform((float) Math.Round((double) r.Right - (double) Levels), 0.0f);
        g.FillRectangle((Brush) this._vertBrush, (float) Math.Round((double) r.Right - (double) Levels), r.Top + (float) Levels, (float) Levels, r.Height - (float) (2 * Levels));
        this._vertBrush.ResetTransform();
      }
      if (flag1)
      {
        this._horzBrush.TranslateTransform(0.0f, r.Top);
        this._horzBrush.RotateTransform(180f);
        this._horzBrush.TranslateTransform(0.0f, 1f);
        g.FillRectangle((Brush) this._horzBrush, r.Left + (float) Levels, r.Top, r.Width - (float) (2 * Levels), (float) Levels);
        this._horzBrush.ResetTransform();
      }
      if (flag4)
      {
        this._horzBrush.TranslateTransform(0.0f, (float) Math.Round((double) r.Bottom - (double) Levels));
        g.FillRectangle((Brush) this._horzBrush, r.Left + (float) Levels, (float) Math.Round((double) r.Bottom - (double) Levels), r.Width - (float) (2 * Levels), (float) Levels);
        this._horzBrush.ResetTransform();
      }
      if (flag2 || flag1)
        this.DrawRoundedCorner(g, r.Left, r.Top, CornerType.UpperLeft);
      if (flag1 || flag3)
        this.DrawRoundedCorner(g, r.Right - (float) Levels, r.Top, CornerType.UpperRight);
      if (flag4 || flag2)
        this.DrawRoundedCorner(g, r.Left, r.Bottom - (float) Levels, CornerType.LowerLeft);
      if (!flag4 && !flag3)
        return;
      this.DrawRoundedCorner(g, r.Right - (float) Levels, r.Bottom - (float) Levels, CornerType.LowerRight);
    }

    public void DrawGradientShadow(
      Graphics g,
      ref RectangleF r,
      Edges edges,
      Color LightColor,
      Color DarkColor,
      bool Inverted,
      int Levels)
    {
      this.DrawGradientShadow(g, r, edges, LightColor, DarkColor, Inverted, Levels);
      this.AdjustRectForGradient(ref r, edges, Levels);
    }
  }
}
