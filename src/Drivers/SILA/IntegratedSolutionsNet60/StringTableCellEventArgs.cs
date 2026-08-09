using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public class StringTableCellEventArgs : EventArgs
    {
        public int Row
        {
            get
            {
                return this._Row;
            }
        }


        public int Col
        {
            get
            {
                return this._Col;
            }
        }


        public string Value
        {
            get
            {
                return this._Value;
            }
        }


        public StringTableCellEventArgs(int r, int c, string value)
        {
            this._Row = r;
            this._Col = c;
            this._Value = value;
        }

        private int _Row;

        private int _Col;

        private string _Value;
    }
}
