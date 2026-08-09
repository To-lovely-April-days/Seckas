using BioFoundry.ApplicationManager;
using BioFoundry.Base.Common.EmailHelper;
using Microsoft.AspNetCore.Http;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.SystemModule.ViewModels.Setting
{
    public class ProgramSettingViewModel : BindableBase
    {
        private string ThemeChange;
        private string ContenteChange;
        private string FromToChange;
        private string _mails;

        public XRelayCommand<object> SendComand { get; private set; }

        public Mail mails { get; set; }

        public string Theme
        {
            get
            {
                if (ThemeChange != null)
                {
                    return ThemeChange;
                }
                return ThemeChange;
            }
            set
            {
                SetProperty(ref ThemeChange, value);
            }
        }

        public string Content
        {
            get
            {
                if (FromToChange != null)
                {
                    return FromToChange;
                }
                return FromToChange;
            }
            set
            {
                SetProperty(ref FromToChange, value);
            }
        }

        public string FromTo
        {
            get
            {
                if (ContenteChange != null)
                {
                    return ContenteChange;
                }
                return ContenteChange;
            }
            set
            {
                SetProperty(ref ContenteChange, value);
            }
        }

        public ProgramSettingViewModel()
        {
            SendComand = new XRelayCommand<object>(SendMail);
        }

        public void SendMail(object s)
        {
            Mail sa = new Mail
            {
                fromPerson = "xvedi.tang@biohandler.com",
                recipientArry = new string[] { "haisong.ma@biohandler.com" },
                mailCcArray= new string[] { "xvedi.tang@biohandler.com" },
                mailTitle = "欢迎加入汉赞迪",
                mailBody = "马老师你好,您在汉赞迪已工作了大半年时间了,辛苦了",
                isbodyHtml = true
            };

            //截取发件人邮箱地址从而判断Smtp的值
            string[] array = sa.fromPerson.Split(new char[2] { '@', '.' });
            if (array[2] == "qq")
            {
                sa.host = "smtp.qq.com";
            }
            else if (array[2] == "163")
            {
                sa.host = "smtp.163.com";
            }
            else if (array[2] == "biohandler")
            {
                sa.host = "smtp.biohandler.com";
            }


            //将发件人邮箱带入MailAddress中初始化
            MailAddress mailAddress = new MailAddress(sa.fromPerson);
            //创建Email的Message对象
            MailMessage mailMessage = new MailMessage();

            //判断收件人数组中是否有数据
            if (sa.recipientArry.Any())
            {
                foreach (var item in sa.recipientArry)
                {
                    if (!string.IsNullOrEmpty(item))
                        mailMessage.To.Add(item.ToString());
                }
            }

            //判断抄送地址数组是否有数据
            if (sa.mailCcArray.Any())
            {
                foreach (var item in sa.mailCcArray)
                {
                    if (!string.IsNullOrEmpty(item))
                        mailMessage.To.Add(item.ToString());
                }
            }

            //发件人邮箱
            mailMessage.From = mailAddress;
            //标题
            mailMessage.Subject = sa.mailTitle;
            //编码
            mailMessage.SubjectEncoding = Encoding.UTF8;
            //正文
            mailMessage.Body = sa.mailBody;
            //正文编码
            mailMessage.BodyEncoding = Encoding.Default;
            //邮件优先级
            mailMessage.Priority = MailPriority.High;
            //正文是否是Html格式
            mailMessage.IsBodyHtml = sa.isbodyHtml;
            //取得Web根目录和内容根目录的物理路径
            //string webRootPath = string.Empty;
            //添加附件
            //foreach (IFormFile item in s.files)
            //{
            //    mailMessage.Attachments.Add(new Attachment(item.OpenReadStream(), item.FileName));
            //};

            //实例化一个Smtp客户端
            SmtpClient smtp = new SmtpClient();
            sa.code = "0MUW1Vg4VFlY0j9b";

            //将发件人的邮件地址和客户端授权码带入以验证发件人身份
            smtp.Credentials = new System.Net.NetworkCredential(sa.fromPerson, sa.code);
            //指定SMTP邮件服务器
            smtp.Host = sa.host;

            //邮件发送到SMTP服务器
            smtp.Send(mailMessage);
        }
    }
}
