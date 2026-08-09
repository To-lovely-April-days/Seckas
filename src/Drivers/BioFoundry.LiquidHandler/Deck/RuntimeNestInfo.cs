
using BioFoundry.ApplicationManager.Variables;

namespace BioFoundry.LiquidHandler.Deck
{
  public class RuntimeNestInfo : Nest
  {
    private string BarcodePrivate;

    public string Barcode
    {
      get => this.BarcodePrivate;
      set
      {
        if (!(this.BarcodePrivate != value))
          return;
        this.BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Barcode));
      }
    }

    public VariableBase Variable { get; set; }
  }
}
