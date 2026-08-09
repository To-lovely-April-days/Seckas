
// Type: Sagian.Controls.Grid.CellTemplateTests




using Sagian.TestingFramework;
using System.Drawing;

namespace Sagian.Controls.Grid
{
  internal class CellTemplateTests : TestSet
  {
    public void TestHeaderTemplateInstantiation()
    {
      GridCore gridCore = new GridCore();
      gridCore.RowCount = 10;
      gridCore.ColumnCount = 10;
      gridCore.RowHeaderTemplate.Renderer = (CellRenderer) StaticCellRenderer.Default;
      gridCore.RowHeaderTemplate.Format.Background = new CellBackground(Color.Red);
      gridCore.RowHeaderTemplate.Validator = (CellValidator) new IntegerCellValidator();
      gridCore.RowHeaderTemplate.TextAssigner = new CellTextFunction(this.RowHeaderTextFunction);
      gridCore.ColumnHeaderTemplate.Renderer = (CellRenderer) CellComboBoxRenderer.Default;
      gridCore.ColumnHeaderTemplate.Format.Background = new CellBackground(Color.Blue);
      gridCore.ColumnHeaderTemplate.Validator = (CellValidator) new DecimalCellValidator();
      gridCore.ColumnHeaderTemplate.TextAssigner = new CellTextFunction(this.ColumnHeaderTextFunction);
      gridCore.TableHeaderTemplate.Renderer = (CellRenderer) CellButtonRenderer.Default;
      gridCore.TableHeaderTemplate.Format.Background = new CellBackground(Color.Green);
      gridCore.TableHeaderTemplate.Validator = (CellValidator) new DoubleCellValidator();
      gridCore.TableHeaderTemplate.TextAssigner = new CellTextFunction(this.TableHeaderTextFunction);
      TestSet.Assert(gridCore.Cells[4, 0].Renderer is StaticCellRenderer);
      TestSet.Assert(gridCore.Cells[4, 0].Background.Color1 == Color.Red);
      TestSet.Assert(gridCore.Cells[4, 0].Validator is IntegerCellValidator);
      TestSet.Assert(gridCore.Cells[4, 0].Text == "RowHeader_4_0");
      TestSet.Assert(gridCore.Cells[0, 4].Renderer is CellComboBoxRenderer);
      TestSet.Assert(gridCore.Cells[0, 4].Background.Color1 == Color.Blue);
      TestSet.Assert(gridCore.Cells[0, 4].Validator is DecimalCellValidator);
      TestSet.Assert(gridCore.Cells[0, 4].Text == "ColumnHeader_0_4");
      TestSet.Assert(gridCore.Cells[0, 0].Renderer is CellButtonRenderer);
      TestSet.Assert(gridCore.Cells[0, 0].Background.Color1 == Color.Green);
      TestSet.Assert(gridCore.Cells[0, 0].Validator is DoubleCellValidator);
      TestSet.Assert(gridCore.Cells[0, 0].Text == "TableHeader_0_0");
      gridCore.Cells[4, 0].Text = "foo";
      gridCore.Cells[0, 4].Text = "bar";
      gridCore.Cells[0, 0].Text = "baz";
      TestSet.Assert(gridCore.Cells[4, 0].Renderer is StaticCellRenderer);
      TestSet.Assert(gridCore.Cells[4, 0].Background.Color1 == Color.Red);
      TestSet.Assert(gridCore.Cells[4, 0].Validator is IntegerCellValidator);
      TestSet.Assert(gridCore.Cells[0, 4].Renderer is CellComboBoxRenderer);
      TestSet.Assert(gridCore.Cells[0, 4].Background.Color1 == Color.Blue);
      TestSet.Assert(gridCore.Cells[0, 4].Validator is DecimalCellValidator);
      TestSet.Assert(gridCore.Cells[0, 0].Renderer is CellButtonRenderer);
      TestSet.Assert(gridCore.Cells[0, 0].Background.Color1 == Color.Green);
      TestSet.Assert(gridCore.Cells[0, 0].Validator is DoubleCellValidator);
    }

    private string RowHeaderTextFunction(Cell cell) => string.Format("RowHeader_{0}_{1}", (object) cell.Row, (object) cell.Column);

    private string ColumnHeaderTextFunction(Cell cell) => string.Format("ColumnHeader_{0}_{1}", (object) cell.Row, (object) cell.Column);

    private string TableHeaderTextFunction(Cell cell) => string.Format("TableHeader_{0}_{1}", (object) cell.Row, (object) cell.Column);

