
// Type: Sagian.Controls.Grid.DefaultCellTemplates




using System.Drawing;
using System.Drawing.Drawing2D;

namespace Sagian.Controls.Grid
{
  public class DefaultCellTemplates
  {
    private static CellTemplateCollection _Templates = (CellTemplateCollection) null;
    public static readonly string TableHeaderName = "TableHeader";
    public static readonly string RowHeaderName = "RowHeader";
    public static readonly string ColumnHeaderName = "ColumnHeader";
    public static readonly string DefaultName = "Default";

    public static CellTemplateCollection Templates
    {
      get
      {
        if (DefaultCellTemplates._Templates == null)
          DefaultCellTemplates._Templates = DefaultCellTemplates.BuildTemplates();
        return DefaultCellTemplates._Templates;
      }
    }

    public static CellTemplateCollection BuildTemplates()
    {
      CellTemplateCollection templates = new CellTemplateCollection();
      templates.AllowDuplicateNames = false;
      DefaultCellTemplates.BuildTemplates(templates);
      return templates;
    }

    public static void BuildTemplates(CellTemplateCollection templates)
    {
      templates.AllowDuplicateNames = false;
      if (!templates.Contains("Default"))
        templates.Add(new CellTemplate("Default")
        {
          Renderer = CellRenderer.Default,
          Format = {
            ShouldCacheStringFormat = true
          }
        });
      if (!templates.Contains("TableHeader"))
      {
        CellTemplate template = new CellTemplate("TableHeader")
        {
          Renderer = (CellRenderer) CellHeaderRenderer.TableHeader,
          Format = {
            Background = {
              Color1 = Color.FromArgb(238, 234, 216),
              Color2 = Color.FromArgb(203, 199, 184),
              GradientMode = LinearGradientMode.ForwardDiagonal
            },
            VerticalAlignment = CellVerticalAlignment.Center,
            HorizontalAlignment = CellHorizontalAlignment.Center,
            Appearance = CellAppearance.Raised,
            Border = CellBorder.None,
            ReadOnly = true
          }
        };
        template.Format.Font = new Font(template.Format.Font, FontStyle.Bold);
        template.Format.ShouldCacheStringFormat = true;
        templates.Add(template);
      }
      if (!templates.Contains("RowHeader"))
      {
        CellTemplate template = new CellTemplate("RowHeader")
        {
          Renderer = (CellRenderer) CellHeaderRenderer.RowHeader,
          Format = {
            Background = {
              Color1 = Color.FromArgb(238, 234, 216),
              Color2 = Color.FromArgb(203, 199, 184),
              GradientMode = LinearGradientMode.Horizontal
            },
            VerticalAlignment = CellVerticalAlignment.Center,
            HorizontalAlignment = CellHorizontalAlignment.Center,
            Appearance = CellAppearance.Raised,
            Border = CellBorder.None,
            ReadOnly = true
          }
        };
        template.Format.Font = new Font(template.Format.Font, FontStyle.Bold);
        template.Format.ShouldCacheStringFormat = true;
        templates.Add(template);
      }
      if (!templates.Contains("ColumnHeader"))
      {
        CellTemplate template = new CellTemplate("ColumnHeader")
        {
          Renderer = (CellRenderer) CellHeaderRenderer.ColumnHeader,
          Format = {
            Background = {
              Color1 = Color.FromArgb(238, 234, 216),
              Color2 = Color.FromArgb(203, 199, 184),
              GradientMode = LinearGradientMode.Vertical
            },
            VerticalAlignment = CellVerticalAlignment.Center,
            HorizontalAlignment = CellHorizontalAlignment.Center,
            Appearance = CellAppearance.Raised,
            Border = CellBorder.None,
            ReadOnly = true
          }
        };
        template.Format.Font = new Font(template.Format.Font, FontStyle.Bold);
        template.Format.ShouldCacheStringFormat = true;
        templates.Add(template);
      }
      templates["RowHeader"].TextAssigner = new CellTextFunction(DefaultCellTemplates.GetCellTextFromRow);
      templates["ColumnHeader"].TextAssigner = new CellTextFunction(DefaultCellTemplates.GetCellTextFromColumn);
    }

    public static string GetCellTextFromRow(Cell cell) => cell.Core.HasColumnHeader ? cell.Row.ToString() : (cell.Row + 1).ToString();

    public static string GetCellTextFromColumn(Cell cell) => DefaultCellTemplates.GetCellTextFromColumn(cell, !cell.Core.HasRowHeader);

    public static string GetCellTextFromColumn(Cell cell, bool startAtZero)
    {
      int x = cell.Column + (startAtZero ? 1 : 0);
      if (x < 27)
        return DefaultCellTemplates.AsciiIntToUppercaseLetter(x).ToString();
      string cellTextFromColumn = "";
      for (; x > 0; x = (x - 1) / 26)
        cellTextFromColumn = DefaultCellTemplates.AsciiIntToUppercaseLetter((x - 1) % 26 + 1).ToString() + cellTextFromColumn;
      return cellTextFromColumn;
    }

    private static char AsciiIntToUppercaseLetter(int x) => (char) (65 + (x - 1));
  }
}
