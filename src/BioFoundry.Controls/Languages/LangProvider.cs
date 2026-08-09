using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.Controls.Languages
{
    public class LangProvider
    {
        public static event EventHandler<PropertyChangedEventArgs> StaticPropertyChanged;

        internal static ResourceDictionary langRes = new ResourceDictionary()
        {
            Source = new Uri($"pack://application:,,,/BioFoundry.Controls;component/Languages/Lang.en-us.xaml", UriKind.RelativeOrAbsolute)
        };

        public static string _currentLang = "zh-cn";
        public static string CurrentLang
        {
            get => _currentLang;
            set
            {
                _currentLang = value;
                string uriStr = $"pack://application:,,,/BioFoundry.Controls;component/Languages/Lang.{value}.xaml";
                langRes.Source = new Uri(uriStr, UriKind.RelativeOrAbsolute);

                // 属性变化通知
                Assembly assembly = Assembly.Load("BioFoundry.Controls");
                Type type = assembly.GetType("BioFoundry.Controls.Languages.LangProvider");
                PropertyInfo[] pis = type.GetProperties(BindingFlags.Static | BindingFlags.Public);
                foreach (var pi in pis)
                {
                    // if (pi.IsDefined(typeof(NotifyAttribute))) //可以判断是否通知，节约内存考虑
                    StaticPropertyChanged?.Invoke(null, new PropertyChangedEventArgs(pi.Name));
                }
            }
        }

        #region 公共
        public static string SearchWaterMark => Localize();

        //查询仪器
        public static string SearchInstrumentName => Localize();
        #endregion

        #region Login
        // 变化的时候需要一个通知
        [Notify]
        public static string LoginWelcome =>Localize();
        public static string LoginTitle => Localize();
        public static string Language => Localize(); 
        public static string Account => Localize(); 
        public static string Password => Localize();
        public static string SystemName => Localize();
        public static string Login => Localize();
        public static string EnterMask_UN => Localize();
        public static string EnterMask_PWD => Localize(); 
        public static string RememberPassword => Localize();


        /// <summary>
        /// 登录逻辑里调用的字符串
        /// </summary>
        public static string LoginExceptionHeader => Localize();
        public static string LoginUserError => Localize();
        #endregion

        #region LeftMenu 
        public static string Variable => Localize();
        public static string Log => Localize(); 
        public static string DataDash => Localize();
        public static string DataRecordTable => Localize();
        public static string Camera => Localize();
        public static string Clipboard => Localize(); 
        public static string Robot => Localize();
        public static string Simulation => Localize();
        public static string LabwareEditor => Localize(); 
        public static string ErrorLibrary => Localize();
        #endregion

        public static string OperationalReport => Localize();

        #region HearderMenu 
        public static string WorkArea => Localize();
        public static string Process => Localize();
        public static string Run => Localize();
        public static string Schudle => Localize();
        public static string Advance => Localize();
        public static string Pause => Localize();
        public static string Stop => Localize();
        #endregion

        #region Layout 
        public static string SelectedInstrument => Localize();
        #endregion

        #region Process
        public static string UniversalCommands => Localize();
        public static string New_Consumables => Localize();
        public static string Reuse_Consumables => Localize();
        public static string Setting_Positions => Localize();
        public static string Change_Positions => Localize();
        public static string Set_Variables => Localize();


        public static string CollectionMethods => Localize();
        #endregion

        #region Run
        public static string TableLayout => Localize();
        public static string ConsumablesProgress => Localize();
        public static string GanttChart => Localize();
        public static string ProgramView => Localize();
        public static string RunLog => Localize();
        public static string Equipmentprogress => Localize();
        #endregion

        #region Error 
        public static string DragError => Localize();
        #endregion

        #region File

        public static string File_NewCreate => Localize();
        public static string File_Open => Localize();
        public static string File_CloudDoc => Localize();
        public static string File_HistoryVersion => Localize();
        public static string File_Save => Localize();
        public static string File_SaveAs => Localize();
        public static string File_Import => Localize();
        public static string File_Export => Localize();
        public static string File_Help=> Localize();
        public static string File_About => Localize();

        #endregion


        public static string Localize([CallerMemberName] string key="")
        {
            return langRes[key] !=null  ? langRes[key].ToString(): key;
        }


    }

    public class LangListItem
    {
        public LangListItem() { }
        // 显示中文、English
        // 获取zh-cn   en-us
        public LangListItem(string key, string displayName)
        {
            Key = key;
            DisplayName = displayName;
        }
        public string Key { get; set; }
        public string DisplayName { get; set; }
    }

    class NotifyAttribute : Attribute { }
}
