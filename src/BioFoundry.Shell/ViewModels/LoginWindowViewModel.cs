using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using BioFoundry.Base.Entities;
//using BioFoundry.Base.Globals;
using BioFoundry.Controls.Languages;
using BioFoundry.DataAccess.IServices;
using BioFoundry.DataAccess.Services;
using BioFoundry.Shell.Models;
using LinqToDB;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Printing;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Xml;
using Unity;
using static HandyControl.Themes.PresetManager;

namespace BioFoundry.Shell.ViewModels
{
    public class LoginWindowViewModel : BindableBase
    {
        #region 属性
        private string cacheFilePath = ConfigurationManager.AppDataFolder + "\\CacheData.xml";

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

        private string _errorMessage;
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { SetProperty(ref _errorMessage, value); }
        }

        public List<LangListItem> Langs { get; set; } = new List<LangListItem>();
        public UserModel UserInfo { get; set; } = new UserModel();

        [Dependency]
        public Dispatcher MainDispatcher { get; set; }
        //[Dependency]
        //public GlobalValue _globalValue { get; set; }

        // 必要的登录过程
        public ICommand LoginCommand { get; set; }

        private bool _RememberUser;

        public bool RememberUser
        {
            get { return _RememberUser; }
            set
            {
                SetProperty(ref _RememberUser, value);
            }
        }
        #endregion

        private ILoginService _LoginService;
        private string ConfigPath = ConfigurationManager.AppDataFolder + "\\SysUserConfgure.xml";
        private bool _SaveUser = false;
        public bool SaveUser
        {
            get
            {
                return _SaveUser;
            }
            set
            {
                //_SaveUser=value;
                SetProperty(ref _SaveUser, value);
            }
        }

        public LoginWindowViewModel(ILoginService loginService, IEventAggregator ea)
        {
            _LoginService = loginService;

            if (File.Exists(cacheFilePath))
            {
                GetXmlUserPassWord(cacheFilePath);
            }
            Langs.Add(new LangListItem { Key = "zh-cn", DisplayName = "中文" });
            Langs.Add(new LangListItem { Key = "en-us", DisplayName = "English" });

            if (File.Exists(ConfigPath))
            {
                GetXmlUserPassWord(ConfigPath);
            }

            LoginCommand = new XRelayCommand<object>(DoLogin);
        }

        public static string GetValidCollationName(string providerName)
        {
            return "NOCASE";
        }

        private void DoLogin(object obj)
        {
            if (string.IsNullOrEmpty(UserInfo.UserName))
            {
                this.ErrorMessage = LangProvider.LoginUserError;
                return;
            }
            if (string.IsNullOrEmpty(UserInfo.Password))
            {
                this.ErrorMessage = LangProvider.LoginExceptionHeader;
                return;
            }

            SaveCacheUser();
            try
            {
                //MainDispatcher.Invoke(() =>
                //{
                //    (obj as Window).DialogResult = true;// 关闭登录   进入主窗口    必须是UI线程
                //});

                //return;

                //解决大小写的方式位：  Sql.Collate(x.userName, "NOCASE")
                using var dbcontext = new SystemConfigDataContext();

                var user = dbcontext.UserTable.WhereBioHandler(x => 
                Sql.Collate(x.UserName, "NOCASE").Equals(UserInfo.UserName)//userName忽略大小写
                &&
                x.Password.Equals(MD5Helper.MD5Encrypt32(UserInfo.Password))).FirstOrDefault();

                if (user == null || user.IsDisabled)
                {
                    //MainDispatcher.Invoke(() =>
                    //{
                    //    MessageBox.Show(_LoginService.Msg);
                    //});
                    throw new Exception("登录失败，请联系管理人员。");
                }

                //记录登录用户账号和密码
                if (SaveUser)
                {
                    //加密密码
                    string password= DESEncrypt.Encrypt(UserInfo.Password);
                    //写入xml
                    //ConfigPath= ConfigurationManager.AppDataFolder+ "\\SysUserConfgure.xml";

                    if (!File.Exists(ConfigPath))
                    {
                        XmlDocument xml = new XmlDocument();
                        XmlDeclaration xmlDeclaration = xml.CreateXmlDeclaration("1.0","UTF-8","");
                        xml.AppendChild(xmlDeclaration);

                        //创建根节点UserInfo
                        XmlElement xmlElement = xml.CreateElement("UserInfo");

                        //把根节点加到xml文档中
                        xml.AppendChild(xmlElement);

                        //创建用户名节点
                        XmlElement username = xml.CreateElement("UserName");
                        username.InnerText = UserInfo.UserName;
                        xmlElement.AppendChild(username);

                        //创建密码节点
                        XmlElement passwords = xml.CreateElement("PassWord");
                        passwords.InnerText = password;
                        xmlElement.AppendChild(passwords);

                        xml.Save(ConfigPath);
                    }
                    else
                    {

                    }
                }

                // 将用户信息保存在内存中
                // _globalValue.UserInfo = user;
                ProgramManager programManager = BootStrapper.GetInstance<ProgramManager>();
                programManager.User=new ApplicationManager.Security.User(user);

                MainDispatcher.Invoke(() =>
                {
                    (obj as Window).DialogResult = true;// 关闭登录   进入主窗口    必须是UI线程
                }); 
            }
            catch (Exception ex)
            {
                // 异常信息  在界面显示
                ErrorMessage = LanguageManager.Instance.GetLangValue("LoginErrorMessage")+   ex.Message;
            }

        }

