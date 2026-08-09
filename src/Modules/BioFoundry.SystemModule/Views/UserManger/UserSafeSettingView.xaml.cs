using BioFoundry.Controls.Languages;
using BioFoundry.SystemModule.ViewModels.UserManger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BioFoundry.SystemModule.Views.UserManger
{
    /// <summary>
    /// UserSafeSettingView.xaml 的交互逻辑
    /// </summary>
    public partial class UserSafeSettingView : UserControl
    {
        public UserSafeSettingView()
        {
            this.Name = LanguageManager.Instance.GetLangValue("SafeSetting");

            InitializeComponent();

            //DataContext = "{Binding Path=DataContext,RelativeSource={RelativeSource AncestorLevel=1,Mode=FindAncestor,AncestorType={x:Type UserControl}}}

            RelativeSource rs = new RelativeSource(RelativeSourceMode.FindAncestor);
            //设定为离自己控件最近的第一层父控件
            rs.AncestorLevel =2 ;
            //设定父控件为UserControl类型
            rs.AncestorType = typeof(UserControl);
            //绑定源为Grid的名称
            Binding binding = new Binding("DataContext") { RelativeSource = rs };
            //将绑定的源放在文本显示内容中
            this.MyGrid.SetBinding(Grid.DataContextProperty, binding);

            //MyBinding(RB_Idl,"");


        }

        //加载时还为null，无法绑定
        //public void MyBinding(RadioButton radioButton, string key)
        //{
        //    var models = this.MyGrid.DataContext as UserMangerDialogViewModel; 
        //    Binding myBinding = new Binding("Name");
        //    myBinding.Source = models.CheckedSafeObj;// ..FirstOrDefault(x => x.Name == key);
        //    radioButton.SetBinding(RadioButton.IsCheckedProperty, models.CheckedSafeObj.IsIdleChecked.ToString());
        //    radioButton.SetBinding(RadioButton.ContentStringFormatProperty, models.CheckedSafeObj.IdleVal.ToString()); 

        //}
    }
}
