using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.ViewModels;
using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace BioFoundry.LiquidHandler.Deck
{
    [DataContract]
    public class Nest : BaseViewModel
    {
        private string NamePrivate;
        private double XPrivate;
        private double YPrivate;
        private double WidthPrivate;
        private double HeightPrivate;

        [DataMember(Order = 1)]
        public string Name
        {
            get => this.NamePrivate;
            set
            {
                //if (!(this.NamePrivate != value))
                //    return;
                this.NamePrivate = value;
                //this.OnPropertyChanged(nameof(Name));
                RaisePropertyChanged("Name");
            }
        }
        [DataMember(Order = 1)]

        public double X
        {
            get => this.XPrivate;
            set
            {
                if (this.XPrivate == value)
                    return;
                this.XPrivate = value;
                //this.OnPropertyChanged(nameof(X));
                RaisePropertyChanged("X");
            }
        }
        [DataMember(Order = 1)]

        public double Y
        {
            get => this.YPrivate;
            set
            {
                if (this.YPrivate == value)
                    return;
                this.YPrivate = value;
                //this.OnPropertyChanged(nameof(Y));
                RaisePropertyChanged("Y");
            }
        }

        [DataMember(Order = 1)]
        public double Width
        {
            get => this.WidthPrivate;
            set
            {
                if (this.WidthPrivate == value)
                    return;
                this.WidthPrivate = value;
                //this.OnPropertyChanged(nameof(Width));
                RaisePropertyChanged("Width");
            }
        }

        [DataMember(Order = 1)]
        public double Height
        {
            get => this.HeightPrivate;
            set
            {
                if (this.HeightPrivate == value)
                    return;
                this.HeightPrivate = value;
                RaisePropertyChanged("Height");
                //this.OnPropertyChanged(nameof(Height));
            }
        }
    }
}
