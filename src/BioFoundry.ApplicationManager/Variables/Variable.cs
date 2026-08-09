using BioFoundry.ApplicationManager.Programes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Variables
{
    [Serializable]
    public class Variable<T> : VariableBase
    {
        [XmlIgnore]
        public T UIBindingValue
        {
            get
            {
                return Value;
            }
            set
            {
                Value = value;
                OnPropertyChanged();
                if (base.ProgramManager != null)
                {
                    base.ProgramManager.UnsaveIfRunning();
                }
            }
        }

        [XmlIgnore]
        public string UIBindingBaseValue
        {
            get
            {
                return base.BaseValue;
            }
            set
            {
                base.BaseValue = value;
                OnPropertyChanged();
                if (base.ProgramManager != null)
                {
                    base.ProgramManager.UnsaveIfRunning();
                }
            }
        }

        [XmlIgnore]
        public T Value
        {
            get
            {
                return GetValue();
            }
            set
            {
                if (value == null)
                {
                    base.BaseValue = string.Empty;
                }
                else
                {
                    base.BaseValue = value.ToString();
                }
            }
        }

        public virtual T GetValue()
        {
            return default(T);
        }

        public Variable()
            : this(string.Empty)
        {
        }

        public Variable(string name)
        {
            base.Name = name;
            if (!string.IsNullOrEmpty(base.Name) && VariableBase.CreatedByOverride.ContainsKey(base.Name))
            {
                base.CreatedBy = VariableBase.CreatedByOverride[base.Name].CreatedBy;
                base.ContextInfo = VariableBase.CreatedByOverride[base.Name].ContextInfo;
            }
        }

        public override string ToString()
        {
            return base.BaseValue;
        }

        public override object AsObject()
        {
            return Value;
        }
    }

    public static class Variable
    {
        public static string VALID_NAME_REGEX_PATTERN = "[^A-Za-z0-9_)(. ,-]";

        private static Clock ClockPrivate;

        private static Clock Clock
        {
            get
            {
                if (ClockPrivate == null)
                {
                    ClockPrivate = BootStrapper.GetInstance<Clock>();
                }
                return ClockPrivate;
            }
        }

        public static bool IsFailedAttemptAtVariableName(string text, IEnumerable<VariableBase> variables)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }
            text = text.Trim();
            bool flag = false;
            StringBuilder currentVariableName = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '{')
                {
                    flag = true;
                    continue;
                }
                if (text[i] == '}')
                {
                    if (variables.Where((VariableBase v) => v.Name == currentVariableName.ToString().Trim()).FirstOrDefault() != null && i == text.Length - 1)
                    {
                        return false;
                    }
                    return true;
                }
                if (flag)
                {
                    currentVariableName.Append(text[i]);
                }
            }
            if (flag)
            {
                return true;
            }
            return false;
        }

        public static bool IsJSON(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            if (text.Contains("{") || text.Contains("["))
            {
                object obj = null;
                try
                {
                    obj = JsonConvert.DeserializeObject(text);
                }
                catch
                {
                }
                return obj != null;
            }
            return false;
        }

        public static string ReplaceVariablesInText(string text, IEnumerable<VariableBase> variables)
        {
            return ReplaceVariablesInText(text, variables, useQuotesAroundStringVariables: false);
        }

        public static string ReplaceVariablesInText(string text, IEnumerable<VariableBase> variables, bool useQuotesAroundStringVariables)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return text;
            }
            if (text == StringVariable.DateTimeIdentifier)
            {
                return Clock.NowString;
            }
            bool flag = false;
            StringBuilder stringBuilder = new StringBuilder();
            StringBuilder currentVariableName = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '{')
                {
                    flag = true;
                }
                else if (text[i] == '}')
                {
                    flag = false;
                    VariableBase variableBase = variables.Where((VariableBase v) => v.Name == currentVariableName.ToString().Trim()).FirstOrDefault();
                    if (variableBase == null)
                    {
                        if (IsJSON(text))
                        {
                            return text;
                        }
                        throw new VariableTextFormatException("Format is invalid - a variable by the name of " + currentVariableName.ToString() + " could not be found.");
                    }
                    if (useQuotesAroundStringVariables && variableBase is StringVariable)
                    {
                        stringBuilder.Append("\"");
                    }
                    stringBuilder.Append(variableBase.ToString());
                    if (useQuotesAroundStringVariables && variableBase is StringVariable)
                    {
                        stringBuilder.Append("\"");
                    }
                    currentVariableName = new StringBuilder();
                }
                else if (flag)
                {
                    currentVariableName.Append(text[i]);
                }
                else
                {
                    stringBuilder.Append(text[i]);
                }
            }
            string text2 = stringBuilder.ToString();
            if (text2.Contains("%"))
            {
                text2 = BootStrapCache.EnvironmnetVariablesManager.ReplaceEnvironmentVariablesInString(text2);
            }
            return text2;
        }

        public static VariableBase GetVariableByName(string name, Program currentProgram, bool isInsertionName)
        {
            if (isInsertionName)
            {
                return currentProgram.Parameters.Variables.Where((VariableBase v) => v.InsertionName == name).FirstOrDefault();
            }
            return currentProgram.Parameters.Variables.Where((VariableBase v) => v.Name == name).FirstOrDefault();
        }
    }

}
