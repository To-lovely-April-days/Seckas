using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public class BoolEventArgs : EventArgs
    {
        public BoolEventArgs(bool value)
        {
            this._Value = value;
        }


        public bool Value
        {
            get
            {
                return this._Value;
            }
        }

        private bool _Value = false;
    }
}
