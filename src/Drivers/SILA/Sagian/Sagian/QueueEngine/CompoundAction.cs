 
using Sagian.TestingFramework;
using System;

namespace Sagian.QueueEngine
{
  [Owner("Chris Payne")]
  public class CompoundAction : Action
  {
    protected Sagian.QueueEngine.QueueEngine Engine;
    private bool AcceptActions;

    private void RuntimeError(object sender, RuntimeErrorEventArgs e)
    {
      this.Engine.Reset();
      this.AcceptActions = true;
      this.Engine.PushContext((INotifyContext) EventContext.NotifyEnd((Delegate) new CompoundAction.SimpleFunction(this.PhaseEnd)));
      this.Failed(e.Error.Error);
    }

    public CompoundAction()
    {
      this.AcceptActions = true;
      this.Engine = new Sagian.QueueEngine.QueueEngine();
      this.Engine.Pause();
      this.Engine.RuntimeError += new RuntimeErrorEventHandler(this.RuntimeError);
      this.Engine.PushContext((INotifyContext) EventContext.NotifyEnd((Delegate) new CompoundAction.SimpleFunction(this.PhaseEnd)));
    }

    public override void Go() => this.PhaseBegin();

    public override void Abort()
    {
      this.Engine.Reset();
      this.AcceptActions = true;
      this.Engine.PushContext((INotifyContext) EventContext.NotifyEnd((Delegate) new CompoundAction.SimpleFunction(this.PhaseEnd)));
    }

    protected virtual void PhaseFinished() => this.Done();

    protected void PhaseBegin()
    {
      this.AcceptActions = false;
      this.Engine.PopContext();
      this.Engine.Resume();
    }

    protected void PhaseEnd()
    {
      this.AcceptActions = true;
      this.Engine.PushContext((INotifyContext) EventContext.NotifyEnd((Delegate) new CompoundAction.SimpleFunction(this.PhaseEnd)));
      this.PhaseFinished();
    }

    public void Enqueue(Action action)
    {
      if (!this.AcceptActions)
        throw new Exception("CompoundAction cannot enqueue commands while it is running");
      this.Engine.Enqueue(action);
    }

    private delegate void SimpleFunction();
  }
}
