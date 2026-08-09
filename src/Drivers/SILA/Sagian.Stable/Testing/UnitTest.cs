// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Testing.UnitTest
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using System;

namespace Sagian.Stable.Testing
{
  public static class UnitTest
  {
    public static void ExpectException<TExceptionType>(string message, Thunk proc) where TExceptionType : Exception
    {
      bool flag = false;
      try
      {
        proc();
      }
      catch (TExceptionType ex)
      {
        TExceptionType inner = ex;
        if (!inner.Message.ToLowerInvariant().Contains(message.ToLowerInvariant()))
          throw new WrongExceptionTextException(string.Format("Expected: {0}", (object) message), (Exception) inner);
        flag = true;
      }
      if (!flag)
        throw new NoExceptionThrownException(string.Format("Expecting {0} with \"{1}\" in the message.", (object) typeof (TExceptionType).FullName, (object) message));
    }

    public static void ExpectException(string message, Thunk proc) => UnitTest.ExpectException<Exception>(message, proc);
  }
}
