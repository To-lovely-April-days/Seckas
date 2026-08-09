
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Resources;
using System.Reflection;
using System.Xml.Linq;

namespace BioFoundry.Controls.Languages
{
    public class LanguageManager : INotifyPropertyChanged
    {
        private readonly ResourceManager _resourceManager;
        private static readonly Lazy<LanguageManager> _lazy = new Lazy<LanguageManager>(() => new LanguageManager());
        public static LanguageManager Instance => _lazy.Value;
        public event PropertyChangedEventHandler PropertyChanged;

        private LanguageManager()
        {
            _resourceManager = new ResourceManager(typeof(XLang));
        }

        public List<string> Langs => new List<string> {"zh-CN", "en-Us"};

        public string _currentLang = "zh-CN";
        public string CurrentLang
        {
            get => _currentLang;
            set
            {
                _currentLang = value;
                var cul = new CultureInfo(_currentLang);
                CultureInfo.CurrentCulture = cul;
                CultureInfo.CurrentUICulture = cul;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            }
        }



        public string this[string name]
        {
            get
            {
                if (name == null || string.IsNullOrEmpty(name))
                {
                    return string.Empty; 
                }
                string value = _resourceManager.GetString(name);
                if (string.IsNullOrEmpty(value))
                {
                    return name;
                }

                return value;
            }
        }

        public string GetLangValue(string name)
        {
            try
            {
                string value = _resourceManager.GetString(name);

                return value;
            }
            catch (Exception)
            {
                return name;
            }

        }


        public void ChangeLanguage(CultureInfo cultureInfo)
        {
            CultureInfo.CurrentCulture = cultureInfo;
            CultureInfo.CurrentUICulture = cultureInfo;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }
}
