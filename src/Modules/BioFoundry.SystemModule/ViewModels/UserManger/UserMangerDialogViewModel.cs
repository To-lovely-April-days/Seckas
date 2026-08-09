using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Events;
using Prism.Regions;
using BioFoundry.ApplicationManager.CommonModels;
using BioFoundry.Controls.Common.MessageSentEvent;
using Prism.Ioc;
using System.Windows.Controls;
using System.Collections.ObjectModel;
using BioFoundry.Base.Entities;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using System.Windows.Input;
using BioFoundry.SystemModule.Views.UserManger;
using LinqToDB;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Windows;
using BioFoundry.Base.Common.Enums;
using System.Text.RegularExpressions;
using BioFoundry.Controls.Languages;

namespace BioFoundry.SystemModule.ViewModels.UserManger
{
    public class UserMangerDialogViewModel : BindableBase, IDialogAware
    {

        private const string UserMangerLeftMenuViewRegion = "UserMangerLeftMenuViewRegion";
        private const string UserMangeMainViewRegion = "UserMangeMainViewRegion";
        private IRegionManager _regionManager;
        private IEventAggregator _ea;
   
        public List<MenuItemModel> LeftMenus { get; set; } = new List<MenuItemModel>();
        public XRelayCommand CloseWindowCommand { get; private set; }
        public XRelayCommand MinWindowCommand { get; private set; }
        public XRelayCommand<object> SearchCommand { get; private set; }

        public XRelayCommand CancelDialogCommand { get; set; }
        public XRelayCommand SaveDialogCommand { get; set; }

        //数据源：
        public ObservableCollection<UserEntity> UserCollection { get; set; } = new ObservableCollection<UserEntity>();
        public ObservableCollection<UserSafeEntity> UserSafeCollection { get; set; } = new ObservableCollection<UserSafeEntity>();
        //public ObservableCollection<UserPermissionEntity> UserPermissionCollection { get; set; } = new ObservableCollection<UserPermissionEntity>();

        public ICommand ChooseUserCommand { get; private set; }


        #region 向下子级别页面传递的实体--MVVM--其子级属性也要加
        private bool _isEdit;


        public bool IsEdit
        {
            get { return _isEdit; }
            set { SetProperty(ref _isEdit, value); }
        }

        private UserEntity _CheckedUserObj;
        public UserEntity CheckedUserObj
        {
            get { return _CheckedUserObj; }
            set { SetProperty(ref _CheckedUserObj, value); }
        }

        private UserSafeEntity _CheckedSafeObj;
        public UserSafeEntity CheckedSafeObj
        {
            get { return _CheckedSafeObj; }
            set { SetProperty(ref _CheckedSafeObj, value); }
        }

        //private UserPermissionEntity _CheckedPermissionObj;
        //public UserPermissionEntity CheckedPermissionObj
        //{
        //    get { return _CheckedPermissionObj; }
        //    set { SetProperty(ref _CheckedPermissionObj, value); }
        //}

        //public string basicTitle { get; set; } = "基础信息";
        //public string safeTitle { get; set; } = "安全设置";
        //public string permissionTitle { get; set; } = "权限设置";

        //从页面的角度，控件上都能改，但是不能点击保存。

        public int OperStatusLock = 0;//0无状态--查看。 1.新增--选中设置为空，清空3个实体。 2. 修改---有选中项，实体有值。
        private bool _SaveDialogBtnIsEnable = false;
        public bool SaveDialogBtnIsEnable
        {
            get { return _SaveDialogBtnIsEnable; }
            set { SetProperty(ref _SaveDialogBtnIsEnable, value); }
        }

        public XRelayCommand InsertBtnCommand { get; set; }
        public XRelayCommand DeleteBtnCommand { get; set; }
        public XRelayCommand UpdateBtnCommand { get; set; }


        private bool _insertBtnIsEnable = false;
        private bool _deleteBtnIsEnable = false;
        private bool _updateBtnIsEnable = false;
        public bool InsertBtnIsEnable { get => _insertBtnIsEnable; set { SetProperty(ref _insertBtnIsEnable, value); } }
        public bool DeleteBtnIsEnable { get => _deleteBtnIsEnable; set { SetProperty(ref _deleteBtnIsEnable, value); } }
        public bool UpdateBtnIsEnable { get => _updateBtnIsEnable; set { SetProperty(ref _updateBtnIsEnable, value); } }

        public List<string> RolesEnums => Enum.GetNames<UserRoles>().ToList();
        private const string xingxing = "*************";
        private const string PWDRexeg = "^(?=.*[A-Za-z])(?=.*\\d)[A-Za-z\\d]{8,}$";
        //至少8个字符，至少1个大写字母，1个小写字母和1个数字,不能包含特殊字符（非数字字母）：

        private string _updatePWDstr = xingxing;
        private string _updatePWD2str = xingxing;


        public string UpdatePWDstr { get => _updatePWDstr; set { SetProperty(ref _updatePWDstr, value); } }
        public string UpdatePWD2str { get => _updatePWD2str; set { SetProperty(ref _updatePWD2str, value); } }

