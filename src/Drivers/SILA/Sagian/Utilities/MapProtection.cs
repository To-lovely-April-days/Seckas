 
using System;

namespace Utilities
{
  [Flags]
  public enum MapProtection
  {
    PageNone = 0,
    PageReadOnly = 2,
    PageReadWrite = 4,
    PageWriteCopy = 8,
    SecImage = 16777216, // 0x01000000
    SecReserve = 67108864, // 0x04000000
    SecCommit = 134217728, // 0x08000000
    SecNoCache = 268435456, // 0x10000000
  }
}
