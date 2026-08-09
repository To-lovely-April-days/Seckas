
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.LayoutModule.Models;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BioFoundry.LayoutModule.ViewModels
{
    public class LayoutViewModel : BindableBase
    {
        [ImportMany]
        public ObservableCollection<Lazy<Instrument>> LazyInstruments { get; set; }
        
        private List<Instrument> _Instruments;
        public IEnumerable<Instrument> ExposeInstruments
        {
            get
            {
                if (_Instruments == null)
                {
                    _Instruments = new List<Instrument>();
                    foreach (Lazy<Instrument> lazyInstrument in LazyInstruments)
                    {
                        try
                        {
                            Instrument value = lazyInstrument.Value;
                            _Instruments.Add(value);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error loading instrument, please check to make sure the driver is up to date: " + ex.Message);
                        }
                    }
                }
                return _Instruments;
            }
        }

        public LayoutViewModel()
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
            InitLayoutToolMenus();

            var ins = ExposeInstruments;
        }

        #region InstrumentPalette
        public ICommand SearchCommand { get; set; }
        public ICommand CollapseCommand { get; set; }

        private Visibility _PaletteVisibility;
        public Visibility PaletteVisibility
        {
            get { return _PaletteVisibility; }
            set { SetProperty(ref _PaletteVisibility, value); }
        }

        private Visibility _ExpanderVisibility = Visibility.Hidden;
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

        private InstrumentInstanceModel _SelectedInstance;
        public InstrumentInstanceModel SelectedInstance
        {
            get { return _SelectedInstance; }
            set { SetProperty(ref _SelectedInstance, value); }
        }

        public ObservableCollection<InstrumentInstanceModel> InstrumentInstances { get; set; } = new ObservableCollection<InstrumentInstanceModel>();
        public ObservableCollection<InstrumentGroup> Instruments { get; set; } = new ObservableCollection<InstrumentGroup>();
        private void InitInstrumentInstances()
        {
            for (int i = 1; i < 6; i++)
            {
                InstrumentInstances.Add(new InstrumentInstanceModel
                {
                    Index = i,
                    Name = $"仪器{i}",
                    DisableStatus = i % 2 == 0 ? true : false,

                    PicturePath = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentIcos/{i}.png"
                });
            }

            InstrumentGroup group1 = new InstrumentGroup() { CategoryName = LangProvider.Localize(InstrumentCategory.Robots.ToString()) };
            group1.InstrumentModels?.Add(new InstrumentModel
            {
                Name = "KX2",
                Manufacturer = "ABB",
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

        #endregion

        #region LayoutSuface
        public List<LayoutToolMenuModel> LayoutToolMenus { get; set; } = new List<LayoutToolMenuModel>();

        private void InitLayoutToolMenus()
        {
            LayoutToolMenus = new List<LayoutToolMenuModel>()
            {
                new LayoutToolMenuModel(){LayoutToolIco="\ue656",  LayoutToolName="ReName", LayoutDisplayText=LangProvider.Localize("ReName")},
                new LayoutToolMenuModel(){LayoutToolIco="\ue642",  LayoutToolName="MoveTop", LayoutDisplayText=LangProvider.Localize("MoveTop")},
                 new LayoutToolMenuModel(){LayoutToolIco="\ue650",  LayoutToolName="MoveBottom", LayoutDisplayText=LangProvider.Localize("MoveBottom")},
                 new LayoutToolMenuModel(){LayoutToolIco="\ue63e",  LayoutToolName="Delete", LayoutDisplayText=LangProvider.Localize("Delete")},
                 new LayoutToolMenuModel(){LayoutToolIco="\ue636",  LayoutToolName="Disable", LayoutDisplayText=LangProvider.Localize("Disable")},
                 new LayoutToolMenuModel(){LayoutToolIco="\ue654",  LayoutToolName="Enable", LayoutDisplayText=LangProvider.Localize("Enable")},
                 new LayoutToolMenuModel(){LayoutToolIco="\ue65c",  LayoutToolName="Option", LayoutDisplayText=LangProvider.Localize("Option")},
                  new LayoutToolMenuModel(){LayoutToolIco="\ue668",  LayoutToolName="Manual", LayoutDisplayText=LangProvider.Localize("Manual")},

            };
        }

        #endregion

    }
}
