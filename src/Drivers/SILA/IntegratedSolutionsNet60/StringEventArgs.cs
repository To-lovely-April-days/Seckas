using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public class StringEventArgs : EventArgs
    {
        public StringEventArgs(string value)
        {
            this._Value = value;
        }


        public string Value
        {
            get
            {
                return this._Value;
            }
        }


        private string _Value = null;
    }
}
