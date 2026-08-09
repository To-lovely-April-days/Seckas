
using Sagian.SILAS2005;
using System;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class CommandDefaultsInMs : StructuredMessage
  {
    public int this[string command] => Math.Max(0, this.Values.Contains((object) command) ? Utils.StrToInt(this.Values[(object) command].ToString(), 0) : 0);
  }
}
