
// Type: Sagian.Controls.ToolButton




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls
{
  [ToolboxBitmap(typeof (ToolButton), "Toolbars.ToolButton.bmp")]
  [Owner("Nate Terpstra")]
  public class ToolButton : Button
  {
    private bool _mouseInControl = false;
    private bool _down = false;
    private bool _dropDownDown = false;
    private bool _mouseDown = false;
    private bool _dropMouseDown = false;
    private bool _dropDownArrow = false;
    private int _dropDownArrowWidth = 9;
    private ContextMenu _menu;
    private int _margin = 0;
    private int _textMargin = 0;

    public ToolButton() => this.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);

    public bool MouseInControl
    {
      get => this._mouseInControl;
      set
      {
        if (value == this._mouseInControl)
          return;
        this._mouseInControl = value;
        this.Invalidate();
      }
    }

    private Rectangle DropDownArrowRect
    {
      get
      {
        Rectangle clientRectangle = this.ClientRectangle;
        int x = clientRectangle.Right - this.DropDownArrowWidth - 2;
        clientRectangle = this.ClientRectangle;
        int top = clientRectangle.Top;
        int width = this.DropDownArrowWidth + 2;
        int height = this.ClientSize.Height;
        return new Rectangle(x, top, width, height);
      }
    }

    private Rectangle ButtonRect
    {
      get
      {
        Rectangle clientRectangle = this.ClientRectangle;
        int left = clientRectangle.Left;
        clientRectangle = this.ClientRectangle;
        int top = clientRectangle.Top;
        Size clientSize = this.ClientSize;
        int width = clientSize.Width - this.DropDownArrowWidth;
        clientSize = this.ClientSize;
        int height = clientSize.Height;
        return new Rectangle(left, top, width, height);
      }
    }

    private bool DropDownDown
    {
      get => this._dropDownDown;
      set
      {
        if (value == this._dropDownDown)
          return;
        this._dropDownDown = value;
        this.Invalidate(this.DropDownArrowRect);
      }
    }

    [DefaultValue(false)]
    public bool DropDownArrow
    {
      get => this._dropDownArrow;
      set
      {
        if (value == this._dropDownArrow)
          return;
        this._dropDownArrow = value;
        this.Invalidate();
      }
    }

    [DefaultValue(9)]
    public int DropDownArrowWidth
    {
      get => this._dropDownArrowWidth;
      set
      {
        if (value == this._dropDownArrowWidth)
          return;
        this._dropDownArrowWidth = value;
        this.Invalidate();
      }
    }

    [DefaultValue(false)]
    public bool Down
    {
      get => this._down;
      set
      {
        if (value == this._down)
          return;
        this._down = value;
        this.Invalidate();
      }
    }

    [DefaultValue(0)]
    public int Margin
    {
      get => this._margin;
      set
      {
        if (value == this._margin)
          return;
        this._margin = value;
        this.Invalidate();
      }
    }

    [DefaultValue(0)]
    public int TextMargin
    {
      get => this._textMargin;
      set
      {
        if (value == this._textMargin)
          return;
        this._textMargin = value;
        this.Invalidate();
      }
    }

    [DefaultValue(null)]
    public ContextMenu DropDownMenu
    {
      get => this._menu;
      set => this._menu = value;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
      this.MouseInControl = true;
      base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
      this.MouseInControl = false;
      base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
      if (!this.Enabled)
        return;
      if (this.DropDownArrow && this.DropDownArrowRect.Contains(e.X, e.Y))
      {
        this.DropDownDown = true;
        if (this._menu != null)
          this._menu.Show((Control) this, new Point(0, this.Height));
        this.DropDownDown = false;
      }
      else
      {
        this._mouseDown = true;
        this.Down = true;
      }
      base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      if (!this.Enabled)
        return;
      if ((MouseButtons.Left & e.Button) != MouseButtons.None)
      {
        if (this._mouseDown)
          this.Down = !this.ButtonRect.Contains(e.X, e.Y) ? !this._mouseDown : this._mouseDown;
        else if (this._dropMouseDown)
          this.DropDownDown = !this.DropDownArrowRect.Contains(e.X, e.Y) ? !this._dropMouseDown : this._dropMouseDown;
      }
      base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      if (!this.Enabled)
        return;
      this.Down = false;
      this.DropDownDown = false;
      this._mouseDown = false;
      this._dropMouseDown = false;
      base.OnMouseUp(e);
    }

    protected override void OnClick(EventArgs e)
    {
      if (!this.Enabled)
        return;
      base.OnClick(e);
    }

    protected override void OnBackColorChanged(EventArgs e) => base.OnBackColorChanged(e);

    protected override void OnPaint(PaintEventArgs e)
    {
      this.OnPaintBackground(e);
      SolidBrush solidBrush1 = new SolidBrush(this.BackColor);
      SolidBrush solidBrush2 = new SolidBrush(this.ForeColor);
      using (solidBrush1)
      {
        using (solidBrush2)
        {
          Rectangle clientRectangle1 = this.ClientRectangle;
          Rectangle clientRectangle2 = this.ClientRectangle;
          Point point1 = new Point(0, 0);
          Point point2 = new Point(this.Width - 1, 0);
          Point point3 = new Point(0, this.Height - 1);
          Point point4 = new Point(this.Width - 1, this.Height - 1);
          if (this.DropDownArrow)
          {
            Rectangle dropDownArrowRect = this.DropDownArrowRect;
            Point point5 = new Point(dropDownArrowRect.Left, dropDownArrowRect.Top);
            Point point6 = new Point(dropDownArrowRect.Left, dropDownArrowRect.Bottom);
            if (this.MouseInControl || this.DesignMode || this.DropDownDown || this.Down)
            {
              ControlUtils.DrawBorder3D(e.Graphics, dropDownArrowRect, this.BackColor, !this.DropDownDown);
              dropDownArrowRect.Inflate(-1, -1);
            }
            e.Graphics.FillRectangle((Brush) solidBrush1, dropDownArrowRect);
            GraphicsPath path = new GraphicsPath();
            using (path)
            {
              Point point7 = new Point(point5.X + 1 + (this.DropDownArrowWidth - 5) / 2, point5.Y + (this.ClientSize.Height - 3) / 2);
              if (this.DropDownDown)
                point7.Offset(1, 1);
              path.AddLines(new Point[3]
              {
                new Point(point7.X, point7.Y),
                new Point(point7.X + 5, point7.Y),
                new Point(point7.X + 2, point7.Y + 3)
              });
              path.CloseFigure();
              e.Graphics.FillPath((Brush) solidBrush2, path);
            }
            --point5.X;
            --point6.X;
            clientRectangle1.Width -= this.DropDownArrowWidth + 2;
            clientRectangle2.Width -= this.DropDownArrowWidth + 2;
          }
          clientRectangle2.Inflate(-1, -1);
          if (this.Down)
            clientRectangle2.Offset(1, 1);
          if (this.MouseInControl || this.DesignMode || this.Down || this.DropDownDown)
          {
            ControlUtils.DrawBorder3D(e.Graphics, clientRectangle1, this.BackColor, !this.Down);
            clientRectangle1.Inflate(-1, -1);
          }
          e.Graphics.FillRectangle((Brush) solidBrush1, clientRectangle1);
          clientRectangle2.Inflate(-this.Margin, 0);
          if (this.Image != null)
          {
            Point point8 = new Point(0, 0);
            switch (this.ImageAlign)
            {
              case ContentAlignment.TopLeft:
                point8 = new Point(clientRectangle2.Left, clientRectangle2.Top);
                break;
              case ContentAlignment.TopCenter:
                point8 = new Point(clientRectangle2.Left + (clientRectangle2.Width - this.Image.Width) / 2, clientRectangle2.Top);
                break;
              case ContentAlignment.TopRight:
                point8 = new Point(clientRectangle2.Right - this.Image.Width, clientRectangle2.Top);
                break;
              case ContentAlignment.MiddleLeft:
                point8 = new Point(clientRectangle2.Left, clientRectangle2.Top + (clientRectangle2.Height - this.Image.Height) / 2);
                break;
              case ContentAlignment.MiddleCenter:
                point8 = new Point(clientRectangle2.Left + (clientRectangle2.Width - this.Image.Width) / 2, clientRectangle2.Top + (clientRectangle2.Height - this.Image.Height) / 2);
                break;
              case ContentAlignment.MiddleRight:
                point8 = new Point(clientRectangle2.Right - this.Image.Width, clientRectangle2.Top + (clientRectangle2.Height - this.Image.Height) / 2);
                break;
              case ContentAlignment.BottomLeft:
                point8 = new Point(clientRectangle2.Left, clientRectangle2.Bottom - this.Image.Height);
                break;
              case ContentAlignment.BottomCenter:
                point8 = new Point(clientRectangle2.Left + (clientRectangle2.Width - this.Image.Width) / 2, clientRectangle2.Bottom - this.Image.Height);
                break;
              case ContentAlignment.BottomRight:
                point8 = new Point(clientRectangle2.Right - this.Image.Width, clientRectangle2.Bottom - this.Image.Height);
                break;
            }
            if (this.Enabled)
              e.Graphics.DrawImage(this.Image, point8);
            else
              ControlPaint.DrawImageDisabled(e.Graphics, this.Image, point8.X, point8.Y, this.BackColor);
          }
          SolidBrush solidBrush3 = new SolidBrush(this.ForeColor);
          StringFormat format = new StringFormat();
          switch (this.TextAlign)
          {
            case ContentAlignment.TopLeft:
              format.LineAlignment = StringAlignment.Near;
              format.Alignment = StringAlignment.Near;
              break;
            case ContentAlignment.TopCenter:
              format.LineAlignment = StringAlignment.Near;
              format.Alignment = StringAlignment.Center;
              break;
            case ContentAlignment.TopRight:
              format.LineAlignment = StringAlignment.Near;
              format.Alignment = StringAlignment.Far;
              break;
            case ContentAlignment.MiddleLeft:
              format.LineAlignment = StringAlignment.Center;
              format.Alignment = StringAlignment.Near;
              break;
            case ContentAlignment.MiddleCenter:
              format.LineAlignment = StringAlignment.Center;
              format.Alignment = StringAlignment.Center;
              break;
            case ContentAlignment.MiddleRight:
              format.LineAlignment = StringAlignment.Center;
              format.Alignment = StringAlignment.Far;
              break;
            case ContentAlignment.BottomLeft:
              format.LineAlignment = StringAlignment.Far;
              format.Alignment = StringAlignment.Near;
              break;
            case ContentAlignment.BottomCenter:
              format.LineAlignment = StringAlignment.Far;
              format.Alignment = StringAlignment.Center;
              break;
            case ContentAlignment.BottomRight:
              format.LineAlignment = StringAlignment.Far;
              format.Alignment = StringAlignment.Far;
              break;
          }
          clientRectangle2.X += this._textMargin;
          clientRectangle2.Width -= this._textMargin;
          format.Trimming = StringTrimming.EllipsisCharacter;
          format.FormatFlags = StringFormatFlags.NoWrap;
          if (this.Enabled)
            e.Graphics.DrawString(this.Text, this.Font, (Brush) solidBrush3, (RectangleF) clientRectangle2, format);
          else
            ControlPaint.DrawStringDisabled(e.Graphics, this.Text, this.Font, this.BackColor, (RectangleF) clientRectangle2, format);
        }
      }
    }
  }
}
