using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Storages;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Controls.Languages;
using BioFoundry.StorageBaseDrvier.Processes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Threading;

namespace BioFoundry.StorageBaseDrvier
{
    [Export(typeof(Instrument))]
    public class StorageWedgeInstrument : UniversalStorageInstrument 
    {
        public StorageWedgeInstrument()
        {
            try
            {
                PropertyInfo propertyInfo = (from p in (this).GetType().GetProperties()
                                             where p.Name == "ImplementsStreamlinedProcessTiming"
                                             select p).FirstOrDefault();
                if (propertyInfo != null)
                {
                    propertyInfo.SetValue(this, true);
                }
            }
            catch (Exception)
            {
            }
            base.IsLinkable = true;
            base.Name = LanguageManager.Instance.GetLangValue("Plate Storage");
            base.Manufacturer = "Universal";
            base.ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
            base.Description = "Generic plate storage driver for random access hotels and LIFO stacks.";
            
            base.Configurations = new ObservableCollection<InstrumentConfiguration>
            {
                new InstrumentConfiguration
                {
                    Name = "Quad",
                    HeightInMilliMeters = 533.4,
                    WidthInMilliMeters = 762.0,
                    ImageUrl = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/pie.png"
                },
                new InstrumentConfiguration
                {
                    Name = "Single Hotel",
                    HeightInMilliMeters = 203.2,
                    WidthInMilliMeters = 152.39999999999998,
                    ImageUrl = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png"
                },
                new InstrumentConfiguration
                {
                    Name = "Single Stack",
                    HeightInMilliMeters = 203.2,
                    WidthInMilliMeters = 152.39999999999998,
                    ImageUrl = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitStack.png"
                },
                new InstrumentConfiguration
                {
                    Name = "Dual Hotel",
                    HeightInMilliMeters = 228.6,
                    WidthInMilliMeters = 279.4,
                    ImageUrl = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotelDual.png"
                },
                new InstrumentConfiguration
                {
                    Name = "Carousel",
                    HeightInMilliMeters = 711.19999999999993,
                    WidthInMilliMeters = 711.19999999999993,
                    ImageUrl = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/carousel.png"
                },
                new InstrumentConfiguration
                {
                    Name = "QTray",
                    HeightInMilliMeters = 243.0,
                    WidthInMilliMeters = 311.0,
                    ImageUrl = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/qtray hotel top view.png"
                }
            };
            if (base.SelectedConfiguration == null)
            {
                base.SelectedConfiguration = base.Configurations.FirstOrDefault();
            }
            base.StorageConfigurations = new ObservableCollection<StorageConfiguration>
            {
                new StorageConfiguration(LanguageManager.Instance.GetLangValue("Storage Configuration")+"1", 4, 0)
            };
            if (base.SelectedStorageConfiguration == null && base.StorageConfigurations != null && base.StorageConfigurations.Count > 0)
            {
                base.SelectedStorageConfiguration = base.StorageConfigurations.FirstOrDefault();
            }
            base.Nests.Clear();
            base.Processes = new ObservableCollection<InstrumentProcess>
            {
                new UniversalGetPlateFromHotelProcess
                {
                    Instrument = this
                },
                new UniversalPutPlateInHotelProcess
                {
                    Instrument = this
                },
                new UniversalGetPlateFromStackProcess
                {
                    Instrument = this
                },
                new UniversalPutPlateInStackProcess
                {
                    Instrument = this
                },
                new UniversalLoadStorageConfigurationProcess
                {
                    Instrument = this
                },
                new UniversalIncubateProcess
                {
                    Instrument = this
                },
                new UniversalStorageHoldProcess
                {
                    Instrument = this
                }
            };
            List<InstrumentCommand> list = (List<InstrumentCommand>)(Commands = new List<InstrumentCommand>
            {
                new InstrumentCommand
                {
                    Name = "Find In Hotel By Barcode Or Zone",
                    HelpText = "Find an available plate by barcode or by zone.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the plate to find."
                            },
                            new StringVariable("Zone")
                            {
                                HelpText = "The zone in which to find the plate."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel Name")
                            {
                                HelpText = "The name of the hotel where the plate was found."
                            },
                            new NumberVariable("Shelf", isInteger: true)
                            {
                                HelpText = "The shelf where the plate was found."
                            },
                            new StringVariable("Labware")
                            {
                                HelpText = "The labware of the plate that was found."
                            },
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the plate that was found."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string barcode3 = p.GetOrDefault("Identifier", "[Not Found]");
                        if (barcode3 == "[Not Found]")
                        {
                            barcode3 = p.GetValue<string>("Barcode");
                        }
                        string zone = p.GetValue<string>("Zone");
                        if (string.IsNullOrWhiteSpace(zone))
                        {
                            zone = StorageManager.GetAllHotelZonesWithPlates(this).FirstOrDefault() ?? "";
                        }
                        bool flag = false;
                        ShelfRow shelfRow2 = null;
                        if (string.IsNullOrWhiteSpace(barcode3))
                        {
                            shelfRow2 = base.StorageManager.AllShelves.Where((ShelfRow shelf) => !string.IsNullOrWhiteSpace(shelf.Barcode) && shelf.Zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string s) => zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((string z) => z == s)) && !shelf.Has_Been_Run && string.IsNullOrWhiteSpace(shelf.Placed_By_Process)).FirstOrDefault();
                            if (shelfRow2 == null)
                            {
                                throw new InvalidOperationException("'Find In Hotel By Barcode Or Zone' could not find a shelf from which to get a plate. Barcode: " + barcode3 + ". Zone: " + zone + ".");
                            }
                            barcode3 = shelfRow2.Barcode;
                            flag = true;
                        }
                        else
                        {
                            shelfRow2 = base.StorageManager.AllShelves.Where((ShelfRow shelf) => shelf.Barcode.Trim() == barcode3.Trim()).FirstOrDefault();
                        }
                        if (string.IsNullOrWhiteSpace(barcode3))
                        {
                            throw new InvalidOperationException("Storage 'Find in Hotel by Barcode or Zone' returned a blank barcode after finding the shelf");
                        }
                        if (shelfRow2 == null)
                        {
                            throw new InvalidOperationException("Storage could not find a shelf with Zone: '" + zone + "' Barcode: '" + barcode3 + "'");
                        }
                        shelfRow2.Previous_Barcode = shelfRow2.Barcode;
                        shelfRow2.Barcode = string.Empty;
                        zone = shelfRow2.Zone;
                        if (flag)
                        {
                            SetGetTime(zone);
                        }
                        string text7 = shelfRow2.Labware;
                        if (string.IsNullOrWhiteSpace(text7) || text7 == "NULL")
                        {
                            VariableBase variableBase4 = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Current Labware").FirstOrDefault();
                            if (variableBase4 != null)
                            {
                                text7 = variableBase4.BaseValue;
                            }
                        }
                        bool is_Lidded = shelfRow2.Is_Lidded;
                        bool is_Sealed = shelfRow2.Is_Sealed;
                        base.StorageManager.UpdateCurrentRunTableByBarcode(barcode3, new string[3] { "IS_SEALED", "IS_LIDDED", "OWNS_LID" }, new string[3]
                        {
                            is_Sealed.ToString(),
                            is_Lidded.ToString(),
                            is_Lidded.ToString()
                        });
                        CalculateNextEventTimeForInputThrottle();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Barcode")
                                {
                                    BaseValue = barcode3
                                },
                                new NumberVariable("Shelf")
                                {
                                    BaseValue = shelfRow2.Shelf.ToString()
                                },
                                new StringVariable("Labware")
                                {
                                    BaseValue = text7
                                },
                                new StringVariable("Hotel Name")
                                {
                                    BaseValue = shelfRow2.Hotel
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Register Plate In Hotel",
                    HelpText = "Attempts to finds an empty location in the hotel and registers the plate in that location.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the plate."
                            },
                            new StringVariable("Zone")
                            {
                                HelpText = "The zone which is to be used."
                            },
                            new StringVariable("Labware", "{Current Labware}")
                            {
                                HelpText = "The labware of the plate."
                            },
                            new BooleanVariable("Prefer Original Location", initialValue: true)
                            {
                                HelpText = "If true, places plate in zone but in original spot if available. If false, places in first available shelf in zone."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel Name")
                            {
                                HelpText = "The name of the hotel that was found."
                            },
                            new NumberVariable("Shelf", isInteger: true)
                            {
                                HelpText = "The shelf that was found."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string text5 = base.InstanceName + "Register Plate In Hotel";
                        string orDefault6 = p.GetOrDefault("Barcode", string.Empty);
                        if (string.IsNullOrWhiteSpace(orDefault6))
                        {
                            throw new InvalidOperationException(text5 + " was submitted a blank barcode");
                        }
                        bool orDefault7 = p.GetOrDefault("Prefer Original Location", value: true);
                        _ = "Plate On " + base.InstanceName;
                        string text6 = p.GetOrDefault("Zone", string.Empty);
                        bool enoughRoom4;
                        Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom2 = StorageManager.GetAllHotelZonesWithRoom(this, out enoughRoom4);
                        if (string.IsNullOrWhiteSpace(text6))
                        {
                            if (!enoughRoom4)
                            {
                                throw new InvalidOperationException("'Register Plate In Hotel' could not find an empty shelf in any zone.");
                            }
                            text6 = allHotelZonesWithRoom2.ElementAt(0).Value[0].Zone;
                        }
                        else if (!allHotelZonesWithRoom2.ContainsKey(text6))
                        {
                            throw new InvalidOperationException("'Register Plate In Hotel' could not find an empty shelf in zone '" + text6 + "'.");
                        }
                        string name4 = Process.FindCurrentInstrumentProcess().Name;
                        string name5 = Process.FindCurrentPlateProcess().Name;
                        string name6 = Process.FindCurrentWorkcellProcess().Name;
                        string placed_By_Process2 = name6 + "." + name5 + "." + name4;
                        ShelfRow shelfToLoad2 = GetShelfToLoad(text6, orDefault6, orDefault7);
                        shelfToLoad2.Has_Been_Run = true;
                        shelfToLoad2.Barcode = orDefault6;
                        shelfToLoad2.Placed_By_Process = placed_By_Process2;
                        string orDefault8 = p.GetOrDefault("Labware", string.Empty);
                        string currentRunTableName = base.StorageManager.GetCurrentRunTableName();
                        if (base.RuntimeDataManager.ContainsTable(currentRunTableName))
                        {
                            RunTableRow runTableRowForCurrentProcess3 = base.StorageManager.GetRunTableRowForCurrentProcess(orDefault6);
                            shelfToLoad2.Is_Sealed = runTableRowForCurrentProcess3.IsSealed;
                            shelfToLoad2.Is_Lidded = runTableRowForCurrentProcess3.IsLidded;
                            if (string.IsNullOrEmpty(orDefault8))
                            {
                                shelfToLoad2.Labware = runTableRowForCurrentProcess3.LabwareType;
                            }
                        }
                        if (!string.IsNullOrEmpty(orDefault8))
                        {
                            shelfToLoad2.Labware = orDefault8;
                        }
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Hotel Name")
                                {
                                    BaseValue = shelfToLoad2.Hotel
                                },
                                new NumberVariable("Shelf")
                                {
                                    BaseValue = shelfToLoad2.Shelf.ToString()
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Dequeue Barcode From Table",
                    HelpText = "Finds a plate and removes it from the storage datatable.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    DescriptionBuilder = (Parameters ip, Parameters op) => base.InstanceName + " - Dequeue Barcode from Table " + ip.Get("Table Name").BaseValue,
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Table Name")
                            {
                                HelpText = "Name of the table from which to dequeue the barcode"
                            },
                            new BooleanVariable("Any Available", initialValue: true)
                            {
                                HelpText = "Depreciated, non functional.  Left for backwards compatibility."
                            },
                            new StringVariable("No Plate Strategy", WorklistResponseStrategy.Wait.ToString())
                            {
                                HelpText = "Strategy of how to handle no plate found.",
                                Options = new ObservableCollection<string>
                                {
                                    WorklistResponseStrategy.Error.ToString(),
                                    WorklistResponseStrategy.Reshuffle.ToString(),
                                    WorklistResponseStrategy.NextAvailable.ToString()
                                },
                                ConstrainToOptions = true
                            },
                            new StringVariable("Current Batch")
                            {
                                HelpText = "Constrain results to this batch."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the plate found"
                            },
                            new StringVariable("Data")
                            {
                                HelpText = "The data from the data column for the plate."
                            },
                            new StringVariable("Batch")
                            {
                                HelpText = "The batch from the batch column for the plate."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        _ = base.InstanceName + " Dequeue Barcode From Table";
                        string barcode2 = string.Empty;
                        string orDefault5 = p.GetOrDefault("Current Batch", string.Empty);
                        string value13 = p.GetValue<string>("Table Name");
                        string value14 = p.GetValue<string>("No Plate Strategy");
                        WorklistResponseStrategy result = WorklistResponseStrategy.Wait;
                        if (!Enum.TryParse<WorklistResponseStrategy>(value14, out result))
                        {
                            throw new InvalidOperationException("Dequeue Barcode could not parse a value for the 'No plate strategy'");
                        }
                        bool readyBarcodeIsPresent = true;
                        if (!AnyQueuedBarcodesReady(result, value13, reshuffle: true, out barcode2, out readyBarcodeIsPresent, orDefault5))
                        {
                            throw new InvalidOperationException("Dequeue Barcode found no ready plate in the worklist");
                        }
                        if (!readyBarcodeIsPresent)
                        {
                            throw new InvalidOperationException("Dequeue Barcode could not find a suitable plate according to the 'No plate strategy' that was present in storage");
                        }
                        TimePointWorklistItem timePointWorklistItem = base.StorageManager.DeQueueBarcode(value13, barcode2, orDefault5);
                        CompletedTimePointWorklistItem fromWorklistItem = CompletedTimePointWorklistItem.GetFromWorklistItem(timePointWorklistItem, Clock.Get().Now);
                        base.StorageManager.RecordCompletedWorklistItem(fromWorklistItem);
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Barcode")
                                {
                                    BaseValue = barcode2
                                },
                                new StringVariable("Data")
                                {
                                    BaseValue = timePointWorklistItem.Data
                                },
                                new StringVariable("Batch")
                                {
                                    BaseValue = timePointWorklistItem.Batch
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Find Next Plate In Stack",
                    HelpText = "Finds the next available plate in the stack.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone")
                            {
                                HelpText = "The Zone in which to find the next plate."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Stack Name")
                            {
                                HelpText = "The name of the stack."
                            },
                            new NumberVariable("Plate Number")
                            {
                                HelpText = "The plate number of the next available plate."
                            },
                            new StringVariable("Labware", "Current Labware")
                            {
                                HelpText = "The labware of the next available plate."
                            },
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the next available plate."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string value12 = p.GetValue<string>("Zone");
                        StackContentRow stackContentRow2 = base.StorageManager.FindNextPlateFromStackByZone(value12, errorIfNone: true);
                        value12 = stackContentRow2.Zone;
                        string empty = string.Empty;
                        empty = stackContentRow2.Labware;
                        if (empty == string.Empty)
                        {
                            VariableBase variableBase3 = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Current Labware").FirstOrDefault();
                            if (variableBase3 != null)
                            {
                                empty = variableBase3.BaseValue;
                            }
                        }
                        string nextBarcode = base.StorageManager.GetNextBarcode();
                        stackContentRow2.Plates_In_Stack--;
                        bool plates_Lidded = stackContentRow2.Plates_Lidded;
                        bool plates_Sealed = stackContentRow2.Plates_Sealed;
                        base.StorageManager.UpdateCurrentRunTableByBarcode(nextBarcode, new string[3] { "IS_SEALED", "IS_LIDDED", "OWNS_LID" }, new string[3]
                        {
                            plates_Sealed.ToString(),
                            plates_Lidded.ToString(),
                            plates_Lidded.ToString()
                        });
                        if (!string.IsNullOrEmpty(value12))
                        {
                            SetGetTime(value12);
                        }
                        CalculateNextEventTimeForInputThrottle();
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Stack Name")
                                {
                                    BaseValue = stackContentRow2.Stack
                                },
                                new NumberVariable("Plate Number")
                                {
                                    BaseValue = (stackContentRow2.Plates_In_Stack + 1).ToString()
                                },
                                new StringVariable("Labware")
                                {
                                    BaseValue = empty
                                },
                                new StringVariable("Barcode")
                                {
                                    BaseValue = nextBarcode
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Register Plate In Stack",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    HelpText = "Finds an available locations and registers a plate in the stack.",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone")
                            {
                                HelpText = "The zone in which to register the plate."
                            },
                            new StringVariable("Labware")
                            {
                                HelpText = "The labware of the plate to register."
                            },
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the plate to register."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Stack Name")
                            {
                                HelpText = "The name of the stack where the plate got registered."
                            },
                            new NumberVariable("Plate Number")
                            {
                                HelpText = "The plate number where the plate got registered."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string text3 = base.InstanceName + " Register Plate In Stack";
                        string orDefault3 = p.GetOrDefault("Labware", string.Empty);
                        if (string.IsNullOrWhiteSpace(orDefault3))
                        {
                            throw new InvalidOperationException(text3 + " - cannot determine stack capacities as the labware input is blank");
                        }
                        string text4 = p.GetValue<string>("Zone");
                        bool enoughRoom3;
                        Dictionary<string, List<StackContentRow>> allStackZonesWithRoom = StorageManager.GetAllStackZonesWithRoom(this, out enoughRoom3, orDefault3);
                        if (!enoughRoom3)
                        {
                            StorageManager.ChangeEmptyInputStackToOutput(this, text4);
                            allStackZonesWithRoom = StorageManager.GetAllStackZonesWithRoom(this, out enoughRoom3, orDefault3);
                        }
                        if (string.IsNullOrWhiteSpace(text4))
                        {
                            if (!enoughRoom3)
                            {
                                throw new InvalidOperationException("'Register Plate In Stack' could not find an empty stack in any zone.");
                            }
                            text4 = allStackZonesWithRoom.ElementAt(0).Value[0].Zone;
                        }
                        else if (!allStackZonesWithRoom.ContainsKey(text4))
                        {
                            throw new InvalidOperationException("'Register Plate In Stack' could not find an empty stack in zone '" + text4 + "'.");
                        }
                        StackContentRow stackContentRow = allStackZonesWithRoom[text4][0];
                        string orDefault4 = p.GetOrDefault("Barcode", string.Empty);
                        if (string.IsNullOrWhiteSpace(orDefault4))
                        {
                            throw new InvalidOperationException(text3 + " - Barcode was blank");
                        }
                        if (stackContentRow.Plates_In_Stack == 0)
                        {
                            RunTableRow runTableRowForCurrentProcess2 = base.StorageManager.GetRunTableRowForCurrentProcess(orDefault4);
                            stackContentRow.Plates_Sealed = runTableRowForCurrentProcess2.IsSealed;
                            stackContentRow.Plates_Lidded = runTableRowForCurrentProcess2.IsLidded;
                        }
                        stackContentRow.Plates_In_Stack++;
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Stack Name")
                                {
                                    BaseValue = stackContentRow.Stack
                                },
                                new NumberVariable("Plate Number")
                                {
                                    BaseValue = stackContentRow.Plates_In_Stack.ToString()
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Find In Incubation",
                    Info = "Finds the plate in incubation and outputs the location and properties of the plate.",
                    HelpText = "Finds the plate in incubation and outputs the location and properties of the plate.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone")
                            {
                                HelpText = "The zone in which to find the plate."
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel Name")
                            {
                                HelpText = "The name of the hotel where the incubating plate was found."
                            },
                            new NumberVariable("Shelf")
                            {
                                HelpText = "The name of the shelf where the incubating plate was found."
                            },
                            new StringVariable("Labware")
                            {
                                HelpText = "The labware of the incubating plate."
                            },
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the incubating plate."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        UniversalIncubateProcess.FindMostOverdueIncubateShelf(p.GetValue<string>("Zone"), out var mostOverduePlateLocation, out var _, out var _, out var _);
                        if (mostOverduePlateLocation == null)
                        {
                            throw new InvalidOperationException(base.InstanceName + " could not find a finished incubating plate");
                        }
                        mostOverduePlateLocation.Previous_Barcode = mostOverduePlateLocation.Barcode;
                        mostOverduePlateLocation.Barcode = string.Empty;
                        string text2 = mostOverduePlateLocation.Labware;
                        if (text2 == string.Empty)
                        {
                            VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Current Labware").FirstOrDefault();
                            if (variableBase2 != null)
                            {
                                text2 = variableBase2.BaseValue;
                            }
                        }
                        return new Parameters
                        {
                            Variables = new ObservableCollection<VariableBase>
                            {
                                new StringVariable("Hotel Name")
                                {
                                    BaseValue = mostOverduePlateLocation.Hotel
                                },
                                new NumberVariable("Shelf")
                                {
                                    BaseValue = mostOverduePlateLocation.Shelf.ToString()
                                },
                                new StringVariable("Barcode")
                                {
                                    BaseValue = mostOverduePlateLocation.Previous_Barcode
                                },
                                new StringVariable("Labware")
                                {
                                    BaseValue = text2
                                }
                            }
                        };
                    }
                },
                new InstrumentCommand
                {
                    Name = "Register Incubation",
                    HelpText = "Updates the datatable to register a plates incubation.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode of the plate to register."
                            },
                            new StringVariable("Zone")
                            {
                                HelpText = "The Zone in which to incubate the plate."
                            },
                            new NumberVariable("Incubation Time (min)", isInteger: false, 0.0, double.MaxValue, 10.0)
                            {
                                HelpText = "The duration of the incubation"
                            },
                            new BooleanVariable("Prefer Original Location", initialValue: true)
                            {
                                HelpText = "If true, places plate in zone but in original spot if available. If false, places in first available shelf in zone"
                            }
                        }
                    },
                    OutputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel Name")
                            {
                                HelpText = "The name of the hotel found for incubation."
                            },
                            new NumberVariable("Shelf")
                            {
                                HelpText = "The shelf found for incubation."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        try
                        {
                            double value9 = p.GetValue<double>("Incubation Time (min)");
                            string value10 = p.GetValue<string>("Barcode");
                            string text = p.GetValue<string>("Zone");
                            bool enoughRoom2;
                            Dictionary<string, List<ShelfRow>> allHotelZonesWithRoom = StorageManager.GetAllHotelZonesWithRoom(this, out enoughRoom2);
                            if (string.IsNullOrWhiteSpace(text))
                            {
                                if (!enoughRoom2)
                                {
                                    throw new InvalidOperationException("'Register Incubation' could not find an empty shelf in any zone.");
                                }
                                text = allHotelZonesWithRoom.ElementAt(0).Value[0].Zone;
                            }
                            else if (!allHotelZonesWithRoom.ContainsKey(text))
                            {
                                throw new InvalidOperationException("'Register Incubation' could not find an empty shelf in zone '" + text + "'.");
                            }
                            bool value11 = p.GetValue<bool>("Prefer Original Location");
                            VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentInstrumentProcessVariableName).FirstOrDefault();
                            if (variableBase == null || string.IsNullOrWhiteSpace(variableBase.BaseValue))
                            {
                                throw new InvalidOperationException(base.InstanceName + " - Register Incubation can find no variable named '" + VariableNameHelper.CurrentInstrumentProcessVariableName + "'");
                            }
                            string name = Process.FindCurrentInstrumentProcess().Name;
                            string name2 = Process.FindCurrentPlateProcess().Name;
                            string name3 = Process.FindCurrentWorkcellProcess().Name;
                            string placed_By_Process = name3 + "." + name2 + "." + name;
                            ShelfRow shelfToLoad = GetShelfToLoad(text, value10, value11);
                            Clock clock = Clock.Get();
                            shelfToLoad.IncubationStart = clock.Now;
                            shelfToLoad.IncubationDuration = TimeSpan.FromMinutes(value9);
                            if (((object)clock).GetType().GetMethods().Any((MethodInfo m) => m.Name == "AddEventTime"))
                            {
                                clock.AddEventTime(shelfToLoad.IncubationStart + shelfToLoad.IncubationDuration + TimeSpan.FromSeconds(1.0));
                            }
                            shelfToLoad.Has_Been_Run = false;
                            shelfToLoad.Placed_By_Process = placed_By_Process;
                            RunTableRow runTableRowForCurrentProcess = base.StorageManager.GetRunTableRowForCurrentProcess(value10);
                            shelfToLoad.Is_Sealed = runTableRowForCurrentProcess.IsSealed;
                            shelfToLoad.Is_Lidded = runTableRowForCurrentProcess.IsLidded;
                            shelfToLoad.Labware = runTableRowForCurrentProcess.LabwareType;
                            shelfToLoad.Barcode = value10;
                            return new Parameters
                            {
                                Variables = new ObservableCollection<VariableBase>
                                {
                                    new StringVariable("Hotel Name")
                                    {
                                        BaseValue = shelfToLoad.Hotel
                                    },
                                    new NumberVariable("Shelf")
                                    {
                                        BaseValue = shelfToLoad.Shelf.ToString()
                                    }
                                }
                            };
                        }
                        catch (Exception ex3)
                        {
                            throw new InstrumentException(this, ex3.Message, ex3);
                        }
                    }
                },
                new InstrumentCommand
                {
                    Name = "Edit Content",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    IsSimulatable = false,
                    HelpText = "Show the user interface for editing the storage content.",
                    AlwaysRunLocal = true,
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>()
                    },
                    Action = delegate
                    {
                        StopIsRequested = false;
                        Application.Current.Dispatcher.Invoke(delegate
                        {
                            try
                            {
                                base.StorageManager.DataTableHelper.CreateShelfAndStackRows();
                                BootStrapCache.MessagingService.SafePublish<ProgramPopupMessage>(new ProgramPopupMessage(this), false);
                                LaunchStorageContentView();
                                BootStrapCache.MessagingService.SafePublish<StorageEditorInteractionNotificationMessage>(new StorageEditorInteractionNotificationMessage(this), false);
                                if (base.ProgramManager.CurrentProgram.IsRunning)
                                {
                                    BootStrapCache.MessagingService.SafePublish<ProgramRunMessage>(new ProgramRunMessage(this), false);
                                }
                            }
                            catch (Exception ex2)
                            {
                                throw new InvalidOperationException(base.InstanceName + LanguageManager.Instance.GetLangValue("Edit Content threw an exception. Message:")+" -  " + ex2.Message);
                            }
                            finally
                            {
                                base.StorageManager.DataTableHelper.StorageTypeVisibilityOverride = StorageTypeVisibility.Auto;
                            }
                        });
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Load Worklist",
                    HelpText = "Loads the plates from the specified file into a worklist table.",
                    AlwaysRunLocal = true,
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("File Name")
                            {
                                IsFile = true,
                                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*",
                                HelpText = "The file name and path."
                            },
                            new StringVariable("Table Name")
                            {
                                HelpText = "The name of the table to populate from the file."
                            },
                            new BooleanVariable("Clear Table", initialValue: true)
                            {
                                HelpText = "If true, will clear the table before populating it with the data from the file."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string value8 = p.GetValue<string>("File Name");
                        string tableName = base.RuntimeDataManager.CleanName(p.GetValue<string>("Table Name"));
                        bool orDefault2 = p.GetOrDefault("Clear Table", value: true);
                        EnsureQueueAndArchiveTablesExist(tableName);
                        if (orDefault2)
                        {
                            base.RuntimeDataManager.ClearTable(tableName);
                        }
                        ParseTimepointWorklistFile(value8, tableName);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Enqueue Barcode",
                    HelpText = "Enqueues a barcode to the specified table.",
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    AlwaysRunLocal = true,
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Barcode")
                            {
                                HelpText = "The barcode to enqueue.  If coma separated, will enqueue multiple plates."
                            },
                            new StringVariable("Table Name")
                            {
                                HelpText = "The name of the table in which to enqueue the barcode."
                            },
                            new BooleanVariable("Clear", initialValue: false)
                            {
                                HelpText = "If true, will clear the table before enqueing the barcode."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string value6 = p.GetValue<string>("Barcode");
                        string value7 = p.GetValue<string>("Table Name");
                        bool orDefault = p.GetOrDefault("Clear", value: false);
                        base.StorageManager.EnQueueBarcodes(value7, value6.Split(',').ToList(), orDefault);
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Populate Hotels",
                    HelpText = "Populates the hotel with plates.",
                    AlwaysRunLocal = true,
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new NumberVariable("Number of Plates", isInteger: true, 0.0, 2147483647.0, 0.0)
                            {
                                HelpText = "The number of plates to populate the hotel with."
                            },
                            new StringVariable("Barcode Prefix")
                            {
                                HelpText = "The prefix for the barcode."
                            },
                            new StringVariable("Zone")
                            {
                                HelpText = "The zone to populate."
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        string value3 = p.GetValue<string>("Barcode Prefix");
                        int value4 = p.GetValue<int>("Number of Plates");
                        string value5 = p.GetValue<string>("Zone");
                        bool enoughRoom;
                        Dictionary<string, List<ShelfRow>> dictionary = StorageManager.GetAllHotelZonesWithRoom(this, out enoughRoom, value4);
                        if (string.IsNullOrWhiteSpace(value5))
                        {
                            if (!enoughRoom)
                            {
                                throw new InvalidOperationException("'Populate Hotels' couldn't find enough empty shelves in any combination of zones to add " + value4 + " plates.");
                            }
                        }
                        else
                        {
                            if (!dictionary.ContainsKey(value5) || dictionary[value5].Count < value4)
                            {
                                throw new InvalidOperationException("'Populate Hotels' could not find enough empty shelves in zone '" + value5 + "' to add " + value4 + " plates.");
                            }
                            dictionary = new Dictionary<string, List<ShelfRow>> {
                            {
                                value5,
                                dictionary[value5]
                            } };
                        }
                        int num = 1;
                        for (int i = 0; i < value4; i++)
                        {
                            ShelfRow shelfRow = dictionary.ElementAt(0).Value[0];
                            dictionary.ElementAt(0).Value.RemoveAt(0);
                            if (dictionary.ElementAt(0).Value.Count == 0)
                            {
                                dictionary.Remove(dictionary.ElementAt(0).Key);
                            }
                            string barcode = (value3 + " " + num).Trim();
                            num++;
                            shelfRow.Barcode = barcode;
                            shelfRow.Has_Been_Run = false;
                        }
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Clear Storage",
                    HelpText = "Clears plates from the storage.",
                    AlwaysRunLocal = true,
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>()
                    },
                    IsSimulatable = false,
                    Action = delegate
                    {
                        foreach (ShelfRow allShelf in base.StorageManager.AllShelves)
                        {
                            allShelf.Clear();
                        }
                        foreach (StackContentRow allStackContent in base.StorageManager.AllStackContents)
                        {
                            allStackContent.Clear();
                        }
                        return Parameters.Empty();
                    }
                },
                new InstrumentCommand
                {
                    Name = "Import Contents From File",
                    HelpText = "Imports plates into storage from a file.",
                    AlwaysRunLocal = true,
                    ImageLocation = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png",
                    InputParameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Hotel File Name", string.Empty)
                            {
                                HelpText = "The file name and path for the file with which to populate the hotels.",
                                IsFile = true,
                                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*"
                            },
                            new StringVariable("Stack File Name", string.Empty)
                            {
                                HelpText = "The file name and path for the file with which to populate the stacks.",
                                IsFile = true,
                                FileExtensionFilter = "Data File (*.xlsx;*.xls;*.csv)|*.xlsx;*.xls;*.csv|All Files (*.*)|*.*"
                            }
                        }
                    },
                    IsSimulatable = false,
                    Action = delegate(Parameters p)
                    {
                        Application.Current.Dispatcher.Invoke(delegate
                        {
                            string value = p.GetValue<string>("Hotel File Name");
                            string value2 = p.GetValue<string>("Stack File Name");
                            if (!string.IsNullOrWhiteSpace(value))
                            {
                                LoadRandomAccessFromFile(value);
                            }
                            if (!string.IsNullOrWhiteSpace(value2))
                            {
                                LoadLIFOFromFile(value2);
                            }
                        });
                        return Parameters.Empty();
                    }
                }
            });
            SetPropertyIfExists("Signature", "LNAe7fHIs1llZ1UiHReFq7PTrek6ygLmDJ5yVFdwBSmH9OzLdzQVAvbXMNTXlMjWQ8kE92PUbwnITS0lKAPr/NNXUxxwMiyyMcR287kIu3/a9+yOle9iotLGmbQNiTXWo3F1wU0NNU2ElrHhEit119+Cd7swT0fhKOi/85ueLVE=");
        }

