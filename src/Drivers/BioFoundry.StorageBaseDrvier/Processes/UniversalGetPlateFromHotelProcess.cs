using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Process = BioFoundry.ApplicationManager.Processes.Process;

namespace BioFoundry.StorageBaseDrvier.Processes
{
    public class UniversalGetPlateFromHotelProcess : InstrumentProcess
    {
        public string FindPlateProcedureName => InstrumentInstanceName + ".Find Plate In Hotel";

        public virtual string GetPlateProcedureName => "Get Plate From " + InstrumentInstanceName + " Hotel";

        public override bool ProvidesBarcode => Instrument.IsBarcodeScanner;

        public UniversalGetPlateFromHotelProcess()
        {
            Category = ProcessCategory.GetPlate;
            Name = "Get From Hotel";
            ImageSource = "pack://application:,,,/BioFoundry.StorageBaseDrvier;component/Images/PortraitHotel.png";
            Strategies = new ObservableCollection<ProcessExecutionStrategy>
            {
                new ProcessExecutionStrategy
                {
                    Name = "From Zone",
                    Description = "Gets all plates from a specified zone.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "Zone in contents table from which to pull. Blank indicates 'any zone'."
                            },
                            new NumberVariable("Start Delay (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                            {
                                HelpText = "Number of minutes to wait before feeding any plates from this process."
                            },
                            new NumberVariable("Input Throttle (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                            {
                                HelpText = "Minimum interval in minutes between plate releases."
                            },
                            new BooleanVariable("Require All Plates", initialValue: true)
                            {
                                HelpText = "Keeps the process from reporting finished until all plates from zone have been marked as having run."
                            }
                        }
                    }
                },
                new ProcessExecutionStrategy
                {
                    Name = "From Worklist",
                    Description = "Gets a plate based on a worklist datatable.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Table Name", "Plate_Storage_Worklist")
                            {
                                HelpText = "BioFoundry data table that will be read for worklist values."
                            },
                            new BooleanVariable("End If Empty", initialValue: true)
                            {
                                HelpText = "Used to modify the finished evaluation: false if the process should stay open and wait for additional plates."
                            },
                            new StringVariable("Batch Variable")
                            {
                                HelpText = "Name of a BioFoundry variable. If the value of the variable matches the batch specified for a given plate in the worklist table, that plate will be processed."
                            },
                            new StringVariable("No Plate Strategy", WorklistResponseStrategy.Wait.ToString())
                            {
                                Options = new ObservableCollection<string>
                                {
                                    WorklistResponseStrategy.Wait.ToString(),
                                    WorklistResponseStrategy.Error.ToString(),
                                    WorklistResponseStrategy.Reshuffle.ToString(),
                                    WorklistResponseStrategy.NextAvailable.ToString()
                                },
                                ConstrainToOptions = true,
                                HelpText = "Applies when top plate in queue is unavailable. Wait: wait for it. Error: throw error. Reshuffle: Move top plate to bottom of queue. Next Available: Get next without changing order of top plate."
                            }
                        }
                    }
                },
                new ProcessExecutionStrategy
                {
                    Name = "Specified Quantity",
                    Description = "Gets a specified number of plates from a zone.",
                    Parameters = new Parameters
                    {
                        Variables = new ObservableCollection<VariableBase>
                        {
                            new StringVariable("Zone", "Zone 1")
                            {
                                HelpText = "The zone from which to get plates"
                            },
                            new NumberVariable("Start Delay (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                            {
                                HelpText = "Number of minutes to wait before feeding any plates from this process"
                            },
                            new NumberVariable("Input Throttle (min)", isInteger: false, 0.0, double.MaxValue, 0.0)
                            {
                                HelpText = "Minimum interval in minutes between plate releases"
                            },
                            new NumberVariable("Quantity", isInteger: true, 1.0, 2147483647.0, 10.0)
                            {
                                HelpText = "The number of plates to get."
                            }
                        }
                    }
                }
            };
            ExecutionTimeSeconds = 3.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            if (!program.Variables.Any((v) => v.Name == "Plate On " + InstrumentInstanceName))
            {
                program.Variables.Add(new StringVariable("Plate On " + InstrumentInstanceName));
            }
            if (!program.Variables.Any((v) => v.Name == "Table Name"))
            {
                program.Variables.Add(new StringVariable("Table Name"));
            }
            if (!program.Variables.Any((v) => v.Name == "Barcode"))
            {
                program.Variables.Add(new StringVariable("Barcode"));
            }
            if (!program.Variables.Any((v) => v.Name == "Start Delay (min)"))
            {
                program.Variables.Add(new NumberVariable("Start Delay (min)", isInteger: false));
            }
            if (!program.Variables.Any((v) => v.Name == "Input Throttle (min)"))
            {
                program.Variables.Add(new NumberVariable("Input Throttle (min)", isInteger: false));
            }
            if (!program.Variables.Any((v) => v.Name == "Hotel Name"))
            {
                program.Variables.Add(new StringVariable("Hotel Name"));
            }
            if (!program.Variables.Any((v) => v.Name == "Any Available"))
            {
                program.Variables.Add(new BooleanVariable("Any Available"));
            }
            if (!program.Variables.Any((v) => v.Name == "Zone"))
            {
                program.Variables.Add(new StringVariable("Zone"));
            }
            if (!program.Variables.Any((v) => v.Name == "Shelf"))
            {
                program.Variables.Add(new NumberVariable("Shelf"));
            }
            if (!program.Variables.Any((v) => v.Name == "Labware"))
            {
                program.Variables.Add(new NumberVariable("Labware"));
            }
            if (!program.Variables.Any((v) => v.Name == "Plate Data"))
            {
                program.Variables.Add(new StringVariable("Plate Data"));
            }
            if (!program.Variables.Any((v) => v.Name == "No Plate Strategy"))
            {
                program.Variables.Add(new StringVariable("No Plate Strategy"));
            }
            if (!program.Variables.Any((v) => v.Name == "Batch Variable"))
            {
                program.Variables.Add(new StringVariable("Batch Variable"));
            }
            if (!program.Variables.Any((v) => v.Name == "Current Batch"))
            {
                program.Variables.Add(new StringVariable("Current Batch"));
            }
            Instrument instrument = program.Instruments.FirstOrDefault((i) => i is IRobotInstrument);
            if (instrument == null)
            {
                throw new Exception("No robotic arm was selected in the Layout tab.");
            }
            string baseValue = "Plate On " + instrument.InstanceName;
            string nestVariableName = GetNestVariableName();
            if (!program.Procedures.Any((p) => p.Title == FindPlateProcedureName))
            {
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow();
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    LeftType = Identifier.Variable,
                    Left = "Strategy",
                    Evaluator = Evaluator.NotEqual,
                    RightType = Identifier.Value,
                    Right = "From Worklist"
                };
                InstrumentCommand instrumentCommand = Instrument.Commands.First((c) => c.Name == "Find In Hotel By Barcode Or Zone").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((v) => v.Name == "Zone").BaseValue = "{Zone}";
                instrumentCommand.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
                InstrumentCommand instrumentCommand2 = Instrument.Commands.First((c) => c.Name == "Dequeue Barcode From Table").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Table Name").BaseValue = "{Table Name}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Any Available").BaseValue = "True";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "No Plate Strategy").BaseValue = "{No Plate Strategy}";
                instrumentCommand2.InputParameters.Variables.First((v) => v.Name == "Current Batch").BaseValue = "{Batch Variable}";
                instrumentCommand2.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
                instrumentCommand2.OutputParameters.Get("Data").OutputMappedToGlobalVariable = "{Plate Data}";
                InstrumentCommand instrumentCommand3 = Instrument.Commands.First((c) => c.Name == "Find In Hotel By Barcode Or Zone").CreateNewInstance() as InstrumentCommand;
                instrumentCommand3.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + nestVariableName + "}";
                instrumentCommand3.OutputParameters.Get("Hotel Name").OutputMappedToGlobalVariable = "{Hotel Name}";
                instrumentCommand3.OutputParameters.Get("Shelf").OutputMappedToGlobalVariable = "Shelf";
                instrumentCommand3.OutputParameters.Get("Labware").OutputMappedToGlobalVariable = "{Current Labware}";
                instrumentCommand3.OutputParameters.Get("Barcode").OutputMappedToGlobalVariable = "{" + nestVariableName + "}";
                LookupLabwareInfo lookupLabwareInfo = new LookupLabwareInfo();
                lookupLabwareInfo.InputParameters.Variables.First((v) => v.Name == "Operation").BaseValue = "Set Value";
                lookupLabwareInfo.InputParameters.Variables.First((v) => v.Name == "Barcode").BaseValue = "{" + nestVariableName + "}";
                lookupLabwareInfo.InputParameters.Variables.First((v) => v.Name == "Property").BaseValue = "Data";
                lookupLabwareInfo.InputParameters.Variables.First((v) => v.Name == "Set Value").BaseValue = "{Plate Data}";
                branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
                branchingWorkflow.NoBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
                branchingWorkflow.NoBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = instrumentCommand3
                });
                branchingWorkflow.NoBranch.AddToSequence(new WorkflowCommandHandler
                {
                    Command = lookupLabwareInfo
                });
                CreateProcedure(FindPlateProcedureName).AddWorkflow(branchingWorkflow);
            }
            if (!program.Procedures.Any((p) => p.Title == GetPlateProcedureName))
            {
                Procedure procedure = CreateProcedure(GetPlateProcedureName);
                RecordPlateMoveCommand recordPlateMoveCommand = new RecordPlateMoveCommand();
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Source Nest").BaseValue = nestVariableName;
                recordPlateMoveCommand.InputParameters.Variables.First((v) => v.Name == "Destination Nest").BaseValue = baseValue;
                InstrumentCommand instrumentCommand4 = instrument.Commands.First((c) => c.Name == "Get From Hotel").CreateNewInstance() as InstrumentCommand;
                instrumentCommand4.InputParameters.Variables.First((v) => v.Name == "Hotel").BaseValue = "{Hotel Name}";
                instrumentCommand4.InputParameters.Variables.First((v) => v.Name == "Position").BaseValue = "{Shelf}";
                instrumentCommand4.UseProcessTimeForEstimatedDuration = true;
                instrumentCommand4.IsAsyncronous = false;
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand4
                });
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = recordPlateMoveCommand
                });
            }
        }

        public override bool Finished()
        {
            if (SelectedStrategy.Name == "From Zone")
            {
                if (!SelectedStrategy.Parameters.GetOrDefault("Require All Plates", value: true))
                {
                    return true;
                }
                string value = SelectedStrategy.Parameters.GetValue<string>("Zone");
                value = Variable.ReplaceVariablesInText(value, ProgramManager.CurrentProgram.Variables);
                if (string.IsNullOrWhiteSpace(value))
                {
                    value = StorageManager.GetAllHotelZonesWithPlates(Instrument).FirstOrDefault() ?? "";
                }
                return !(Instrument as UniversalStorageInstrument).StorageManager.MoreRandomAccessPlatesInZone(value);
            }
            if (SelectedStrategy.Name == "From Worklist")
            {
                if (!BooleanVariable.ParseValue(Variable.ReplaceVariablesInText(SelectedStrategy.Parameters.Get("End If Empty").BaseValue, ProgramManager.CurrentProgram.Variables)))
                {
                    return false;
                }
                return !AnyTimePointBarcodesIncomplete();
            }
            if (SelectedStrategy.Name == "Specified Quantity")
            {
                if (string.IsNullOrWhiteSpace(Variable.ReplaceVariablesInText(SelectedStrategy.Parameters.GetValue<string>("Zone"), ProgramManager.CurrentProgram.Variables)))
                {
                    StorageManager.GetAllHotelZonesWithPlates(Instrument).FirstOrDefault();
                }
                int quantity = GetQuantity();
                return GetPlatesOutOfStorage() >= quantity;
            }
            throw new InvalidOperationException(Name + " - Finished method failed to find a strategy named '" + SelectedStrategy.Name + "'");
        }

        public override string GetGrabPlateProcedureName()
        {
            return GetPlateProcedureName;
        }

        public override string GetPresentPlateProcedureName()
        {
            return FindPlateProcedureName;
        }

        protected override ProcessStatus GetStatusInternal()
        {
            DateTime startTime = ProgramManager.CurrentProgram.Assays.FirstOrDefault((p) => p.Name.ToLower() == AssayName.ToLower()).StartTime;
            if (SelectedStrategy.Name == "From Zone")
            {
                string value = SelectedStrategy.Parameters.GetValue<string>("Zone");
                value = Variable.ReplaceVariablesInText(value, ProgramManager.CurrentProgram.Variables);
                if (string.IsNullOrWhiteSpace(value))
                {
                    value = StorageManager.GetAllHotelZonesWithPlates(Instrument).FirstOrDefault() ?? "";
                }
                double orDefault = SelectedStrategy.Parameters.GetOrDefault("Start Delay (min)", 0.0);
                if (orDefault > 0.0)
                {
                    Clock.AdvanceSimulationTime();
                    DateTime dateTime = startTime.AddMinutes(orDefault);
                    if (Clock.Get().Now < dateTime)
                    {
                        ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, string.Concat("Storage start time delay of '", dateTime, "' has not expired"));
                        return ProcessStatus.Busy;
                    }
                }
                if ((Instrument as UniversalStorageInstrument).ZoneGetTimes.ContainsKey(value))
                {
                    double value2 = SelectedStrategy.Parameters.GetValue<double>("Input Throttle (min)");
                    Clock.AdvanceSimulationTime();
                    DateTime dateTime2 = (Instrument as UniversalStorageInstrument).ZoneGetTimes[value].AddMinutes(value2);
                    if (Clock.Get().Now < dateTime2)
                    {
                        ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Zone '" + value + "' throttle of '" + value2 + "' has not expired");
                        return ProcessStatus.Busy;
                    }
                }
                if ((Instrument as UniversalStorageInstrument).StorageManager.MoreRandomAccessPlatesInZone(value))
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Zone '" + value + "' has more plates");
                    return ProcessStatus.ReadyToGivePlate;
                }
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Zone '" + value + "' has no more plate");
                return ProcessStatus.Busy;
            }
            if (SelectedStrategy.Name == "From Worklist")
            {
                string value3 = SelectedStrategy.Parameters.GetValue<string>("Batch Variable");
                value3 = Variable.ReplaceVariablesInText(value3, ProgramManager.CurrentProgram.Variables);
                string value4 = SelectedStrategy.Parameters.GetValue<string>("Table Name");
                string value5 = SelectedStrategy.Parameters.GetValue<string>("No Plate Strategy");
                WorklistResponseStrategy result = WorklistResponseStrategy.Error;
                if (!Enum.TryParse(value5, out result))
                {
                    throw new InvalidOperationException("Get Plate From Hotel Process could not parse a value for the 'No plate strategy' while trying to get its status");
                }
                string barcode = string.Empty;
                bool readyBarcodeIsPresent = true;
                bool num = (Instrument as UniversalStorageInstrument).AnyQueuedBarcodesReady(result, value4, reshuffle: false, out barcode, out readyBarcodeIsPresent, value3);
                bool flag = false;
                if (!string.IsNullOrEmpty(barcode))
                {
                    ShelfRow shelfRow = (Instrument as UniversalStorageInstrument).StorageManager.AllShelves.FirstOrDefault((s) => s.Barcode == barcode);
                    if (shelfRow != null)
                    {
                        bool has_Been_Run = shelfRow.Has_Been_Run;
                        string placed_By_Process = shelfRow.Placed_By_Process;
                        _ = shelfRow.Incubation_Start;
                        flag = !has_Been_Run && placed_By_Process.ToLower().Contains(".incubate");
                    }
                }
                if (!num)
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "No plates queued or no incomplete plates have matured past their time points.");
                    return ProcessStatus.Busy;
                }
                if (!readyBarcodeIsPresent)
                {
                    if (result == WorklistResponseStrategy.Error)
                    {
                        throw new InvalidOperationException("Get From Hotel error: There is a plate queued in the worklist but not present in storage")
                        {
                            Data = {
                            {
                                "RETHROW",
                                "Let the exception through the Process catch"
                            } }
                        };
                    }
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Plate queued but not present; strategy set to wait for plate to be present");
                    return ProcessStatus.Busy;
                }
                if (flag)
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "'" + barcode + "' is present but is currently in incubation.");
                    Trace.WriteLine("'" + barcode + "' is present but is currently in incubation.");
                    return ProcessStatus.Busy;
                }
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, barcode + " is ready to be processed.");
                return ProcessStatus.ReadyToGivePlate;
            }
            if (SelectedStrategy.Name == "Specified Quantity")
            {
                string value6 = SelectedStrategy.Parameters.GetValue<string>("Zone");
                value6 = Variable.ReplaceVariablesInText(value6, ProgramManager.CurrentProgram.Variables);
                if (string.IsNullOrWhiteSpace(value6))
                {
                    value6 = StorageManager.GetAllHotelZonesWithPlates(Instrument).FirstOrDefault() ?? "";
                }
                double orDefault2 = SelectedStrategy.Parameters.GetOrDefault("Start Delay (min)", 0.0);
                if (orDefault2 > 0.0)
                {
                    Clock.AdvanceSimulationTime();
                    DateTime dateTime3 = startTime.AddMinutes(orDefault2);
                    if (Clock.Get().Now < dateTime3)
                    {
                        ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, string.Concat("Storage start time delay of '", dateTime3, "' has not expired"));
                        return ProcessStatus.Busy;
                    }
                }
                if ((Instrument as UniversalStorageInstrument).ZoneGetTimes.ContainsKey(value6))
                {
                    double value7 = SelectedStrategy.Parameters.GetValue<double>("Input Throttle (min)");
                    Clock.AdvanceSimulationTime();
                    DateTime dateTime4 = (Instrument as UniversalStorageInstrument).ZoneGetTimes[value6].AddMinutes(value7);
                    if (Clock.Get().Now < dateTime4)
                    {
                        ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Zone '" + value6 + "' throttle of '" + value7 + "' has not expired");
                        return ProcessStatus.Busy;
                    }
                }
                int quantity = GetQuantity();
                int platesOutOfStorage = GetPlatesOutOfStorage();
                bool flag2 = platesOutOfStorage < quantity;
                if ((Instrument as UniversalStorageInstrument).StorageManager.MoreRandomAccessPlatesInZone(value6) && flag2)
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.ReadyToGivePlate, "Zone '" + value6 + "' has more plates, " + (quantity - platesOutOfStorage) + " remaining");
                    return ProcessStatus.ReadyToGivePlate;
                }
                if (!flag2)
                {
                    ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, platesOutOfStorage + " plates have already been retrieved, no more required.");
                    return ProcessStatus.Busy;
                }
                ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.Busy, "Zone '" + value6 + "' has no more plates, but " + (quantity - platesOutOfStorage) + " more are required.");
                return ProcessStatus.Busy;
            }
            throw new InvalidOperationException("Get Plate From Hotel strategy not recognized");
        }

        private int GetQuantity()
        {
            if (!int.TryParse(Variable.ReplaceVariablesInText(SelectedStrategy.Parameters.Get("Quantity").BaseValue, ProgramManager.CurrentProgram.Variables), out var result))
            {
                throw new InvalidOperationException("Could not parse 'Quanity' parameter from selected strategy.");
            }
            return result;
        }

        private int GetPlatesOutOfStorage()
        {
            Process parent = Parent;
            if (parent is PoolProcess)
            {
                parent = parent.Parent;
            }
            string plateProcessRuntimeTableName = ProcessDataHelper.GetPlateProcessRuntimeTableName(parent as PlateProcess);
            return BootStrapCache.RuntimeDataManager.GetAllRows(plateProcessRuntimeTableName, new string[1] { "Barcode" }).Count();
        }

        public bool AnyTimePointBarcodesReadyToBeProcessed(string responseStrategy, out string barcode)
        {
            string tableName = RuntimeDataManager.CleanName(SelectedStrategy.Parameters.GetValue<string>("Table Name"));
            (Instrument as UniversalStorageInstrument).EnsureQueueAndArchiveTablesExist(tableName);
            TimePointWorklistItem timePointWorklistItem = (from p in RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName)
                                                           where p.ParseTime() <= Clock.Get().Now
                                                           select p).ToList().FirstOrDefault();
            if (timePointWorklistItem != null)
            {
                barcode = timePointWorklistItem.Barcode;
                return true;
            }
            barcode = string.Empty;
            return false;
        }

        public bool AnyTimePointBarcodesIncomplete()
        {
            string tableName = RuntimeDataManager.CleanName(SelectedStrategy.Parameters.GetValue<string>("Table Name"));
            (Instrument as UniversalStorageInstrument).EnsureQueueAndArchiveTablesExist(tableName);
            return RuntimeDataManager.LoadCollectionFromTable<TimePointWorklistItem>(tableName).Any();
        }

        public override string GetBarcodeOfPlate()
        {
            if (SelectedStrategy.Name == "From Worklist")
            {
                string value = SelectedStrategy.Parameters.GetValue<string>("Table Name");
                string value2 = SelectedStrategy.Parameters.GetValue<string>("No Plate Strategy");
                WorklistResponseStrategy result = WorklistResponseStrategy.Error;
                if (!Enum.TryParse(value2, out result))
                {
                    throw new InvalidOperationException("Get Plate From Hotel Process could not parse a value for the 'No plate strategy' while trying to get the barcode of its plate");
                }
                string value3 = SelectedStrategy.Parameters.GetValue<string>("Batch Variable");
                value3 = Variable.ReplaceVariablesInText(value3, ProgramManager.CurrentProgram.Variables);
                string barcode = string.Empty;
                bool readyBarcodeIsPresent = true;
                if ((Instrument as UniversalStorageInstrument).AnyQueuedBarcodesReady(result, value, reshuffle: false, out barcode, out readyBarcodeIsPresent, value3))
                {
                    return barcode;
                }
                return string.Empty;
            }
            if (SelectedStrategy.Name == "From Zone")
            {
                string zone = SelectedStrategy.Parameters.GetValue<string>("Zone");
                _ = zone;
                zone = Variable.ReplaceVariablesInText(zone, ProgramManager.CurrentProgram.Variables);
                if (string.IsNullOrWhiteSpace(zone))
                {
                    zone = StorageManager.GetAllHotelZonesWithPlates(Instrument).FirstOrDefault() ?? "";
                }
                ShelfRow shelfRow = (Instrument as UniversalStorageInstrument).StorageManager.AllShelves.Where((shelf) => !string.IsNullOrWhiteSpace(shelf.Barcode) && shelf.Zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((s) => zone.Trim().Split(",".ToArray(), StringSplitOptions.RemoveEmptyEntries).Any((z) => z == s)) && !shelf.Has_Been_Run && string.IsNullOrWhiteSpace(shelf.Placed_By_Process)).FirstOrDefault();
                if (shelfRow == null)
                {
                    return string.Empty;
                }
                return shelfRow.Barcode;
            }
            return base.GetBarcodeOfPlate();
        }

        public override void Initialize(RunType runType)
        {
            base.Initialize(runType);
            if (runType != 0 || Instrument.HasBeenInitialized)
            {
                return;
            }
            if (SelectedStrategy != null && SelectedStrategy.Name == "From Worklist")
            {
                string tableName = RuntimeDataManager.CleanName(SelectedStrategy.Parameters.GetValue<string>("Table Name"));
                (Instrument as UniversalStorageInstrument).EnsureQueueAndArchiveTablesExist(tableName);
                if (!string.IsNullOrWhiteSpace(tableName))
                {
                    DataTableDescription dataTableDescription = RuntimeDataManager.GetDataTableDescriptions().FirstOrDefault((d) => d.Name == tableName);
                    if (dataTableDescription != null && dataTableDescription.ClearAtBeginningOfRun)
                    {
                        (Instrument as UniversalStorageInstrument).StorageManager.ClearTable(tableName);
                    }
                }
            }
            (Instrument as UniversalStorageInstrument).StorageManager.SetInitialValuesOnAll();
            (Instrument as UniversalStorageInstrument).StorageManager.DataTableHelper.CreateShelfAndStackRows();
        }

        public override void OnAddedToProcess()
        {
            base.OnAddedToProcess();
            Strategies.SelectMany((s) => s.Parameters.Variables).FirstOrDefault((v) => v.Name == "Table Name");
            InstrumentProcess editContentProcess = (Instrument as UniversalStorageInstrument).GetEditContentProcess();
            editContentProcess.Instrument = Instrument;
            WorkcellProcess workcellProcess = Parent as WorkcellProcess;
            if (workcellProcess == null && Parent != null)
            {
                workcellProcess = Parent.Parent as WorkcellProcess;
            }
            if (workcellProcess != null)
            {
                InstrumentProcess instProcess = null;
                if (!workcellProcess.StartupProcess.SubProcesses.Any((p) => (instProcess = p as InstrumentProcess) != null && instProcess.Instrument == Instrument))
                {
                    workcellProcess.StartupProcess.SubProcesses.Insert(0, editContentProcess);
                }
            }
            if (!ProgramManager.CurrentProgram.GetType().GetProperties().Any((p) => p.Name == "DynamicStringOptionsProvider"))
            {
                return;
            }
            foreach (VariableBase item2 in from v in Strategies.SelectMany((s) => s.Parameters.Variables)
                                           where v.Name == "Zone"
                                           select v)
            {
                if (item2 is StringVariable)
                {
                    string item = "[" + InstrumentInstanceName + " Hotel Zones]";
                    StringVariable stringVariable = item2 as StringVariable;
                    if (stringVariable.Options == null)
                    {
                        stringVariable.Options = new ObservableCollection<string> { item };
                    }
                    else if (!stringVariable.Options.Contains(item))
                    {
                        stringVariable.Options.Insert(0, item);
                    }
                }
            }
        }


    }
}
