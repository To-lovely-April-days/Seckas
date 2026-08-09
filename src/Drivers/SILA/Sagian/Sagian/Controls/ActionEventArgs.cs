
// Type: Sagian.Controls.ActionEventArgs




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ActionEventArgs : EventArgs
  {
    private ActionQueue.Action _Action;

    public ActionQueue.Action Action => this._Action;

    public ActionEventArgs(ActionQueue.Action action) => this._Action = action;
  }
}
