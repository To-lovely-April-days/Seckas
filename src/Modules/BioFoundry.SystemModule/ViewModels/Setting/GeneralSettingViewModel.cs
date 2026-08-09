using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.Base.Common;
using BioFoundry.Base.Entities;
using BioFoundry.Controls.Languages;
using LinqToDB;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BioFoundry.SystemModule.ViewModels.Setting
{
    public class GeneralSettingViewModel : BindableBase
    {
        public XRelayCommand<object> OpenChoosePathCommand { get; private set; }

        public XRelayCommand OkPathCommand { get; private set; }

        private string LocationPrivate1;
        private string LocationPrivate2;
        private string LocationPrivate3;
        private string LocationPrivate4;
        private string LocationPrivate5;
        private string LocationPrivate6;
        private string LocationPrivate7;
        private string LocationPrivate8;
        private string LocationPrivate9;

        private string _currentLangName;
        public string CurrentLangName
        {
            get { return _currentLangName; }
            set
            {
                SetProperty(ref _currentLangName, value);
                LangProvider.CurrentLang = value;
            }
        }

        public List<LangListItem> Langs { get; set; } = new List<LangListItem>();

        public string Location1
        {
            get
            {
                if (LocationPrivate1 != null)
                {
                    return LocationPrivate1;
                }
                return LocationPrivate1;
            }
            set
            {
                SetProperty(ref LocationPrivate1, value);
            }
        }
        public string Location2
        {
            get
            {
                if (LocationPrivate2 != null)
                {
                    return LocationPrivate2;
                }
                return LocationPrivate2;
            }
            set
            {
                SetProperty(ref LocationPrivate2, value);
            }
        }

        public string Location3
        {
            get
            {
                if (LocationPrivate3 != null)
                {
                    return LocationPrivate3;
                }
                return LocationPrivate3;
            }
            set
            {
                SetProperty(ref LocationPrivate3, value);
            }
        }

        public string Location4
        {
            get
            {
                if (LocationPrivate4 != null)
                {
                    return LocationPrivate4;
                }
                return LocationPrivate4;
            }
            set
            {
                SetProperty(ref LocationPrivate4, value);
            }
        }

        public string Location5
        {
            get
            {
                if (LocationPrivate5 != null)
                {
                    return LocationPrivate5;
                }
                return LocationPrivate5;
            }
            set
            {
                SetProperty(ref LocationPrivate5, value);
            }
        }

        public string Location6
        {
            get
            {
                if (LocationPrivate6 != null)
                {
                    return LocationPrivate6;
                }
                return LocationPrivate6;
            }
            set
            {
                SetProperty(ref LocationPrivate6, value);
            }
        }

        public string Location7
        {
            get
            {
                if (LocationPrivate7 != null)
                {
                    return LocationPrivate7;
                }
                return LocationPrivate7;
            }
            set
            {
                SetProperty(ref LocationPrivate7, value);
            }
        }

        public string Location8
        {
            get
            {
                if (LocationPrivate8 != null)
                {
                    return LocationPrivate8;
                }
                return LocationPrivate8;
            }
            set
            {
                SetProperty(ref LocationPrivate8, value);
            }
        }

        public string Location9
        {
            get
            {
                if (LocationPrivate9 != null)
                {
                    return LocationPrivate9;
                }
                return LocationPrivate9;
            }
            set
            {
                SetProperty(ref LocationPrivate9, value);
            }
        }



        public GeneralSettingViewModel()
        {
            using var dbcontext = new SystemConfigDataContext();
            var list = dbcontext.SettingTable.ToList();
            foreach (var item in list)
            {
                if (item.FilePath != null)
                {
                    switch (item.Name)
                    {
                        case "Location1":
                            Location1 = item.FilePath;
                            break;
                        case "Location2":
                            Location2 = item.FilePath;
                            break;
                        case "Location3":
                            Location3 = item.FilePath;
                            break;
                        case "Location4":
                            Location4 = item.FilePath;
                            break;
                        case "Location5":
                            Location5 = item.FilePath;
                            break;
                        case "Location6":
                            Location6 = item.FilePath;
                            break;
                        case "Location7":
                            Location7 = item.FilePath;
                            break;
                        case "Location8":
                            Location8 = item.FilePath;
                            break;
                        case "Location9":
                            Location9 = item.FilePath;
                            break;
                    }
                }
            }

            //选择文件
            OpenChoosePathCommand = new XRelayCommand<object>((str) =>
            {
                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                switch (str)
                {
                    case "T1":
                        folderBrowserDialog.SelectedPath = LocationPrivate1;
                        break;
                    case "T2":
                        folderBrowserDialog.SelectedPath = LocationPrivate2;
                        break;
                    case "T3":
                        folderBrowserDialog.SelectedPath = LocationPrivate3;
                        break;
                    case "T4":
                        folderBrowserDialog.SelectedPath = LocationPrivate4;
                        break;
                    case "T5":
                        folderBrowserDialog.SelectedPath = LocationPrivate5;
                        break;
                    case "T6":
                        folderBrowserDialog.SelectedPath = LocationPrivate6;
                        break;
                    case "T7":
                        folderBrowserDialog.SelectedPath = LocationPrivate7;
                        break;
                    case "T8":
                        folderBrowserDialog.SelectedPath = LocationPrivate8;
                        break;
                    case "T9":
                        folderBrowserDialog.SelectedPath = LocationPrivate9;
                        break;
                }
                
                if (!string.IsNullOrEmpty(folderBrowserDialog.ShowDialog().ToString()))
                {
                    switch (str)
                    {
                        case "T1":
                            Location1 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T2":
                            Location2 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T3":
                            Location3 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T4":
                            Location4 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T5":
                            Location5 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T6":
                            Location6 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T7":
                            Location7 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T8":
                            Location8 = folderBrowserDialog.SelectedPath;
                            break;
                        case "T9":
                            Location9 = folderBrowserDialog.SelectedPath;
                            break;
                    }
                }
            });

            //保存
            OkPathCommand = new XRelayCommand(() =>
            {

                using var dbcontext = new SystemConfigDataContext();


                Dictionary<string, string> list = new Dictionary<string, string>();
                list.Add("Location1", Location1);
                list.Add("Location2", Location2);
                list.Add("Location3", Location3);
                list.Add("Location4", Location4);
                list.Add("Location5", Location5);
                list.Add("Location6", Location6);
                list.Add("Location7", Location7);
                list.Add("Location8", Location8);
                list.Add("Location9", Location9);


                list.ForEach(x =>
                {
                    if (x.Value != null)
                    {
                        var query = dbcontext.SettingTable.Where(c => c.Name == x.Key).FirstOrDefault();

                        if (!string.IsNullOrEmpty(x.Value) && query != null)
                        {
                            query.FilePath = x.Value;
                            query.Name = x.Key;
                            dbcontext.Update(query);
                        }
                        else
                        {
                            dbcontext.Insert(new SettingEntity
                            {
                                Id = 0,
                                Name = x.Key,
                                FilePath = x.Value
                            });
                        }
                    }
                });

                //foreach (var item in list)
                //{
                //    if (item.Value != null)
                //    {
                //        var query = dbcontext.SettingTable.Where(x => x.Name == item.Key).FirstOrDefault();

                //        if (!string.IsNullOrEmpty(item.Value) && query != null)
                //        {
                //            query.FilePath = item.Value;
                //            query.Name = item.Key;
                //            dbcontext.Update(query);
                //        }
                //        else
                //        {
                //            dbcontext.Insert(new SettingEntity
                //            {
                //                Id = 0,
                //                Name = item.Key,
                //                FilePath = item.Value
                //            });
                //        }
                //    }
                //}
            });

            //语言
            Langs.Add(new LangListItem { Key = "zh-cn", DisplayName = "简体中文" });
            Langs.Add(new LangListItem { Key = "en-us", DisplayName = "English" });
        }
    }
}
