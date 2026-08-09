
using BeckmanCoulter.NetSILAS.Messages;
using System;
using System.Linq;

namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class PositionList : MessageList<ShuttlePosition>
  {
    private ConfigModel _config;

    public PositionList() => this._config = (ConfigModel) null;

    public PositionList(Message message)
      : base(message)
    {
      this._config = (ConfigModel) null;
      foreach (ShuttlePosition shuttlePosition in (MessageList<ShuttlePosition>) this)
        shuttlePosition.Config = (ConfigModel) null;
    }

    public PositionList(ConfigModel config) => this._config = config;

    public PositionList(ConfigModel config, Message message)
      : base(message)
    {
      this._config = config;
      foreach (ShuttlePosition shuttlePosition in (MessageList<ShuttlePosition>) this)
        shuttlePosition.Config = config;
    }

    public override void Add(ShuttlePosition item)
    {
      item.Config = this._config;
      if (this.BCRPosition != null)
        this.Insert(this.IndexOf(this.BCRPosition), item);
      else
        base.Add(item);
    }

    public override void Insert(int index, ShuttlePosition item)
    {
      item.Config = this._config;
      base.Insert(index, item);
    }

    public override ShuttlePosition this[int index]
    {
      get => base[index];
      set
      {
        base[index] = value;
        value.Config = this._config;
      }
    }

    public ShuttlePosition BCRPosition => this.internalList.FirstOrDefault<ShuttlePosition>((Func<ShuttlePosition, bool>) (pos => pos.IsBarcodeReader));

    protected override void UpdateIndexes()
    {
      base.UpdateIndexes();
      for (int index = 0; index < this.internalList.Count; ++index)
      {
        if (this.internalList[index] != null)
        {
          ShuttlePosition shuttlePosition = this.internalList[index];
          if (shuttlePosition.IsBarcodeReader)
          {
            shuttlePosition.Index = 100;
            shuttlePosition.Message.Name = index.ToString();
          }
          else
          {
            shuttlePosition.Index = index;
            shuttlePosition.Message.Name = shuttlePosition.Index.ToString();
          }
        }
      }
    }
  }
}
