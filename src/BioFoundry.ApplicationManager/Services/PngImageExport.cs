using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows;
using BioFoundry.ApplicationManager.Loggers;
using System.Diagnostics;
using Microsoft.Win32;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Services
{
    [Export(typeof(IExportService))]
    public class PngImageExport : IExportService
    {
        private SelectionManager SelectionManager;

        public string Name { get; set; }

        public PngImageExport()
        {
            Name = "Image (.png)";
            SelectionManager = BootStrapper.GetInstance<SelectionManager>();
        }

        public void Export(string fileName = null)
        {
            Canvas canvas = null;
            try
            {
                canvas = UIHelper.FindChildinContentControl<Canvas>(Application.Current.MainWindow, "IntegrationSurfaceCanvas", 1,"MainContent");
                ScrollViewer scrollViewer = UIHelper.FindVisualParent<ScrollViewer>(canvas);
                scrollViewer.ScrollToTop();
                scrollViewer.ScrollToLeftEnd();
                canvas.Background = Brushes.White;
                SelectionManager.ClearSelecedItems();
                UIHelper.ForceUIToUpdate();
                double num = 0.0;
                double num2 = 0.0;
                foreach (FrameworkElement child in canvas.Children)
                {
                    double num3 = Canvas.GetLeft(child) + child.ActualWidth + 100.0;
                    double num4 = Canvas.GetTop(child) + child.ActualHeight + 100.0;
                    if (num3 > num)
                    {
                        num = num3;
                    }
                    if (num4 > num2)
                    {
                        num2 = num4;
                    }
                }
                Size size = new Size(num, num2);
                _ = canvas.LayoutTransform;
                _ = canvas.RenderTransform;
                canvas.LayoutTransform = null;
                canvas.RenderTransform = null;
                DrawingVisual drawingVisual = new DrawingVisual();
                DrawingContext drawingContext = drawingVisual.RenderOpen();
                using (drawingContext)
                {
                    drawingContext.DrawRectangle(canvas.Background, null, new Rect(new Point(0.0, 0.0), size));
                }
                bool flag = false;
                if (fileName != null)
                { 
                    RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size.Width, (int)size.Height, 96.0, 96.0, PixelFormats.Default);
                    renderTargetBitmap.Render(drawingVisual);
                    for (int i = 0; i < canvas.Children.Count; i++)
                    {
                        renderTargetBitmap.Render(canvas.Children[i]);
                    }
                    PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
                    pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
                    using (FileStream stream = File.Open(fileName, FileMode.OpenOrCreate))
                    {
                        pngBitmapEncoder.Save(stream);
                    }
                    if (flag)
                    {
                        Process.Start(fileName);
                    }
                }
                else
                {
                    flag = true;
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "PNG Files (*.png)|*.png|All Files (*.*)|*.*";
                    saveFileDialog.DefaultExt = ".png";
                    bool? flag2 = saveFileDialog.ShowDialog();
                    if (flag2.HasValue && flag2.Value)
                    {
                        fileName = saveFileDialog.FileName; 
                        RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)size.Width, (int)size.Height, 96.0, 96.0, PixelFormats.Default);
                        renderTargetBitmap.Render(drawingVisual);
                        for (int i = 0; i < canvas.Children.Count; i++)
                        {
                            renderTargetBitmap.Render(canvas.Children[i]);
                        }
                        PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
                        pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
                        using (FileStream stream = File.Open(fileName, FileMode.OpenOrCreate))
                        {
                            pngBitmapEncoder.Save(stream);
                        }
                        if (flag)
                        {
                            Process.Start(fileName);
                        }
                    } 
                }
            
            }
            catch (Exception ex)
            {
                Log.LogException(ex, "PngImageExport.Export()");
                UserInteraction.ShowError(LanguageManager.Instance.GetLangValue("Error generating image:") + ex.Message, LanguageManager.Instance.GetLangValue("Export Error"));
            }
        }
    }
}

