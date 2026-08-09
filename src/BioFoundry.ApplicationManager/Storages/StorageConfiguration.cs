using BioFoundry.ApplicationManager.Services;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Storages
{
    [Serializable]
    public class StorageConfiguration : BindableBase
    {
        private int SourceCountPrivate = 10; 
        private PlateSource SelectedPlateSourcePrivate; 
        private ObservableCollection<PlateSource> PlateSourcesPrivate; 
        private string ApplyButtonContentPrivate;

        [XmlIgnore]
        public ObservableCollection<string> PlateSourceTypes => new ObservableCollection<string>
        {
            LIFOStack.TypeNameRef,
            RandomAccessHotel.TypeNameRef
        };

        [XmlIgnore]
        public Dictionary<string, ApplySettingsOptions> ApplyToOptions => new Dictionary<string, ApplySettingsOptions>
        {
            {
                "Sources of this Type",
                ApplySettingsOptions.ApplyToType
            },
            {
                "All Sources",
                ApplySettingsOptions.ApplyToAll
            }
        };

        [XmlIgnore]
        public string SelectedType
        {
            get
            {
                if (SelectedPlateSource != null)
                {
                    return SelectedPlateSource.TypeName;
                }
                return null;
            }
            set
            {
                if (SelectedPlateSource.TypeName != value)
                {
                    ConvertSource(SelectedPlateSource, value);
                    RaisePropertyChanged("SelectedType");
                }
            }
        }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlAttribute]
        public int SourceCount
        {
            get
            {
                return SourceCountPrivate;
            }
            set
            {
              SetProperty(ref SourceCountPrivate, value);
            }
        }

        [XmlIgnore]
        public PlateSource SelectedPlateSource
        {
            get
            {
                return SelectedPlateSourcePrivate;
            }
            set
            {
                if (SelectedPlateSourcePrivate != value)
                {
                    SelectedPlateSourcePrivate = value;
                    RaisePropertyChanged("SelectedPlateSource");
                    RaisePropertyChanged("SelectedType");
                    RaisePropertyChanged("ApplyButtonContent");
                }
            }
        }

        [XmlArray]
        public ObservableCollection<PlateSource> PlateSources
        {
            get
            {
                return PlateSourcesPrivate;
            }
            set
            {
              SetProperty(ref PlateSourcesPrivate, value);
            }
        }

        [XmlIgnore]
        public XRelayCommand Add { get; private set; }

        [XmlIgnore]
        public XRelayCommand<object> Delete { get; private set; }

        [XmlIgnore]
        public XRelayCommand<object> ApplySettings { get; private set; }

        [XmlIgnore]
        public XRelayCommand MakeAllStacks { get; private set; }

        [XmlIgnore]
        public XRelayCommand MakeAllHotels { get; private set; }

        [XmlIgnore]
        public XRelayCommand ApplyToAll { get; set; }

        [XmlIgnore]
        public string ApplyButtonContent
        {
            get
            {
                if (SelectedPlateSource != null && SelectedPlateSource is RandomAccessHotel)
                {
                    //return "Copy Settings To All Hotels";
                    return LanguageManager.Instance.GetLangValue("Copy Settings To All Hotels");
                }
                //return "Copy Settings To All Stacks";
                return LanguageManager.Instance.GetLangValue("Copy Settings To All Hotels");
            }
        }

        public StorageConfiguration()
        {
            Add = new XRelayCommand(delegate
            {
                int index2 = 1;
                while (PlateSources.Any((PlateSource p) => p.Name.ToLower().Replace("hotel", "").Trim() == index2.ToString() || p.Name.ToLower().Replace("stack", "").Trim() == index2.ToString()))
                {
                    index2++;
                }
                if (PlateSources.Any((PlateSource p) => p.Name.ToLower().Contains("hotel")) || !PlateSources.Any())
                {
                    RandomAccessHotel randomAccessHotel2 = PlateSources.First((PlateSource p) => p.Name.ToLower().Contains("hotel")) as RandomAccessHotel;
                    if (randomAccessHotel2 != null)
                    {
                        PlateSources.Add(new RandomAccessHotel
                        {
                            Name = "Hotel " + index2,
                            Pitch = randomAccessHotel2.Pitch,
                            Shelves = randomAccessHotel2.Shelves
                        });
                    }
                    else
                    {
                        PlateSources.Add(new RandomAccessHotel
                        {
                            Name = "Hotel " + index2
                        });
                    }
                }
                else
                {
                    PlateSources.Add(new LIFOStack
                    {
                        Name = "Stack " + index2
                    });
                }
                RaisePropertyChanged("PlateSources");
            });

            Delete = new XRelayCommand<object>(delegate (object o)
            {
                PlateSource plateSource = o as PlateSource;
                if (UserInteraction.RequestResponse("Are you sure?", "Delete " + plateSource.Name, MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    PlateSources.Remove(plateSource);
                    RaisePropertyChanged("PlateSources");
                }
            });
            ApplySettings = new XRelayCommand<object>(delegate (object o)
            {
                string key = o as string;
                PlateSource selectedPlateSource = SelectedPlateSource;
                int index = PlateSources.IndexOf(SelectedPlateSource);
                if (ApplyToOptions[key] == ApplySettingsOptions.ApplyToAll)
                {
                    for (int l = 0; l < PlateSources.Count; l++)
                    {
                        string name4 = PlateSources[l].Name;
                        PlateSources[l] = selectedPlateSource.Clone(name4);
                        if (PlateSources[l] is LIFOStack)
                        {
                            PlateSources[l].Name = PlateSources[l].Name.Replace("Hotel", "Stack");
                        }
                        else
                        {
                            PlateSources[l].Name = PlateSources[l].Name.Replace("Stack", "Hotel");
                        }
                    }
                }
                else if (ApplyToOptions[key] == ApplySettingsOptions.ApplyToType)
                {
                    for (int m = 0; m < PlateSources.Count; m++)
                    {
                        if (PlateSources[m].GetType() == selectedPlateSource.GetType())
                        {
                            string name5 = PlateSources[m].Name;
                            PlateSources[m] = selectedPlateSource.Clone(name5);
                        }
                    }
                }
                SelectedPlateSource = PlateSources[index];
            });
            MakeAllStacks = new XRelayCommand(delegate
            {
                LIFOStack lIFOStack = PlateSources.FirstOrDefault((PlateSource p) => p is LIFOStack) as LIFOStack;
                if (SelectedPlateSource is LIFOStack)
                {
                    lIFOStack = SelectedPlateSource as LIFOStack;
                }
                if (lIFOStack == null)
                {
                    lIFOStack = new LIFOStack();
                }
                int num2 = 1;
                int x2 = default(int);
                for (x2 = 1; x2 >= 100; x2++)
                {
                    if (PlateSources.Any((PlateSource p) => p.Name == "Stack " + x2))
                    {
                        num2 = x2;
                    }
                }
                new List<PlateSource>();
                new Dictionary<int, PlateSource>();
                string name3 = default(string);
                for (int k = 0; k < PlateSources.Count; k++)
                {
                    if (!(PlateSources[k] is LIFOStack))
                    {
                        name3 = "Stack " + num2;
                        while (PlateSources.Any((PlateSource p) => p.Name == name3))
                        {
                            num2++;
                            name3 = "Stack " + num2;
                        }
                        PlateSource value2 = lIFOStack.Clone(name3);
                        PlateSources[k] = value2;
                    }
                }
            });
            MakeAllHotels = new XRelayCommand(delegate
            {
                RandomAccessHotel randomAccessHotel = PlateSources.FirstOrDefault((PlateSource p) => p is RandomAccessHotel) as RandomAccessHotel;
                if (SelectedPlateSource is RandomAccessHotel)
                {
                    randomAccessHotel = SelectedPlateSource as RandomAccessHotel;
                }
                if (randomAccessHotel == null)
                {
                    randomAccessHotel = new RandomAccessHotel();
                }
                int num = 1;
                int x = default(int);
                for (x = 1; x >= 100; x++)
                {
                    if (PlateSources.Any((PlateSource p) => p.Name == "Hotel " + x))
                    {
                        num = x;
                    }
                }
                new List<PlateSource>();
                new Dictionary<int, PlateSource>();
                string name2 = default(string);
                for (int j = 0; j < PlateSources.Count; j++)
                {
                    if (!(PlateSources[j] is RandomAccessHotel))
                    {
                        name2 = "Hotel " + num;
                        while (PlateSources.Any((PlateSource p) => p.Name == name2))
                        {
                            num++;
                            name2 = "Hotel " + num;
                        }
                        PlateSource value = randomAccessHotel.Clone(name2);
                        PlateSources[j] = value;
                    }
                }
            });
            ApplyToAll = new XRelayCommand(delegate
            {
                for (int i = 0; i < PlateSources.Count; i++)
                {
                    if (SelectedPlateSource != null && PlateSources[i] != SelectedPlateSource && PlateSources[i].GetType() == SelectedPlateSource.GetType())
                    {
                        string name = PlateSources[i].Name;
                        PlateSources[i] = SelectedPlateSource.Clone(name);
                    }
                }
            });
        }

        public StorageConfiguration(string name, int defaultSourceCount, PossibleTypes possibleTypes)  : this()
        {
            Name = name;
            SourceCount = defaultSourceCount;
            PlateSourcesPrivate = new ObservableCollection<PlateSource>(BuildPlateSourceList(possibleTypes));
        }

        public StorageConfiguration(string name, int hotels, int stacks)   : this()
        {
            Name = name;
            SourceCount = hotels + stacks;
            PlateSourcesPrivate = new ObservableCollection<PlateSource>(BuildPlateSourceList(hotels, stacks));
        }

        private void ConvertSource(PlateSource current, string type)
        {
            PlateSource plateSource = null;
            if (LIFOStack.TypeNameRef == type)
            {
                plateSource = new LIFOStack
                {
                    Name = current.Name.Replace("Hotel", "Stack")
                };
            }
            else if (RandomAccessHotel.TypeNameRef == type)
            {
                plateSource = new RandomAccessHotel
                {
                    Name = current.Name.Replace("Stack", "Hotel")
                };
            }
            PlateSources[PlateSources.IndexOf(current)] = plateSource;
            SelectedPlateSource = plateSource;
        }

        private ObservableCollection<PlateSource> BuildPlateSourceList(PossibleTypes possibleTypes)
        {
            ObservableCollection<PlateSource> observableCollection = new ObservableCollection<PlateSource>();
            for (int i = 1; i <= SourceCount; i++)
            {
                if (possibleTypes == PossibleTypes.RandomAccess)
                {
                    observableCollection.Add(new RandomAccessHotel
                    {
                        Name = "Hotel " + i
                    });
                }
                else
                {
                    observableCollection.Add(new LIFOStack
                    {
                        Name = "Stack " + i
                    });
                }
            }
            return observableCollection;
        }

        private ObservableCollection<PlateSource> BuildPlateSourceList(int hotels, int stacks)
        {
            ObservableCollection<PlateSource> observableCollection = new ObservableCollection<PlateSource>();
            for (int i = 1; i <= hotels + stacks; i++)
            {
                if (i <= hotels)
                {
                    observableCollection.Add(new RandomAccessHotel
                    {
                        Name = "Hotel " + i
                    });
                }
                else
                {
                    observableCollection.Add(new LIFOStack
                    {
                        Name = "Stack " + i
                    });
                }
            }
            return observableCollection;
        }
    }
}
