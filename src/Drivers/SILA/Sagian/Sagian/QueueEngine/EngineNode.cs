 

using System;

namespace Sagian.QueueEngine
{
  public class EngineNode : Node
  {
    private Action _Action;
    public TimeSpan _EstimatedStartTime;
    public EngineNodeState State;

    public EngineNode(Action action)
    {
      this._Action = action;
      action.Node = (Node) this;
      this.State = EngineNodeState.Ready;
    }

    public Action Action => this._Action;

    public TimeSpan EstimatedStartTime
    {
      get => this._EstimatedStartTime;
      set => this._EstimatedStartTime = value;
    }
  }
}
