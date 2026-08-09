using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class RuntimeConfigurationManager : IPartImportsSatisfiedNotification
    {
        private RuntimeDataManager RuntimeDataManagerPrivate;

        private ProgramManager ProgramManagerPrivate;

        private IMessagingService MessagingServicePrivate;

        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public IMessagingService MessagingService
        {
            get
            {
                if (MessagingServicePrivate == null)
                {
                    MessagingServicePrivate = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServicePrivate;
            }
        }

        private string ConfigurationTableName => RuntimeDataManager.CleanName("Runtime Configuration");

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                BuildDataTable();
            });
        }

        public void BuildDataTable()
        {
            Program currentProgram = ProgramManager.CurrentProgram;
            if (!currentProgram.DataTables.Any((DataTableDescription dt) => dt.Name == ConfigurationTableName))
            {
                List<string> source = new List<string> { "Parameter", "Value", "InitialValue" };
                currentProgram.DataTables.Add(new DataTableDescription
                {
                    Name = ConfigurationTableName,
                    ClearAtBeginningOfRun = false,
                    ColumnInfos = new List<ColumnInfo>(source.Select((string h) => new ColumnInfo
                    {
                        Name = h,
                        Type = "TEXT"
                    }))
                });
                RuntimeDataManager.RefreshAndSyncProgramTableInfo();
            }
        }

        public void AddVariable(string name, string value, string initialValue)
        {
            RuntimeDataManager.InsertOnly(ConfigurationTableName, new string[3] { "Parameter", "Value", "InitialValue" }, new string[3] { name, value, initialValue });
        }

        public void SetVariable(string name, string value, string initialValue)
        {
            RuntimeDataManager.UpdateRow(ConfigurationTableName, "Parameter", name, new string[2] { "Value", "InitialValue" }, new string[2] { value, initialValue });
        }

        public void SetVariable(string name, string value)
        {
            RuntimeDataManager.UpdateRow(ConfigurationTableName, "Parameter", name, new string[1] { "Value" }, new string[1] { value });
        }

        public void SetOrAddVariable(string name, string value, string initialValue)
        {
            RuntimeDataManager.InsertOrUpdate(ConfigurationTableName, "Parameter", name, new string[2] { "Value", "InitialValue" }, new string[2] { value, initialValue });
        }

        public string GetValue(string parameterName)
        {
            string[] obj = (from r in RuntimeDataManager.GetAllRows(ConfigurationTableName, new string[2] { "Parameter", "Value" })
                            where r[0].Trim() == parameterName
                            select r).FirstOrDefault() ?? throw new InvalidOperationException("RuntimeConfigurationManager did not find variable " + parameterName);
            if (obj.Length < 2)
            {
                throw new InvalidOperationException("RuntimeConfigurationManager found variable " + parameterName + " but did not find a value for this variable");
            }
            return obj[1];
        }

        public string GetProcessSpecificName(string assayName, string plateProcessName, string baseName)
        {
            return RuntimeDataManager.CleanName(assayName + "." + plateProcessName + "." + baseName);
        }

        public T GetValue<T>(string name)
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == name);
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable " + name);
            }
            if (variableBase is Variable<T>)
            {
                return (variableBase as Variable<T>).Value;
            }
            if (typeof(T) == typeof(int) && variableBase is Variable<double>)
            {
                return (T)(object)Convert.ToInt32((variableBase as Variable<double>).Value);
            }
            if (typeof(T) == typeof(string))
            {
                return (T)(object)variableBase.BaseValue;
            }
            return default(T);
        }

        public void SetValue<T>(string name, T value)
        {
            (ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == name) ?? throw new InvalidOperationException("Could not find variable " + name)).BaseValue = value.ToString();
        }

        public T GetOrDefault<T>(string name, T value)
        {
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == name))
            {
                return value;
            }
            return GetValue<T>(name);
        }
    }
}
