using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.ViewModels;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Deck
{ 
    [DataContract]
    public class DeckLayout : BaseViewModel
    {
        private string NamePrivate;
        private string DeckImageUriPrivate;
        private double WidthInMMPrivate;
        private double HeightInMMPrivate;
        private double NestWidthPrivate = 35.0;
        private double NestHeightPrivate = 20.0;
        private ObservableCollection<Nest> NestsPrivate = new ObservableCollection<Nest>();



        [DataMember(Order =0)]
        public ObservableCollection<Nest> Nests
        {
            get => this.NestsPrivate;
            set
            {
                //if (this.NestsPrivate == value)
                //    return;
                this.NestsPrivate = value;
                RaisePropertyChanged("Nests");
            }
        }


        [DataMember(Order = 2)]
        public string Name
        {
            get => this.NamePrivate;
            set
            {
                //if (!(this.NamePrivate != value))
                //    return;
                this.NamePrivate = value;
                RaisePropertyChanged("Name");
            }
        }
        [DataMember(Order = 2)]
        public string DeckImageUri
        {
            get => this.DeckImageUriPrivate;
            set
            {
                //if (!(this.DeckImageUriPrivate != value))
                //    return;
                this.DeckImageUriPrivate = value;
                RaisePropertyChanged("DeckImageUri");
            }
        }
        [DataMember(Order = 2)]
        public double WidthInMM
        {
            get => this.WidthInMMPrivate;
            set
            {
                //if (this.WidthInMMPrivate == value)
                    //return;
                this.WidthInMMPrivate = value;
                RaisePropertyChanged("WidthInMM");
            }
        }
        [DataMember(Order = 2)]
        public double HeightInMM
        {
            get => this.HeightInMMPrivate;
            set
            {
                //if (this.HeightInMMPrivate == value)
                //    return;
                this.HeightInMMPrivate = value;
                RaisePropertyChanged("HeightInMM");
            }
        }
        [DataMember(Order = 2)]
        public double NestWidth
        {
            get => this.NestWidthPrivate;
            set
            {
                //if (this.NestWidthPrivate == value)
                //    return;
                this.NestWidthPrivate = value;
                RaisePropertyChanged("NestWidth");
                this.UpdateNestDimensions();
            }
        }
        [DataMember(Order = 2)]

        public double NestHeight
        {
            get => this.NestHeightPrivate;
            set
            {
                //if (this.NestHeightPrivate == value)
                //    return;
                this.NestHeightPrivate = value;
                RaisePropertyChanged("NestHeight");
                this.UpdateNestDimensions();
            }
        } 


        private void UpdateNestDimensions()
        {
            foreach (Nest nest in (Collection<Nest>)this.Nests)
            {
                if (nest.Width != this.NestWidth)
                    nest.Width = this.NestWidth;
                if (nest.Height != this.NestHeight)
                    nest.Height = this.NestHeight;
            }
        }
    }
}
