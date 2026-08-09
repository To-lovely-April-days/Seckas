 

using System;

namespace Sagian.QueueEngine
{
  public interface IActionCallback
  {
    void ActionSucceeded(Action action);

    void ActionFailed(Action action, Exception error);
  }
}
