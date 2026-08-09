
// Type: Sagian.Controls.ContextCookie




using Sagian.TestingFramework;
using System;

namespace Sagian.Controls
{
  [Owner("Chris Frolik")]
  public class ContextCookie : IDisposable
  {
    private ValidationErrorManager Manager;
    private IUserInterfaceContext Context;

    internal ContextCookie(ValidationErrorManager errorMgr, IUserInterfaceContext ctx)
    {
      this.Context = ctx;
      this.Manager = errorMgr;
      errorMgr.PushContext(ctx);
    }

    public void Dispose()
    {
      if (this.Context == null)
        return;
      this.Manager.PopContext();
      this.Context = (IUserInterfaceContext) null;
    }
  }
}
