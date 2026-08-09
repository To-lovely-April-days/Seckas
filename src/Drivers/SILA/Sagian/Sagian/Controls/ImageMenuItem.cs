
// Type: Sagian.Controls.ImageMenuItem




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Designer(typeof (ImageMenuItemDesigner))]
  public class ImageMenuItem : MenuItem
  {
    public static Brush ImageOverlayBrush;
    public static ColorMap MaskColorMap;
    public static ImageAttributes MaskShadowAttributes;
    protected static int _refCount = 0;
    protected static HatchBrush _hatch = (HatchBrush) null;
    protected static Bitmap _check = (Bitmap) null;
    private int _imageIndex = -1;
    private ImageList _menuItemsImages = (ImageList) null;
    private ImageList _localImages;
    private Image _OriginalImage;
    public object Tag;
    private ImageMenuItemCollection _items;
    private Pen MenuColorPen = new Pen(SystemBrushes.Menu, 1f);

    public ImageMenuItem()
    {
      this._items = new ImageMenuItemCollection(this.MenuItems);
      this.OwnerDraw = true;
      ImageMenuItem.NewItem();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.MenuColorPen.Dispose();
        this.MenuColorPen = (Pen) null;
        ImageMenuItem.DisposedItem();
      }
      base.Dispose(disposing);
    }

    protected static void NewItem()
    {
      if (ImageMenuItem._refCount == 0)
      {
        ImageMenuItem.ImageOverlayBrush = (Brush) new SolidBrush(Color.FromArgb(51, Color.White));
        ImageMenuItem.MaskColorMap = new ColorMap();
        ImageMenuItem.MaskShadowAttributes = new ImageAttributes();
        ImageMenuItem._hatch = new HatchBrush(HatchStyle.Percent50, SystemColors.ControlLightLight, SystemColors.Control);
        ImageMenuItem._check = Image.FromHbitmap(NativeMethods.LoadImage(IntPtr.Zero, 32760, 0U, 0, 0, 0U));
        ImageMenuItem._check.MakeTransparent(Color.White);
      }
      ++ImageMenuItem._refCount;
    }

    protected static void DisposedItem()
    {
      --ImageMenuItem._refCount;
      if (ImageMenuItem._refCount != 0)
        return;
      ImageMenuItem.ImageOverlayBrush.Dispose();
      ImageMenuItem.ImageOverlayBrush = (Brush) null;
      ImageMenuItem.MaskColorMap = (ColorMap) null;
      ImageMenuItem.MaskShadowAttributes.Dispose();
      ImageMenuItem.MaskShadowAttributes = (ImageAttributes) null;
      ImageMenuItem._hatch.Dispose();
      ImageMenuItem._hatch = (HatchBrush) null;
      ImageMenuItem._check.Dispose();
      ImageMenuItem._check = (Bitmap) null;
    }

    [DefaultValue(-1)]
    public int ImageIndex
    {
      get => this._imageIndex;
      set
      {
        if (value == this._imageIndex)
          return;
        this._imageIndex = value;
      }
    }

    [DefaultValue(null)]
    public ImageList ImageList
    {
      get => this._menuItemsImages;
      set
      {
        if (value == this._menuItemsImages)
          return;
        this._menuItemsImages = value;
      }
    }

    [DefaultValue(null)]
    public ImageList LocalImageList
    {
      get => this._localImages;
      set
      {
        if (value == this._localImages)
          return;
        this._localImages = value;
      }
    }

    [DefaultValue(null)]
    public Image OriginalImage
    {
      get => this._OriginalImage;
      set => this._OriginalImage = value;
    }

    public new string Text
    {
      get => base.Text;
      set
      {
        if (!(value != base.Text))
          return;
        base.Text = value;
        ImageContextMenu.RecreateItems(this.Parent);
      }
    }

    public ImageMenuItem ParentItem => this.Parent as ImageMenuItem;

    public ImageMenuItemCollection ImageMenuItems => this._items;

    public bool ShouldSerializeImageMenuItems() => false;

    protected string DisplayText => this.ShowShortcut && this.Shortcut != Shortcut.None ? string.Format("{0}\t{1}", (object) this.Text, (object) TypeDescriptor.GetConverter(typeof (Keys)).ConvertToString((object) (Keys) this.Shortcut)) : this.Text;

    protected ImageList Images
    {
      get
      {
        if (this.LocalImageList != null)
          return this.LocalImageList;
        ImageMenuItem parentItem = this.ParentItem;
        if (parentItem != null && parentItem.ImageList != null)
          return parentItem.ImageList;
        return this.GetContextMenu() is ImageContextMenu contextMenu ? contextMenu.ImageList : (ImageList) null;
      }
    }

    protected int MaxTextLen(Graphics g, Font font)
    {
      if (this.Parent == null)
        return (int) g.MeasureString(this.Text, font).Width + 8;
      int val2 = 0;
      foreach (MenuItem menuItem in this.Parent.MenuItems)
        val2 = Math.Max((int) g.MeasureString(menuItem.Text, font).Width, val2);
      return val2 + 8;
    }

    public ImageContextMenu GetImageContextMenu() => this.GetContextMenu() as ImageContextMenu;

    public MenuStyle GetMenuStyle()
    {
      ImageContextMenu imageContextMenu = this.GetImageContextMenu();
      return imageContextMenu != null ? imageContextMenu.MenuStyle : MenuStyle.Office2000;
    }

    protected override void OnMeasureItem(MeasureItemEventArgs e)
    {
      if (this.Text == "-")
      {
        Font menuFont = SystemInformation.MenuFont;
        e.ItemWidth = this.MaxTextLen(e.Graphics, menuFont);
        if (this.GetMenuStyle() == MenuStyle.OfficeXP)
          e.ItemHeight = 3;
        else
          e.ItemHeight = 8;
      }
      else
      {
        StringFormat format = new StringFormat();
        format.HotkeyPrefix = HotkeyPrefix.Show;
        Font menuFont = SystemInformation.MenuFont;
        int firstTabOffset = this.MaxTextLen(e.Graphics, menuFont);
        format.SetTabStops((float) firstTabOffset, new float[1]
        {
          2f
        });
        SizeF sizeF = e.Graphics.MeasureString(this.DisplayText, menuFont, int.MaxValue, format);
        MenuStyle menuStyle = this.GetMenuStyle();
        e.ItemWidth = (int) sizeF.Width;
        ImageList images = this.Images;
        Size size;
        if (menuStyle == MenuStyle.OfficeXP)
        {
          e.ItemHeight = 23;
          e.ItemWidth += 31;
        }
        else
        {
          e.ItemHeight = (int) sizeF.Height;
          if (images != null)
          {
            MeasureItemEventArgs measureItemEventArgs1 = e;
            size = images.ImageSize;
            int num = Math.Max(size.Height, e.ItemHeight);
            measureItemEventArgs1.ItemHeight = num;
            MeasureItemEventArgs measureItemEventArgs2 = e;
            int itemWidth = measureItemEventArgs2.ItemWidth;
            size = images.ImageSize;
            int width = size.Width;
            measureItemEventArgs2.ItemWidth = itemWidth + width;
          }
          e.ItemHeight += 4;
        }
        e.ItemWidth += 13;
        int itemWidth1 = e.ItemWidth;
        size = SystemInformation.MenuCheckSize;
        int width1 = size.Width;
        if (itemWidth1 > width1)
        {
          MeasureItemEventArgs measureItemEventArgs = e;
          int itemWidth2 = measureItemEventArgs.ItemWidth;
          size = SystemInformation.MenuCheckSize;
          int width2 = size.Width;
          measureItemEventArgs.ItemWidth = itemWidth2 - width2;
        }
        if (this.MenuItems.Count <= 0)
          return;
        e.ItemWidth += 8;
      }
    }

    public static Color LightenColor(Color c, int multiplier, int divisor)
    {
      int num = divisor - multiplier;
      return Color.FromArgb((int) c.R * multiplier / divisor + (int) byte.MaxValue * num / divisor, (int) c.G * multiplier / divisor + (int) byte.MaxValue * num / divisor, (int) c.B * multiplier / divisor + (int) byte.MaxValue * num / divisor);
    }

    public static Color FractionColor(Color c, int multiplier, int divisor) => Color.FromArgb((int) c.R * multiplier / divisor, (int) c.G * multiplier / divisor, (int) c.B * multiplier / divisor);

    public static void DrawLightenedRectangle(Graphics g, Color c, Rectangle r, int lightenFactor)
    {
      using (Brush brush = (Brush) new SolidBrush(ImageMenuItem.LightenColor(c, lightenFactor, 10)))
        g.FillRectangle(brush, r);
      using (Pen pen = new Pen(c))
        g.DrawRectangle(pen, r.Left, r.Top, r.Width - 1, r.Height - 1);
    }

    public static void DrawImageMask(
      Graphics g,
      ImageList images,
      int imageIndex,
      Color c,
      int x,
      int y)
    {
      IntPtr icon = NativeMethods.ImageList_GetIcon(images.Handle, imageIndex, 16U);
      try
      {
        ImageMenuItem.MaskColorMap.OldColor = Color.Black;
        ImageMenuItem.MaskColorMap.NewColor = c;
        ImageMenuItem.MaskShadowAttributes.SetRemapTable(new ColorMap[1]
        {
          ImageMenuItem.MaskColorMap
        });
        Bitmap bitmap = Bitmap.FromHicon(icon);
        using (bitmap)
          g.DrawImage((Image) bitmap, new Rectangle(x, y, bitmap.Width, bitmap.Height), 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel, ImageMenuItem.MaskShadowAttributes);
      }
      finally
      {
        NativeMethods.DeleteObject(icon);
      }
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
      if (this.GetContextMenu() is ImageContextMenu contextMenu)
        contextMenu.HookTheDamnWindow(this, e.Graphics);
      MenuStyle menuStyle = this.GetMenuStyle();
      if (this.Text == "-")
      {
        if (menuStyle == MenuStyle.Office2000)
        {
          Graphics graphics1 = e.Graphics;
          Pen controlDark = SystemPens.ControlDark;
          int x1 = e.Bounds.Left + 1;
          Rectangle bounds = e.Bounds;
          int y1 = bounds.Top + 3;
          Point pt1_1 = new Point(x1, y1);
          bounds = e.Bounds;
          int x2 = bounds.Right - 2;
          bounds = e.Bounds;
          int y2 = bounds.Top + 3;
          Point pt2_1 = new Point(x2, y2);
          graphics1.DrawLine(controlDark, pt1_1, pt2_1);
          Graphics graphics2 = e.Graphics;
          Pen controlLightLight = SystemPens.ControlLightLight;
          bounds = e.Bounds;
          int x3 = bounds.Left + 1;
          bounds = e.Bounds;
          int y3 = bounds.Top + 4;
          Point pt1_2 = new Point(x3, y3);
          bounds = e.Bounds;
          int x4 = bounds.Right - 2;
          bounds = e.Bounds;
          int y4 = bounds.Top + 4;
          Point pt2_2 = new Point(x4, y4);
          graphics2.DrawLine(controlLightLight, pt1_2, pt2_2);
        }
        else
        {
          Rectangle bounds1 = e.Bounds;
          e.Graphics.FillRectangle(SystemBrushes.Control, bounds1.Left, bounds1.Top, 24, bounds1.Height);
          e.Graphics.FillRectangle(ImageMenuItem.ImageOverlayBrush, bounds1.Left, bounds1.Top, 24, bounds1.Height);
          e.Graphics.FillRectangle(Brushes.White, bounds1.Left + 24, bounds1.Top, 8, bounds1.Height);
          Graphics graphics3 = e.Graphics;
          Pen white1 = Pens.White;
          Point pt1_3 = new Point(e.Bounds.Left + 32, e.Bounds.Top);
          Rectangle bounds2 = e.Bounds;
          int x5 = bounds2.Right + 2;
          bounds2 = e.Bounds;
          int top = bounds2.Top;
          Point pt2_3 = new Point(x5, top);
          graphics3.DrawLine(white1, pt1_3, pt2_3);
          Graphics graphics4 = e.Graphics;
          Pen white2 = Pens.White;
          bounds2 = e.Bounds;
          int x6 = bounds2.Left + 32;
          bounds2 = e.Bounds;
          int y5 = bounds2.Top + 2;
          Point pt1_4 = new Point(x6, y5);
          bounds2 = e.Bounds;
          int x7 = bounds2.Right + 2;
          bounds2 = e.Bounds;
          int y6 = bounds2.Top + 2;
          Point pt2_4 = new Point(x7, y6);
          graphics4.DrawLine(white2, pt1_4, pt2_4);
          Graphics graphics5 = e.Graphics;
          Pen controlDark = SystemPens.ControlDark;
          bounds2 = e.Bounds;
          int x8 = bounds2.Left + 32;
          bounds2 = e.Bounds;
          int y7 = bounds2.Top + 1;
          Point pt1_5 = new Point(x8, y7);
          bounds2 = e.Bounds;
          int x9 = bounds2.Right + 2;
          bounds2 = e.Bounds;
          int y8 = bounds2.Top + 1;
          Point pt2_5 = new Point(x9, y8);
          graphics5.DrawLine(controlDark, pt1_5, pt2_5);
        }
      }
      else
      {
        Rectangle bounds3 = e.Bounds;
        bounds3.Width += SystemInformation.MenuCheckSize.Width;
        ImageList images = this.Images;
        if (menuStyle == MenuStyle.OfficeXP && this.Enabled && (e.State & DrawItemState.Selected) != DrawItemState.None)
        {
          Rectangle bounds4 = e.Bounds;
          --bounds4.Width;
          --bounds4.Height;
          bounds4.Inflate(-1, 0);
          ImageMenuItem.DrawLightenedRectangle(e.Graphics, SystemColors.Highlight, bounds4, 3);
        }
        if (images != null)
        {
          Size imageSize;
          if (menuStyle == MenuStyle.Office2000)
          {
            if ((e.State & DrawItemState.Checked) != DrawItemState.None)
            {
              if ((e.State & DrawItemState.Selected) != DrawItemState.None)
              {
                Graphics graphics = e.Graphics;
                Brush control = SystemBrushes.Control;
                int x = bounds3.Left + 1;
                int y = bounds3.Top + 1;
                int width = images.ImageSize.Width + 2;
                imageSize = images.ImageSize;
                int height = imageSize.Height + 2;
                graphics.FillRectangle(control, x, y, width, height);
              }
              else
              {
                Graphics graphics = e.Graphics;
                HatchBrush hatch = ImageMenuItem._hatch;
                int x = bounds3.Left + 1;
                int y = bounds3.Top + 1;
                int width = images.ImageSize.Width + 2;
                imageSize = images.ImageSize;
                int height = imageSize.Height + 2;
                graphics.FillRectangle((Brush) hatch, x, y, width, height);
              }
              if (this.ImageIndex >= 0)
              {
                if (this.Enabled)
                  images.Draw(e.Graphics, bounds3.Left + 2, bounds3.Top + 2, this.ImageIndex);
                else
                  ControlPaint.DrawImageDisabled(e.Graphics, this._OriginalImage == null ? images.Images[this.ImageIndex] : this._OriginalImage, bounds3.Left + 2, bounds3.Top + 2, SystemColors.Menu);
              }
              else
              {
                Graphics graphics = e.Graphics;
                Bitmap check = ImageMenuItem._check;
                int num1 = bounds3.Left + 4;
                imageSize = images.ImageSize;
                int num2 = (imageSize.Width - ImageMenuItem._check.Width) / 2;
                int x = num1 + num2;
                int num3 = bounds3.Top + 3;
                imageSize = images.ImageSize;
                int num4 = (imageSize.Height - ImageMenuItem._check.Height) / 2;
                int y = num3 + num4;
                graphics.DrawImage((Image) check, x, y);
              }
              Graphics graphics6 = e.Graphics;
              int left = bounds3.Left;
              int top = bounds3.Top;
              imageSize = images.ImageSize;
              int width1 = imageSize.Width + 4;
              imageSize = images.ImageSize;
              int height1 = imageSize.Height + 4;
              ControlPaint.DrawBorder3D(graphics6, left, top, width1, height1, Border3DStyle.SunkenOuter);
            }
            else if ((e.State & DrawItemState.Selected) != DrawItemState.None)
            {
              if (this.ImageIndex >= 0)
              {
                Graphics graphics7 = e.Graphics;
                Brush menu = SystemBrushes.Menu;
                int x = bounds3.Left + 1;
                int y = bounds3.Top + 1;
                int width2 = images.ImageSize.Width + 2;
                imageSize = images.ImageSize;
                int height2 = imageSize.Height + 2;
                graphics7.FillRectangle(menu, x, y, width2, height2);
                if (this.Enabled)
                {
                  images.Draw(e.Graphics, bounds3.Left + 2, bounds3.Top + 2, this.ImageIndex);
                  Graphics graphics8 = e.Graphics;
                  int left = bounds3.Left;
                  int top = bounds3.Top;
                  imageSize = images.ImageSize;
                  int width3 = imageSize.Width + 4;
                  imageSize = images.ImageSize;
                  int height3 = imageSize.Height + 4;
                  ControlPaint.DrawBorder3D(graphics8, left, top, width3, height3, Border3DStyle.RaisedInner);
                }
                else
                  ControlPaint.DrawImageDisabled(e.Graphics, this._OriginalImage == null ? images.Images[this.ImageIndex] : this._OriginalImage, bounds3.Left + 2, bounds3.Top + 2, SystemColors.Menu);
              }
              else
              {
                Graphics graphics = e.Graphics;
                Brush highlight = SystemBrushes.Highlight;
                int left = bounds3.Left;
                int top = bounds3.Top;
                imageSize = images.ImageSize;
                int width = imageSize.Width + 5;
                imageSize = images.ImageSize;
                int height = imageSize.Height + 4;
                graphics.FillRectangle(highlight, left, top, width, height);
              }
            }
            else
            {
              Graphics graphics9 = e.Graphics;
              Brush menu = SystemBrushes.Menu;
              int x = bounds3.Left + 1;
              int y = bounds3.Top + 1;
              int width4 = images.ImageSize.Width + 2;
              imageSize = images.ImageSize;
              int height4 = imageSize.Height + 2;
              graphics9.FillRectangle(menu, x, y, width4, height4);
              if (this.ImageIndex >= 0)
              {
                if (this.Enabled)
                  images.Draw(e.Graphics, bounds3.Left + 2, bounds3.Top + 2, this.ImageIndex);
                else
                  ControlPaint.DrawImageDisabled(e.Graphics, this._OriginalImage == null ? images.Images[this.ImageIndex] : this._OriginalImage, bounds3.Left + 2, bounds3.Top + 2, SystemColors.Menu);
              }
              else
              {
                Graphics graphics10 = e.Graphics;
                Pen control = SystemPens.Control;
                int left1 = bounds3.Left;
                imageSize = images.ImageSize;
                int width5 = imageSize.Width;
                int x1 = left1 + width5 + 4;
                int top = bounds3.Top;
                int left2 = bounds3.Left;
                imageSize = images.ImageSize;
                int width6 = imageSize.Width;
                int x2 = left2 + width6 + 4;
                int bottom = bounds3.Bottom;
                graphics10.DrawLine(control, x1, top, x2, bottom);
              }
              Graphics graphics11 = e.Graphics;
              Pen menuColorPen = this.MenuColorPen;
              int left = bounds3.Left;
              int top1 = bounds3.Top;
              imageSize = images.ImageSize;
              int width7 = imageSize.Width + 3;
              imageSize = images.ImageSize;
              int height5 = imageSize.Height + 3;
              graphics11.DrawRectangle(menuColorPen, left, top1, width7, height5);
            }
          }
          else
          {
            if (this.Enabled && (e.State & DrawItemState.Selected) != DrawItemState.None)
            {
              if ((e.State & DrawItemState.Checked) != DrawItemState.None)
              {
                Rectangle r = new Rectangle(bounds3.Left + 2, bounds3.Top + 1, 20, 20);
                ImageMenuItem.DrawLightenedRectangle(e.Graphics, SystemColors.Highlight, r, 5);
                if (this.ImageIndex >= 0)
                  images.Draw(e.Graphics, bounds3.Left + 4, bounds3.Top + 3, this.ImageIndex);
                else
                  e.Graphics.DrawImage((Image) ImageMenuItem._check, bounds3.Left + 3 + (20 - ImageMenuItem._check.Width) / 2, bounds3.Top + 2 + (20 - ImageMenuItem._check.Height) / 2);
              }
              else if (this.ImageIndex >= 0)
              {
                ImageMenuItem.DrawImageMask(e.Graphics, images, this.ImageIndex, ImageMenuItem.FractionColor(ImageMenuItem.LightenColor(SystemColors.Highlight, 3, 10), 3, 4), bounds3.Left + 5, bounds3.Top + 4);
                images.Draw(e.Graphics, bounds3.Left + 3, bounds3.Top + 2, this.ImageIndex);
              }
            }
            else
            {
              e.Graphics.FillRectangle(SystemBrushes.Control, bounds3.Left, bounds3.Top, 24, bounds3.Height);
              if ((e.State & DrawItemState.Checked) != DrawItemState.None)
              {
                e.Graphics.FillRectangle(ImageMenuItem.ImageOverlayBrush, bounds3.Left, bounds3.Top, 24, bounds3.Height);
                ImageMenuItem.DrawLightenedRectangle(e.Graphics, SystemColors.Highlight, new Rectangle(bounds3.Left + 2, bounds3.Top + 1, 20, 20), 2);
                if (this.ImageIndex >= 0)
                {
                  if (this.Enabled)
                    images.Draw(e.Graphics, bounds3.Left + 4, bounds3.Top + 3, this.ImageIndex);
                  else
                    ControlPaint.DrawImageDisabled(e.Graphics, this._OriginalImage == null ? images.Images[this.ImageIndex] : this._OriginalImage, bounds3.Left + 4, bounds3.Top + 3, Color.White);
                }
                else
                  e.Graphics.DrawImage((Image) ImageMenuItem._check, bounds3.Left + 3 + (20 - ImageMenuItem._check.Width) / 2, bounds3.Top + 2 + (20 - ImageMenuItem._check.Height) / 2);
              }
              else
              {
                if (this.ImageIndex >= 0)
                {
                  if (this.Enabled)
                    images.Draw(e.Graphics, bounds3.Left + 4, bounds3.Top + 3, this.ImageIndex);
                  else
                    ControlPaint.DrawImageDisabled(e.Graphics, this._OriginalImage == null ? images.Images[this.ImageIndex] : this._OriginalImage, bounds3.Left + 4, bounds3.Top + 3, Color.White);
                }
                e.Graphics.FillRectangle(ImageMenuItem.ImageOverlayBrush, bounds3.Left, bounds3.Top, 24, bounds3.Height);
              }
              e.Graphics.FillRectangle(Brushes.White, bounds3.Left + 24, bounds3.Top, 8, bounds3.Height);
            }
            bounds3.X += 8;
            bounds3.Width -= 8;
          }
          ref Rectangle local1 = ref bounds3;
          int x10 = local1.X;
          imageSize = images.ImageSize;
          int num5 = imageSize.Width + 5;
          local1.X = x10 + num5;
          ref Rectangle local2 = ref bounds3;
          int width8 = local2.Width;
          imageSize = images.ImageSize;
          int num6 = imageSize.Width + 5;
          local2.Width = width8 - num6;
        }
        RectangleF layoutRectangle = (RectangleF) bounds3;
        StringFormat format = new StringFormat();
        format.HotkeyPrefix = HotkeyPrefix.Show;
        int firstTabOffset = this.MaxTextLen(e.Graphics, e.Font);
        format.SetTabStops((float) firstTabOffset, new float[1]
        {
          2f
        });
        SizeF sizeF = e.Graphics.MeasureString(this.DisplayText, e.Font, int.MaxValue, format);
        if ((e.State & DrawItemState.Selected) != DrawItemState.None)
        {
          if (menuStyle == MenuStyle.Office2000)
            e.Graphics.FillRectangle(SystemBrushes.Highlight, bounds3);
          layoutRectangle.Inflate(0.0f, (float) (-((double) layoutRectangle.Height - (double) sizeF.Height) / 2.0));
          if (menuStyle == MenuStyle.Office2000)
            e.Graphics.DrawString(this.DisplayText, e.Font, this.Enabled ? SystemBrushes.HighlightText : SystemBrushes.ControlDark, layoutRectangle, format);
          else
            e.Graphics.DrawString(this.DisplayText, e.Font, this.Enabled ? SystemBrushes.ControlText : SystemBrushes.ControlDark, layoutRectangle, format);
        }
        else
        {
          if (menuStyle == MenuStyle.Office2000)
            e.Graphics.FillRectangle(SystemBrushes.Menu, bounds3);
          else
            e.Graphics.FillRectangle(Brushes.White, bounds3);
          layoutRectangle.Inflate(0.0f, (float) (-((double) layoutRectangle.Height - (double) sizeF.Height) / 2.0));
          e.Graphics.DrawString(this.DisplayText, e.Font, this.Enabled ? SystemBrushes.ControlText : SystemBrushes.ControlDark, layoutRectangle, format);
        }
      }
    }
  }
}
