 
using System;

namespace Sagian.QueueEngine
{
  public class ErrorWrap : IError
  {
    private EngineNode _Node;
    private Sagian.QueueEngine.QueueEngine _Engine;
    private Exception _Error;
    private bool _Handled;

    public ErrorWrap(Sagian.QueueEngine.QueueEngine engine, EngineNode node, Exception error)
    {
      this._Engine = engine;
      this._Node = node;
      this._Error = error;
    }

    public Exception Error
    {
      get => this._Error;
      set => this._Error = value;
    }

    public bool Handled
    {
      get => this._Handled;
      set => this._Handled = value;
    }

    public void Abort() => this._Engine.Abort(this._Node, this._Error);

    public void Retry() => this._Engine.Retry(this._Node, this._Error);

    public void Ignore() => this._Engine.Ignore(this._Node, this._Error);
  }
}
