using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Controls.Ctrs;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BioFoundry.ProcessModule.Views
{
    public partial class PlateProcessTimingView : XWindow
    {
        public const double NO_SHOW_CELL_CODE = -1.9;

        private bool _byRow;

        private DataGrid _dataGrid;

        private int _firstEditColumn;

        private int _lastEditColumn;

        private int _robotPutTimeColumn;

        private int _robotGetTimeColumn;


        public PlateProcessTimingView()
        {
            InitializeComponent();
        }

        private void dgdPlateTiming_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            _ = e.OriginalSource;
            if (e.Key == Key.Return)
            {
                e.Handled = true;
                int num = 0;
                int num2 = 0;
                if (sender as DataGrid != _dataGrid)
                {
                    return;
                }
                bool flag = true;
                PlateTimingBuffer plateTimingBuffer;
                do
                {
                    DataGridCellInfo currentCell = _dataGrid.CurrentCell;
                    int displayIndex = currentCell.Column.DisplayIndex;
                    int num3 = _dataGrid.Items.IndexOf(currentCell.Item);
                    if (_byRow)
                    {
                        num = displayIndex;
                        num2 = num3 + 1;
                        if (num2 >= _dataGrid.Items.Count)
                        {
                            num2 = 0;
                            num++;
                            if (num > _lastEditColumn)
                            {
                                num = _firstEditColumn;
                            }
                        }
                    }
                    else
                    {
                        num = displayIndex + 1;
                        num2 = num3;
                        if (num > _lastEditColumn)
                        {
                            num = _firstEditColumn;
                            num2++;
                            if (num2 >= _dataGrid.Items.Count)
                            {
                                num2 = 0;
                            }
                        }
                    }
                    plateTimingBuffer = SetEditCell(num, num2);
                }
                while (plateTimingBuffer != null && ((plateTimingBuffer.DisallowRobotGet && num == _robotGetTimeColumn) || (plateTimingBuffer.DisallowRobotPut && num == _robotPutTimeColumn)));
            }
            else if (e.Key == Key.OemMinus || e.Key == Key.Subtract)
            {
                e.Handled = true;
            }
        }

        private PlateTimingBuffer SetEditCell(int columnIndex, int rowIndex)
        {
            _dataGrid.SelectedCells.Clear();
            DataGridCellInfo currentCell = new DataGridCellInfo(_dataGrid.Items[rowIndex], _dataGrid.Columns[columnIndex]);
            _dataGrid.CurrentCell = currentCell;
            _dataGrid.BeginEdit();
            _dataGrid.CancelEdit();
            _dataGrid.SelectedCells.Add(_dataGrid.CurrentCell);
            return currentCell.Item as PlateTimingBuffer;
        }

        private void dgdPlateTiming_Loaded(object sender, RoutedEventArgs e)
        {
            _dataGrid = sender as DataGrid;
            if (_dataGrid != null)
            {
                _firstEditColumn = _dataGrid.Columns.Count - 1;
                _lastEditColumn = 0;
                _robotPutTimeColumn = -1;
                _robotGetTimeColumn = -1;
                for (int i = 0; i < _dataGrid.Columns.Count; i++)
                {
                    DataGridColumn dataGridColumn = _dataGrid.Columns[i];
                    if (dataGridColumn.Header.ToString().Contains(" Time (s)"))
                    {
                        _firstEditColumn = Math.Min(_firstEditColumn, i);
                        _lastEditColumn = Math.Max(_lastEditColumn, i);
                    }
                    if (dataGridColumn.Header.ToString().Contains("Robot Put Time (s)"))
                    {
                        _robotPutTimeColumn = i;
                    }
                    if (dataGridColumn.Header.ToString().Contains("Robot Get Time (s)"))
                    {
                        _robotGetTimeColumn = i;
                    }
                }
                SetEditCell(_firstEditColumn, 0);
            }
            _byRow = btnByRow.IsChecked.Value;
            if (_robotPutTimeColumn == -1)
            {
                throw new InvalidOperationException("Could not determine column with header 'Robot Put Time (s)'");
            }
            if (_robotGetTimeColumn == -1)
            {
                throw new InvalidOperationException("Could not determine column with header 'Robot Get Time (s)'");
            }
        }

        private void btnByRow_Click(object sender, RoutedEventArgs e)
        {
            _byRow = true;
            if (_dataGrid != null)
            {
                SetEditCell(_firstEditColumn, 0);
            }
        }

        private void btnByColumn_Click(object sender, RoutedEventArgs e)
        {
            _byRow = false;
            if (_dataGrid != null)
            {
                SetEditCell(_firstEditColumn, 0);
            }
        }

        private void _btnOK_Click(object sender, RoutedEventArgs e)
        {
            base.DialogResult = true;
        }

        private void dgdPlateTiming_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            TextBlock textBlock = e.Column.GetCellContent(e.Row) as TextBlock;
            e.Cancel = textBlock.Text.ToString() == "-1.9";
        }
    }
}
