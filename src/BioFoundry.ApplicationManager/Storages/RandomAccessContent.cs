using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Storages
{
    public class RandomAccessContent : Content
    {
        private string BarcodePrivate;

        private string PreviousBarcodePrivate;

        private string PlacedByProcessPrivate;

        private bool HasBeenRunPrivate;

        private bool IsLiddedPrivate;

        private bool IsSealedPrivate;

        private DateTime IncubationStartTimePrivate;

        private TimeSpan IncubationDurationPrivate;

        public int Shelf { get; set; }

        public string Barcode
        {
            get
            {
                return BarcodePrivate;
            }
            set
            {SetProperty(ref BarcodePrivate, value);
            }
        }

        public string PreviousBarcode
        {
            get
            {
                return PreviousBarcodePrivate;
            }
            set
            {
                SetProperty(ref PreviousBarcodePrivate, value);
            }
        }

        public bool HasBeenRun
        {
            get
            {
                return HasBeenRunPrivate;
            }
            set
            {
               SetProperty(ref HasBeenRunPrivate,value); 
            }
        }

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
        public string PlacedByProcess
        {
            get
            {
                return PlacedByProcessPrivate;
            }
            set
            {
                SetProperty(ref PlacedByProcessPrivate, value);
            }
        }
        public DateTime IncubationStartTime
        {
            get
            {
                return IncubationStartTimePrivate;
            }
            set
            {
                SetProperty(ref IncubationStartTimePrivate, value);
            }
        }

        public TimeSpan IncubationDuration
        {
            get
            {
                return IncubationDurationPrivate;
            }
            set
            {
              SetProperty(ref IncubationDurationPrivate, value);
            }
        }

        public override void Clear()
        {
            Barcode = string.Empty;
            PreviousBarcode = string.Empty;
            IncubationStartTime = default(DateTime);
            IncubationDuration = default(TimeSpan);
        }
    }
}
