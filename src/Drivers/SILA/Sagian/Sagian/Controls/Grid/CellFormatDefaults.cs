
// Type: Sagian.Controls.Grid.CellFormatDefaults




using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  [Serializable]
  public class CellFormatDefaults : IDisposable
  {
    private static Stack ActiveStack = new Stack();
    private static CellFormatDefaults _Active = new CellFormatDefaults();
    public CellBackground Background = new CellBackground();
    public Pen BorderPen = CellFormatDefaults.MakePen(Color.Gray, 1f, DashStyle.Dot);
    public Font Font = Control.DefaultFont;
    public CellVerticalAlignment VerticalAlignment = CellVerticalAlignment.Top;
    public CellHorizontalAlignment HorizontalAlignment = CellHorizontalAlignment.Left;
    public bool ReadOnly = false;
    public bool Enabled = true;
    public Color TextColor = SystemColors.WindowText;
    public StringTrimming Trimming = StringTrimming.Character;
    public bool AllowEnter = false;
    public bool Clickable = true;
    public CellAppearance Appearance = CellAppearance.Flat;
    public bool WrapText = true;
    public Size TextMargin = new Size(5, 3);

    public static CellFormatDefaults Active
    {
      get => CellFormatDefaults._Active;
      set
      {
        if (CellFormatDefaults._Active == value)
          return;
        CellFormatDefaults._Active = value;
      }
    }

    public static void Push(CellFormatDefaults defaults)
    {
      if (CellFormatDefaults.Active != null)
        CellFormatDefaults.ActiveStack.Push((object) CellFormatDefaults.Active);
      CellFormatDefaults.Active = defaults;
    }

    public static CellFormatDefaults Pop()
    {
      CellFormatDefaults active = CellFormatDefaults.Active;
      if (CellFormatDefaults.ActiveStack.Count > 0)
        CellFormatDefaults.Active = (CellFormatDefaults) CellFormatDefaults.ActiveStack.Pop();
      return active;
    }

    public static Pen MakePen(Color color, float width, DashStyle dashStyle) => new Pen(color, width)
    {
      DashStyle = dashStyle
    };

    public void Dispose() => this.BorderPen.Dispose();
  }
}
