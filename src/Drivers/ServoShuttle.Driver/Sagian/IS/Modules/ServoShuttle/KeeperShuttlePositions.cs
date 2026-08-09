
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  [SubmessagesAre(typeof (KeeperShuttlePosition))]
  public class KeeperShuttlePositions : ZeroBasedMessageList
  {
    public KeeperShuttlePosition this[int i]
    {
      get => (KeeperShuttlePosition) base[i];
      set => this[i] = (KeeperShuttlePosition)(StructuredMessage) value;
    }

    public int RealPositionCount => !this.HasBCR ? this.Count : this.Count - 1;

    public bool HasBCR
    {
      get
      {
        bool hasBcr = false;
        for (int i = 0; i < this.Count; ++i)
        {
          if (this[i].Name == "BarcodeReader")
          {
            hasBcr = true;
            break;
          }
        }
        return hasBcr;
      }
    }
  }
}
