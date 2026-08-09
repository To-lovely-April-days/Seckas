

using Sagian.SILAS2005;

namespace Sagian.IS.Modules.ServoShuttle
{
  public class MovePlate_CommandParameters : CommandParameters
  {
    [StructuredMessage.KeyName("FromName")]
    private string _fromName;
    [StructuredMessage.KeyName("ToName")]
    private string _toName;
    [StructuredMessage.KeyName("Match Compare Bar Code?")]
    private string _matchCompareBarCode;
    [StructuredMessage.KeyName("Match on failure")]
    private string _matchOnFailure;
    [StructuredMessage.KeyName("Match Transport")]
    private string _matchTransport;
    [StructuredMessage.KeyName("RampDownSpeed")]
    private string _rampDownSpeed;
    [StructuredMessage.KeyName("Read barcode?")]
    private string _readBarcode;
    [StructuredMessage.KeyName("Read Error")]
    private string _readError;
    [StructuredMessage.KeyName("Retries")]
    private string _retries;
    [StructuredMessage.KeyName("Speed")]
    private string _speed;
    [StructuredMessage.KeyName("Time Out")]
    private string _timeOut;

    public string FromName
    {
      get => this._fromName;
      set => this._fromName = value;
    }

    public string ToName
    {
      get => this._toName;
      set => this._toName = value;
    }

    public bool MatchCompareBarCode
    {
      get
      {
        bool result;
        return bool.TryParse(this._matchCompareBarCode, out result) && result;
      }
      set => this._matchCompareBarCode = value.ToString();
    }

    public string MatchOnFailure
    {
      get => this._matchOnFailure;
      set => this._matchOnFailure = value;
    }

    public string MatchTransport
    {
      get => this._matchTransport;
      set => this._matchTransport = value;
    }

    public int RampDownSpeed
    {
      get
      {
        int result;
        return !int.TryParse(this._rampDownSpeed, out result) ? 20 : result;
      }
      set => this._rampDownSpeed = value.ToString();
    }

    public bool ReadBarcode
    {
      get
      {
        bool result;
        return bool.TryParse(this._readBarcode, out result) && result;
      }
      set => this._readBarcode = value.ToString();
    }

    public string ReadError
    {
      get => this._readError;
      set => this._readError = value;
    }

    public int Retries
    {
      get
      {
        int result;
        return !int.TryParse(this._retries, out result) ? 3 : result;
      }
    }

    public int Speed
    {
      get
      {
        int result;
        return !int.TryParse(this._speed, out result) ? 100 : result;
      }
      set
      {
        if (value > 100)
          value = 100;
        if (value < 1)
          value = 1;
        this._speed = value.ToString();
      }
    }

    public int TimeOut
    {
      get
      {
        int result;
        return !int.TryParse(this._timeOut, out result) ? 10000 : result;
      }
    }
  }
}
