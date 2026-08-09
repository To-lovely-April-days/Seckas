using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using System.Collections.ObjectModel;

namespace BioFoundry.LiquidHandler.Deck
{
  public class RuntimeDeckView2Model : Command
  {
    private string DeckImageUriPrivate;
    private ObservableCollection<RuntimeNestInfo> NestsPrivate = new ObservableCollection<RuntimeNestInfo>();

    public string DeckImageUri
    {
      get => this.DeckImageUriPrivate;
      set
      {
        if (!(this.DeckImageUriPrivate != value))
          return;
        this.DeckImageUriPrivate = value;
        this.OnPropertyChanged(nameof (DeckImageUri));
      }
    }

    public ObservableCollection<RuntimeNestInfo> Nests
    {
      get => this.NestsPrivate;
      set
      {
        if (this.NestsPrivate == value)
          return;
        this.NestsPrivate = value;
        this.OnPropertyChanged(nameof (Nests));
      }
    }

    public void BuildNests(DeckLayout layout)
    {
      this.DeckImageUri = layout.DeckImageUri;
      foreach (Nest nest in (Collection<Nest>) layout.Nests)
      {
        ObservableCollection<RuntimeNestInfo> nests = this.Nests;
        RuntimeNestInfo runtimeNestInfo = new RuntimeNestInfo();
        runtimeNestInfo.Name = nest.Name;
        runtimeNestInfo.Height = nest.Height;
        runtimeNestInfo.Width = nest.Width;
        runtimeNestInfo.X = nest.X;
        runtimeNestInfo.Y = nest.Y;
        nests.Add(runtimeNestInfo);
      }
    }
  }
}
