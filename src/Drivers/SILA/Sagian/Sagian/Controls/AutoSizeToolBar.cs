
// Type: Sagian.Controls.AutoSizeToolBar




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  [ToolboxBitmap(typeof (AutoSizeToolBar), "AutoSizeToolBar.bmp")]
  [Designer(typeof (AutoSizeToolBar.AutoSizeToolBarDesigner))]
  public class AutoSizeToolBar : ToolBar, ISupportInitialize
  {
    private Container components = (Container) null;
    private bool _suspendUpdates = false;
    private bool _updatingButtons;
    private bool _autoSize = true;
    private bool _autoSizeButtons = true;
    private bool _doubleBuffer = true;
    private Bitmap _buffer = (Bitmap) null;
    private AutoSizeToolBar.ToolBarButtonBoolCache _radioStyle;
    private AutoSizeToolBar.ToolBarButtonBoolCache _wholeDropDown;

    public AutoSizeToolBar()
    {
      this.InitializeComponent();
      this.AutoSize = false;
      this.Divider = false;
      this._wholeDropDown = new AutoSizeToolBar.ToolBarButtonBoolCache(this);
      this._radioStyle = new AutoSizeToolBar.ToolBarButtonBoolCache(this);
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (this.components != null)
          this.components.Dispose();
        this.ReleaseBuffer();
      }
      base.Dispose(disposing);
    }

    private void InitializeComponent() => this.components = new Container();

    public void BeginInit() => this._suspendUpdates = true;

    public void EndInit()
    {
      this._suspendUpdates = false;
      this.UpdateButtonAutoSize();
      this.SetBounds(this.Left, this.Top, this.Width, this.Height, BoundsSpecified.All);
    }

    protected void UpdateButtonAutoSize()
    {
      if (this._suspendUpdates)
        return;
      for (int btnIndex = 0; btnIndex < this.Buttons.Count; ++btnIndex)
        this.UpdateButtonAutoSize(btnIndex);
    }

    protected void UpdateButtonAutoSize(ToolBarButton btn)
    {
      if (this._suspendUpdates)
        return;
      this.UpdateButtonAutoSize(this.Buttons.IndexOf(btn));
      this.SetBounds(this.Left, this.Top, this.Width, this.Height, BoundsSpecified.All);
    }

    protected void UpdateButtonAutoSize(int btnIndex)
    {
      if (this._suspendUpdates)
        return;
      this._updatingButtons = true;
      try
      {
        NativeMethods.TBBUTTONINFO lParam = new NativeMethods.TBBUTTONINFO();
        lParam.cbSize = Marshal.SizeOf(typeof (NativeMethods.TBBUTTONINFO));
        lParam.dwMask = 8;
        if ((int) NativeMethods.SendMessage(this.Handle, 1087, btnIndex, ref lParam) < 0 || ((int) lParam.fsStyle & 1) != 0)
          return;
        if (this._autoSizeButtons)
        {
          if (this.Buttons[btnIndex].ImageIndex == -1)
          {
            lParam.dwMask |= 1;
            lParam.iImage = -2;
          }
          lParam.fsStyle |= (byte) 16;
        }
        else
          lParam.fsStyle &= (byte) 239;
        if (((int) lParam.fsStyle & 2) != 0)
        {
          if (this.RadioStyle[this.Buttons[btnIndex]])
            lParam.fsStyle |= (byte) 4;
          else
            lParam.fsStyle &= (byte) 251;
        }
        else if (((int) lParam.fsStyle & 8) != 0)
        {
          if (this.WholeDropDown[this.Buttons[btnIndex]])
            lParam.fsStyle |= (byte) 128;
          else
            lParam.fsStyle &= (byte) 127;
        }
        NativeMethods.SendMessage(this.Handle, 1088, btnIndex, ref lParam);
      }
      finally
      {
        this._updatingButtons = false;
      }
    }

    protected int CalcHeightFromWidth(int width, int defaultHeight)
    {
      if (this._suspendUpdates || this.Buttons == null || this.Buttons.Count == 0 || !this.IsHandleCreated)
        return defaultHeight;
      int num1 = 0;
      int num2 = 0;
      int num3 = 1;
      bool flag1 = true;
      int num4 = 0;
      bool flag2 = false;
      int num5 = this.Appearance == ToolBarAppearance.Normal ? 4 : 0;
      NativeMethods.TBBUTTONINFO lParam1 = new NativeMethods.TBBUTTONINFO();
      lParam1.cbSize = Marshal.SizeOf(typeof (NativeMethods.TBBUTTONINFO));
      lParam1.dwMask = 64;
      for (int index = 0; index < this.Buttons.Count; ++index)
      {
        ToolBarButton button = this.Buttons[index];
        if (button.Visible && (int) NativeMethods.SendMessage(this.Handle, 1087, index, ref lParam1) != -1)
        {
          if (!flag2)
          {
            flag2 = true;
            NativeMethods.RECT lParam2 = new NativeMethods.RECT();
            NativeMethods.SendMessage(this.Handle, 1053, index, ref lParam2);
            num5 += lParam2.bottom - lParam2.top;
          }
          if (button.Style == ToolBarButtonStyle.Separator)
          {
            num1 += 4;
            num2 = 0;
            flag1 = false;
          }
          else
          {
            num1 += (int) lParam1.cx;
            num2 += (int) lParam1.cx;
          }
          if (num1 > width)
          {
            num1 = num2;
            ++num3;
            if (!flag1)
              ++num4;
            flag1 = true;
          }
        }
      }
      return num5 * num3 + 8 * num4 + (this.Divider ? 2 : 0);
    }

    protected Bitmap Buffer
    {
      get
      {
        if (this._buffer == null)
        {
          using (Graphics graphics = this.CreateGraphics())
            this._buffer = new Bitmap(this.Width, this.Height, graphics);
        }
        return this._buffer;
      }
    }

    protected void ReleaseBuffer()
    {
      if (this._buffer == null)
        return;
      this._buffer.Dispose();
      this._buffer = (Bitmap) null;
    }

    protected override void SetBoundsCore(
      int x,
      int y,
      int width,
      int height,
      BoundsSpecified specified)
    {
      if (this._autoSize)
        base.SetBoundsCore(x, y, width, this.CalcHeightFromWidth(width, height), specified);
      else
        base.SetBoundsCore(x, y, width, height, specified);
    }

    protected override void OnResize(EventArgs e)
    {
      this.ReleaseBuffer();
      base.OnResize(e);
    }

    protected virtual void OnButtonsChanged(EventArgs e)
    {
      this.UpdateButtonAutoSize();
      this.SetBounds(0, 0, this.Width, this.Height, BoundsSpecified.Size);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
      base.OnHandleCreated(e);
      if (this._suspendUpdates)
        return;
      this.UpdateButtonAutoSize();
      this.SetBounds(this.Left, this.Top, this.Width, this.Height, BoundsSpecified.All);
    }

    protected override void WndProc(ref Message m)
    {
      if (this._doubleBuffer && this.Buttons.Count != 0)
      {
        if (m.Msg == 20)
          return;
        if (m.Msg == 15)
        {
          Bitmap buffer = this.Buffer;
          using (Graphics graphics = Graphics.FromImage((Image) buffer))
          {
            graphics.Clear(SystemColors.Control);
            IntPtr hdc = graphics.GetHdc();
            try
            {
              NativeMethods.SendMessage(this.Handle, 791, (int) hdc, 60);
            }
            finally
            {
              graphics.ReleaseHdc(hdc);
            }
          }
          NativeMethods.PAINTSTRUCT lpPaint = new NativeMethods.PAINTSTRUCT();
          IntPtr hdc1 = NativeMethods.BeginPaint(this.Handle, ref lpPaint);
          try
          {
            using (Graphics graphics = Graphics.FromHdc(hdc1))
              graphics.DrawImage((Image) buffer, 0, 0);
          }
          finally
          {
            NativeMethods.EndPaint(this.Handle, ref lpPaint);
          }
        }
        else
          base.WndProc(ref m);
      }
      else
      {
        base.WndProc(ref m);
        switch (m.Msg)
        {
          case 1088:
            if (this._updatingButtons)
              break;
            this.UpdateButtonAutoSize((int) m.WParam);
            break;
          case 1092:
            this.OnButtonsChanged(EventArgs.Empty);
            break;
        }
      }
    }

    [Category("Behavior")]
    [Description("Allow this toolbar to size its height based on its width and the size of the visible buttons.")]
    [DefaultValue(true)]
    public bool TrueAutoSize
    {
      get => this._autoSize;
      set
      {
        if (value == this._autoSize)
          return;
        this._autoSize = value;
        this.SetStyle(ControlStyles.FixedHeight, this._autoSize);
        this.SetBounds(this.Left, this.Top, this.Width, this.Height, BoundsSpecified.All);
      }
    }

    [Description("Have each button set its width relative to its content (instead of having a fixed size.")]
    [Category("Behavior")]
    [DefaultValue(true)]
    public bool AutoSizeButtons
    {
      get => this._autoSizeButtons;
      set
      {
        if (value == this._autoSizeButtons)
          return;
        this._autoSizeButtons = value;
        this.RecreateHandle();
      }
    }

    [Description("Double-buffer the painting of the toolbar to reduce flicker during resize.")]
    [Category("Behavior")]
    [DefaultValue(true)]
    public new bool DoubleBuffered
    {
      get => this._doubleBuffer;
      set => this._doubleBuffer = value;
    }

    [Browsable(false)]
    [Description("Buttons whose style is ToggleButton should behave like radio buttons.")]
    [Category("Behavior")]
    public AutoSizeToolBar.ToolBarButtonBoolCache RadioStyle => this._radioStyle;

    [Category("Behavior")]
    [Description("Gets or sets the WholeDropDown property of buttons.")]
    [Browsable(false)]
    public AutoSizeToolBar.ToolBarButtonBoolCache WholeDropDown => this._wholeDropDown;

    public bool ShouldSerializeDivider() => this.Divider;

    public int PreferredHeight(int width, int defaultHeight) => this.CalcHeightFromWidth(width, defaultHeight);

    public class ToolBarButtonBoolCache
    {
      private Hashtable _data = new Hashtable();
      private AutoSizeToolBar _owner;

      public ToolBarButtonBoolCache(AutoSizeToolBar owner) => this._owner = owner;

      public bool this[ToolBarButton button]
      {
        get => this._data.ContainsKey((object) button);
        set
        {
          if (value == this[button])
            return;
          if (value)
            this._data.Add((object) button, (object) value);
          else
            this._data.Remove((object) button);
          if (this._owner == null)
            return;
          this._owner.UpdateButtonAutoSize(button);
        }
      }
    }

    public class AutoSizeToolBarDesigner : ControlDesigner
    {
      protected override void PostFilterProperties(IDictionary properties)
      {
        properties.Remove((object) "AutoSize");
        properties.Remove((object) "ButtonSize");
      }

      public override ICollection AssociatedComponents => (ICollection) ((ToolBar) this.Control).Buttons;
    }
  }
}