        #endregion

        public UserMangerDialogViewModel(IRegionManager regionManager, IEventAggregator ea)
        {
            //只有管理人员有权限
            if (BootStrapCache.ProgramManager.CurrentProgram.CurrentUser?.Role == UserRoles.Administrator)
            { 
                InsertBtnIsEnable = true;
                DeleteBtnIsEnable = true;
                UpdateBtnIsEnable = true; 
            }

            _regionManager = regionManager;
            _ea = ea;
            CloseWindowCommand = new XRelayCommand(() =>
            {
                // 关闭当前窗口--取消
                DialogResult result = new DialogResult(ButtonResult.Cancel);
                RequestClose?.Invoke(result);
            });
            MinWindowCommand = new XRelayCommand(() =>
            {
                //this.WindowState = WindowState.Minimized;
            });

            SearchCommand = new XRelayCommand<object>(t =>
            {
                var obj = t;
            });
            ChooseUserCommand = new XRelayCommand<string>(username =>
            {
                RefreshPage(username);
            });
            InsertBtnCommand = new XRelayCommand(() =>
            {
                RefreshPage(null);
                OperStatusLock = 1;
                IsEdit = true;
                SaveDialogBtnIsEnable = true;
            });

            UpdateBtnCommand = new XRelayCommand(() =>
            {
                string username = CheckedUserObj?.UserName;
                if (String.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Please select 1 user"));
                    return;
                }
                //防止新增后直接改username的情况--去数据库查一下
                if (UserCollection?.Where(x => x.UserName == username)?.Count() ==0)
                {
                    //查不到，就刷新一下，没办法。
                    RefreshPage(null);
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Please select 1 user"));
                    return;

                } 

                OperStatusLock = 2;
                IsEdit = true;
                SaveDialogBtnIsEnable = true;
            });
            DeleteBtnCommand = new XRelayCommand(() =>
            {
                string username = CheckedUserObj?.UserName;
                if (String.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Please select 1 user"));
                    return;
                }

                if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Prohibit deleting super administrator accounts")); 
                    return;
                } 

                using var dbcontext = new SystemConfigDataContext();

                dbcontext.DeleteBioHandler<UserEntity>(CheckedUserObj);
                dbcontext.DeleteBioHandler<UserSafeEntity>(CheckedSafeObj);
                //dbcontext.DeleteBioHandler<UserPermissionEntity>(CheckedPermissionObj);
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Successfully deleted"));
                //删除之后也要--重新加载页面
                InitLeftMenus();
                RefreshPage(null);
                OperStatusLock = 0;
                IsEdit = false;
                SaveDialogBtnIsEnable = false;
            });


            CancelDialogCommand = new XRelayCommand(() =>
            {
                // 关闭当前窗口--取消
                DialogResult result = new DialogResult(ButtonResult.Cancel);
                RequestClose?.Invoke(result);

            });
            SaveDialogCommand = new XRelayCommand(() =>
            {
                if (OperStatusLock == 0)
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Please click on the add or modify operation button")); 
                    return;
                }
                string username = CheckedUserObj?.UserName;
                if (String.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show(LanguageManager.Instance.GetLangValue("Please enter a required item - username")); 
                    return;
                }
                try
                {
                    if (OperStatusLock == 1)
                    {

                        using var dbcontext = new SystemConfigDataContext();
                        var haveData = dbcontext.UserTable.FirstOrDefaultBioHandler(x => x.UserName == username);
                        if (!String.IsNullOrWhiteSpace(haveData?.UserName))
                        {
                            MessageBox.Show(LanguageManager.Instance.GetLangValue("The username already exists, please re-enter")); 
                            return;
                        }
                        if (String.IsNullOrWhiteSpace(CheckedUserObj?.Role))
                        {
                            MessageBox.Show(LanguageManager.Instance.GetLangValue("Please select access level")); 
                            return;
                        }

                        if (UpdatePWDstr != xingxing)
                        {
                            if (UpdatePWDstr != UpdatePWD2str)
                            {
                                MessageBox.Show(LanguageManager.Instance.GetLangValue("Two different passwords entered")); 
                                return;
                            }

                            //if (!Regex.IsMatch(UpdatePWDstr, PWDRexeg))
                            //{
                            //    MessageBox.Show("密码至少8个字符，至少1个大写字母，1个小写字母和1个数字,不能包含特殊字符");
                            //    return;
                            //}
                            CheckedUserObj.Password = MD5Helper.MD5Encrypt32(UpdatePWDstr);
                        }
                        else
                        {
                            MessageBox.Show(LanguageManager.Instance.GetLangValue("Please enter the password correctly")); 
                            return;
                        }


                        dbcontext.InsertBioHandler<UserEntity>(CheckedUserObj);

                        CheckedSafeObj.UserName = username;
                        dbcontext.InsertBioHandler<UserSafeEntity>(CheckedSafeObj);
                        //CheckedPermissionObj.UserName = username;
                        //dbcontext.InsertBioHandler<UserPermissionEntity>(CheckedPermissionObj);
                        MessageBox.Show(LanguageManager.Instance.GetLangValue("Added successfully")); 

                    }

                    if (OperStatusLock == 2)
                    {
                        //修改


                        if (UpdatePWDstr != xingxing)
                        {
                            if (UpdatePWDstr != UpdatePWD2str)
                            {
                                MessageBox.Show(LanguageManager.Instance.GetLangValue("Two different passwords entered")); 
                                return;
                            }

                            //if (!Regex.IsMatch(UpdatePWDstr, PWDRexeg))
                            //{
                            //    MessageBox.Show("密码至少8个字符，至少1个大写字母，1个小写字母和1个数字,不能包含特殊字符");
                            //    return;
                            //}
                            CheckedUserObj.Password = MD5Helper.MD5Encrypt32(UpdatePWDstr);
                        }


                        using var dbcontext = new SystemConfigDataContext();
                        dbcontext.UpdateBioHandler<UserEntity>(CheckedUserObj);
                        //存在修改username的情况
                        CheckedSafeObj.UserName = CheckedUserObj.UserName; 
                        dbcontext.UpdateBioHandler<UserSafeEntity>(CheckedSafeObj);
                        //if (null == CheckedPermissionObj)
                        //{
                        //    dbcontext.UpdateBioHandler<UserPermissionEntity>(CheckedPermissionObj);
                        //}
                        //else
                        //{
                        //    dbcontext.InsertBioHandler<UserPermissionEntity>(CheckedPermissionObj);
                        //}
                        MessageBox.Show(LanguageManager.Instance.GetLangValue("Successfully modified")); 
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{LanguageManager.Instance.GetLangValue("Error")}：{ex.Message} "); 
                    return;
                }

                //重新加载页面
                InitLeftMenus();
                RefreshPage(username);
            });