        private void GetXmlUserPassWord(string xmlPath)
        {
            //声明XmlDocument对象，并加载XML文件
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(xmlPath);


            var nodeRemeber = xmlDocument.SelectSingleNode("Root/UserInfo/IsRememberUser");
            if (nodeRemeber == null || !bool.Parse(nodeRemeber.InnerText))
            {
                UserInfo.UserName = string.Empty;
                UserInfo.Password = string.Empty;
                return;
            }

            //取得根节点
            XmlNode xmlNode = xmlDocument.SelectSingleNode("Root/UserInfo");

            if (xmlNode == null) return;

            //取得根节点的所有子节点
            XmlNodeList xmlNodeList = xmlNode.ChildNodes;

            foreach (XmlNode item in xmlNodeList)
            {
                if (item.Name == "UserName")
                {
                    UserInfo.UserName = item.InnerText;
                }
                if (item.Name == "PassWord")
                {
                    UserInfo.Password = DESEncrypt.Decrypt(item.InnerText);
                }
                if (item.Name == "IsRememberUser")
                {
                    bool.TryParse(item.InnerText, out bool isRemember);
                    RememberUser = isRemember;
                }
            }
        }

        private void SaveCacheUser()
        {
            //记录登录用户账号和密码
            //加密密码
            string password = DESEncrypt.Encrypt(UserInfo.Password);

            if (!File.Exists(cacheFilePath)) //文件不存在
            {
                XmlDocument xml = new XmlDocument();
                XmlDeclaration xmlDeclaration = xml.CreateXmlDeclaration("1.0", "UTF-8", "");
                xml.AppendChild(xmlDeclaration);

                XmlElement root = xml.CreateElement("Root");
                xml.AppendChild(root);

                //创建根节点UserInfo
                XmlElement xmlElement = xml.CreateElement("UserInfo");

                //把根节点加到xml文档中
                root.AppendChild(xmlElement);

                //创建用户名节点.
                XmlElement username = xml.CreateElement("UserName");
                username.InnerText = UserInfo.UserName;
                xmlElement.AppendChild(username);

                //创建密码节点
                XmlElement passwords = xml.CreateElement("PassWord");
                passwords.InnerText = password;
                xmlElement.AppendChild(passwords);

                XmlElement isRemember = xml.CreateElement("IsRememberUser");
                isRemember.InnerText = RememberUser.ToString();
                xmlElement.AppendChild(isRemember);

                xml.Save(cacheFilePath);
            }
            else
            {
                try
                {
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.Load(cacheFilePath);

                    string[] nodes = new string[] { "Root/UserInfo/UserName", "Root/UserInfo/PassWord", "Root/UserInfo/IsRememberUser" };
                    string[] values = new string[] { UserInfo.UserName, password, RememberUser.ToString() };


                    for (int i = 0; i < 3; i++)
                    {

                        XmlNode nodeName = xmlDoc.SelectSingleNode(nodes[i]);

                        nodeName.InnerText = values[i];

                    }
                     
                    xmlDoc.Save(cacheFilePath);
                }
                catch (Exception ex)
                { 
                   ErrorMessage=ex.Message;
                }
              

            }
        }

    }
}
