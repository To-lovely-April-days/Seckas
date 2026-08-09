using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.LayoutModule.Models;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BioFoundry.LayoutModule.ViewModels
{
    public class InstrumentPaletteViewModel : BindableBase
    {
        public ICommand SearchCommand { get; set; }
        public ICommand CollapseCommand { get; set; }

        private Visibility _PaletteVisibility;
        public Visibility PaletteVisibility
        {
            get { return _PaletteVisibility; }
            set { SetProperty(ref _PaletteVisibility, value); }
        }

        private Visibility _ExpanderVisibility= Visibility.Hidden;
        public Visibility ExpanderVisibility
        {
            get { return _ExpanderVisibility; }
            set { SetProperty(ref _ExpanderVisibility, value); }
        } 
        private double _SelfWidth = 208;
        public double SelfWidth
        {
            get { return _SelfWidth; }
            set { SetProperty(ref _SelfWidth, value); }
        }

        public ObservableCollection<InstrumentInstanceModel> InstrumentInstances { get; set; } = new ObservableCollection<InstrumentInstanceModel>();
        public ObservableCollection<InstrumentGroup> Instruments { get; set; } = new ObservableCollection<InstrumentGroup>();

        public InstrumentPaletteViewModel()
        {
            SearchCommand = new DelegateCommand<object>(t =>
            {
                var obj = t;
            });

            CollapseCommand = new DelegateCommand<string>(t =>
            {
                switch (t)
                {
                    case "Expand":
                        {
                            ExpanderVisibility = Visibility.Hidden;
                            PaletteVisibility = Visibility.Visible;
                            SelfWidth = 208;
                            break;
                        }
                    case "Collapse":
                        {
                            ExpanderVisibility = Visibility.Visible;
                            PaletteVisibility = Visibility.Hidden;
                            SelfWidth = 22;
                            break;
                        }
                } 
            });

            InitInstrumentInstances();
        }

        private void InitInstrumentInstances()
        {
            for (int i = 1; i < 6; i++)
            { 
                InstrumentInstances.Add(new InstrumentInstanceModel { 
                    Index = i, 
                    Name = $"仪器{i}" , 
                    DisableStatus= i%2==0 ? true:false,

                    PicturePath= $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentIcos/{i}.png" 
                });
            }
             
            InstrumentGroup group1 = new InstrumentGroup() { CategoryName = LangProvider.Localize(InstrumentCategory.Robots.ToString()) };
            group1.InstrumentModels?.Add(new InstrumentModel
            {
                Name="KX2",
                Manufacturer="ABB",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/1.png" 
            });
            group1.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX3",
                Manufacturer = "SIEMENS",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/2.png"
            });
            group1.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX4",
                Manufacturer = "BioHandler",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/3.png"
            });
            group1.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX3",
                Manufacturer = "SIEMENS",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/2.png"
            });
            group1.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX4",
                Manufacturer = "BioHandler",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/3.png"
            });

            InstrumentGroup group2 = new InstrumentGroup() { CategoryName = LangProvider.Localize(InstrumentCategory.Storage.ToString()) };
            group2.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX2",
                Manufacturer = "ABB",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/1.png"
            });
            group2.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX3",
                Manufacturer = "SIEMENS",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/PCR.png"
            });
            Instruments.Add(group1);
            Instruments.Add(group2);

        }

    }
}
