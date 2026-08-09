
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Sagian.IS.Modules.ServoShuttle.Model
{
  public class DeviceDefinition : INotifyPropertyChanged, IComparable<DeviceDefinition>, IComparable
  {
    private string _Name;
    private string _ModuleIdentifier;
    private ObservableCollection<string> _AvailableGrips;

    public string Name
    {
      get => this._Name;
      set
      {
        this._Name = value;
        this.FireProperty(nameof (Name));
      }
    }

    public string ModuleIdentifier
    {
      get => this._ModuleIdentifier;
      set
      {
        this._ModuleIdentifier = value;
        this.FireProperty(nameof (ModuleIdentifier));
      }
    }

    public ObservableCollection<string> AvailableGrips
    {
      get => this._AvailableGrips;
      set
      {
        if (value == this._AvailableGrips)
          return;
        this._AvailableGrips = value;
        this.FireProperty("Positions");
      }
    }

    public DeviceDefinition()
    {
      ObservableCollection<string> observableCollection = new ObservableCollection<string>();
      observableCollection.Add("Narrow");
      observableCollection.Add("Wide");
      this._AvailableGrips = observableCollection;
    }

    protected void FireProperty(string propertyName)
    {
      if (this.PropertyChanged == null)
        return;
      this.PropertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public int CompareTo(DeviceDefinition other) => this.Name.CompareTo(other.Name);

    public int CompareTo(object obj) => obj is DeviceDefinition deviceDefinition ? this.Name.CompareTo(deviceDefinition.Name) : throw new ArgumentException("Can only compare DeviceDefinitions to other DeviceDefinitions.");
  }
}