    public void TestRowTemplates()
    {
      GridCore gridCore = new GridCore()
      {
        RowCount = 10,
        ColumnCount = 10,
        DefaultTemplate = {
          Format = {
            Background = new CellBackground(Color.Purple),
            VerticalAlignment = CellVerticalAlignment.Bottom
          },
          Renderer = (CellRenderer) CellTextBoxRenderer.Default
        }
      };
      gridCore.RowTemplates[3] = new CellTemplate(gridCore.DefaultTemplate);
      gridCore.RowTemplates[3].Format.Background = new CellBackground(Color.Green);
      gridCore.RowTemplates[3].Renderer = (CellRenderer) StaticCellRenderer.Default;
      gridCore.RowTemplates[4] = new CellTemplate(gridCore.DefaultTemplate);
      gridCore.RowTemplates[4].Format.Background = new CellBackground(Color.Yellow);
      gridCore.RowTemplates[4].Renderer = (CellRenderer) CellButtonRenderer.Default;
      TestSet.Assert(gridCore.Cells[2, 1].Background.Color1 == Color.Purple);
      TestSet.Assert(gridCore.Cells[2, 1].VerticalAlignment == CellVerticalAlignment.Bottom);
      TestSet.Assert(gridCore.Cells[2, 1].Renderer is CellTextBoxRenderer);
      TestSet.Assert(gridCore.Cells[3, 1].Background.Color1 == Color.Green);
      TestSet.Assert(gridCore.Cells[3, 1].VerticalAlignment == CellVerticalAlignment.Bottom);
      TestSet.Assert(gridCore.Cells[3, 1].Renderer is StaticCellRenderer);
      TestSet.Assert(gridCore.Cells[4, 1].Background.Color1 == Color.Yellow);
      TestSet.Assert(gridCore.Cells[4, 1].VerticalAlignment == CellVerticalAlignment.Bottom);
      TestSet.Assert(gridCore.Cells[4, 1].Renderer is CellButtonRenderer);
    }

    public void TestColumnTemplates()
    {
      GridCore gridCore = new GridCore()
      {
        RowCount = 10,
        ColumnCount = 10,
        DefaultTemplate = {
          Format = {
            Background = new CellBackground(Color.Purple),
            VerticalAlignment = CellVerticalAlignment.Bottom
          },
          Renderer = (CellRenderer) CellTextBoxRenderer.Default
        }
      };
      gridCore.ColumnTemplates[3] = new CellTemplate(gridCore.DefaultTemplate);
      gridCore.ColumnTemplates[3].Format.Background = new CellBackground(Color.Green);
      gridCore.ColumnTemplates[3].Renderer = (CellRenderer) StaticCellRenderer.Default;
      gridCore.ColumnTemplates[4] = new CellTemplate(gridCore.DefaultTemplate);
      gridCore.ColumnTemplates[4].Format.Background = new CellBackground(Color.Yellow);
      gridCore.ColumnTemplates[4].Renderer = (CellRenderer) CellButtonRenderer.Default;
      TestSet.Assert(gridCore.Cells[1, 2].Background.Color1 == Color.Purple);
      TestSet.Assert(gridCore.Cells[1, 2].VerticalAlignment == CellVerticalAlignment.Bottom);
      TestSet.Assert(gridCore.Cells[1, 2].Renderer is CellTextBoxRenderer);
      TestSet.Assert(gridCore.Cells[1, 3].Background.Color1 == Color.Green);
      TestSet.Assert(gridCore.Cells[1, 3].VerticalAlignment == CellVerticalAlignment.Bottom);
      TestSet.Assert(gridCore.Cells[1, 3].Renderer is StaticCellRenderer);
      TestSet.Assert(gridCore.Cells[1, 4].Background.Color1 == Color.Yellow);
      TestSet.Assert(gridCore.Cells[1, 4].VerticalAlignment == CellVerticalAlignment.Bottom);
      TestSet.Assert(gridCore.Cells[1, 4].Renderer is CellButtonRenderer);
    }

    public void TestTemplatePrecedence()
    {
      GridCore gridCore1 = new GridCore();
      gridCore1.RowCount = 10;
      gridCore1.ColumnCount = 10;
      gridCore1.FavorRowFormatTemplates = true;
      gridCore1.RowTemplates[1] = new CellTemplate();
      gridCore1.RowTemplates[1].Format.Background = new CellBackground(Color.Red);
      gridCore1.ColumnTemplates[1] = new CellTemplate();
      gridCore1.ColumnTemplates[1].Format.Background = new CellBackground(Color.Blue);
      TestSet.Assert(gridCore1.Cells[1, 1].Background.Color1 == Color.Red);
      gridCore1.Cells[1, 1].Text = "foo";
      TestSet.Assert(gridCore1.Cells[1, 1].Background.Color1 == Color.Red);
      GridCore gridCore2 = new GridCore();
      gridCore2.RowCount = 10;
      gridCore2.ColumnCount = 10;
      gridCore2.FavorRowFormatTemplates = false;
      gridCore2.RowTemplates[1] = new CellTemplate();
      gridCore2.RowTemplates[1].Format.Background = new CellBackground(Color.Red);
      gridCore2.ColumnTemplates[1] = new CellTemplate();
      gridCore2.ColumnTemplates[1].Format.Background = new CellBackground(Color.Blue);
      TestSet.Assert(gridCore2.Cells[1, 1].Background.Color1 == Color.Blue);
      gridCore2.Cells[1, 1].Text = "foo";
      TestSet.Assert(gridCore2.Cells[1, 1].Background.Color1 == Color.Blue);
    }
  }
}
