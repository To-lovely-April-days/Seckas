
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Hardware;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.LayoutModule.Controls;
using BioFoundry.LayoutModule.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using Prism.Mvvm;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Application = System.Windows.Application;
using ConfigurationManager = BioFoundry.ApplicationManager.Managers.ConfigurationManager;
using Instrument = BioFoundry.ApplicationManager.Instruments.Instrument;

namespace BioFoundry.LayoutModule.ViewModels
{
    public class LayoutViewModel : BindableBase//, IPartImportsSatisfiedNotification
    {

        private ConfigurationManager _configurationManager;
        private IEnumerable<Instrument> _ExposedInstruments;
        public IEnumerable<Instrument> ExposedInstruments
        {
            get
            {
                if (_ExposedInstruments == null)
                {
                    _ExposedInstruments = BootStrapper.GetInstances<Instrument>();
                }
                return _ExposedInstruments;
            }
        }
        public List<InstrumentGroup> Instruments
        {
            get
            {
                return ExposedInstruments.GroupBy(x => x.Category)
                   .Select(group => new InstrumentGroup
                   {
                       CategoryNameStr = LanguageManager.Instance.GetLangValue(group.Key.ToString()),
                       InstrumentModels = group.ToList()
                   }).ToList();
            }
        }

        public List<LayoutToolMenuModel> LayoutToolMenus
        {
            get
            {
                return new List<LayoutToolMenuModel>()
                {
                    new LayoutToolMenuModel()
                    {
                        LayoutToolIco="\ue656",  LayoutToolName=LanguageManager.Instance.GetLangValue("Rename"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("Rename"),
                        LayoutToolCommand=new XRelayCommand<object>(o =>
                        {
                             var item= SelectedItem as Instrument;
                            if(item !=null)
                            {
                              RenameInstrument.Execute(item);
                            }
                        })
                    },
                    new LayoutToolMenuModel()
                    {
                        LayoutToolIco="\ue642",  LayoutToolName=LanguageManager.Instance.GetLangValue("MoveTop"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("MoveTop"),
                        LayoutToolCommand=new XRelayCommand<object>(o =>
                        {
                             var item= SelectedItem as Instrument;
                            if(item !=null)
                            {
                                InstrumentsOnDeck.Remove(item);
                                InstrumentsOnDeck.Add(item);
                                SelectionManager.Select(this, item);
                            } 
                        }) 
                    },
                     new LayoutToolMenuModel()
                     {
                         LayoutToolIco="\ue650",  LayoutToolName=LanguageManager.Instance.GetLangValue("MoveBottom"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("MoveBottom"),
                        LayoutToolCommand=new XRelayCommand<object>(o =>
                        {
                                 var item= SelectedItem as Instrument;
                            if(item !=null)
                            {
                                InstrumentsOnDeck.Remove(item);
                                InstrumentsOnDeck.Insert(0, item);
                                SelectionManager.Select(this, item);
                            } 
                        }) 
                     },
                     new LayoutToolMenuModel()
                     {
                         LayoutToolIco="\ue63e",  LayoutToolName=LanguageManager.Instance.GetLangValue("Delete"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("Delete"),
                          LayoutToolCommand=new XRelayCommand<object>(o =>
                        {
                                 var item= SelectedItem as Instrument;
                                if(item !=null)
                                {
                                    DeleteInstrument.Execute(item);
                                }
                        })

                     },
                     new LayoutToolMenuModel()
                     {
                         LayoutToolIco="\ue636",  LayoutToolName=LanguageManager.Instance.GetLangValue("Disable"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("Disable"),
                        LayoutToolCommand=new XRelayCommand<object>(o =>
                        {
                                 var item= SelectedItem as Instrument;
                                if(item !=null)
                                {
                                  item.IsDisabled=true;
                                }
                        })

                     },
                     new LayoutToolMenuModel()
                     {
                         LayoutToolIco="\ue654",  LayoutToolName=LanguageManager.Instance.GetLangValue("Enable"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("Enable"),
                       LayoutToolCommand=new XRelayCommand<object>(o =>
                        {
                                 var item= SelectedItem as Instrument;
                                if(item !=null)
                                {
                                  item.IsDisabled=false;
                                }
                        })

                     },
                     new LayoutToolMenuModel(){LayoutToolIco="\ue65c",  LayoutToolName=LanguageManager.Instance.GetLangValue("Option"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("Option")},
                      new LayoutToolMenuModel()
                      {
                          LayoutToolIco="\ue668",  LayoutToolName=LanguageManager.Instance.GetLangValue("Manual"), LayoutDisplayText=LanguageManager.Instance.GetLangValue("Manual"),
                             LayoutToolCommand=new XRelayCommand<object>(o =>
                            {
                                     var item= SelectedItem as Instrument;
                                    if(item !=null)
                                    {
                                     item.Advanced.Execute();
                                    }
                            }) 
                      },

                };
            }
        }
         
        private SelectionManager SelectionManager= BootStrapper.GetInstance<SelectionManager>(); 
        private IMessagingService MessagingService = BootStrapper.GetInstance<IMessagingService>();

        private ProgramManager _ProgramManager;
        public ProgramManager ProgramManager
        {
            get
            {
                if (_ProgramManager == null)
                {
                    _ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                return _ProgramManager;
            }
        }
        public ObservableCollection<Instrument> InstrumentsOnDeck
        {
            get
            {
                if (ProgramManager.CurrentProgram == null)
                { 
                     return null; 
                }
                return ProgramManager.CurrentProgram.Instruments;
            }
        }

        public bool IsLocked
        {
            get
            {
                if (ProgramManager == null || ProgramManager.CurrentProgram == null)
                {
                    return false;
                }
                return ProgramManager.CurrentProgram.AreInstrumentsLockedFromNewAdditions;
            }
            set
            {
                ProgramManager.CurrentProgram.AreInstrumentsLockedFromNewAdditions = value;
                RaisePropertyChanged("IsLocked");
            }
        }

        private double ZoomPrivate = 0.95;
        public double Zoom
        {
            get
            {
                return ZoomPrivate;
            }
            set
            {
                if (ZoomPrivate != value)
                {
                    SetProperty(ref ZoomPrivate, value);
                    if (_configurationManager != null)
                    {
                        _configurationManager.Set("LayoutDesignerScale", ZoomPrivate);
                    }
                }
            }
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


        private WorkcellItem SelectedItemPrivate;


        public ObservableCollection<InstrumentInstanceModel> InstrumentInstances { get; set; } = new ObservableCollection<InstrumentInstanceModel>();
   
   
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
        }

        #endregion
         
        public XRelayCommand<Instrument> CreateInstrument { get; set; } 
        public XRelayCommand<object> RenameInstrument { get; set; } 
        public XRelayCommand RotateInstrumentClockwise { get; set; } 
        public XRelayCommand RotateInstrumentCounterClockwise { get; set; } 
        public XRelayCommand<object> LockCommand { get; set; }

        public XRelayCommand<object> DeleteInstrument { get; set; } 
        public XRelayCommand OpenExportWindow { get; set; } 
        public XRelayCommand Export { get; set; } 
        public XRelayCommand Lock { get; set; } 
        public XRelayCommand Unlock { get; set; } 
        public XRelayCommand<object> Help { get; set; }
        public XRelayCommand LayoutSurface100PCommand { get; set; }

        
        public WorkcellItem SelectedItem
        {
            get
            {
                return SelectedItemPrivate;
            }
            set
            {
                if(SelectedItemPrivate !=value && value !=null)
                {
                  
                    var selectedIns = ProgramManager.CurrentProgram.Instruments.Where(t => t.InstanceName == (value as Instrument)?.InstanceName).FirstOrDefault();
                  if(selectedIns !=null )
                    {
                        foreach (var item in ProgramManager.CurrentProgram.Instruments)
                        {
                            item.IsSelected = false;
                        }
                        selectedIns.IsSelected = true;
                    }
                    SetProperty(ref SelectedItemPrivate, value);

                }
            }
        }

        public bool LayOutIsEnabled { get => _layOutIsEnabled; set { _layOutIsEnabled = value; SetProperty(ref _layOutIsEnabled, value); } }

        private bool _layOutIsEnabled = false;

        public LayoutViewModel()
        {
            LayOutIsEnabled = ProgramManager.User.HasPermission("LayOutIsEnabled");

            SearchCommand = new XRelayCommand<object>(t =>
            {
                var obj = t;
            });

            CollapseCommand = new XRelayCommand<string>(t =>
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
            CreateInstrument = new XRelayCommand<Instrument>(delegate (Instrument obj)
            {
                if(obj==null) return;
                Instrument ins = obj.CreateNewInstance(new InstrumentInstance(obj)
                {
                    InstanceName = CreateUniqueName(obj),
                    LayoutPositionLeftInMillimeters = obj.LayoutPositionLeftInMillimeters,
                    LayoutPositionTopInMillimeters = obj.LayoutPositionTopInMillimeters
                }, loadDefaultValues: true);

                SelectionManager.Select(this, ins);
                if (ProgramManager.CurrentProgram != null)
                {
                    ProgramManager.CurrentProgram.Instruments.Add(ins);
                    ins.OnInstrumentAddedToProgram(ProgramManager.CurrentProgram);
                }
                 
            },(obj) => ProgramManager.User.HasPermission("DragDown"));
            DeleteInstrument = new XRelayCommand<object>(delegate (object o)
            {
                InstrumentDeletionOptionsWindow instrumentDeletionOptionsWindow = new InstrumentDeletionOptionsWindow();
                instrumentDeletionOptionsWindow.Owner = Application.Current.MainWindow;
                instrumentDeletionOptionsWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                instrumentDeletionOptionsWindow.ShowDialog();
                if (instrumentDeletionOptionsWindow.DeleteInstrumentConfirmed)
                {
                    Instrument instrument = o as Instrument;
                    InstrumentsOnDeck.Remove(instrument);
                    instrument.OnRemovedFromProgram(ProgramManager.CurrentProgram);
                    instrument.OnInstrumentDeleted(instrumentDeletionOptionsWindow.DeleteVariables, instrumentDeletionOptionsWindow.DeleteSequences, instrumentDeletionOptionsWindow.DeleteTeachPoints, instrumentDeletionOptionsWindow.DeleteProcedures, instrumentDeletionOptionsWindow.DeleteCommands, instrumentDeletionOptionsWindow.DeleteProcesses, instrumentDeletionOptionsWindow.DeleteDataTables);
                    if (SelectedItem == instrument)
                    {
                        SelectedItem = null;
                        SelectionManager.ClearSelecedItems();
                    }
                }
            },(o) => ProgramManager.User.HasPermission("DragDown"));

            RenameInstrument = new XRelayCommand<object>(delegate (object o)
            {
                new RenameInstrumentViewModel(o as Instrument);
                RaisePropertyChanged("SelectedItem");
            }, (o) => ProgramManager.User.HasPermission("DragDown"));
 
            MessagingService.Subscribe<SelectedItemChangedMessage>(delegate
            {
                UpdateSelection();
            });

            _configurationManager = BootStrapper.GetInstance<ConfigurationManager>();
            if (_configurationManager != null)
            {
                Zoom = _configurationManager.GetOrDefault("LayoutDesignerScale", 0.95);
            }

            LockCommand = new XRelayCommand<object>((t) =>
            {
                IsLocked = (bool)t;
                //IsEnabled = !IsLocked;
                if (IsLocked)
                {
                    ExpanderVisibility = Visibility.Hidden;
                    PaletteVisibility = Visibility.Hidden;
                    SelfWidth = 0;
                }
                else
                {
                    ExpanderVisibility = Visibility.Hidden;
                    PaletteVisibility = Visibility.Visible;
                    SelfWidth = 208;
                }
                MessagingService.SafePublish(new LayoutDesignerLockChangedMessage(this, IsLocked));
            });

            LayoutSurface100PCommand = new XRelayCommand(() =>
            {
                Zoom = 0.5;
            });

        }

        private string CreateUniqueName(Instrument instrument)
        {
            string defaultName = instrument.Name;
           
            if (!string.IsNullOrEmpty(instrument.DefaultInstanceName))
            {
                defaultName = instrument.DefaultInstanceName;
            }
            if (!InstrumentsOnDeck.Any((Instrument i) => i.InstanceName == defaultName))
            {
                string text = defaultName;
                if (ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.AutoAppend1ToFirstInstrument)
                {
                    text += " 1";
                }
                return text;
            }
            int index = 2;
            while (InstrumentsOnDeck.Any((Instrument i) => i.InstanceName == defaultName + " " + index))
            {
                index++;
            }
            return  $"{defaultName} {index}";
        }
         
         
        private void UpdateSelection()
        {
            SelectedItem = SelectionManager.CurrentlySelectedItems.Where((object i) => i is WorkcellItem).Cast<WorkcellItem>().FirstOrDefault();
            Instrument instrument = SelectedItem as Instrument;
            if (instrument != null)
            {
                //ContextualHelpManager instance = BootStrapper.GetInstance<ContextualHelpManager>();
                //ShowHelp = instance.HelpExisits(instrument);
            }
        }

    }
}
