 

using System;
using System.Collections;

namespace Sagian.QueueEngine
{
  public class Context
  {
    private int _Enqueued = 0;
    private int _Succeeded = 0;
    private bool _Opened = false;
    private bool _Launched = false;
    private Context _Parent = (Context) null;
    private INotifyContext NotifyClient;

    private void FinishCheck()
    {
      if (this._Succeeded != this._Enqueued || this._Opened)
        return;
      if (!this._Launched)
        this.ContextStart();
      this.ContextFinish();
    }

    public Context(INotifyContext client) => this.NotifyClient = client;

    public Context Parent
    {
      get => this._Parent;
      set => this._Parent = value;
    }

    public ArrayList GetClients()
    {
      ArrayList clients = new ArrayList();
      for (Context context = this; context != null; context = context.Parent)
        clients.Add((object) context.NotifyClient);
      return clients;
    }

    public void Open() => this._Opened = true;

    public void Close()
    {
      this._Opened = false;
      this.FinishCheck();
    }

    public void ActionEnqueued()
    {
      if (this.Parent != null)
        this.Parent.ActionEnqueued();
      ++this._Enqueued;
    }

    public void ActionLaunching()
    {
      if (this.Parent != null)
        this.Parent.ActionLaunching();
      if (this._Launched)
        return;
      this.ContextStart();
      this._Launched = true;
    }

    public void ActionSucceeded()
    {
      ++this._Succeeded;
      this.FinishCheck();
      if (this.Parent == null)
        return;
      this.Parent.ActionSucceeded();
    }

    public void ActionFailed(IError error)
    {
      this.ContextError(error);
      if (error.Handled || this.Parent == null)
        return;
      this.Parent.ActionFailed(error);
    }

    public void ActionAborted(Exception cause)
    {
      this.ContextAbort(cause);
      if (this.Parent == null)
        return;
      this.Parent.ActionAborted(cause);
    }

    public void ActionIgnored(Exception cause)
    {
      this.ContextIgnore(cause);
      if (this.Parent == null)
        return;
      this.Parent.ActionIgnored(cause);
    }

    public void ActionRetry(Exception cause)
    {
      this.ContextRetry(cause);
      if (this.Parent == null)
        return;
      this.Parent.ActionRetry(cause);
    }

    public void ContextStart()
    {
      if (this.NotifyClient == null)
        return;
      this.NotifyClient.NotifyStart();
    }

    public void ContextFinish()
    {
      if (this.NotifyClient == null)
        return;
      this.NotifyClient.NotifyFinish();
    }

    public void ContextError(IError error)
    {
      if (this.NotifyClient == null)
        return;
      this.NotifyClient.NotifyError(error);
    }

    public void ContextAbort(Exception cause)
    {
      if (this.NotifyClient == null)
        return;
      this.NotifyClient.NotifyAbort(cause);
    }

    public void ContextRetry(Exception cause)
    {
      if (this.NotifyClient == null)
        return;
      this.NotifyClient.NotifyRetry(cause);
    }

    public void ContextIgnore(Exception cause)
    {
      if (this.NotifyClient == null)
        return;
      this.NotifyClient.NotifyIgnore(cause);
    }
  }
}
