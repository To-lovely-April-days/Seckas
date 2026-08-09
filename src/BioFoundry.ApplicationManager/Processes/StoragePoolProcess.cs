using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Variables;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class StoragePoolProcess : PoolProcess
    { 
        private InstrumentProcess PromisedReadyToGiveInstrument;

        private RuntimeDataManager _RuntimeDataManager;
        [XmlIgnore]
        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (_RuntimeDataManager == null)
                {
                    _RuntimeDataManager = BootStrapper.GetInstance<RuntimeDataManager>();
                }

                return _RuntimeDataManager;
            }
        }

        public StoragePoolProcess()
        {
            base.Name = "Storage Pool";
            base.ImageSource = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/pool.png"; // "/Images/Pool.png";
            SubProcesses.Add(new EmptyProcess());
            base.Strategies = new ObservableCollection<ProcessExecutionStrategy>();
            base.ExecutionTimeMinutes = 1.5;
            base.Strategies.Add(new ProcessExecutionStrategy
            {
                Name = "First Available",
                Description = "Use for plate get or return. Provides preference in the order listed in pool.  If the first instrument is available, it will be used."
            });
            base.IsPrimary = true;
            base.DeleteProcess = new XRelayCommand(delegate
            {
                Delete(confirm: true);
            });
        }

        private void UpdateDescription()
        {
            base.PoolStrategeyDescription = "";
        }

        public override Process Clone(bool isMove)
        {
            StoragePoolProcess storagePoolProcess = new StoragePoolProcess
            {
                Name = base.Name,
                ImageSource = base.ImageSource
            };
            foreach (Process subProcess in SubProcesses)
            {
                storagePoolProcess.SubProcesses.Add(subProcess.Clone(isMove));
            }

            storagePoolProcess.AgeBy = base.AgeBy;
            storagePoolProcess.AgePriority = base.AgePriority;
            storagePoolProcess.Priority = base.Priority;
            storagePoolProcess.LimitPlates = base.LimitPlates;
            storagePoolProcess.MaxNumberOfPlates = base.MaxNumberOfPlates;
            storagePoolProcess.IsPrimary = base.IsPrimary;
            storagePoolProcess.BasicScreenLoadInstructions = base.BasicScreenLoadInstructions;
            return storagePoolProcess;
        }

        public override string GetBarcodeOfPlate()
        {
            InstrumentProcess instrumentProcess = ((PromisedReadyToGiveInstrument != null) ? PromisedReadyToGiveInstrument : GetReadyToGiveInstrumentProcess());
            if (instrumentProcess != null)
            {
                string variableName = instrumentProcess.GetNestVariableName();
                if (!string.IsNullOrWhiteSpace(variableName))
                {
                    return (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault() ?? throw new InvalidOperationException("Process was asked for barcode of plate, but the variable '" + variableName + "' was not found.")).BaseValue;
                }

                return string.Empty;
            }

            return string.Empty;
        }
    }
}
