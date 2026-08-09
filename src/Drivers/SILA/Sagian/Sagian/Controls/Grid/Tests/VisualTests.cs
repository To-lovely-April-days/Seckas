
// Type: Sagian.Controls.Grid.Tests.VisualTests




using Sagian.TestingFramework;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Utilities;

namespace Sagian.Controls.Grid.Tests
{
  [TestOwner("CRF")]
  internal class VisualTests : TestSet
  {
    public static string TestingPath => Environment.CurrentDirectory;

    protected internal override void SetupOnce()
    {
      base.SetupOnce();
      CellFormatDefaults.Active.Background = new CellBackground(Color.White);
      CellFormatDefaults.Active.TextColor = Color.Black;
      CellFormatDefaults.Active.Font = new Font("Tahoma", 8f);
    }

    protected void RunTestWithFormVisible(string testName, GridCore grid, Size size)
    {
      using (GridBase gridBase = new GridBase(grid))
      {
        gridBase.CleanupCoreWhenDisposed = false;
        gridBase.Size = size;
        gridBase.Dock = DockStyle.Fill;
        using (Form form = new Form())
        {
          form.ClientSize = size;
          form.Controls.Add((Control) gridBase);
          form.StartPosition = FormStartPosition.Manual;
          ((Control) form).Location = new Point(-1000, -1000);
          form.ShowInTaskbar = false;
          form.Visible = true;
          try
          {
            using (Bitmap bmp = ControlUtils.GrabControl((Control) gridBase))
              this.RunTest(testName, bmp);
          }
          finally
          {
            form.Visible = false;
          }
        }
      }
    }

    protected void RunTest(string testName, GridCore grid) => this.RunTest(testName, grid, new Size(640, 480));

    protected void RunTest(string testName, GridCore grid, Size size)
    {
      using (GridBase grid1 = new GridBase(grid))
      {
        grid1.CleanupCoreWhenDisposed = false;
        grid1.Size = size;
        this.RunTest(testName, grid1);
      }
    }

    protected void RunTest(string testName, GridBase grid)
    {
      using (Graphics g1 = Graphics.FromHwnd(IntPtr.Zero))
      {
        Bitmap bmp = new Bitmap(grid.Width + 5, grid.Height + 5, g1);
        using (Graphics g2 = Graphics.FromImage((Image) bmp))
          grid.DrawTo(g2, new Point(0, 0));
        this.RunTest(testName, bmp);
      }
    }

    protected void RunTest(string testName, Bitmap bmp)
    {
      string str = Path.Combine(VisualTests.TestingPath, Path.ChangeExtension(testName, ".bmp"));
      if (!File.Exists(str))
      {
        Console.WriteLine("WARNING: Grid Tests: Reference image for {0} does not exist; it will be created at {1}", (object) testName, (object) str);
        bmp.Save(str);
      }
      else
      {
        Bitmap bitmapXORResult;
        Bitmap bitmapMaskedResult;
        if (!BitmapComparer.SameImages(BitmapComparer.To32Bit((Image) bmp), BitmapComparer.To32Bit(Image.FromFile(str)), Color.White, Color.Black, out bitmapXORResult, out bitmapMaskedResult))
        {
          bitmapXORResult?.Save(Path.Combine(VisualTests.TestingPath, testName + "xor.bmp"));
          bitmapMaskedResult?.Save(Path.Combine(VisualTests.TestingPath, testName + "mask.bmp"));
          throw new Exception(string.Format("Grid Tests: {0} failed", (object) testName));
        }
      }
    }

    protected GridCore CreateCore(
      int rows,
      int columns,
      bool rowHeaders,
      bool columnHeaders)
    {
      return new GridCore()
      {
        RowCount = rows,
        ColumnCount = columns,
        HasRowHeader = rowHeaders,
        HasColumnHeader = columnHeaders
      };
    }

    public void BasicTest1() => this.RunTest("BasicTest01", this.CreateCore(10, 5, true, true));

