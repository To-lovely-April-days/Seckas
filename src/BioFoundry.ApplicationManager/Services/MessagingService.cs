using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Services
{
    /// <summary>
    /// 消息服务实现，发布-->订阅
    /// </summary>
    [Export(typeof(IMessagingService))]
    public class MessagingService : IMessagingService
    {
        private Dictionary<Type, object> Channels = new Dictionary<Type, object>();

        public Action<Exception> ExceptionLoggerForSafePublish { get; set; }

        public IDisposable Subscribe<T>(Action<T> callBack) where T : IMessage
        {
            return GetChannel<T>().Subscribe(callBack);
        }

        public void Publish<T>(T message) where T : IMessage
        {
            GetChannel<T>().OnNext(message);
        }

        public void SafePublish<T>(T message, bool throwExceptions = false) where T : IMessage
        {
            if (!throwExceptions)
            {
                try
                {
                    GetChannel<T>().SafeOnNext(message);
                }
                catch (Exception obj)
                {
                    if (ExceptionLoggerForSafePublish != null)
                    {
                        ExceptionLoggerForSafePublish(obj);
                    }
                }
            }
            else
            {
                GetChannel<T>().SafeOnNext(message);
            }
        }

        public Subject<T> GetChannel<T>() where T : IMessage
        {
            Type typeFromHandle = typeof(T);
            if (!Channels.ContainsKey(typeFromHandle))
            {
                Subject<T> value = new Subject<T>();
                Channels.Add(typeFromHandle, value);
            }

            return (Subject<T>)Channels[typeFromHandle];
        }
    }
}
