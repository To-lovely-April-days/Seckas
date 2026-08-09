using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public class StringTable
    {
        protected int Compare(string s1, string s2, int col)
        {
            int result;
            if (this.OverrideCompareItemsWithColumn != null)
            {
                result = this.OverrideCompareItemsWithColumn(s1, s2, col);
            }
            else if (this.OverrideCompareItems != null)
            {
                result = this.OverrideCompareItems(s1, s2);
            }
            else
            {
                result = LogicalStringComparer.DoCompare(s1, s2, true);
            }
            return result;
        }


        protected void CopyStringCollection(StringCollection from, StringCollection to)
        {
            if (from != null)
            {
                if (to == null)
                {
                    to = new StringCollection();
                }
                to.Clear();
                for (int i = 0; i < from.Count; i++)
                {
                    to.Add(from[i]);
                }
            }
        }

        protected void SwapRows(int row1, int row2)
        {
            if (row1 >= 0 && row1 < this.Rows)
            {
                if (row2 >= 0 && row2 < this.Rows)
                {
                    if (row1 != row2)
                    {
                        StringCollection stringCollection = new StringCollection();
                        this.CopyStringCollection(this.rowContents[row1] as StringCollection, stringCollection);
                        this.CopyStringCollection(this.rowContents[row2] as StringCollection, this.rowContents[row1] as StringCollection);
                        this.CopyStringCollection(stringCollection, this.rowContents[row2] as StringCollection);
                    }
                }
            }
        }


        protected void ProcessColumnSortItems(int row1, int row2, int col, bool ascending)
        {
            if (row1 >= 0 && row1 < this.Rows)
            {
                if (row2 >= 0 && row2 < this.Rows)
                {
                    if (col >= 0 && col < this.Columns)
                    {
                        if (row1 != row2)
                        {
                            string s = this[row1, col];
                            string s2 = this[row2, col];
                            int num = this.Compare(s, s2, col);
                            if (num != 0)
                            {
                                if (num < 0)
                                {
                                    if (ascending)
                                    {
                                        if (row1 >= row2)
                                        {
                                            this.SwapRows(row1, row2);
                                        }
                                    }
                                    else if (row1 <= row2)
                                    {
                                        this.SwapRows(row1, row2);
                                    }
                                }
                                else if (ascending)
                                {
                                    if (row1 <= row2)
                                    {
                                        this.SwapRows(row1, row2);
                                    }
                                }
                                else if (row1 >= row2)
                                {
                                    this.SwapRows(row1, row2);
                                }
                            }
                        }
                    }
                }
            }
        }


        protected StringCollection ParseLine(string line, char delimiter)
        {
            char c = '"';
            if (delimiter == c)
            {
                throw new Exception("The delimiter cannot be a double quote");
            }
            StringCollection stringCollection = new StringCollection();
            StringBuilder stringBuilder = new StringBuilder("");
            bool flag = false;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == c)
                {
                    if (flag)
                    {
                        if (i < line.Length - 1)
                        {
                            if (line[i + 1] == c)
                            {
                                stringBuilder.Append(line[i]);
                                i++;
                            }
                            else
                            {
                                flag = false;
                            }
                        }
                        else
                        {
                            flag = false;
                        }
                    }
                    else
                    {
                        flag = true;
                    }
                }
                else if (flag)
                {
                    stringBuilder.Append(line[i]);
                }
                else if (line[i] == delimiter)
                {
                    stringCollection.Add(stringBuilder.ToString());
                    stringBuilder.Length = 0;
                }
                else
                {
                    stringBuilder.Append(line[i]);
                }
            }
            stringCollection.Add(stringBuilder.ToString());
            stringBuilder.Length = 0;
            return stringCollection;
        }


        public int Rows
        {
            get
            {
                return this.rowContents.Count;
            }
            set
            {
                if (this.rowContents.Count != value)
                {
                    if (value < 0)
                    {
                        value = 0;
                    }
                    if (value < this.rowContents.Count)
                    {
                        while (this.rowContents.Count > value)
                        {
                            (this.rowContents[this.rowContents.Count - 1] as StringCollection).Clear();
                            this.rowContents.RemoveAt(this.rowContents.Count - 1);
                        }
                    }
                    else
                    {
                        for (int i = this.rowContents.Count; i < value; i++)
                        {
                            StringCollection stringCollection = new StringCollection();
                            while (stringCollection.Count < this._Columns)
                            {
                                stringCollection.Add("");
                            }
                            this.rowContents.Add(stringCollection);
                        }
                    }
                    this.DoUpdated();
                }
            }
        }


        public int Columns
        {
            get
            {
                return this._Columns;
            }
            set
            {
                if (this._Columns != value)
                {
                    if (value < 0)
                    {
                        value = 0;
                    }
                    if (value < this._Columns)
                    {
                        for (int i = 0; i < this.rowContents.Count; i++)
                        {
                            StringCollection stringCollection = this.rowContents[i] as StringCollection;
                            while (stringCollection.Count > value)
                            {
                                stringCollection.RemoveAt(stringCollection.Count - 1);
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < this.rowContents.Count; i++)
                        {
                            StringCollection stringCollection = this.rowContents[i] as StringCollection;
                            while (stringCollection.Count < value)
                            {
                                stringCollection.Add("");
                            }
                        }
                    }
                    this._Columns = value;
                    this.DoUpdated();
                }
            }
        }


        public string this[int row, int col]
        {
            get
            {
                string result;
                if (row < 0 || row >= this.Rows)
                {
                    result = "";
                }
                else if (col < 0 || col >= this.Columns)
                {
                    result = "";
                }
                else
                {
                    result = (this.rowContents[row] as StringCollection)[col];
                }
                return result;
            }
            set
            {
                if (this._AutoTrim)
                {
                    value = value.Trim();
                }
                if (row >= 0 && col >= 0)
                {
                    if (row >= this.Rows)
                    {
                        this.Rows = row + 1;
                    }
                    if (col >= this.Columns)
                    {
                        this.Columns = col + 1;
                    }
                    if ((this.rowContents[row] as StringCollection)[col] != value)
                    {
                        (this.rowContents[row] as StringCollection)[col] = value;
                        this.DoCellChanged(row, col, value);
                        this.DoUpdated();
                    }
                }
            }
        }


        public bool AutoTrim
        {
            get
            {
                return this._AutoTrim;
            }
            set
            {
                if (this._AutoTrim != value)
                {
                    this.BeginUpdate();
                    try
                    {
                        this._AutoTrim = value;
                        if (this._AutoTrim)
                        {
                            for (int i = 0; i < this.Rows; i++)
                            {
                                for (int j = 0; j < this.Columns; j++)
                                {
                                    this[i, j] = this[i, j].Trim();
                                }
                            }
                        }
                    }
                    finally
                    {
                        this.EndUpdate();
                    }
                }
            }
        }


        public bool Updating
        {
            get
            {
                return this.UpdatingCount > 0;
            }
        }


        public void DeleteRow(int row)
        {
            if (row >= 0 && row < this.Rows)
            {
                this.rowContents.RemoveAt(row);
                this.DoUpdated();
            }
        }


        public void SortColumn(int col, bool ascending)
        {
            this.BeginUpdate();
            try
            {
                if (col >= 0 && col < this.Columns)
                {
                    if (ascending)
                    {
                        for (int i = 0; i < this.Rows; i++)
                        {
                            for (int j = 0; j < this.Rows - 1; j++)
                            {
                                this.ProcessColumnSortItems(j, j + 1, col, ascending);
                            }
                        }
                    }
                    else
                    {
                        for (int i = this.Rows - 1; i >= 0; i--)
                        {
                            for (int j = this.Rows - 1; j > 0; j--)
                            {
                                this.ProcessColumnSortItems(j, j - 1, col, ascending);
                            }
                        }
                    }
                }
            }
            finally
            {
                this.EndUpdate();
            }
        }


        public void SortColumn(int col)
        {
            if (this.ColumnIsSorted(col, true))
            {
                this.SortColumn(col, false);
            }
            else
            {
                this.SortColumn(col, true);
            }
        }


        public bool ColumnIsSorted(int col, bool ascending)
        {
            bool result;
            if (col < 0 || col >= this.Columns)
            {
                result = false;
            }
            else
            {
                for (int i = 0; i < this.Rows - 1; i++)
                {
                    string s = this[i, col];
                    string s2 = this[i + 1, col];
                    if (ascending && this.Compare(s, s2, col) > 0)
                    {
                        return false;
                    }
                    if (!ascending && this.Compare(s, s2, col) < 0)
                    {
                        return false;
                    }
                }
                result = true;
            }
            return result;
        }

        public void Clear()
        {
            this.BeginUpdate();
            try
            {
                this.Rows = 0;
                this.Columns = 0;
            }
            finally
            {
                this.EndUpdate();
            }
        }


        public void ClearValues()
        {
            this.BeginUpdate();
            try
            {
                for (int i = 0; i < this.Rows; i++)
                {
                    for (int j = 0; j < this.Columns; j++)
                    {
                        this[i, j] = "";
                    }
                }
            }
            finally
            {
                this.EndUpdate();
            }
        }


        public int AppendValuesFromFile(string filename, char delimiter, bool fileHasHeaderRow)
        {
            int result;
            if (!File.Exists(filename))
            {
                result = 0;
            }
            else
            {
                int num = 0;
                this.BeginUpdate();
                try
                {
                    using (StreamReader streamReader = new StreamReader(filename))
                    {
                        string line;
                        if (fileHasHeaderRow)
                        {
                            line = streamReader.ReadLine();
                        }
                        while ((line = streamReader.ReadLine()) != null)
                        {
                            num++;
                            this.Rows++;
                            int num2 = 0;
                            foreach (string value in this.ParseLine(line, delimiter))
                            {
                                this[this.Rows - 1, num2] = value;
                                num2++;
                            }
                        }
                    }
                }
                finally
                {
                    this.EndUpdate();
                }
                result = num;
            }
            return result;
        }


        public void LoadValuesFromFile(string filename, char delimiter, bool fileHasHeaderRow)
        {
            this.BeginUpdate();
            try
            {
                this.Clear();
                this.AppendValuesFromFile(filename, delimiter, fileHasHeaderRow);
            }
            finally
            {
                this.EndUpdate();
            }
        }


        public void BeginUpdate()
        {
            this.UpdatingCount++;
        }


        public void EndUpdate()
        {
            if (this.UpdatingCount > 0)
            {
                this.UpdatingCount--;
            }
            if (this.UpdatingCount < 0)
            {
                this.UpdatingCount = 0;
            }
            this.DoUpdated();
        }


        public StringCollection UniqueValuesInColumn(int col)
        {
            return this.UniqueValuesInColumn(col, false);
        }


        public StringCollection UniqueValuesInColumn(int col, bool ignoreEmptyCells)
        {
            StringCollection stringCollection = new StringCollection();
            StringCollection result;
            if (col < 0 || col >= this.Columns)
            {
                result = stringCollection;
            }
            else
            {
                for (int i = 0; i < this.Rows; i++)
                {
                    if (!(this[i, col] == "") || !ignoreEmptyCells)
                    {
                        if (!stringCollection.Contains(this[i, col]))
                        {
                            stringCollection.Add(this[i, col]);
                        }
                    }
                }
                result = stringCollection;
            }
            return result;
        }


        public int NumberInColumn(string val, int col)
        {
            int result;
            if (col < 0 || col >= this.Columns)
            {
                result = 0;
            }
            else
            {
                int num = 0;
                for (int i = 0; i < this.Rows; i++)
                {
                    if (this[i, col].Equals(val))
                    {
                        num++;
                    }
                }
                result = num;
            }
            return result;
        }


        public bool Contains(string val, bool ignoreCase, out int row, out int col)
        {
            row = -1;
            col = -1;
            for (int i = 0; i < this.Rows; i++)
            {
                for (int j = 0; j < this.Columns; j++)
                {
                    if (0 == string.Compare(this[i, j], val, ignoreCase))
                    {
                        row = i;
                        col = j;
                        return true;
                    }
                }
            }
            return false;
        }


        public bool Contains(string val, out int row, out int col)
        {
            return this.Contains(val, false, out row, out col);
        }


        public bool Contains(string val)
        {
            int num;
            int num2;
            return this.Contains(val, false, out num, out num2);
        }


        public bool Contains(string val, bool ignoreCase)
        {
            int num;
            int num2;
            return this.Contains(val, ignoreCase, out num, out num2);
        }


        public int RowIndexOf(string value, int column)
        {
            return this.RowIndexOf(value, column, 0, false);
        }


        public int RowIndexOf(string value, int column, bool ignoreCase)
        {
            return this.RowIndexOf(value, column, 0, ignoreCase);
        }


        public int RowIndexOf(string value, int column, int startingRow)
        {
            return this.RowIndexOf(value, column, startingRow, false);
        }


        public int RowIndexOf(string value, int column, int startingRow, bool ignoreCase)
        {
            int result;
            if (column < 0 || column >= this.Columns)
            {
                result = -1;
            }
            else
            {
                if (startingRow < 0)
                {
                    startingRow = 0;
                }
                for (int i = startingRow; i < this.Rows; i++)
                {
                    if (0 == string.Compare(this[i, column], value, ignoreCase))
                    {
                        return i;
                    }
                }
                result = -1;
            }
            return result;
        }


        public bool ContainsDuplicate(int row, int col)
        {
            int num;
            int num2;
            return this.ContainsDuplicate(row, col, false, out num, out num2);
        }


        public bool ContainsDuplicate(int row, int col, bool ignoreCase)
        {
            int num;
            int num2;
            return this.ContainsDuplicate(row, col, ignoreCase, out num, out num2);
        }


        public bool ContainsDuplicate(int inRow, int inCol, out int outRow, out int outCol)
        {
            return this.ContainsDuplicate(inRow, inCol, false, out outRow, out outCol);
        }


        public bool ContainsDuplicate(int inRow, int inCol, bool ignoreCase, out int outRow, out int outCol)
        {
            outRow = -1;
            outCol = -1;
            for (int i = 0; i < this.Rows; i++)
            {
                for (int j = 0; j < this.Columns; j++)
                {
                    if (i != inRow || j != inCol)
                    {
                        if (!(this[i, j] == ""))
                        {
                            if (0 == string.Compare(this[i, j], this[inRow, inCol], ignoreCase))
                            {
                                outRow = i;
                                outCol = j;
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }


        public StringCollection ColumnData(int col)
        {
            StringCollection stringCollection = new StringCollection();
            StringCollection result;
            if (col < 0 || col >= this.Columns)
            {
                result = stringCollection;
            }
            else
            {
                for (int i = 0; i < this.Rows; i++)
                {
                    stringCollection.Add(this[i, col]);
                }
                result = stringCollection;
            }
            return result;
        }


        public void CopyTo(StringTable table)
        {
            if (table == null)
            {
                table = new StringTable();
            }
            table.Rows = this.Rows;
            table.Columns = this.Columns;
            for (int i = 0; i < this.Rows; i++)
            {
                for (int j = 0; j < this.Columns; j++)
                {
                    table[i, j] = this[i, j];
                }
            }
        }


        public int AddRow(StringCollection values)
        {
            this.BeginUpdate();
            int result;
            try
            {
                this.Rows++;
                for (int i = 0; i < values.Count; i++)
                {
                    this[this.Rows - 1, i] = values[i];
                }
                result = this.Rows - 1;
            }
            finally
            {
                this.EndUpdate();
            }
            return result;
        }


        public int AddRow(params string[] values)
        {
            StringCollection stringCollection = new StringCollection();
            for (int i = 0; i < values.Length; i++)
            {
                stringCollection.Add(values[i]);
            }
            return this.AddRow(stringCollection);
        }


        public bool ContainsRow(StringCollection values)
        {
            int num;
            return this.ContainsRow(out num, values);
        }

        public bool ContainsRow(out int row, StringCollection values)
        {
            row = -1;
            for (int i = 0; i < this.Rows; i++)
            {
                bool flag = true;
                for (int j = 0; j < values.Count; j++)
                {
                    if (!this[i, j].Equals(values[j]))
                    {
                        flag = false;
                    }
                    if (flag)
                    {
                        if (j == values.Count - 1)
                        {
                            row = i;
                            return true;
                        }
                    }
                }
            }
            return false;
        }


        public bool ContainsRow(params string[] values)
        {
            int num;
            return this.ContainsRow(out num, values);
        }


        public bool ContainsRow(out int row, params string[] values)
        {
            StringCollection stringCollection = new StringCollection();
            for (int i = 0; i < values.Length; i++)
            {
                stringCollection.Add(values[i]);
            }
            return this.ContainsRow(out row, stringCollection);
        }


        public event EventHandler Updated;


        protected virtual void OnUpdated(EventArgs e)
        {
            if (this.Updated != null)
            {
                this.Updated(this, e);
            }
        }


        protected void DoUpdated()
        {
            if (!this.Updating)
            {
                this.OnUpdated(EventArgs.Empty);
            }
        }


        public event StringTableCellEventHandler CellChanged;


        protected virtual void OnCellChanged(StringTableCellEventArgs e)
        {
            if (this.CellChanged != null)
            {
                this.CellChanged(this, e);
            }
        }


        protected void DoCellChanged(int row, int col, string value)
        {
            this.OnCellChanged(new StringTableCellEventArgs(row, col, value));
        }


        private ArrayList rowContents = new ArrayList();


        private int UpdatingCount = 0;


        private int _Columns = 0;


        private bool _AutoTrim = false;


        public CompareItems OverrideCompareItems;


        public CompareItemsWithColumn OverrideCompareItemsWithColumn;
    }
}
