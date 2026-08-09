using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    /// <summary>
    /// 消息服务接口，发布-->订阅
    /// </summary>
    public interface IMessagingService
    {
        Action<Exception> ExceptionLoggerForSafePublish { get; set; }

        Subject<T> GetChannel<T>() where T : IMessage;

        void Publish<T>(T message) where T : IMessage;

        void SafePublish<T>(T message, bool throwExceptions = false) where T : IMessage;

        IDisposable Subscribe<T>(Action<T> callBack) where T : IMessage;
    }
}
