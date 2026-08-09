
// Type: Sagian.Controls.DragImageManager




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [ProvideProperty("EnableAutoDrag", typeof (Control))]
  [ProvideProperty("EnableDragImage", typeof (Control))]
  [Owner("Nate Terpstra")]
  public class DragImageManager : Component, IExtenderProvider
  {
    protected const int WH_MOUSE = 7;
    private Container components = (Container) null;
    private ImageList _Images;
    private int _DragThreshold = 3;
    private bool _IsDisposed = false;
    private ImageList _CurrentDragImages = (ImageList) null;
    private int _CurrentDragImage = -1;
    private Point _CurrentHotSpot = Point.Empty;
    private Hashtable _autoDragControls = new Hashtable();
    private IntPtr LockedHandle;
    private Control _LastMouseDownControl;
    private Point _MouseDownAt;
    private PerPixelAlphaForm _DragImage;
    private bool _Dragging = false;
    private int hHook = 0;
    private DragImageManager.HookProc MouseHookProcedure;

    public DragImageManager(IContainer container)
    {
      container.Add((IComponent) this);
      this.InitializeComponent();
      this.HookMouse();
    }

    public DragImageManager()
    {
      this.InitializeComponent();
      this.HookMouse();
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        this.ReleaseDragImage();
        this._IsDisposed = true;
      }
      this.UnhookMouse();
    }

    private void InitializeComponent() => this.components = new Container();

    [Description("The list of images to draw the drag image from.")]
    [DefaultValue(null)]
    public ImageList Images
    {
      get => this._Images;
      set => this._Images = value;
    }

    [Description("The number of pixels the mouse should move before a drag begins.")]
    [DefaultValue(3)]
    public int DragThreshold
    {
      get => this._DragThreshold;
      set => this._DragThreshold = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public bool IsDisposed => this._IsDisposed;

    public event AutoDragEventHandler AutoDragBegin;

    public event AutoDragEventHandler AutoDragEnd;

    public void HideDragImage()
    {
      if (this._Images != null)
      {
        NativeMethods.ImageList_DragLeave(this.LockedHandle);
        this.LockedHandle = IntPtr.Zero;
      }
      else
      {
        if (this._DragImage == null)
          return;
        this._DragImage.Visible = false;
      }
    }

    public void ShowDragImage()
    {
      if (this._Images != null)
      {
        this.LockedHandle = NativeMethods.GetDesktopWindow();
        IntPtr lockedHandle = this.LockedHandle;
        Point position = Cursor.Position;
        int x = position.X;
        position = Cursor.Position;
        int y = position.Y;
        NativeMethods.ImageList_DragEnter(lockedHandle, x, y);
      }
      else
      {
        if (this._DragImage == null)
          return;
        ((Control) this._DragImage).Location = new Point(Cursor.Position.X - this._CurrentHotSpot.X, Cursor.Position.Y - this._CurrentHotSpot.Y);
        this._DragImage.ShowNoActivate();
      }
    }

    public bool CanExtend(object target) => target is Control;

    protected void ReleaseDragImage()
    {
      if (this._DragImage == null)
        return;
      this._DragImage.Dispose();
      this._DragImage = (PerPixelAlphaForm) null;
    }

    protected void RecreateDragImage(Image image)
    {
      if (!(image is Bitmap))
        return;
      if (this._DragImage == null)
      {
        this._DragImage = new PerPixelAlphaForm();
        this._DragImage.TopMost = true;
        this._DragImage.CanActivate = false;
        this._DragImage.NonInteractive = true;
      }
      this._DragImage.Bitmap = (Bitmap) image;
    }

    protected void UpdateDragImageLocation(int x, int y)
    {
      if (this._CurrentDragImages != null && this._CurrentDragImage >= 0)
      {
        NativeMethods.ImageList_DragMove(x, y);
      }
      else
      {
        if (this._DragImage == null)
          return;
        ((Control) this._DragImage).Location = new Point(x - this._CurrentHotSpot.X, y - this._CurrentHotSpot.Y);
      }
    }

    [Obsolete("EnableDragImage is no longer supported")]
    public void SetEnableDragImage(Control control, bool value)
    {
      if (control == null)
        return;
      if (value)
        this.AddDragImage(control);
      else
        this.RemoveDragImage(control);
    }

    [Obsolete("EnableDragImage is no longer supported")]
    [DefaultValue(false)]
    public bool GetEnableDragImage(Control control) => false;

    [Obsolete]
    protected void AddDragImage(Control control)
    {
    }

    [Obsolete]
    protected void RemoveDragImage(Control control)
    {
    }

    public void SetEnableAutoDrag(Control control, bool value)
    {
      if (control == null)
        return;
      if (value)
        this.AddAutoDrag(control);
      else
        this.RemoveAutoDrag(control);
    }

    [DefaultValue(false)]
    public bool GetEnableAutoDrag(Control control) => this._autoDragControls.Contains((object) control);

    protected void AddAutoDrag(Control control)
    {
      if (this.GetEnableAutoDrag(control))
        return;
      this._autoDragControls[(object) control] = (object) null;
      control.MouseDown += new MouseEventHandler(this.MouseDown);
      control.MouseMove += new MouseEventHandler(this.MouseMove);
    }

    protected void RemoveAutoDrag(Control control)
    {
      if (!this.GetEnableAutoDrag(control))
        return;
      this._autoDragControls.Remove((object) control);
      control.MouseDown -= new MouseEventHandler(this.MouseDown);
      control.MouseMove -= new MouseEventHandler(this.MouseMove);
    }

    protected void MouseDown(object sender, MouseEventArgs e)
    {
      if (!(sender is Control control))
        return;
      this._MouseDownAt = new Point(e.X, e.Y);
      this._LastMouseDownControl = control;
    }

    protected void MouseMove(object sender, MouseEventArgs e)
    {
      if (!(sender is Control control) || control != this._LastMouseDownControl || Math.Abs(e.X - this._MouseDownAt.X) <= this.DragThreshold && Math.Abs(e.Y - this._MouseDownAt.Y) <= this.DragThreshold || (Control.MouseButtons & (MouseButtons.Left | MouseButtons.Right)) == MouseButtons.None)
        return;
      this.PerformAutoDrag(control, this._MouseDownAt);
      this._LastMouseDownControl = (Control) null;
    }

    public void PerformAutoDrag(Control control, Point startPoint)
    {
      int num = (int) this.PerformAutoDragWithResult(control, startPoint);
    }

    public DragDropEffects PerformAutoDragWithResult(
      Control control,
      Point startPoint)
    {
      return this.OnAutoDrag(new AutoDragEventArgs(control, startPoint));
    }

    protected virtual DragDropEffects OnAutoDrag(AutoDragEventArgs e)
    {
      if (this.AutoDragBegin != null)
        this.AutoDragBegin((object) this, e);
      this._CurrentDragImage = -1;
      this._CurrentDragImages = (ImageList) null;
      if (e.Data == null)
        return DragDropEffects.None;
      bool flag = false;
      if (e.DragImage != null)
      {
        this.RecreateDragImage(e.DragImage);
        this._CurrentHotSpot = new Point(e.HotSpot.X, e.HotSpot.Y);
        PerPixelAlphaForm dragImage = this._DragImage;
        Point point1 = Cursor.Position;
        int x1 = point1.X;
        point1 = e.HotSpot;
        int x2 = point1.X;
        int x3 = x1 - x2;
        point1 = Cursor.Position;
        int y1 = point1.Y;
        point1 = e.HotSpot;
        int y2 = point1.Y;
        int y3 = y1 - y2;
        Point point2 = new Point(x3, y3);
        ((Control) dragImage).Location = point2;
        this._DragImage.ShowNoActivate();
      }
      else if (this._Images != null && e.DragImageIndex >= 0)
      {
        flag = true;
        this._CurrentDragImages = this._Images;
        this._CurrentDragImage = e.DragImageIndex;
        this._CurrentHotSpot = new Point(e.HotSpot.X, e.HotSpot.Y);
        IntPtr handle = this._CurrentDragImages.Handle;
        int currentDragImage = this._CurrentDragImage;
        Point hotSpot = e.HotSpot;
        int x = hotSpot.X;
        hotSpot = e.HotSpot;
        int y = hotSpot.Y;
        NativeMethods.ImageList_BeginDrag(handle, currentDragImage, x, y);
        NativeMethods.ImageList_DragShowNolock(true);
        NativeMethods.ImageList_DragMove(Cursor.Position.X, Cursor.Position.Y);
      }
      this._Dragging = true;
      try
      {
        e._ResultingEffect = e.Control.DoDragDrop(e.Data, e.AllowedEffects);
        return e._ResultingEffect;
      }
      finally
      {
        this._Dragging = false;
        this.LockedHandle = IntPtr.Zero;
        this._LastMouseDownControl = (Control) null;
        if (flag)
        {
          NativeMethods.ImageList_DragShowNolock(false);
          NativeMethods.ImageList_EndDrag();
        }
        else if (this._DragImage != null)
          this._DragImage.Visible = false;
        if (this.AutoDragEnd != null)
          this.AutoDragEnd((object) this, e);
      }
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
    protected static extern int SetWindowsHookEx(
      int idHook,
      DragImageManager.HookProc lpfn,
      IntPtr hInstance,
      int threadId);

    [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
    protected static extern bool UnhookWindowsHookEx(int idHook);

    [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
    protected static extern int CallNextHookEx(
      int idHook,
      int nCode,
      IntPtr wParam,
      IntPtr lParam);

    protected bool HookMouse()
    {
      this.MouseHookProcedure = new DragImageManager.HookProc(this.MouseHookProc);
      this.hHook = DragImageManager.SetWindowsHookEx(7, this.MouseHookProcedure, IntPtr.Zero, AppDomain.GetCurrentThreadId());
      return this.hHook != 0;
    }

    protected bool UnhookMouse()
    {
      if (this.hHook == 0)
        return true;
      bool flag = DragImageManager.UnhookWindowsHookEx(this.hHook);
      this.hHook = 0;
      return flag;
    }

    private int MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
    {
      DragImageManager.MouseHookStruct structure = (DragImageManager.MouseHookStruct) Marshal.PtrToStructure(lParam, typeof (DragImageManager.MouseHookStruct));
      if (structure == null || nCode < 0 || !this._Dragging)
        return DragImageManager.CallNextHookEx(this.hHook, nCode, wParam, lParam);
      this.UpdateDragImageLocation(structure.pt.x, structure.pt.y);
      return DragImageManager.CallNextHookEx(this.hHook, nCode, wParam, lParam);
    }

    public static void FadeImage(Bitmap image, int hotSpotX, int hotSpotY)
    {
      if (image == null)
        return;
      PixelFormat format = PixelFormat.Format32bppArgb;
      if (image.PixelFormat != format)
        throw new ArgumentException("PixelFormat must be 32-bit.", nameof (image));
      int num1 = Marshal.SizeOf(typeof (NativeMethods.RGBQUAD));
      BitmapData bitmapdata = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.WriteOnly, format);
      int scan0 = (int) bitmapdata.Scan0;
      int num2 = scan0;
      int num3 = Math.Max(Math.Max(hotSpotX, image.Width - hotSpotX), Math.Max(hotSpotY, image.Height - hotSpotY));
      int num4 = num3 * num3;
      float num5 = 1f / (float) num4;
      for (int index1 = 0; index1 < image.Height; ++index1)
      {
        int num6 = Math.Abs(hotSpotY - index1);
        for (int index2 = 0; index2 < image.Width; ++index2)
        {
          byte num7 = Marshal.ReadByte((IntPtr) scan0, 3);
          if (num7 > (byte) 0)
          {
            int num8 = Math.Abs(hotSpotX - index2);
            int num9 = num8 * num8 + num6 * num6;
            byte val;
            if (num9 >= num4)
            {
              val = (byte) 0;
            }
            else
            {
              float num10 = (float) (1.0 - (double) num9 * (double) num5);
              val = (byte) Math.Round((double) num7 * (double) num10);
            }
            Marshal.WriteByte((IntPtr) scan0, 3, val);
          }
          scan0 += num1;
        }
        scan0 += (scan0 - num2 ^ 3) + 1 & 3;
      }
      image.UnlockBits(bitmapdata);
    }

    public static void FadeImage(Bitmap image)
    {
      if (image == null)
        return;
      DragImageManager.FadeImage(image, image.Width / 2, image.Height / 2);
    }

    protected delegate int HookProc(int nCode, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    protected class POINT
    {
      public int x;
      public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    protected class MouseHookStruct
    {
      public DragImageManager.POINT pt;
      public int hwnd;
      public int wHitTestCode;
      public int dwExtraInfo;
    }

    private delegate void UpdateImageLocationDelegate(int x, int y);
  }
}
