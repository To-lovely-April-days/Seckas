 

using Sagian.TestingFramework;
using System;
using System.Collections;

namespace Sagian.QueueEngine
{
  [Owner("Chris Payne")]
  public class Action
  {
    private IActionCallback _ActionCallback;
    private ArrayList _Resources;
    private string _Description;
    private Node _Node;
    private Context _Context;
    private DateTime _Start;
    private DateTime _Finish;
    private TimeSpan _TimeEstimate;

    public Action()
    {
      this._ActionCallback = (IActionCallback) null;
      this._Resources = new ArrayList();
      this._Description = "";
      this._Context = (Context) null;
    }

    public IActionCallback ActionCallback
    {
      get => this._ActionCallback;
      set => this._ActionCallback = value;
    }

    public ArrayList Resources => this._Resources;

    public string Description
    {
      get => this._Description;
      set => this._Description = value;
    }

    public Node Node
    {
      get => this._Node;
      set => this._Node = value;
    }

    public Context Context
    {
      get => this._Context;
      set => this._Context = value;
    }

    public DateTime Start
    {
      get => this._Start;
      set => this._Start = value;
    }

    public DateTime Finish
    {
      get => this._Finish;
      set => this._Finish = value;
    }

    public TimeSpan TimeEstimate
    {
      get => this._TimeEstimate;
      set => this._TimeEstimate = value;
    }

    public virtual void Go()
    {
    }

    public virtual void Abort()
    {
    }

    public virtual void Done()
    {
      if (this._ActionCallback == null)
        return;
      this._ActionCallback.ActionSucceeded(this);
    }

    public virtual void Failed(Exception error)
    {
      if (this._ActionCallback == null)
        return;
      this._ActionCallback.ActionFailed(this, error);
    }

    public void Failed(string msg) => this.Failed(new Exception(msg));
  }
}