    public void BasicTest2()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.Columns[0].Width = 25;
      core.Columns[1].Width = 200;
      core.Rows[0].Height = core.Rows[0].MinHeight;
      core.Rows[1].Height = 100;
      core.ActiveCell = core.Cells[3, 1];
      this.RunTest("BasicTest02", core);
    }

    public void BasicTest3() => this.RunTest("BasicTest03", this.CreateCore(10, 5, true, false));

    public void BasicTest4()
    {
      GridCore core = this.CreateCore(10, 5, false, true);
      core.ActiveCell = core.Cells[3, 1];
      this.RunTest("BasicTest04", core);
    }

    public void BasicTest5()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.Selection = new Range(2, 2, 2, 2);
      this.RunTest("BasicTest05", core);
    }

    public void BasicTest6()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.Rows[2].Selected = true;
      this.RunTest("BasicTest06", core);
    }

    public void BasicTest7()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.Columns[2].Selected = true;
      this.RunTest("BasicTest07", core);
    }

    public void BasicTest8()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.WholeGridSelected = true;
      this.RunTest("BasicTest08", core);
    }

    public void CellAlignmentTest()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.Cells[1, 1].Text = "top left";
      core.Cells[1, 1].VerticalAlignment = CellVerticalAlignment.Top;
      core.Cells[1, 1].HorizontalAlignment = CellHorizontalAlignment.Left;
      core.Cells[1, 2].Text = "top center";
      core.Cells[1, 2].VerticalAlignment = CellVerticalAlignment.Top;
      core.Cells[1, 2].HorizontalAlignment = CellHorizontalAlignment.Center;
      core.Cells[1, 3].Text = "top right";
      core.Cells[1, 3].VerticalAlignment = CellVerticalAlignment.Top;
      core.Cells[1, 3].HorizontalAlignment = CellHorizontalAlignment.Right;
      core.Cells[2, 1].Text = "center left";
      core.Cells[2, 1].VerticalAlignment = CellVerticalAlignment.Center;
      core.Cells[2, 1].HorizontalAlignment = CellHorizontalAlignment.Left;
      core.Cells[2, 2].Text = "center center";
      core.Cells[2, 2].VerticalAlignment = CellVerticalAlignment.Center;
      core.Cells[2, 2].HorizontalAlignment = CellHorizontalAlignment.Center;
      core.Cells[2, 3].Text = "center right";
      core.Cells[2, 3].VerticalAlignment = CellVerticalAlignment.Center;
      core.Cells[2, 3].HorizontalAlignment = CellHorizontalAlignment.Right;
      core.Cells[3, 1].Text = "bottom left";
      core.Cells[3, 1].VerticalAlignment = CellVerticalAlignment.Bottom;
      core.Cells[3, 1].HorizontalAlignment = CellHorizontalAlignment.Left;
      core.Cells[3, 2].Text = "bottom center";
      core.Cells[3, 2].VerticalAlignment = CellVerticalAlignment.Bottom;
      core.Cells[3, 2].HorizontalAlignment = CellHorizontalAlignment.Center;
      core.Cells[3, 3].Text = "bottom right";
      core.Cells[3, 3].VerticalAlignment = CellVerticalAlignment.Bottom;
      core.Cells[3, 3].HorizontalAlignment = CellHorizontalAlignment.Right;
      core.Rows[1].Height = 80;
      core.Rows[2].Height = 80;
      core.Rows[3].Height = 80;
      core.Columns[1].Width = 150;
      core.Columns[2].Width = 150;
      core.Columns[3].Width = 150;
      this.RunTest(nameof (CellAlignmentTest), core);
    }

    public void WordWrapTest()
    {
      GridCore core = this.CreateCore(10, 5, true, true);
      core.Cells[1, 1].Text = "This cell has a lot of text and does NOT use word wrap.";
      core.Cells[1, 1].WrapText = false;
      core.Cells[2, 1].Text = "This cell has a lot of text and DOES use word wrap.";
      core.Cells[2, 1].WrapText = true;
      core.Rows[1].Height = 80;
      core.Rows[2].Height = 80;
      core.Rows[3].Height = 80;
      core.Columns[1].Width = 150;
      core.Columns[2].Width = 150;
      core.Columns[3].Width = 150;
      this.RunTest(nameof (WordWrapTest), core);
    }

    public void CellBackgroundTest()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Cells[1, 1].Background = new CellBackground(Color.Red);
      core.Cells[1, 2].Background = new CellBackground(Color.Blue, Color.Green, LinearGradientMode.Horizontal);
      core.Cells[1, 3].Background = new CellBackground((Brush) new SolidBrush(Color.Purple));
      this.RunTest(nameof (CellBackgroundTest), core);
    }

    public void CellFontTest()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Columns[1].Width = 250;
      for (int index = 1; index < core.RowCount; ++index)
      {
        core.Rows[index].Height = 36;
        core.Cells[index, 1].Text = "This is some text, displayed in different fonts";
      }
      core.Cells[1, 1].Font = new Font("Courier New", 12f, FontStyle.Italic);
      core.Cells[2, 1].Font = new Font("Tahoma", 10f, FontStyle.Bold);
      core.Cells[3, 1].Font = new Font("Microsoft Sans Serif", 16f, FontStyle.Regular);
      core.Cells[4, 1].Font = new Font("Arial", 8f, FontStyle.Regular);
      this.RunTest(nameof (CellFontTest), core);
    }

    public void CellTextColorTest()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Columns[1].Width = 250;
      core.Cells[1, 1].TextColor = Color.Black;
      core.Cells[2, 1].TextColor = Color.Blue;
      core.Cells[3, 1].TextColor = Color.Red;
      core.Cells[4, 1].TextColor = Color.White;
      core.Cells[4, 1].Background = new CellBackground(Color.Black);
      core.Cells[1, 1].Text = "Black text";
      core.Cells[2, 1].Text = "Blue text";
      core.Cells[3, 1].Text = "Red text";
      core.Cells[4, 1].Text = "White text on black";
      this.RunTest("CellTextColor", core);
    }

    public void CellTrimmingTest()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Columns[1].Width = 150;
      core.Cells[1, 1].Trimming = StringTrimming.None;
      core.Cells[1, 1].Text = "This cell uses StringTrimming.None";
      core.Cells[2, 1].Trimming = StringTrimming.Character;
      core.Cells[2, 1].Text = "This cell uses StringTrimming.Character";
      core.Cells[3, 1].Trimming = StringTrimming.EllipsisWord;
      core.Cells[3, 1].Text = "This cell uses StringTrimming.EllipsesWord";
      core.Cells[4, 1].Trimming = StringTrimming.EllipsisCharacter;
      core.Cells[4, 1].Text = "This cell uses StringTrimming.ElipsesCharacter";
      this.RunTest("CellTrimming", core);
    }

    public void CellBorderTest()
    {
      GridCore core = this.CreateCore(6, 6, true, true);
      core.DefaultTemplate.Format.Border = CellBorder.None;
      CellBorderInfo cellBorderInfo1 = new CellBorderInfo(new Pen(Color.Red, 2f));
      CellBorderInfo cellBorderInfo2 = new CellBorderInfo(new Pen(Color.Blue, 1f));
      core.Cells[2, 2].Border = new CellBorder(CellBorderInfo.BlackLine, CellBorderInfo.BlackLine, CellBorderInfo.BlackLine, CellBorderInfo.BlackLine);
      core.Cells[3, 3].Border = new CellBorder(cellBorderInfo1, cellBorderInfo1, cellBorderInfo1, cellBorderInfo1);
      core.Cells[4, 4].Border = new CellBorder(cellBorderInfo1, cellBorderInfo2, cellBorderInfo1, cellBorderInfo2);
      core.Cells[5, 5].Border = new CellBorder(cellBorderInfo1, cellBorderInfo2, CellBorderInfo.BlackLine, CellBorderInfo.Default);
      this.RunTest("CellBorder", core);
    }

    public void CellAppearanceTest()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Cells[1, 1].Appearance = CellAppearance.Flat;
      core.Cells[1, 1].Text = "Flat";
      core.Cells[1, 2].Appearance = CellAppearance.Raised;
      core.Cells[1, 2].Text = "Raised";
      core.Cells[1, 3].Appearance = CellAppearance.Sunken;
      core.Cells[1, 3].Text = "Sunken";
      this.RunTest("CellAppearance", core);
    }

    public void CellTextMarginTest()
    {
      GridCore core = this.CreateCore(5, 5, false, false);
      for (int index1 = 0; index1 < core.RowCount; ++index1)
      {
        core.Rows[index1].Height = 36;
        for (int index2 = 0; index2 < core.ColumnCount; ++index2)
        {
          core.Columns[index2].Width = 100;
          core.Cells[index1, index2].TextMargin = new Size(index1 * 5, index2 * 5);
          core.Cells[index1, index2].Text = string.Format("TextMargin={0},{1}", (object) (index1 * 5), (object) (index2 * 5));
        }
      }
      this.RunTest("CellTextMargin", core);
    }

    public void TextFormatterTest()
    {
      GridCore core = this.CreateCore(5, 5, false, false);
      core.Cells[0, 0].TextFormatter = new CellTextFormatter(CellFormatType.General, "{0} mm");
      core.Cells[0, 0].Text = "5";
      core.Cells[1, 0].TextFormatter = new CellTextFormatter(CellFormatType.General, "{0}%");
      core.Cells[1, 0].Text = "25";
      core.Cells[2, 0].TextFormatter = new CellTextFormatter(CellFormatType.General, "{0}%");
      core.Cells[2, 0].Text = "25{1}";
      core.Cells[0, 1].TextFormatter = new CellTextFormatter(CellFormatType.Number, "X");
      core.Cells[0, 1].Text = "1024";
      core.Cells[1, 1].TextFormatter = new CellTextFormatter(CellFormatType.Number, "blah");
      core.Cells[1, 1].Text = "1024";
      core.Cells[2, 1].TextFormatter = new CellTextFormatter(CellFormatType.Number, "X");
      core.Cells[2, 1].Text = "not a number";
      core.Cells[0, 2].TextFormatter = new CellTextFormatter(CellFormatType.DateTime, "u");
      core.Cells[0, 2].Text = "12/10/2004 12:34:56 PM";
      core.Cells[1, 2].TextFormatter = new CellTextFormatter(CellFormatType.DateTime, "blah");
      core.Cells[1, 2].Text = "12/10/2004 12:34:56 PM";
      core.Cells[2, 2].TextFormatter = new CellTextFormatter(CellFormatType.DateTime, "u");
      core.Cells[2, 2].Text = "not a date";
      this.RunTest("TextFormatter", core);
    }

    public void CellImageTest()
    {
      GridCore core = this.CreateCore(6, 6, false, false);
      core.Rows[0].Height = 20;
      core.Rows[1].Height = 50;
      core.Rows[2].Height = 100;
      core.Rows[3].Height = 20;
      core.Rows[4].Height = 150;
      core.Rows[5].Height = 100;
      core.Columns[0].Width = 20;
      core.Columns[1].Width = 50;
      core.Columns[2].Width = 100;
      core.Columns[3].Width = 100;
      core.Columns[4].Width = 20;
      core.Columns[5].Width = 50;
      for (int row = 0; row < core.RowCount; ++row)
      {
        for (int column = 0; column < core.ColumnCount; ++column)
        {
          switch (row)
          {
            case 0:
              core.Cells[row, column].ImageInfo = new CellImage((Image) VisualTests.CreateCellImage(20, 20));
              core.Cells[row, column].ImageInfo.Margin = new Size(0, 0);
              core.Cells[row, column].ImageInfo.SizeMode = CellImageSizeMode.Stretch;
              core.Cells[row, column].Text = "";
              break;
            case 1:
              core.Cells[row, column].ImageInfo = new CellImage((Image) VisualTests.CreateCellImage(20, 50));
              core.Cells[row, column].ImageInfo.Margin = new Size(0, 0);
              core.Cells[row, column].ImageInfo.SizeMode = CellImageSizeMode.Stretch;
              core.Cells[row, column].Text = "";
              break;
            case 2:
              core.Cells[row, column].ImageInfo = new CellImage((Image) VisualTests.CreateCellImage(100, 100));
              core.Cells[row, column].ImageInfo.Margin = new Size(0, 0);
              core.Cells[row, column].ImageInfo.SizeMode = CellImageSizeMode.Stretch;
              core.Cells[row, column].Text = "text goes here";
              break;
            case 3:
              core.Cells[row, column].ImageInfo = new CellImage((Image) VisualTests.CreateCellImage(50, 20));
              core.Cells[row, column].ImageInfo.Margin = new Size(0, 0);
              core.Cells[row, column].ImageInfo.SizeMode = CellImageSizeMode.Stretch;
              core.Cells[row, column].Text = "";
              break;
            case 4:
              core.Cells[row, column].ImageInfo = new CellImage((Image) VisualTests.CreateCellImage(80, 80));
              core.Cells[row, column].ImageInfo.Margin = new Size(5, 8);
              core.Cells[row, column].ImageInfo.SizeMode = CellImageSizeMode.Crop;
              core.Cells[row, column].ImageInfo.Align = ContentAlignment.BottomRight;
              core.Cells[row, column].Text = "some text";
              break;
            case 5:
              core.Cells[row, column].ImageInfo = new CellImage((Image) VisualTests.CreateCellImage(100, 100));
              core.Cells[row, column].ImageInfo.Margin = new Size(0, 0);
              core.Cells[row, column].ImageInfo.SizeMode = CellImageSizeMode.Crop;
              core.Cells[row, column].Text = "some more text";
              break;
          }
        }
      }
      this.RunTest(nameof (CellImageTest), core);
    }

    private static Bitmap CreateCellImage(int w, int h) => VisualTests.CreateCellImage(new Size(w, h));

    private static Bitmap CreateCellImage(Size size)
    {
      Bitmap cellImage = new Bitmap(size.Width, size.Height);
      using (Graphics graphics = Graphics.FromImage((Image) cellImage))
      {
        graphics.FillRectangle(Brushes.Green, new Rectangle(new Point(0, 0), size));
        graphics.FillPolygon(Brushes.Orange, new Point[3]
        {
          new Point(size.Width / 2, 1),
          new Point(size.Width - 1, size.Height - 1),
          new Point(1, size.Height - 1)
        });
        using (Pen pen = new Pen(Color.Blue, 3f))
          graphics.DrawRectangle(pen, 3, 3, size.Width - 6, size.Height - 6);
      }
      return cellImage;
    }

    public void CellSpanningTest()
    {
      GridCore core = this.CreateCore(9, 9, true, true);
      core.SpanCell(core.Cells[2, 2], 3, 4);
      for (int row = 1; row < core.RowCount; ++row)
      {
        for (int column = 1; column < core.ColumnCount; ++column)
          core.Cells[row, column].Text = string.Format("Cell {0},{1}", (object) row, (object) column);
      }
      this.RunTest("SpanCellTest1", core);
      core.UnspanCell(3, 3);
      core.SpanCell(core.Cells[4, 4], 2, 2);
      core.SpanCell(core.Cells[6, 2], 3, 1);
      for (int row = 1; row < core.RowCount; ++row)
      {
        for (int column = 1; column < core.ColumnCount; ++column)
          core.Cells[row, column].Text = string.Format("Cell {0},{1}", (object) row, (object) column);
      }
      this.RunTest("SpanCellTest2", core);
      core.UnspanCell(4, 4);
      core.UnspanCell(6, 2);
      this.RunTest("SpanCellTest3", core);
    }

    public void TestRowColumnVisible()
    {
      GridCore core = this.CreateCore(6, 6, true, true);
      for (int row = 1; row < core.RowCount; ++row)
      {
        for (int column = 1; column < core.ColumnCount; ++column)
          core.Cells[row, column].Text = string.Format("Cell {0},{1}", (object) row, (object) column);
      }
      core.Rows[3].Visible = false;
      core.Rows[5].Visible = false;
      this.RunTest("RowVisibleTest1", core);
      core.Rows[3].Visible = true;
      core.Rows[5].Visible = true;
      this.RunTest("RowVisibleTest2", core);
      core.Columns[3].Visible = false;
      core.Columns[5].Visible = false;
      this.RunTest("ColumnVisibleTest1", core);
      core.Columns[3].Visible = true;
      core.Columns[5].Visible = true;
      this.RunTest("ColumnVisibleTest2", core);
      core.Rows[3].Visible = false;
      core.Rows[5].Visible = false;
      core.Columns[3].Visible = false;
      core.Columns[5].Visible = false;
      this.RunTest("RowsAndColumnsHidden", core);
    }

    public void RendererTest_CellButtonRenderer()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.DefaultTemplate.Renderer = (CellRenderer) CellButtonRenderer.Default;
      core.ColumnTemplates[2] = new CellTemplate();
      core.ColumnTemplates[2].Renderer = (CellRenderer) CellButtonRenderer.Flat;
      core.ColumnTemplates[3] = new CellTemplate();
      core.ColumnTemplates[3].Renderer = (CellRenderer) CellButtonRenderer.System;
      for (int row = 1; row < core.RowCount; ++row)
      {
        for (int column = 1; column < core.ColumnCount; ++column)
          core.Cells[row, column].Text = string.Format("Cell {0},{1}", (object) row, (object) column);
      }
      this.RunTestWithFormVisible("CellButtonRenderer", core, new Size(640, 480));
    }

    public void RendererTest_CellCheckBoxRenderer()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.ColumnTemplates[2] = new CellTemplate();
      core.ColumnTemplates[2].Renderer = (CellRenderer) CellCheckBoxRenderer.DualStateCheckBox;
      core.ColumnTemplates[3] = new CellTemplate();
      core.ColumnTemplates[3].Renderer = (CellRenderer) CellCheckBoxRenderer.TriStateCheckBox;
      core.Cells[1, 2].CheckState = CheckState.Checked;
      core.Cells[2, 2].CheckState = CheckState.Unchecked;
      core.Cells[3, 2].CheckState = CheckState.Indeterminate;
      core.Cells[1, 3].CheckState = CheckState.Checked;
      core.Cells[2, 3].CheckState = CheckState.Unchecked;
      core.Cells[3, 3].CheckState = CheckState.Indeterminate;
      for (int row = 1; row < core.RowCount; ++row)
      {
        for (int column = 1; column < core.ColumnCount; ++column)
          core.Cells[row, column].Text = string.Format("Cell {0},{1}", (object) row, (object) column);
      }
      this.RunTestWithFormVisible("CellCheckBoxRenderer", core, new Size(640, 480));
    }

    public void RendererTest_CellDateTimeRenderer()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Columns[1].Width = 200;
      core.Columns[2].Width = 100;
      core.Columns[3].Width = 50;
      core.Cells[1, 1].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Normal, "MM/dd/yyyy");
      core.Cells[1, 1].Text = "10/16/1979";
      core.Cells[2, 1].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Flat, "M/d/yyyy");
      core.Cells[2, 1].Text = "10/16/1979";
      core.Cells[3, 1].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.System, "M/d/yyyy hh:mm:ss tt");
      core.Cells[3, 1].Text = "10/16/1979 12:34:56 PM";
      core.Cells[4, 1].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Normal, "MM/dd/yyyy");
      core.Cells[4, 1].Text = "not a date";
      core.Cells[1, 2].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Normal, "MM/dd/yyyy");
      core.Cells[1, 2].Text = "10/16/1979";
      core.Cells[2, 2].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Flat, "M/d/yyyy");
      core.Cells[2, 2].Text = "10/16/1979";
      core.Cells[3, 2].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.System, "M/d/yyyy hh:mm:ss tt");
      core.Cells[3, 2].Text = "10/16/1979 12:34:56 PM";
      core.Cells[1, 3].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Normal, "MM/dd/yyyy");
      core.Cells[1, 3].Text = "10/16/1979";
      core.Cells[2, 3].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.Flat, "M/d/yyyy");
      core.Cells[2, 3].Text = "10/16/1979";
      core.Cells[3, 3].Renderer = (CellRenderer) new CellDateTimeRenderer(DateTime.Now, CellButtonStyle.System, "M/d/yyyy hh:mm:ss tt");
      core.Cells[3, 3].Text = "10/16/1979 12:34:56 PM";
      this.RunTestWithFormVisible("CellDateTimeRenderer", core, new Size(640, 480));
    }

    public void RendererTest_CellNumericUpDownRenderer()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Columns[1].Width = 200;
      core.Columns[2].Width = 100;
      core.Columns[3].Width = 50;
      core.Cells[1, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Normal, 2, 0.05M);
      core.Cells[1, 1].Text = "5.5623";
      core.Cells[2, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Flat, 2, 0.05M);
      core.Cells[2, 1].Text = "5.0";
      core.Cells[3, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.System, 2, 0.05M);
      core.Cells[3, 1].Text = "5";
      core.Cells[1, 2].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Normal, 0, 1M);
      core.Cells[1, 2].Text = "5.5623";
      core.Cells[2, 2].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Flat, 0, 1M);
      core.Cells[2, 2].Text = "5.0";
      core.Cells[3, 2].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.System, 0, 1M);
      core.Cells[3, 2].Text = "5";
      core.Cells[1, 3].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Normal, 2, 0.05M);
      core.Cells[1, 3].Text = "5.5623";
      core.Cells[2, 3].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Flat, 2, 0.05M);
      core.Cells[2, 3].Text = "5.0";
      core.Cells[3, 3].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.System, 2, 0.05M);
      core.Cells[3, 3].Text = "5";
      core.Cells[4, 1].Renderer = (CellRenderer) new CellNumericUpDownRenderer(CellButtonStyle.Normal, 2, 0.05M);
      core.Cells[4, 1].Text = "not a number";
      this.RunTestWithFormVisible("CellNumericUpDownRenderer", core, new Size(640, 480));
    }

    public void RendererTest_CellComboBoxRenderer()
    {
      GridCore core = this.CreateCore(5, 5, true, true);
      core.Columns[1].Width = 200;
      core.Columns[2].Width = 100;
      core.Columns[3].Width = 50;
      core.Cells[1, 1].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.Normal);
      core.Cells[1, 1].Text = "some text";
      core.Cells[2, 1].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.Flat);
      core.Cells[2, 1].Text = "some text";
      core.Cells[3, 1].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.System);
      core.Cells[3, 1].Text = "some text";
      core.Cells[1, 2].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.Normal);
      core.Cells[1, 2].Text = "some text";
      core.Cells[2, 2].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.Flat);
      core.Cells[2, 2].Text = "some text";
      core.Cells[3, 2].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.System);
      core.Cells[3, 2].Text = "some text";
      core.Cells[1, 3].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.Normal);
      core.Cells[1, 3].Text = "some text";
      core.Cells[2, 3].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.Flat);
      core.Cells[2, 3].Text = "some text";
      core.Cells[3, 3].Renderer = (CellRenderer) new CellComboBoxRenderer(new CellChoiceList(new string[3]
      {
        "foo",
        "bar",
        "baz"
      }), true, true, CellButtonStyle.System);
      core.Cells[3, 3].Text = "some text";
      this.RunTestWithFormVisible("CellComboBoxRenderer", core, new Size(640, 480));
    }
  }
}
