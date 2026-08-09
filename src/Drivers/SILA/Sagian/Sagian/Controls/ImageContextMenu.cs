
// Type: Sagian.Controls.ImageContextMenu




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [Designer(typeof (ImageContextMenuDesigner))]
  public class ImageContextMenu : ContextMenu
  {
    protected static MethodInfo _destroyItems = typeof (Menu).GetMethod("DestroyMenuItems", BindingFlags.Instance | BindingFlags.NonPublic);
    protected static FieldInfo _created = typeof (Menu).GetField("created", BindingFlags.Instance | BindingFlags.NonPublic);
    private ImageList _images;
    private MenuStyle _menuStyle = MenuStyle.Office2000;
    private ImageMenuItemCollection _items;

    public ImageContextMenu() => this._items = new ImageMenuItemCollection(this.MenuItems);

    [DefaultValue(null)]
    public ImageList ImageList
    {
      get => this._images;
      set
      {
        if (value == this._images)
          return;
        this._images = value;
      }
    }

    [DefaultValue(MenuStyle.Office2000)]
    public MenuStyle MenuStyle
    {
      get => this._menuStyle;
      set
      {
        if (value == this._menuStyle)
          return;
        this._menuStyle = value;
        ImageContextMenu.RecreateItems((Menu) this);
      }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public ImageMenuItemCollection ImageMenuItems => this._items;

    public void Dismiss()
    {
      if (this.SourceControl == null)
        return;
      NativeMethods.SendMessage(this.SourceControl.Handle, 31, 0, 0);
    }

    public static void RecreateItems(Menu menu)
    {
      if (menu == null || !(bool) ImageContextMenu._created.GetValue((object) menu))
        return;
      ImageContextMenu._destroyItems.Invoke((object) menu, new object[0]);
      foreach (Menu menuItem in menu.MenuItems)
        ImageContextMenu.RecreateItems(menuItem);
    }

    public void HookTheDamnWindow(ImageMenuItem item, Graphics g)
    {
      if (this._menuStyle != MenuStyle.OfficeXP)
        return;
      ImageContextMenu.ImageContextMenuWindow.AddHackerForGraphics(item, g);
    }

    public class ImageContextMenuWindow : NativeWindow
    {
      private static Hashtable menuHackers = new Hashtable();
      private ImageContextMenu _menu;
      private Rectangle windowRect;

      public static bool AddHackerForGraphics(ImageMenuItem item, Graphics g)
      {
        IntPtr num = ImageContextMenu.ImageContextMenuWindow.WindowHandleFromGraphics(g);
        if (ImageContextMenu.ImageContextMenuWindow.menuHackers.Contains((object) num) || num == IntPtr.Zero)
          return false;
        ImageContextMenu.ImageContextMenuWindow contextMenuWindow = new ImageContextMenu.ImageContextMenuWindow((ImageContextMenu) item.GetContextMenu());
        ImageContextMenu.ImageContextMenuWindow.menuHackers[(object) num] = (object) contextMenuWindow;
        contextMenuWindow.AssignHandle(num);
        contextMenuWindow.FixupHandle();
        return true;
      }

      public static void RemoveHacker(IntPtr handle)
      {
        if (!ImageContextMenu.ImageContextMenuWindow.menuHackers.Contains((object) handle))
          return;
        ImageContextMenu.ImageContextMenuWindow.menuHackers.Remove((object) handle);
      }

      public static IntPtr WindowHandleFromGraphics(Graphics g)
      {
        IntPtr hdc = g.GetHdc();
        try
        {
          return NativeMethods.WindowFromDC(hdc);
        }
        finally
        {
          g.ReleaseHdc(hdc);
        }
      }

      public ImageContextMenuWindow(ImageContextMenu menu) => this._menu = menu;

      public void FixupHandle()
      {
        NativeMethods.SetWindowLong(this.Handle, -16, NativeMethods.GetWindowLong(this.Handle, -16) & -8388609);
        NativeMethods.SetWindowLong(this.Handle, -20, NativeMethods.GetWindowLong(this.Handle, -20) & -258);
        IntPtr handle = IntPtr.Zero;
        if (this._menu != null && this._menu.SourceControl != null)
        {
          Form form = this._menu.SourceControl.FindForm();
          if (form != null)
            handle = form.Handle;
        }
        if (handle == IntPtr.Zero)
          handle = NativeMethods.GetWindow(this.Handle, 4);
        ImageContextMenu.PopupMenuFixer popupMenuFixer = new ImageContextMenu.PopupMenuFixer(handle);
        try
        {
          NativeMethods.RECT lpRect = new NativeMethods.RECT();
          NativeMethods.InvalidateRect(this.Handle, ref lpRect, true);
          NativeMethods.GetWindowRect(this.Handle, out lpRect);
          NativeMethods.SetWindowPos(this.Handle, IntPtr.Zero, 0, 0, lpRect.right - lpRect.left - 5, lpRect.bottom - lpRect.top - 3, 38U);
        }
        finally
        {
          popupMenuFixer.ReleaseHandle();
        }
        NativeMethods.RedrawWindow(this.Handle, (IntPtr) 0, (IntPtr) 0, 1281U);
      }

      public void AdjustClientRect(ref Rectangle r) => r.Inflate(-1, -2);

      protected override void WndProc(ref Message m)
      {
        bool flag = false;
        switch (m.Msg)
        {
          case 2:
            ImageContextMenu.ImageContextMenuWindow.RemoveHacker(this.Handle);
            this.ReleaseHandle();
            flag = true;
            break;
          case 20:
            m.Result = (IntPtr) 1;
            break;
          case 131:
            NativeMethods.NCCalcSizeParams lparam = (NativeMethods.NCCalcSizeParams) m.GetLParam(typeof (NativeMethods.NCCalcSizeParams));
            Rectangle rectangle = NativeMethods.RECT.ToRectangle(lparam.rgrc0);
            this.windowRect = rectangle;
            this.windowRect.Offset(-this.windowRect.Left, -this.windowRect.Top);
            this.AdjustClientRect(ref rectangle);
            lparam.rgrc0 = NativeMethods.RECT.ToRect(rectangle);
            Marshal.StructureToPtr((object) lparam, m.LParam, true);
            m.Result = IntPtr.Zero;
            break;
          case 133:
            this.PerformNCPaint();
            m.Result = IntPtr.Zero;
            break;
          default:
            flag = true;
            break;
        }
        if (!flag)
          return;
        base.WndProc(ref m);
      }

      public void PerformNCPaint()
      {
        IntPtr windowDc = NativeMethods.GetWindowDC(this.Handle);
        try
        {
          Graphics graphics = Graphics.FromHdc(windowDc);
          graphics.ResetClip();
          Rectangle windowRect1 = this.windowRect;
          --windowRect1.Width;
          --windowRect1.Height;
          graphics.DrawRectangle(SystemPens.ControlDarkDark, windowRect1);
          Rectangle windowRect2 = this.windowRect;
          Rectangle rect = windowRect2;
          windowRect2.Inflate(-1, -2);
          graphics.ExcludeClip(windowRect2);
          rect.Inflate(-1, -1);
          graphics.FillRectangle(Brushes.White, rect);
          graphics.Dispose();
        }
        finally
        {
          NativeMethods.ReleaseDC(this.Handle, windowDc);
        }
      }
    }

    public class PopupMenuFixer : NativeWindow
    {
      public PopupMenuFixer(IntPtr handle) => this.AssignHandle(handle);

      protected override void WndProc(ref Message m)
      {
        if (m.Msg == 134)
          m.Result = IntPtr.Zero;
        else
          base.WndProc(ref m);
      }
    }
  }
}
