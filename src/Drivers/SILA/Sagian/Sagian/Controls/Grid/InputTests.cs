
// Type: Sagian.Controls.Grid.InputTests




using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sagian.Controls.Grid
{
  [TestOwner("CRF")]
  public class InputTests : TestSet
  {
    private Cell ButtonClickedOn = (Cell) null;
    private Cell CheckBoxClickedOn = (Cell) null;

    protected static CellTemplate CreateTemplate(GridCore core, CellRenderer renderer) => new CellTemplate(core.DefaultTemplate)
    {
      Renderer = renderer
    };

    protected static GridBase CreateGrid() => InputTests.CreateGrid(new Size(640, 480));

    protected static GridBase CreateGrid(Size size)
    {
      GridBase grid = new GridBase()
      {
        Core = {
          HasColumnHeader = true,
          HasRowHeader = true,
          RowCount = 10,
          ColumnCount = 25
        }
      };
      grid.Core.ColumnTemplates[1] = InputTests.CreateTemplate(grid.Core, CellRenderer.Default);
      grid.Core.ColumnTemplates[2] = InputTests.CreateTemplate(grid.Core, (CellRenderer) StaticCellRenderer.Default);
      grid.Core.ColumnTemplates[3] = InputTests.CreateTemplate(grid.Core, (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[4]
      {
        "foo",
        "bar",
        "baz",
        "a really really long string!"
      }), true, true, CellButtonStyle.System));
      grid.Core.ColumnTemplates[4] = InputTests.CreateTemplate(grid.Core, (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[4]
      {
        "foo",
        "bar",
        "baz",
        "a really really long string!"
      }), false, false, CellButtonStyle.System, false));
      grid.Core.ColumnTemplates[5] = InputTests.CreateTemplate(grid.Core, (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[4]
      {
        "foo",
        "bar",
        "baz",
        "a really really long string!"
      }), false, false, CellButtonStyle.System, true));
      grid.Core.ColumnTemplates[6] = InputTests.CreateTemplate(grid.Core, (CellRenderer) new CellCheckBoxRenderer(false));
      grid.Core.ColumnTemplates[7] = InputTests.CreateTemplate(grid.Core, (CellRenderer) new CellButtonRenderer(CellButtonStyle.System));
      grid.Size = size;
      grid.Core.ActiveCell = grid.Core.Cells[1, 1];
      return grid;
    }

    public void TestArrowKeys()
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        for (int index = 0; index <= grid.Core.ColumnCount + 1; ++index)
          InputTestUtils.PushKey(grid, Keys.Right, Keys.None);
        TestSet.Assert(grid.Core.ActiveCell.Row == 1);
        TestSet.Assert(grid.Core.ActiveCell.Column == grid.Columns.Count - 1);
        for (int index = 0; index <= grid.Core.RowCount + 1; ++index)
          InputTestUtils.PushKey(grid, Keys.Down, Keys.None);
        TestSet.Assert(grid.Core.ActiveCell.Row == grid.Rows.Count - 1);
        TestSet.Assert(grid.Core.ActiveCell.Column == grid.Columns.Count - 1);
        for (int index = 0; index <= grid.Core.ColumnCount + 1; ++index)
          InputTestUtils.PushKey(grid, Keys.Left, Keys.None);
        for (int index = 0; index <= grid.Core.RowCount + 1; ++index)
          InputTestUtils.PushKey(grid, Keys.Up, Keys.None);
        TestSet.Assert(grid.Core.ActiveCell.Row == 1);
        TestSet.Assert(grid.Core.ActiveCell.Column == 1);
        InputTestUtils.PushKey(grid, Keys.Right, Keys.Control);
        TestSet.Assert(grid.Core.ActiveCell.Row == 1);
        TestSet.Assert(grid.Core.ActiveCell.Column == grid.Columns.Count - 1);
        InputTestUtils.PushKey(grid, Keys.Down, Keys.Control);
        TestSet.Assert(grid.Core.ActiveCell.Row == grid.Rows.Count - 1);
        TestSet.Assert(grid.Core.ActiveCell.Column == grid.Columns.Count - 1);
        InputTestUtils.PushKey(grid, Keys.Left, Keys.Shift | Keys.Control);
        InputTestUtils.PushKey(grid, Keys.Up, Keys.Shift | Keys.Control);
        TestSet.Assert(grid.Core.ActiveCell.Row == grid.Rows.Count - 1);
        TestSet.Assert(grid.Core.ActiveCell.Column == grid.Columns.Count - 1);
        TestSet.Assert(grid.Core.Selection.Row == 1);
        TestSet.Assert(grid.Core.Selection.Column == 1);
        TestSet.Assert(grid.Core.Selection.RowCount == grid.Core.RowCount - 1);
        TestSet.Assert(grid.Core.Selection.ColumnCount == grid.Core.ColumnCount - 1);
      }
    }

    [Test(new object[] {false, false})]
    [Test(new object[] {true, true})]
    [Test(new object[] {true, false})]
    [Test(new object[] {false, true})]
    public void TestClickToActivateCell(bool allowLeft, bool allowRight)
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.InputHandler.MouseButtonsThatChangeActiveCell = (MouseButtons) ((allowLeft ? 1048576 : 0) | (allowRight ? 2097152 : 0));
        grid.Core.ActiveCell = grid.Core.Cells[1, 1];
        InputTestUtils.PushClick(grid, grid.Core.Cells[2, 2], MouseButtons.Left, Keys.None);
        if (allowLeft)
          TestSet.Assert(grid.Core.ActiveCell.Row == 2 && grid.Core.ActiveCell.Column == 2);
        else
          TestSet.Assert(grid.Core.ActiveCell.Row == 1 && grid.Core.ActiveCell.Column == 1);
        grid.Core.ActiveCell = grid.Core.Cells[1, 1];
        InputTestUtils.PushClick(grid, grid.Core.Cells[2, 2], MouseButtons.Right, Keys.None);
        if (allowRight)
          TestSet.Assert(grid.Core.ActiveCell.Row == 2 && grid.Core.ActiveCell.Column == 2);
        else
          TestSet.Assert(grid.Core.ActiveCell.Row == 1 && grid.Core.ActiveCell.Column == 1);
        grid.Core.ActiveCell = grid.Core.Cells[1, 1];
        InputTestUtils.PushClick(grid, grid.Core.Cells[0, 0], MouseButtons.Left, Keys.None);
        TestSet.Assert(grid.Core.ActiveCell.Row == 1 && grid.Core.ActiveCell.Column == 1);
        grid.Core.ActiveCell = grid.Core.Cells[1, 1];
        InputTestUtils.PushClick(grid, grid.Core.Cells[0, 0], MouseButtons.Right, Keys.None);
        TestSet.Assert(grid.Core.ActiveCell.Row == 1 && grid.Core.ActiveCell.Column == 1);
      }
    }

    [Test(new object[] {false})]
    [Test(new object[] {true})]
    public void TestClickAndDrag(bool dragFocusInsteadOfAnchor)
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.InputHandler.DragSelectBehavior = !dragFocusInsteadOfAnchor ? DragSelectBehavior.MoveSelectionAnchor : DragSelectBehavior.MoveFocus;
        Point middleOfCell1 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[1, 1]);
        Point middleOfCell2 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[2, 2]);
        grid.InputHandler.OnMouseMove(middleOfCell1, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell1, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseMove(middleOfCell2, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(middleOfCell2, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnClick(middleOfCell2, MouseButtons.Left, Keys.None);
        TestSet.Assert(grid.Core.Selection.Row == 1);
        TestSet.Assert(grid.Core.Selection.Column == 1);
        TestSet.Assert(grid.Core.Selection.RowCount == 2);
        TestSet.Assert(grid.Core.Selection.ColumnCount == 2);
        if (dragFocusInsteadOfAnchor)
        {
          TestSet.Assert(grid.Core.ActiveCell.Row == 2);
          TestSet.Assert(grid.Core.ActiveCell.Column == 2);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Row == 1);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Column == 1);
        }
        else
        {
          TestSet.Assert(grid.Core.ActiveCell.Row == 1);
          TestSet.Assert(grid.Core.ActiveCell.Column == 1);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Row == 2);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Column == 2);
        }
        Point p = new Point(middleOfCell2.X, -100);
        grid.InputHandler.OnMouseMove(middleOfCell2, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell2, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        TestSet.Assert(grid.Core.Selection.Row == 1);
        TestSet.Assert(grid.Core.Selection.Column == 2);
        TestSet.Assert(grid.Core.Selection.RowCount == 2);
        TestSet.Assert(grid.Core.Selection.ColumnCount == 1);
        if (dragFocusInsteadOfAnchor)
        {
          TestSet.Assert(grid.Core.ActiveCell.Row == 1);
          TestSet.Assert(grid.Core.ActiveCell.Column == 2);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Row == 2);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Column == 2);
        }
        else
        {
          TestSet.Assert(grid.Core.ActiveCell.Row == 2);
          TestSet.Assert(grid.Core.ActiveCell.Column == 2);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Row == 1);
          TestSet.Assert(grid.Core.CellSelectionAnchor.Column == 2);
        }
      }
    }

    [Test(new object[] {false, true})]
    [Test(new object[] {false, false})]
    [Test(new object[] {true, true})]
    [Test(new object[] {true, false})]
    public void TestDragToResizeCells(bool allowResizeRows, bool allowResizeColumns)
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.Core.CanResizeColumns = allowResizeColumns;
        grid.Core.CanResizeRows = allowResizeRows;
        int width = grid.Columns[3].Width;
        grid.Core.SelectionStyle = SelectionStyle.All;
        Point p = InputTestUtils.GetRightEdgeOfCell(grid, grid.Cells[0, 3]);
        grid.InputHandler.OnMouseMove(p, MouseButtons.None, Keys.None);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        TestSet.Assert(grid.Columns[3].Width == width);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        p = new Point(p.X - 10, p.Y);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        if (allowResizeColumns)
          TestSet.Assert(Math.Abs(grid.Columns[3].Width - (width - 10)) <= 1);
        else
          TestSet.Assert(grid.Columns[3].Width == width);
        p = InputTestUtils.GetRightEdgeOfCell(grid, grid.Cells[0, 3]);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        p = new Point(p.X - 500, p.Y);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        if (allowResizeColumns)
          TestSet.Assert(grid.Columns[3].Width == grid.Columns[3].MinWidth);
        else
          TestSet.Assert(grid.Columns[3].Width == width);
        int num = 40;
        grid.Rows[3].Height = num;
        p = InputTestUtils.GetBottomEdgeOfCell(grid, grid.Cells[3, 0]);
        grid.InputHandler.OnMouseMove(p, MouseButtons.None, Keys.None);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        p = new Point(p.X, p.Y - 10);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        if (allowResizeRows)
          TestSet.Assert(Math.Abs(grid.Rows[3].Height - (num - 10)) <= 1);
        else
          TestSet.Assert(grid.Rows[3].Height == num);
        p = InputTestUtils.GetBottomEdgeOfCell(grid, grid.Cells[3, 0]);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        p = new Point(p.X, p.Y - 500);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        if (allowResizeRows)
          TestSet.Assert(grid.Rows[3].Height == grid.Rows[3].MinHeight);
        else
          TestSet.Assert(grid.Rows[3].Height == num);
        grid.Columns[3].Width = 123;
        grid.Columns[2].Selected = true;
        grid.Columns[3].Selected = true;
        p = InputTestUtils.GetRightEdgeOfCell(grid, grid.Cells[0, 3]);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        p = new Point(p.X + 10, p.Y);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        if (allowResizeColumns)
          TestSet.Assert(grid.Columns[2].Width == grid.Columns[3].Width);
        else
          TestSet.Assert(grid.Columns[2].Width != grid.Columns[3].Width);
        grid.Core.DeselectAllColumns();
        grid.Columns[2].Width = 55;
        grid.Columns[3].Width = 66;
        grid.Columns[2].Selected = true;
        grid.Columns[3].Selected = true;
        p = InputTestUtils.GetRightEdgeOfCell(grid, grid.Cells[0, 4]);
        grid.InputHandler.OnMouseDown(p, MouseButtons.Left, Keys.None);
        p = new Point(p.X + 10, p.Y);
        grid.InputHandler.OnMouseMove(p, MouseButtons.Left, Keys.None);
        grid.InputHandler.OnMouseUp(p, MouseButtons.Left, Keys.None);
        TestSet.Assert(grid.Columns[2].Width == 55);
        TestSet.Assert(grid.Columns[3].Width == 66);
      }
    }

    [Test(new object[] {true, true})]
    [Test(new object[] {false, true})]
    [Test(new object[] {true, false})]
    [Test(new object[] {false, false})]
    public void TestDoubleClickToAutoSize(bool canAutoSizeColumns, bool canAutoSizeRows)
    {
      using (GridBase grid = InputTests.CreateGrid(new Size(4000, 2000)))
      {
        grid.Core.CanAutoResizeColumns = canAutoSizeColumns;
        grid.Core.CanAutoResizeRows = canAutoSizeRows;
        grid.Core.Columns[1].Width = 10;
        grid.Core.Rows[1].Height = 10;
        for (int index1 = 1; index1 < 10; ++index1)
        {
          for (int index2 = 1; index2 < 10; ++index2)
            grid.Cells[index1, index2].Text = InputTests.CreateCellText(index1, index2);
        }
        for (int index = 1; index < 10; ++index)
        {
          int width = grid.Columns[index].Width;
          Point rightEdgeOfCell = InputTestUtils.GetRightEdgeOfCell(grid, grid.Cells[0, index]);
          InputTestUtils.PushDoubleClick(grid, rightEdgeOfCell, MouseButtons.Left, Keys.None);
          if (canAutoSizeColumns)
            TestSet.Assert(grid.Columns[index].Width > grid.Columns[index - 1].Width);
          else
            TestSet.Assert(grid.Columns[index].Width == width);
        }
        for (int index = 1; index < 10; ++index)
        {
          int height = grid.Rows[index].Height;
          Point bottomEdgeOfCell = InputTestUtils.GetBottomEdgeOfCell(grid, grid.Cells[index, 0]);
          InputTestUtils.PushDoubleClick(grid, bottomEdgeOfCell, MouseButtons.Left, Keys.None);
          if (canAutoSizeRows)
            TestSet.Assert(grid.Rows[index].Height >= grid.Rows[index - 1].Height);
          else
            TestSet.Assert(grid.Rows[index].Height == height);
        }
      }
    }

    private static string CreateCellText(int r, int c)
    {
      StringBuilder stringBuilder = new StringBuilder();
      for (int index1 = 0; index1 < r; ++index1)
      {
        for (int index2 = 0; index2 < c; ++index2)
          stringBuilder.Append("aaaaabbbbbccccc ");
        if (index1 != r - 1)
          stringBuilder.Append(Environment.NewLine);
      }
      return stringBuilder.ToString();
    }

    [Test(new object[] {MouseButtons.Right})]
    [Test(new object[] {MouseButtons.Left})]
    public void TestHeaderSelection(MouseButtons button)
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.Core.SelectionStyle = SelectionStyle.All;
        grid.InputHandler.MouseButtonsThatChangeActiveCell = button;
        InputTestUtils.PushClick(grid, grid.Core.Cells[0, 0], button, Keys.None);
        TestSet.Assert(grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == new Range(0, 0, grid.Rows.Count, grid.Columns.Count));
        InputTestUtils.PushClick(grid, grid.Core.Cells[0, 3], button, Keys.None);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForColumn(3));
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(column.Index == 3 && column.Selected || column.Index != 3 && !column.Selected);
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(!row.Selected);
        InputTestUtils.PushClick(grid, grid.Core.Cells[2, 0], button, Keys.None);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForRow(2));
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(row.Index == 2 && row.Selected || row.Index != 2 && !row.Selected);
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(!column.Selected);
        Point middleOfCell1 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[0, 1]);
        Point p1 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[0, 3]);
        grid.InputHandler.OnMouseMove(middleOfCell1, button, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell1, button, Keys.None);
        grid.InputHandler.OnMouseMove(p1, button, Keys.None);
        grid.InputHandler.OnMouseUp(p1, button, Keys.None);
        grid.InputHandler.OnClick(p1, button, Keys.None);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForColumns(1, 3));
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(column.Index >= 1 && column.Index <= 3 && column.Selected || (column.Index < 1 || column.Index > 3) && !column.Selected);
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(!row.Selected);
        Point middleOfCell2 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[0, 3]);
        p1 = new Point(-400, middleOfCell2.Y);
        grid.InputHandler.OnMouseMove(middleOfCell2, button, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell2, button, Keys.None);
        grid.InputHandler.OnMouseMove(p1, button, Keys.None);
        grid.InputHandler.OnMouseUp(p1, button, Keys.None);
        grid.InputHandler.OnClick(p1, button, Keys.None);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForColumns(1, 3));
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(column.Index >= 1 && column.Index <= 3 && column.Selected || (column.Index < 1 || column.Index > 3) && !column.Selected);
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(!row.Selected);
        Point middleOfCell3 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[1, 0]);
        Point p2 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[3, 0]);
        grid.InputHandler.OnMouseMove(middleOfCell3, button, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell3, button, Keys.None);
        grid.InputHandler.OnMouseMove(p2, button, Keys.None);
        grid.InputHandler.OnMouseUp(p2, button, Keys.None);
        grid.InputHandler.OnClick(p2, button, Keys.None);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForRows(1, 3));
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(row.Index >= 1 && row.Index <= 3 && row.Selected || (row.Index < 1 || row.Index > 3) && !row.Selected);
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(!column.Selected);
        Point middleOfCell4 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[3, 0]);
        p2 = new Point(middleOfCell4.X, -400);
        grid.InputHandler.OnMouseMove(middleOfCell4, button, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell4, button, Keys.None);
        grid.InputHandler.OnMouseMove(p2, button, Keys.None);
        grid.InputHandler.OnMouseUp(p2, button, Keys.None);
        grid.InputHandler.OnClick(p2, button, Keys.None);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForRows(1, 3));
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(row.Index >= 1 && row.Index <= 3 && row.Selected || (row.Index < 1 || row.Index > 3) && !row.Selected);
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(!column.Selected);
        Point middleOfCell5 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[0, 1]);
        Point middleOfCell6 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[0, 3]);
        grid.InputHandler.OnMouseMove(middleOfCell5, button, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell5, button, Keys.None);
        grid.InputHandler.OnMouseMove(middleOfCell6, button, Keys.None);
        grid.InputHandler.OnMouseUp(middleOfCell6, button, Keys.None);
        grid.InputHandler.OnClick(middleOfCell6, button, Keys.None);
        InputTestUtils.PushClick(grid, grid.Cells[0, 4], button, Keys.Shift);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForColumns(1, 4));
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(column.Index >= 1 && column.Index <= 4 && column.Selected || (column.Index < 1 || column.Index > 4) && !column.Selected);
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(!row.Selected);
        Point middleOfCell7 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[1, 0]);
        Point middleOfCell8 = InputTestUtils.GetMiddleOfCell(grid, grid.Cells[3, 0]);
        grid.InputHandler.OnMouseMove(middleOfCell7, button, Keys.None);
        grid.InputHandler.OnMouseDown(middleOfCell7, button, Keys.None);
        grid.InputHandler.OnMouseMove(middleOfCell8, button, Keys.None);
        grid.InputHandler.OnMouseUp(middleOfCell8, button, Keys.None);
        grid.InputHandler.OnClick(middleOfCell8, button, Keys.None);
        InputTestUtils.PushClick(grid, grid.Cells[4, 0], button, Keys.Shift);
        TestSet.Assert(!grid.Core.WholeGridSelected);
        TestSet.Assert(grid.Core.Selection == grid.Core.GetRangeForRows(1, 4));
        foreach (GridRowInfo row in (CollectionBase) grid.Rows)
          TestSet.Assert(row.Index >= 1 && row.Index <= 4 && row.Selected || (row.Index < 1 || row.Index > 4) && !row.Selected);
        foreach (GridColumnInfo column in (CollectionBase) grid.Columns)
          TestSet.Assert(!column.Selected);
      }
    }

    public void TestCellButtonMouseInput()
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.Cells[2, 2].Renderer = (CellRenderer) new CellButtonRenderer(CellButtonStyle.System);
        grid.Core.CellButtonClicked += new CellEventHandler(this.Core_CellButtonClicked);
        this.ButtonClickedOn = (Cell) null;
        InputTestUtils.PushClick(grid, grid.Cells[2, 2], MouseButtons.Left, Keys.None);
        TestSet.Assert(this.ButtonClickedOn == grid.Cells[2, 2]);
        TestSet.Assert(grid.Core.ActiveCell != grid.Cells[2, 2]);
        this.ButtonClickedOn = (Cell) null;
        InputTestUtils.PushClick(grid, grid.Cells[2, 2], MouseButtons.Right, Keys.None);
        TestSet.Assert(this.ButtonClickedOn == (Cell) null);
      }
    }

    public void TestCellButtonKeyboardInput()
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.Core.CellButtonClicked += new CellEventHandler(this.Core_CellButtonClicked);
        grid.Cells[2, 2].Renderer = (CellRenderer) new CellButtonRenderer(CellButtonStyle.System);
        grid.Core.ActiveCell = grid.Cells[2, 2];
        this.ButtonClickedOn = (Cell) null;
        InputTestUtils.PushKey(grid, Keys.Space, Keys.None);
        TestSet.Assert(this.ButtonClickedOn == grid.Cells[2, 2]);
      }
    }

    private void Core_CellButtonClicked(object sender, CellEventArgs e) => this.ButtonClickedOn = e.Cell;

    public void TestCellCheckBoxMouseInput()
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        this.CheckBoxClickedOn = (Cell) null;
        grid.Core.CellCheckStateChanged += new CellEventHandler(this.Core_CellCheckStateChanged);
        grid.Cells[2, 2].Renderer = (CellRenderer) new CellCheckBoxRenderer(false);
        grid.Cells[3, 3].Renderer = (CellRenderer) new CellCheckBoxRenderer(true);
        TestSet.Assert(grid.Cells[2, 2].CheckState == CheckState.Unchecked);
        TestSet.Assert(grid.Cells[3, 3].CheckState == CheckState.Unchecked);
        InputTestUtils.PushClick(grid, grid.Cells[2, 2], MouseButtons.Left, Keys.None);
        TestSet.Assert(this.CheckBoxClickedOn == (Cell) null);
        InputTestUtils.PushClick(grid, grid.Cells[2, 2], MouseButtons.Left, Keys.None);
        TestSet.Assert(this.CheckBoxClickedOn == grid.Cells[2, 2]);
        TestSet.Assert(grid.Cells[2, 2].CheckState == CheckState.Checked);
        InputTestUtils.PushClick(grid, grid.Cells[3, 3], MouseButtons.Left, Keys.None);
        InputTestUtils.PushClick(grid, grid.Cells[3, 3], MouseButtons.Left, Keys.None);
        TestSet.Assert(this.CheckBoxClickedOn == grid.Cells[3, 3]);
        TestSet.Assert(grid.Cells[3, 3].CheckState == CheckState.Indeterminate);
        InputTestUtils.PushClick(grid, grid.Cells[3, 3], MouseButtons.Left, Keys.None);
        TestSet.Assert(grid.Cells[3, 3].CheckState == CheckState.Checked);
      }
    }

    public void TestCellCheckBoxKeyboardInput()
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        this.CheckBoxClickedOn = (Cell) null;
        grid.Core.CellCheckStateChanged += new CellEventHandler(this.Core_CellCheckStateChanged);
        grid.Cells[2, 2].Renderer = (CellRenderer) new CellCheckBoxRenderer(false);
        grid.Cells[3, 3].Renderer = (CellRenderer) new CellCheckBoxRenderer(true);
        TestSet.Assert(grid.Cells[2, 2].CheckState == CheckState.Unchecked);
        TestSet.Assert(grid.Cells[3, 3].CheckState == CheckState.Unchecked);
        grid.Core.ActiveCell = grid.Cells[2, 2];
        InputTestUtils.PushKey(grid, Keys.Space, Keys.None);
        TestSet.Assert(grid.Cells[2, 2].CheckState == CheckState.Checked);
        TestSet.Assert(this.CheckBoxClickedOn == grid.Cells[2, 2]);
        grid.Core.ActiveCell = grid.Cells[3, 3];
        InputTestUtils.PushKey(grid, Keys.Space, Keys.None);
        TestSet.Assert(grid.Cells[3, 3].CheckState == CheckState.Indeterminate);
        TestSet.Assert(this.CheckBoxClickedOn == grid.Cells[3, 3]);
        InputTestUtils.PushKey(grid, Keys.Space, Keys.None);
        TestSet.Assert(grid.Cells[3, 3].CheckState == CheckState.Checked);
      }
    }

    private void Core_CellCheckStateChanged(object sender, CellEventArgs e) => this.CheckBoxClickedOn = e.Cell;

    [Test(new object[] {EditCellFlags.None})]
    [Test(new object[] {EditCellFlags.F2})]
    [Test(new object[] {EditCellFlags.SingleClick})]
    [Test(new object[] {EditCellFlags.Default})]
    [Test(new object[] {EditCellFlags.SingleClick | EditCellFlags.DoubleClick})]
    [Test(new object[] {EditCellFlags.DoubleClick})]
    [Test(new object[] {EditCellFlags.Typing})]
    public void TestEditConditions(EditCellFlags flags)
    {
      using (GridBase grid = InputTests.CreateGrid())
      {
        grid.InputHandler.EditCellFlags = flags;
        grid.InputHandler.MouseButtonsThatChangeActiveCell = MouseButtons.Left;
        InputTestUtils.PushKey(grid, Keys.A, 'a', Keys.None);
        if ((flags & EditCellFlags.Typing) != EditCellFlags.None)
        {
          TestSet.Assert(grid.ActiveView.PerformingInPlaceEdit);
          TestSet.Assert(grid.Core.ActiveCell.ActiveText == "a");
        }
        else
        {
          TestSet.Assert(!grid.ActiveView.PerformingInPlaceEdit);
          TestSet.Assert(grid.Core.ActiveCell.ActiveText == "");
        }
        grid.EndInPlaceEdit(false);
        TestSet.Assert(grid.Core.ActiveCell.Text == "");
        InputTestUtils.PushClick(grid, grid.Core.ActiveCell, MouseButtons.Left, Keys.None);
        if ((flags & EditCellFlags.SingleClick) != EditCellFlags.None)
          TestSet.Assert(grid.ActiveView.PerformingInPlaceEdit);
        else
          TestSet.Assert(!grid.ActiveView.PerformingInPlaceEdit);
        grid.EndInPlaceEdit(false);
        InputTestUtils.PushClick(grid, grid.Core.ActiveCell, MouseButtons.Right, Keys.None);
        TestSet.Assert(!grid.ActiveView.PerformingInPlaceEdit);
        grid.EndInPlaceEdit(false);
        InputTestUtils.PushDoubleClick(grid, grid.Core.ActiveCell, MouseButtons.Left, Keys.None);
        if ((flags & EditCellFlags.DoubleClick) != EditCellFlags.None || (flags & EditCellFlags.SingleClick) != EditCellFlags.None)
          TestSet.Assert(grid.ActiveView.PerformingInPlaceEdit);
        else
          TestSet.Assert(!grid.ActiveView.PerformingInPlaceEdit);
        grid.EndInPlaceEdit(false);
        InputTestUtils.PushDoubleClick(grid, grid.Core.ActiveCell, MouseButtons.Right, Keys.None);
        TestSet.Assert(!grid.ActiveView.PerformingInPlaceEdit);
        grid.EndInPlaceEdit(false);
        InputTestUtils.PushKey(grid, Keys.F2, Keys.None);
        if ((flags & EditCellFlags.F2) != EditCellFlags.None)
          TestSet.Assert(grid.ActiveView.PerformingInPlaceEdit);
        else
          TestSet.Assert(!grid.ActiveView.PerformingInPlaceEdit);
      }
    }
  }
}
