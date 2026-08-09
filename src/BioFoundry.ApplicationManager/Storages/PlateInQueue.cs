using BioFoundry.ApplicationManager.Datas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Storages
{
    public class PlateInQueue : DataTableRowBase
    {
        private string BarcodePrivate;

        private string DataPrivate;

        private string TimePrivate;

        private string DurationPrivate;

        private string BatchPrivate;

        private bool CompletePrivate;

        private string UserPrivate;

        public string Barcode
        {
            get
            {
                return BarcodePrivate;
            }
            set
            {
                if (BarcodePrivate != value)
                {
                    BarcodePrivate = value;
                    OnPropertyChanged("Barcode");
                }
            }
        }

        public string Data
        {
            get
            {
                return DataPrivate;
            }
            set
            {
                if (DataPrivate != value)
                {
                    DataPrivate = value;
                    OnPropertyChanged("Data");
                }
            }
        }

        public string Time
        {
            get
            {
                return TimePrivate;
            }
            set
            {
                if (TimePrivate != value)
                {
                    TimePrivate = value;
                    OnPropertyChanged("Time");
                }
            }
        }

        public string Duration
        {
            get
            {
                return DurationPrivate;
            }
            set
            {
                if (DurationPrivate != value)
                {
                    DurationPrivate = value;
                    OnPropertyChanged("Duration");
                }
            }
        }

        public string Batch
        {
            get
            {
                return BatchPrivate;
            }
            set
            {
                if (BatchPrivate != value)
                {
                    BatchPrivate = value;
                    OnPropertyChanged("Batch");
                }
            }
        }

        public bool Complete
        {
            get
            {
                return CompletePrivate;
            }
            set
            {
                if (CompletePrivate != value)
                {
                    CompletePrivate = value;
                    OnPropertyChanged("Complete");
                }
            }
        }

        public string User
        {
            get
            {
                return UserPrivate;
            }
            set
            {
                if (UserPrivate != value)
                {
                    UserPrivate = value;
                    OnPropertyChanged("User");
                }
            }
        }
    }
}