            //初始化选中自己---登录用户名
            RefreshPage("admin");
        }

        private void RefreshPage(string username)
        {
            UpdatePWDstr = xingxing;
            UpdatePWD2str = xingxing;

            if (String.IsNullOrWhiteSpace(username))
            {
                CheckedUserObj = new UserEntity();
                CheckedSafeObj = new UserSafeEntity();
                //CheckedPermissionObj = new UserPermissionEntity();

                //切换区域
                _regionManager.RequestNavigate(UserMangeMainViewRegion, "UserBasicSettingView");

            }
            else
            {

                //1.根据名称，获取与此用户相关的信息--赋值替换model
                using var dbcontext = new SystemConfigDataContext();
                CheckedUserObj = dbcontext.UserTable.FirstOrDefaultBioHandler(x => x.UserName == username);
                CheckedSafeObj = dbcontext.UserSafeTable.FirstOrDefaultBioHandler(x => x.UserName == username);
                //CheckedPermissionObj = dbcontext.UserPermissionTable.FirstOrDefaultBioHandler(x => x.UserName == username);

                //切换区域
                _regionManager.RequestNavigate(UserMangeMainViewRegion, "UserBasicSettingView");
                //设置状态
                OperStatusLock = 0;
                IsEdit = false;
                SaveDialogBtnIsEnable = false;
            }
        }


        #region Dialog 相关 

        public string Title => "";

        public event Action<IDialogResult> RequestClose;
        /// <summary>
        /// 允许关闭
        /// </summary>
        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            //窗口关闭 
            _regionManager.Regions.Remove(UserMangerLeftMenuViewRegion);
            _regionManager.Regions.Remove(UserMangeMainViewRegion);
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {  //打开之前传递的参数过来，这里接收

            if (parameters.TryGetValue<IRegionManager>("rm", out IRegionManager rm))
                _regionManager = rm;

            InitLeftMenus();

            _regionManager.RegisterViewWithRegion(UserMangerLeftMenuViewRegion, "UserMangerLeftMenuView");

            //将3个view 加入Tab region 

            var basic = ContainerLocator.Container.Resolve<UserBasicSettingView>();
            _regionManager.Regions[UserMangeMainViewRegion].Add(basic);

            //var safe = ContainerLocator.Container.Resolve<UserSafeSettingView>();
            //_regionManager.Regions[UserMangeMainViewRegion].Add(safe);

            //var permission = ContainerLocator.Container.Resolve<UserPermissionSettingView>();
            //_regionManager.Regions[UserMangeMainViewRegion].Add(permission);

        }
        #endregion

        private void InitLeftMenus()
        {

            UserCollection.Clear();
            UserSafeCollection.Clear();
            //UserPermissionCollection.Clear();

            using var dbcontext = new SystemConfigDataContext();

            dbcontext.UserTable.WhereBioHandler(x => !x.IsDeleted).ToList().ForEach(x => { UserCollection.Add(x); });
            dbcontext.UserSafeTable.WhereBioHandler(x => !x.IsDeleted).ToList().ForEach(x => { UserSafeCollection.Add(x); });
            //dbcontext.UserPermissionTable.WhereBioHandler(x => !x.IsDeleted).ToList().ForEach(x => { UserPermissionCollection.Add(x); });

        }

    }
}