        public override InstrumentProcess GetEditContentProcess()
        {
            return new UniversalLoadStorageConfigurationProcess();
        }

        private void SetPropertyIfExists<T>(string propertyName, T value)
        {
            PropertyInfo propertyInfo = ((object)this).GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == propertyName);
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(this, value, null);
            }
        }

        private void CalculateNextEventTimeForInputThrottle()
        {
            Clock clock = Clock.Get();
            if (!((object)clock).GetType().GetMethods().Any((MethodInfo m) => m.Name == "AddEventTime"))
            {
                return;
            }
            VariableBase plateProcessNameVariable = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Plate Process");
            VariableBase workcellProcessNameVariable = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Workcell Process");
            if (plateProcessNameVariable == null || workcellProcessNameVariable == null)
            {
                return;
            }
            WorkcellProcess workcellProcess = base.ProgramManager.CurrentProgram.Assays.FirstOrDefault((WorkcellProcess w) => w.Name == workcellProcessNameVariable.BaseValue);
            if (workcellProcess == null)
            {
                return;
            }
            Process process = workcellProcess.SubProcesses.FirstOrDefault((Process p) => p.Name == plateProcessNameVariable.BaseValue);
            if (process == null)
            {
                return;
            }
            Process process2 = process.SubProcesses.FirstOrDefault();
            foreach (double item in new List<double>(GetInputThrottles(process2)))
            {
                clock.AddEventTime(clock.Now + TimeSpan.FromMinutes(item) + TimeSpan.FromSeconds(1.0));
            }
        }

        private IEnumerable<double> GetInputThrottles(Process process)
        {
            if (process is StoragePoolProcess)
            {
                foreach (Process subProcess in process.SubProcesses)
                {
                    if (subProcess is InstrumentProcess)
                    {
                        VariableBase variableBase = (subProcess as InstrumentProcess).SelectedStrategy.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name.Contains("Throttle (min)"));
                        if (variableBase != null && double.TryParse(Variable.ReplaceVariablesInText(variableBase.BaseValue, base.ProgramManager.CurrentProgram.Variables), out var result))
                        {
                            yield return result;
                        }
                    }
                }
            }
            else if (process is InstrumentProcess)
            {
                VariableBase variableBase2 = (process as InstrumentProcess).SelectedStrategy.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name.Contains("Throttle (min)"));
                if (variableBase2 != null && double.TryParse(Variable.ReplaceVariablesInText(variableBase2.BaseValue, base.ProgramManager.CurrentProgram.Variables), out var result2))
                {
                    yield return result2;
                }
            }
        }

        public static void ParseTimepointWorklistFile(string fileName, string tableName)
        {
            ExcelFileParser.DateTimeFormat = Clock.Get().DateTimeFormat;
            DataTable dataTable;
            if (ExcelFileParser.IsExcelFile(fileName))
            {
                dataTable = ExcelFileParser.ParseToDataTable(fileName);
            }
            else
            {
                dataTable = CsvFileParser.ParseToDataTable(fileName, true);
            }
            ObservableDataTableCollection<TimePointWorklistItem> observableDataTableCollection = BootStrapCache.RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName);
            List<TimePointWorklistItem> list = new List<TimePointWorklistItem>();
            foreach (DataRow dataRow in dataTable.Rows.Cast<DataRow>().Skip(1))
            {
                if (dataRow.ItemArray.Length != 0)
                {
                    TimePointWorklistItem timePointWorklistItem = new TimePointWorklistItem();
                    timePointWorklistItem.Barcode = dataRow[0].ToString();
                    if (dataRow.ItemArray.Length > 1)
                    {
                        timePointWorklistItem.Time = ((dataRow[1] is DateTime) ? ((DateTime)dataRow[1]).ToString(Clock.Get().DateTimeFormat) : dataRow[1].ToString());
                    }
                    else
                    {
                        timePointWorklistItem.Time = string.Empty;
                    }
                    if (dataRow.ItemArray.Length > 2)
                    {
                        timePointWorklistItem.Data = dataRow[2].ToString();
                    }
                    if (dataRow.ItemArray.Length > 3)
                    {
                        timePointWorklistItem.EstimatedDuration = dataRow[3].ToString().Trim();
                    }
                    list.Add(timePointWorklistItem);
                }
            }
            foreach (TimePointWorklistItem timePointWorklistItem2 in from i in list
                                                                     orderby i.ParseTime()
                                                                     select i)
            {
                observableDataTableCollection.Add(timePointWorklistItem2);
                timePointWorklistItem2.Sync = true;
            }
        }


        public override string GetAssemblyVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version.ToString();
        }

        public override void BuildDataTables(Program program, RuntimeDataManager database)
        {
            StorageConfiguration selectedStorageConfiguration = base.SelectedStorageConfiguration;
            using (IEnumerator<StorageConfiguration> enumerator = base.StorageConfigurations.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    StorageConfiguration storageConfiguration = (base.SelectedStorageConfiguration = enumerator.Current);
                    base.StorageManager.DataTableHelper.BuildDataTables();
                }
            }
            base.SelectedStorageConfiguration = selectedStorageConfiguration;
        }

        public override IEnumerable<Procedure> BuildProcedures(Program program, IRobotInstrument robotInstrument)
        {
            return new List<Procedure>();
        }

        private void SetGetTime(string zone)
        {
            if (base.ZoneGetTimes.ContainsKey(zone))
            {
                base.ZoneGetTimes[zone] = Clock.Get().Now;
            }
            else
            {
                base.ZoneGetTimes.Add(zone, Clock.Get().Now);
            }
        }

        public override void Initialize()
        {
            base.ZoneGetTimes.Clear();
            base.Initialize();
        }

        public override void SimulateInitialization()
        {
            base.ZoneGetTimes.Clear();
            base.SimulateInitialization();
        }

        public override void BuildVariables(Program program, IRobotInstrument robotInstrument)
        {
            string variableName = "Plate On " + base.InstanceName;
            if (!program.Variables.Any((VariableBase v) => v.Name == variableName))
            {
                program.Variables.Add(new StringVariable(variableName));
            }
        }

        private void OnCancelPlate(string barcode)
        {
            ShelfRow shelfRow = base.StorageManager.AllShelves.Where((ShelfRow s) => s.Barcode == barcode).FirstOrDefault();
            if (shelfRow != null && !shelfRow.Has_Been_Run)
            {
                shelfRow.Has_Been_Run = true;
            }
        }
    }

}