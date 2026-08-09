using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Services
{
    [Export(typeof(IExportService))]
    public class PdfExport : IExportService
    {
        private SelectionManager SelectionManager;

        public string Name { get; set; }

        public PdfExport()
        {
            Name = "PDF";
            SelectionManager = BootStrapper.GetInstance<SelectionManager>();
        }

        public void Export(string fileName = null)
        {
            //Canvas canvas = null;
            //try
            //{
            //    canvas = UIHelper.FindChildinTabControl<Canvas>(Application.Current.MainWindow, "IntegrationSurfaceCanvas", 1);
            //    ScrollViewer scrollViewer = UIHelper.FindVisualParent<ScrollViewer>(canvas);
            //    scrollViewer.ScrollToTop();
            //    scrollViewer.ScrollToLeftEnd();
            //    canvas.Background = System.Windows.Media.Brushes.White;
            //    SelectionManager.ClearSelecedItems();
            //    UIHelper.ForceUIToUpdate();
            //    System.Windows.Size size = new System.Windows.Size(canvas.ActualWidth, canvas.ActualHeight);
            //    _ = canvas.LayoutTransform;
            //    _ = canvas.RenderTransform;
            //    canvas.LayoutTransform = null;
            //    canvas.RenderTransform = null;
            //    DrawingVisual drawingVisual = new DrawingVisual();
            //    DrawingContext drawingContext = drawingVisual.RenderOpen();
            //    using (drawingContext)
            //    {
            //        drawingContext.DrawRectangle(canvas.Background, null, new Rect(new System.Windows.Point(0.0, 0.0), size));
            //    }
            //    SaveFileDialog saveFileDialog = new SaveFileDialog();
            //    saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*";
            //    saveFileDialog.DefaultExt = ".pdf";
            //    bool? flag = saveFileDialog.ShowDialog();
            //    if (flag.HasValue && flag.Value)
            //    {
            //        RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size.Width, (int)size.Height, 96.0, 96.0, PixelFormats.Default);
            //        renderTargetBitmap.Render(drawingVisual);
            //        for (int i = 0; i < canvas.Children.Count; i++)
            //        {
            //            renderTargetBitmap.Render(canvas.Children[i]);
            //        }
            //        PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
            //        pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
            //        MemoryStream stream = new MemoryStream();
            //        pngBitmapEncoder.Save(stream);
            //        System.Drawing.Image image = System.Drawing.Image.FromStream(stream);
            //        new XSize(0.0, 0.0);
            //        PdfDocument pdfDocument = new PdfDocument();
            //        PdfPage pdfPage = new PdfPage();
            //        XImage xImage = XImage.FromGdiPlusImage(image);
            //        pdfPage.Height = xImage.PointHeight;
            //        pdfPage.Width = xImage.PointWidth;
            //        pdfDocument.Pages.Add(pdfPage);
            //        XGraphics.FromPdfPage(pdfDocument.Pages[0]).DrawImage(xImage, 0, 0);
            //        pdfDocument.Save(saveFileDialog.FileName);
            //        pdfDocument.Close();
            //        Process.Start(saveFileDialog.FileName);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    UserInteraction.ShowError("Error generating image: " + ex.Message, "Export Error");
            //}
        }
    }
}
