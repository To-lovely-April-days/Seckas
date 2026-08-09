using BioFoundry.ApplicationManager.Processes;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Size = System.Windows.Size;

namespace BioFoundry.ProcessModule.Views
{
    public class MultiContainers : Panel
    {


        public MultiContainers() : base()
        {

            Loaded += Panel_Loaded;
        }

        private void Panel_Loaded(object sender, RoutedEventArgs e)
        {
            this.Height = 150;
        }

        public int ColumnCount
        {
            get { return (int)GetValue(ColumnCountProperty); }
            set { SetValue(ColumnCountProperty, value); }
        }

        public static readonly DependencyProperty ColumnCountProperty =
            DependencyProperty.Register("ColumnCount", typeof(int), typeof(MultiContainers),
                 new FrameworkPropertyMetadata(5, FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsMeasure));

        protected override Size MeasureOverride(Size size1)
        {
            double num1 = size1.Width / ColumnCount;

            List<Column> columns = new List<Column>();
            for (int i = 0; i < ColumnCount; i++)
            {
                columns.Add(new Column { X = num1 * i, Width = num1, Height = 0 });
            }

            Size size = new Size(num1, size1.Height);
            foreach (UIElement internalChild in base.InternalChildren)
            {
                if (internalChild == null)
                {
                    continue;
                }
                internalChild.Measure(size);


            }
            return new Size(Width = size1.Width, Height = size1.Height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double num1 = finalSize.Width / ColumnCount;

            List<Column> columns = new List<Column>();
            for (int i = 0; i < ColumnCount; i++)
            {
                columns.Add(new Column { X = num1 * i, Width = num1, Height = 0 });
            }

            for (int i = 0; i < base.InternalChildren.Count; i++)
            {
                if (InternalChildren[i] == null)
                {
                    continue;
                }
                int num2 = i % ColumnCount;
                int num3 = i / ColumnCount;

                var insProcess = ((FrameworkElement)InternalChildren[i]).DataContext as InstrumentProcess;
                if (insProcess == null) continue;

                Column column1 = null;
                if (num3 % 2 == 0)
                {
                    column1 = columns[num2];
                    if (num2 == 0)
                    {
                        if (i == 0)
                            insProcess.LeftLineVisibility = Visibility.Visible;
                        else
                            insProcess.LeftLineVisibility = Visibility.Hidden;

                        insProcess.LeftArrowVisibility = Visibility.Hidden;
                        insProcess.RightLineVisibility = Visibility.Visible;
                        insProcess.RightArrowVisibility = Visibility.Hidden;
                        insProcess.BottomArrowVisibility = Visibility.Hidden;
                    }
                    else if (num2 + 1 == ColumnCount)
                    {
                        insProcess.LeftLineVisibility = Visibility.Visible;
                        insProcess.LeftArrowVisibility = Visibility.Visible;
                        insProcess.RightLineVisibility = Visibility.Hidden;
                        insProcess.RightArrowVisibility = Visibility.Hidden;
                        if (InternalChildren.Count == (num3 + 1) * ColumnCount)
                        {
                            insProcess.BottomArrowVisibility = Visibility.Hidden;
                        }
                        else
                        {
                            insProcess.BottomArrowVisibility = Visibility.Visible;
                        }

                    }
                    else
                    {
                        insProcess.LeftLineVisibility = Visibility.Visible;
                        insProcess.LeftArrowVisibility = Visibility.Visible;
                        insProcess.RightLineVisibility = Visibility.Visible;
                        insProcess.RightArrowVisibility = Visibility.Hidden;
                        insProcess.BottomArrowVisibility = Visibility.Hidden;
                    }

                    InternalChildren[i].Arrange(new Rect(column1.X, column1.Height, column1.Width, InternalChildren[i].DesiredSize.Height));

                }
                else
                {
                    column1 = columns[ColumnCount - num2 - 1];

                    if (num2 == 0)
                    {
                        insProcess.LeftLineVisibility = Visibility.Visible;
                        insProcess.LeftArrowVisibility = Visibility.Hidden;
                        insProcess.RightLineVisibility = Visibility.Hidden;
                        insProcess.RightArrowVisibility = Visibility.Hidden;
                        insProcess.BottomArrowVisibility = Visibility.Hidden;
                    }
                    else if (num2 + 1 == ColumnCount)
                    {
                        insProcess.LeftLineVisibility = Visibility.Hidden;
                        insProcess.LeftArrowVisibility = Visibility.Hidden;
                        insProcess.RightLineVisibility = Visibility.Visible;
                        insProcess.RightArrowVisibility = Visibility.Visible;

                        if (InternalChildren.Count == (num3 + 1) * ColumnCount)
                        {
                            insProcess.BottomArrowVisibility = Visibility.Hidden;
                        }
                        else
                        {
                            insProcess.BottomArrowVisibility = Visibility.Visible;
                        }
                    }
                    else
                    {
                        insProcess.LeftLineVisibility = Visibility.Visible;
                        insProcess.LeftArrowVisibility = Visibility.Hidden;
                        insProcess.RightLineVisibility = Visibility.Visible;
                        insProcess.RightArrowVisibility = Visibility.Visible;
                        insProcess.BottomArrowVisibility = Visibility.Hidden;
                    }

                    var rec = new Rect(column1.X, column1.Height, column1.Width, InternalChildren[i].DesiredSize.Height); //进行子项的排列操作
                    InternalChildren[i].Arrange(rec);
                }

                column1.Height += InternalChildren[i].DesiredSize.Height;
            }


            return new Size(Width = finalSize.Width, Height = columns.Max(c => c.Height));
        }
    }
    internal class Column
    {
        public double X { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

    }
}
