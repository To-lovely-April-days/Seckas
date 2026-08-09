 

using System;

namespace Sagian.QueueEngine
{
  public interface INotifyContext
  {
    void NotifyStart();

    void NotifyError(IError error);

    void NotifyAbort(Exception cause);

    void NotifyRetry(Exception cause);

    void NotifyIgnore(Exception cause);

    void NotifyFinish();
  }
}
