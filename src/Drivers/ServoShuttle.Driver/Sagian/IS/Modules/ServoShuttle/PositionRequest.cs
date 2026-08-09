
using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class PositionRequest : AddressedMessage
  {
    [StructuredMessage.KeyName("Search Position")]
    public string SearchPosition;
    [StructuredMessage.KeyName("Linked Positions")]
    public ZeroBasedValueList LinkedPositions;
    [StructuredMessage.KeyName("Locate First Instance?")]
    private string _LocateFirstInstance;
    [StructuredMessage.KeyName("Labware")]
    public OneBasedValueList Labware;
    [StructuredMessage.KeyName("Action ID")]
    public string ActionID;
    [StructuredMessage.KeyName("OpenForGet?")]
    public string OpenForGet;

    public bool LocateFirstInstance
    {
      get => this._LocateFirstInstance == true.ToString();
      set => this._LocateFirstInstance = value.ToString();
    }
  }
}
