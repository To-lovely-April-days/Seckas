 
using System.Drawing;

namespace Sagian.QueueEngine.Viewer
{
  internal class ResourceBox : FillBox
  {
    private object _resource;
    private int _uid;

    public ResourceBox(Rectangle p, object res)
      : base(p)
    {
      this._resource = res;
      this._uid = -1;
    }

    public int UniqueID
    {
      get => this._uid;
      set => this._uid = value;
    }

    public object Resource
    {
      get => this._resource;
      set => this._resource = value;
    }

    public override void OnMouseDown(Point offset, Point mouse, QueueBox q)
    {
      if (!Box.CtrlKeyPressed() && !Box.ShiftKeyPressed())
        q.DeselectAll();
      this.CurrentState = SelectionState.Selected;
      if (Box.CtrlKeyPressed())
        q.ToggleSelectActionsUsingResource(this._resource);
      else
        q.SelectActionsUsingResource(this._resource);
    }

    public override void Draw(Graphics g, Point offset, QueueBox q)
    {
      Color mainColor = this.MainColor;
      Color black = Color.Black;
      this.DrawCell(g, q, Box.Shift(this.Bounds, offset), mainColor, black, false, false, this.Text, this.CurrentState, this.HasFocus);
    }
  }
}
