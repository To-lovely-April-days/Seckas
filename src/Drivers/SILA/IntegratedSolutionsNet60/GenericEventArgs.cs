using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegratedSolutionsNet60
{
    public class GenericEventArgs<T> : EventArgs
    {
        public T Value
        {
            get
            {
                return this._Value;
            }
        }

        public GenericEventArgs(T value)
        {
            this._Value = value;
        }

        private T _Value;
    }
}
