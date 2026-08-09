
// Type: Sagian.Controls.ToolTipEventArgs




using Sagian.TestingFramework;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls
{
  [Owner("Nate Terpstra")]
  public class ToolTipEventArgs : EventArgs
  {
    private ContentAlignment _Alignment;
    private Point _Location;
    private Rectangle _Bounds;
    private Control _Control;
    private string _ToolTip;
    private bool _ShowAtCursor;
    private object _Tag;

    [Description("Gets or sets the location for this tooltip.")]
    public Point Location
    {
      get => this._Location;
      set => this._Location = value;
    }

    [Description("Gets or sets the placement of the tooltip relative to its Location.")]
    public ContentAlignment Alignment
    {
      get => this._Alignment;
      set => this._Alignment = value;
    }

    [Description("Gets or sets the bounds (in client coordinates) that this tooltip will be valid.\r\nOnce the mouse leaves this rectangle, the tooltip will be hidden.")]
    public Rectangle Bounds
    {
      get => this._Bounds;
      set => this._Bounds = value;
    }

    [Description("Gets the control that this tooltip is for.")]
    public Control Control => this._Control;

    [Description("Gets or sets the tooltip to display for this control.")]
    public string ToolTip
    {
      get => this._ToolTip;
      set => this._ToolTip = value;
    }

    [Description("Gets or sets the value indicating whether to offset the tooltip from the mouse position or the client origin.")]
    public bool ShowAtCursor
    {
      get => this._ShowAtCursor;
      set => this._ShowAtCursor = value;
    }

    [Description("Gets or sets the application-defined tag for this tooltip.")]
    public object Tag
    {
      get => this._Tag;
      set => this._Tag = value;
    }

    public ToolTipEventArgs(Control control, string toolTip)
    {
      this._Alignment = ContentAlignment.TopLeft;
      this._Location = Point.Empty;
      this._Control = control;
      this._Bounds = control.ClientRectangle;
      this._ToolTip = toolTip;
      this._ShowAtCursor = true;
    }
  }
}
