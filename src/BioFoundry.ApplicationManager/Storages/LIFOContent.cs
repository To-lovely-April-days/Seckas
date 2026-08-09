using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Storages
{
    public class LIFOContent : Content
    {
        private int PlatesInStackPrivate;

        private bool IsLiddedPrivate;

        private bool IsSealedPrivate;

        public int PlatesInStack
        {
            get
            {
                return PlatesInStackPrivate;
            }
            set
            {
               SetProperty(ref PlatesInStackPrivate, value);
            }
        }

        public LIFODirection Direction { get; set; }

        public bool IsLidded
        {
            get
            {
                return IsLiddedPrivate;
            }
            set
            {
              SetProperty(ref IsLiddedPrivate, value);
            }
        }

        public bool IsSealed
        {
            get
            {
                return IsSealedPrivate;
            }
            set
            {
                SetProperty(ref IsSealedPrivate, value);
            }
        }

        public override void Clear()
        {
            PlatesInStack = 0;
        }
    }
}
