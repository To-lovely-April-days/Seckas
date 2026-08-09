
// Type: Sagian.Controls.Grid.EditInPlaceInfo




using System.Drawing;

namespace Sagian.Controls.Grid
{
  public class EditInPlaceInfo : IEditInPlaceInfo
  {
    private EditCellFlags _Reason;
    private Point _MouseDownAt;
    private char _KeyPressed;
    public static readonly EditInPlaceInfo Default = new EditInPlaceInfo(EditCellFlags.None);

    public EditCellFlags Reason => this._Reason;

    public Point MouseDownAt => this._MouseDownAt;

    public char KeyPressed => this._KeyPressed;

    public EditInPlaceInfo(EditCellFlags reason) => this._Reason = reason;

    public EditInPlaceInfo(EditCellFlags reason, Point mouseDownAt)
    {
      this._Reason = reason;
      this._MouseDownAt = mouseDownAt;
    }

    public EditInPlaceInfo(EditCellFlags reason, char keyPressed)
    {
      this._Reason = reason;
      this._KeyPressed = keyPressed;
    }
  }
}
