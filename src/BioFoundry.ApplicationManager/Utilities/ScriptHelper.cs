using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class ScriptHelper
    {
        public static string GetValidClassNameFromScriptName(string scriptName, ScriptLanguage language)
        {
            switch (language)
            {
                case ScriptLanguage.CSharp:
                    return ScriptHelper.CleanName(scriptName);
                case ScriptLanguage.VisualBasic:
                    return ScriptHelper.CleanName(scriptName);
                case ScriptLanguage.Javascript:
                    return ScriptHelper.CleanName(scriptName);
                case ScriptLanguage.Python:
                    return ScriptHelper.CleanName(scriptName);
                default:
                    throw new ArgumentException("language is invalid");
            }
        }

        public static string CleanName(string scriptName)
        {
            StringBuilder stringBuilder = new StringBuilder();
            foreach (char c in scriptName)
            {
                if (char.IsLetterOrDigit(c))
                {
                    stringBuilder.Append(c);
                }
                else if (char.IsWhiteSpace(c))
                {
                    stringBuilder.Append('_');
                }
                else
                {
                    stringBuilder.Append("x");
                }
            }
            string text = stringBuilder.ToString();
            if (char.IsDigit(text[0]))
            {
                text = "_" + text;
            }
            return text;
        }

        public static string GetDefaultExtension(ScriptLanguage language)
        {
            switch (language)
            {
                case ScriptLanguage.CSharp:
                    return ".cs";
                case ScriptLanguage.VisualBasic:
                    return ".vb";
                case ScriptLanguage.Javascript:
                    return ".js";
                case ScriptLanguage.Python:
                    return ".py";
                default:
                    return ".txt";
            }
        }

        public static ScriptLanguage GetLanguage(string extension)
        {
            if (extension.ToLower().EndsWith("cs"))
            {
                return ScriptLanguage.CSharp;
            }
            if (extension.ToLower().EndsWith("js"))
            {
                return ScriptLanguage.Javascript;
            }
            if (extension.ToLower().EndsWith("vb"))
            {
                return ScriptLanguage.VisualBasic;
            }
            if (extension.ToLower().EndsWith("py"))
            {
                return ScriptLanguage.Python;
            }
            return ScriptLanguage.CSharp;
        }

        public static string GetExtension(ScriptLanguage language)
        {
            if (language == ScriptLanguage.CSharp)
            {
                return ".cs";
            }
            if (language == ScriptLanguage.VisualBasic)
            {
                return ".vb";
            }
            if (language == ScriptLanguage.Javascript)
            {
                return ".js";
            }
            if (language == ScriptLanguage.Python)
            {
                return ".py";
            }
            return ".cs";
        }

        public static string GetDefaultScriptText(ScriptLanguage language)
        {
            string text = new FileInfo(Assembly.GetExecutingAssembly().Location).DirectoryName;
            if (!text.EndsWith("\\"))
            {
                text += "\\";
            }
            switch (language)
            {
                case ScriptLanguage.CSharp:
                    text += "DefaultCSharpScript.txt";
                    break;
                case ScriptLanguage.VisualBasic:
                    text += "DefaultVisualBasicScript.txt";
                    break;
                case ScriptLanguage.Javascript:
                    text += "DefaultJavaScript.txt";
                    break;
                case ScriptLanguage.Python:
                    text += "DefaultPythonScript.txt";
                    break;
                default:
                    text = string.Empty;
                    break;
            }
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            string result;
            try
            {
                result = File.ReadAllText(text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not load default script text from file") + text + ". Message = " + ex.Message);
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not load default script text from file") + text + ". Message = " + ex.Message);
                result = string.Empty;
            }
            return result;
        }
    }
}
