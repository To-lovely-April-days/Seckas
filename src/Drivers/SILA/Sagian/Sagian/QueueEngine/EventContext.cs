 
using System;
using System.Reflection;

namespace Sagian.QueueEngine
{
  public class EventContext : INotifyContext
  {
    private Delegate _BeginCallback;
    private object[] _BeginArgs;
    private Delegate _EndCallback;
    private object[] _EndArgs;
    private Delegate _FinallyCallback;
    private object[] _FinallyArgs;

    public EventContext(
      Delegate beginCallback,
      object[] beginArgs,
      Delegate endCallback,
      object[] endArgs)
    {
      this._BeginCallback = beginCallback;
      this._BeginArgs = beginArgs;
      this._EndCallback = endCallback;
      this._EndArgs = endArgs;
    }

    public EventContext(
      Delegate beginCallback,
      object[] beginArgs,
      Delegate endCallback,
      object[] endArgs,
      Delegate finallyCallback,
      object[] finallyArgs)
    {
      this._BeginCallback = beginCallback;
      this._BeginArgs = beginArgs;
      this._EndCallback = endCallback;
      this._EndArgs = endArgs;
      this._FinallyCallback = finallyCallback;
      this._FinallyArgs = finallyArgs;
    }

    public static EventContext NotifyBegin(
      Delegate beginCallback,
      params object[] beginArgs)
    {
      return new EventContext(beginCallback, beginArgs, (Delegate) null, (object[]) null);
    }

    public static EventContext NotifyEnd(Delegate endCallback, params object[] endArgs) => new EventContext((Delegate) null, (object[]) null, endCallback, endArgs);

    public static EventContext NotifyFinally(
      Delegate finallyCallback,
      params object[] finallyArgs)
    {
      return new EventContext((Delegate) null, (object[]) null, (Delegate) null, (object[]) null, finallyCallback, finallyArgs);
    }

    public static EventContext NotifyBeginFinally(
      Delegate beginCallback,
      object[] beginArgs,
      Delegate finallyCallback,
      object[] finallyArgs)
    {
      return new EventContext(beginCallback, beginArgs, (Delegate) null, (object[]) null, finallyCallback, finallyArgs);
    }

    private static void FireCallback(Delegate callback, object[] args)
    {
      if (!(callback != (Delegate) null))
        return;
      try
      {
        callback.DynamicInvoke(args);
      }
      catch (TargetInvocationException ex)
      {
        throw ex.GetBaseException();
      }
    }

    public void NotifyStart() => EventContext.FireCallback(this._BeginCallback, this._BeginArgs);

    public void NotifyFinish()
    {
      EventContext.FireCallback(this._EndCallback, this._EndArgs);
      EventContext.FireCallback(this._FinallyCallback, this._FinallyArgs);
    }

    public void NotifyError(IError error)
    {
    }

    public void NotifyAbort(Exception cause) => EventContext.FireCallback(this._FinallyCallback, this._FinallyArgs);

    public void NotifyRetry(Exception cause)
    {
    }

    public void NotifyIgnore(Exception cause)
    {
    }
  }
}
