
// Type: Sagian.Controls.Grid.InputTestUtils




using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  public class InputTestUtils
  {
    public static Point GetBottomEdgeOfCell(GridBase grid, Cell cell)
    {
      foreach (GridView view in (CollectionBase) grid.Views)
      {
        if (view.ViewableCells.Contains(cell.Row, cell.Column))
        {
          Rectangle rectangle = view.RelativeCellBounds(cell);
          Point p = new Point(rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height - 1);
          return view.Window.RelativizePointToParent(p);
        }
      }
      return Point.Empty;
    }

    public static Point GetRightEdgeOfCell(GridBase grid, Cell cell)
    {
      foreach (GridView view in (CollectionBase) grid.Views)
      {
        if (view.ViewableCells.Contains(cell.Row, cell.Column))
        {
          Rectangle rectangle = view.RelativeCellBounds(cell);
          Point p = new Point(rectangle.X + rectangle.Width - 1, rectangle.Y + rectangle.Height / 2);
          return view.Window.RelativizePointToParent(p);
        }
      }
      return Point.Empty;
    }

    public static Point GetMiddleOfCell(GridBase grid, Cell cell)
    {
      foreach (GridView view in (CollectionBase) grid.Views)
      {
        if (view.ViewableCells.Contains(cell.Row, cell.Column))
        {
          Rectangle rectangle = view.RelativeCellBounds(cell);
          Point p = new Point(rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2);
          return view.Window.RelativizePointToParent(p);
        }
      }
      return Point.Empty;
    }

    public static void PushClick(GridBase grid, Cell cell, MouseButtons button, Keys modifiers)
    {
      Point middleOfCell = InputTestUtils.GetMiddleOfCell(grid, cell);
      InputTestUtils.PushClick(grid, middleOfCell, button, modifiers);
    }

    public static void PushDoubleClick(
      GridBase grid,
      Cell cell,
      MouseButtons button,
      Keys modifiers)
    {
      Point middleOfCell = InputTestUtils.GetMiddleOfCell(grid, cell);
      InputTestUtils.PushDoubleClick(grid, middleOfCell, button, modifiers);
    }

    public static void PushClick(GridBase grid, Point point, MouseButtons button, Keys modifiers)
    {
      grid.InputHandler.OnMouseMove(point, button, modifiers);
      grid.InputHandler.OnMouseDown(point, button, modifiers);
      grid.InputHandler.OnMouseUp(point, button, modifiers);
      grid.InputHandler.OnClick(point, button, modifiers);
    }

    public static void PushDoubleClick(
      GridBase grid,
      Point point,
      MouseButtons button,
      Keys modifiers)
    {
      grid.InputHandler.OnMouseMove(point, button, modifiers);
      grid.InputHandler.OnMouseDown(point, button, modifiers);
      grid.InputHandler.OnMouseUp(point, button, modifiers);
      grid.InputHandler.OnClick(point, button, modifiers);
      grid.InputHandler.OnMouseDown(point, button, modifiers);
      grid.InputHandler.OnMouseUp(point, button, modifiers);
      grid.InputHandler.OnDoubleClick(point, button, modifiers);
    }

    public static void PushKey(GridBase grid, Keys key, Keys modifiers)
    {
      grid.InputHandler.OnKeyDown(key, modifiers);
      grid.InputHandler.OnKeyUp(key, modifiers);
    }

    public static void PushKey(GridBase grid, Keys key, char keyChar, Keys modifiers)
    {
      grid.InputHandler.OnKeyDown(key, modifiers);
      grid.InputHandler.OnKeyPress(keyChar, modifiers);
      grid.InputHandler.OnKeyUp(key, modifiers);
    }
  }
}
