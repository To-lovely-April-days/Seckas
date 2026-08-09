
// Type: Sagian.Controls.ScreenCapture




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Michael Van Vertloo")]
  public class ScreenCapture : Component
  {
    private Container components = (Container) null;
    private Control _captureTrigger;
    private Size _captureSize;
    private ScreenCapture.EventWindow events;
    private ScreenCapture.RubberBandForm rubberBand;
    private TimeSpan timerUpdateFrequency = TimeSpan.FromSeconds(0.5);

    public ScreenCapture(IContainer container)
    {
      container.Add((IComponent) this);
      this.rubberBand = new ScreenCapture.RubberBandForm();
      this.rubberBand.KeyPress += new KeyPressEventHandler(this.KeyPress);
      this.InitializeComponent();
    }

    public ScreenCapture()
    {
      this.rubberBand = new ScreenCapture.RubberBandForm();
      this.rubberBand.KeyPress += new KeyPressEventHandler(this.KeyPress);
      this.InitializeComponent();
    }

    private void InitializeComponent() => this.components = new Container();

    [DllImport("user32.dll")]
    private static extern IntPtr SetCapture(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern void ReleaseCapture();

    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(
      IntPtr hdcDest,
      int nXDest,
      int nYDest,
      int nWidth,
      int nHeight,
      IntPtr hdcSrc,
      int nXSrc,
      int nYSrc,
      long dwRop);

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateDC(
      string lpszDriver,
      string lpszDevice,
      string lpszOutput,
      IntPtr lpInitData);

    public Control CaptureTrigger
    {
      get => this._captureTrigger;
      set
      {
        if (this._captureTrigger == value)
          return;
        this.UnhookTrigger();
        this._captureTrigger = value;
        this.HookTrigger();
      }
    }

    public Size CaptureSize
    {
      get => this._captureSize;
      set
      {
        this._captureSize = value;
        this.ResetRubberBand();
      }
    }

    public static unsafe Bitmap PerformCapture(Screen screen, Rectangle bounds)
    {
      IntPtr dc = ScreenCapture.CreateDC(screen.DeviceName, (string) null, (string) null, (IntPtr) (void*) null);
      try
      {
        using (Graphics g = Graphics.FromHdc(dc))
        {
          Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height, g);
          using (Graphics graphics = Graphics.FromImage((Image) bitmap))
          {
            IntPtr hdc1 = g.GetHdc();
            try
            {
              IntPtr hdc2 = graphics.GetHdc();
              try
              {
                ScreenCapture.BitBlt(hdc2, 0, 0, bounds.Width, bounds.Height, hdc1, bounds.Left, bounds.Top, 13369376L);
                return bitmap;
              }
              finally
              {
                graphics.ReleaseHdc(hdc2);
              }
            }
            finally
            {
              g.ReleaseHdc(hdc1);
            }
          }
        }
      }
      finally
      {
        NativeMethods.DeleteDC(dc);
      }
    }

    private Bitmap CaptureAtScreenCoords(Screen screen, int x, int y) => ScreenCapture.PerformCapture(screen, new Rectangle(new Point(x, y), this._captureSize));

    private Bitmap CaptureAtMouseCoords(int x, int y)
    {
      Screen screen;
      Point mousePointInScreenCoords;
      this.GetMousePositionInfo(x, y, out screen, out mousePointInScreenCoords);
      return this.CaptureAtScreenCoords(screen, mousePointInScreenCoords.X, mousePointInScreenCoords.Y);
    }

    private void GetMousePositionInfo(
      int x,
      int y,
      out Screen screen,
      out Point mousePointInScreenCoords)
    {
      Point screen1 = this._captureTrigger.TopLevelControl.PointToScreen(new Point(x, y));
      screen = Screen.FromPoint(screen1);
      Rectangle bounds = screen.Bounds;
      mousePointInScreenCoords = new Point(0, 0);
      mousePointInScreenCoords.X = screen1.X - bounds.Left - 1;
      mousePointInScreenCoords.Y = screen1.Y - bounds.Top - 1;
    }

    private void TriggerMouseDown(object sender, MouseEventArgs e)
    {
      bool cancel;
      this.DoStartCapture(out cancel);
      if (cancel)
        return;
      this.CaptureStarted(e.X, e.Y);
    }

    private void MouseUp(object sender, MouseEventArgs e) => this.events.EndCapture();

    private void MouseMove(object sender, MouseEventArgs e)
    {
      Screen screen;
      Point mousePointInScreenCoords;
      this.GetMousePositionInfo(e.X, e.Y, out screen, out mousePointInScreenCoords);
      Bitmap image = this.CaptureAtScreenCoords(screen, mousePointInScreenCoords.X, mousePointInScreenCoords.Y);
      this.rubberBand.Left = screen.Bounds.Left + mousePointInScreenCoords.X - 1;
      this.rubberBand.Top = screen.Bounds.Top + mousePointInScreenCoords.Y - 1;
      bool cancel;
      this.CaptureProgress(out cancel, image);
      if (!cancel)
        return;
      this.events.EndCapture();
    }

    private void ResetRubberBand()
    {
      this.rubberBand.BandColor = Color.Red;
      this.rubberBand.BandSize = this._captureSize;
      this.rubberBand.Width = this._captureSize.Width + 2;
      this.rubberBand.Height = this._captureSize.Height + 2;
    }

    private void CaptureStarted(int mouseX, int mouseY)
    {
      Screen screen;
      Point mousePointInScreenCoords;
      this.GetMousePositionInfo(mouseX, mouseY, out screen, out mousePointInScreenCoords);
      this.CaptureAtScreenCoords(screen, mousePointInScreenCoords.X, mousePointInScreenCoords.Y);
      this.ResetRubberBand();
      this.rubberBand.Left = screen.Bounds.Left + mousePointInScreenCoords.X - 1;
      this.rubberBand.Top = screen.Bounds.Top + mousePointInScreenCoords.Y - 1;
      this.rubberBand.Show();
      Cursor.Hide();
      this.HookEventWindow();
      this.events.StartCapture();
    }

    private void HookEventWindow()
    {
      this.events = new ScreenCapture.EventWindow(this._captureTrigger.TopLevelControl.Location);
      this.events.MouseMove += new MouseEventHandler(this.MouseMove);
      this.events.MouseUp += new MouseEventHandler(this.MouseUp);
      this.events.CaptureStopped += new MouseEventHandler(this.CaptureComplete);
    }

    private void UnhookEventWindow()
    {
      this.events.CaptureStopped -= new MouseEventHandler(this.CaptureComplete);
      this.events.MouseMove -= new MouseEventHandler(this.MouseMove);
      this.events.MouseUp -= new MouseEventHandler(this.MouseUp);
      this.events = (ScreenCapture.EventWindow) null;
    }

    private void CaptureComplete(object sender, MouseEventArgs e)
    {
      Bitmap image = this.CaptureAtMouseCoords(e.X, e.Y);
      this.UnhookEventWindow();
      Cursor.Show();
      this.rubberBand.Hide();
      this.DoEndCapture(image);
    }

    private void CaptureProgress(out bool cancel, Bitmap image) => this.DoCaptureUpdate(out cancel, image);

    private void UnhookTrigger()
    {
      if (this._captureTrigger == null)
        return;
      this._captureTrigger.MouseDown -= new MouseEventHandler(this.TriggerMouseDown);
    }

    private void HookTrigger()
    {
      if (this._captureTrigger == null)
        return;
      this._captureTrigger.MouseDown += new MouseEventHandler(this.TriggerMouseDown);
    }

    private void KeyPress(object sender, KeyPressEventArgs e)
    {
      switch (e.KeyChar)
      {
        case '+':
          ++this._captureSize.Width;
          ++this._captureSize.Height;
          this.ResetRubberBand();
          break;
        case '-':
          --this._captureSize.Width;
          --this._captureSize.Height;
          this.ResetRubberBand();
          break;
      }
    }

    public event ScreenCapture.CaptureEventHandler StartCapture;

    private void DoStartCapture(out bool cancel)
    {
      ScreenCapture.CaptureEventArgs e = new ScreenCapture.CaptureEventArgs(false, (Bitmap) null);
      if (this.StartCapture != null)
        this.StartCapture((object) this, e);
      cancel = e.Cancel;
    }

    public event ScreenCapture.CaptureEventHandler CaptureUpdate;

    private void DoCaptureUpdate(out bool cancel, Bitmap image)
    {
      ScreenCapture.CaptureEventArgs e = new ScreenCapture.CaptureEventArgs(false, image);
      if (this.CaptureUpdate != null)
        this.CaptureUpdate((object) this, e);
      cancel = e.Cancel;
    }

    public event ScreenCapture.CaptureEventHandler EndCapture;

    private void DoEndCapture(Bitmap image)
    {
      if (this.EndCapture == null)
        return;
      this.EndCapture((object) this, new ScreenCapture.CaptureEventArgs(false, image));
    }

    private class RubberBandForm : Form
    {
      private Color _bandColor;
      private Pen bandPen;
      private Size _bandSize;

      public RubberBandForm()
      {
        this.BackColor = Color.Fuchsia;
        this.TransparencyKey = Color.Fuchsia;
        this.FormBorderStyle = FormBorderStyle.None;
        this.ShowInTaskbar = false;
      }

      public Color BandColor
      {
        get => this._bandColor;
        set
        {
          this._bandColor = value;
          this.bandPen = new Pen(this._bandColor, 1f);
          this.Invalidate();
        }
      }

      public Size BandSize
      {
        get => this._bandSize;
        set
        {
          this._bandSize = value;
          this.Invalidate();
        }
      }

      protected override void OnPaint(PaintEventArgs e) => e.Graphics.DrawRectangle(this.bandPen, 0, 0, this._bandSize.Width + 1, this._bandSize.Height + 1);
    }

    private class EventWindow : NativeWindow
    {
      private int baseXPos;
      private int baseYPos;
      private int xPos;
      private int yPos;

      public EventWindow(Point parentPosition)
      {
        this.CreateHandle(new CreateParams()
        {
          X = 0,
          Y = 0
        });
        this.baseXPos = parentPosition.X;
        this.baseYPos = parentPosition.Y;
      }

      public void StartCapture() => ScreenCapture.SetCapture(this.Handle);

      public void EndCapture() => ScreenCapture.ReleaseCapture();

      public event MouseEventHandler MouseUp;

      private void DoMouseUp(MouseEventArgs e)
      {
        if (this.MouseUp == null)
          return;
        this.MouseUp((object) this, e);
      }

      public event MouseEventHandler MouseMove;

      private void DoMouseMove(MouseEventArgs e)
      {
        if (this.MouseMove == null)
          return;
        this.MouseMove((object) this, e);
      }

      public event MouseEventHandler CaptureStopped;

      private void DoCaptureStopped(MouseEventArgs e)
      {
        if (this.CaptureStopped == null)
          return;
        this.CaptureStopped((object) this, e);
      }

      private short GetLowOrderWord(int value) => (short) (value & (int) ushort.MaxValue);

      private short GetHighOrderWord(int value) => (short) (((long) value & 4294901760L) >> 16);

      protected override void WndProc(ref Message m)
      {
        if (m.Msg == 514)
        {
          this.xPos = (int) this.GetLowOrderWord((int) m.LParam) - this.baseXPos;
          this.yPos = (int) this.GetHighOrderWord((int) m.LParam) - this.baseYPos;
          this.DoMouseUp(new MouseEventArgs(MouseButtons.Left, 1, this.xPos, this.yPos, 0));
        }
        else if (m.Msg == 512)
        {
          this.xPos = (int) this.GetLowOrderWord((int) m.LParam) - this.baseXPos;
          this.yPos = (int) this.GetHighOrderWord((int) m.LParam) - this.baseYPos;
          this.DoMouseMove(new MouseEventArgs(MouseButtons.Left, 0, this.xPos, this.yPos, 0));
        }
        else if (m.Msg == 533)
          this.DoCaptureStopped(new MouseEventArgs(MouseButtons.Left, 0, this.xPos, this.yPos, 0));
        else
          base.WndProc(ref m);
      }
    }

    public class CaptureEventArgs
    {
      public bool Cancel;
      public Bitmap Image;

      public CaptureEventArgs(bool cancel, Bitmap image)
      {
        this.Cancel = cancel;
        this.Image = image;
      }
    }

    public delegate void CaptureEventHandler(object sender, ScreenCapture.CaptureEventArgs e);
  }
}
