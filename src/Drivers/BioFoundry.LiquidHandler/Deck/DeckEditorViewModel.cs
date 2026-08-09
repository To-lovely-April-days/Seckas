using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.ViewModels;
using Microsoft.Win32;
using Prism.Commands;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace BioFoundry.LiquidHandler.Deck
{
  public class DeckEditorViewModel : Command
  {
    private DeckLayout DeckLayoutPrivate;
    private Nest SelectedNestPrivate;
    private DeckLayout SelectedDeckBackgroundPrivate;

    public DeckLayout DeckLayout
    {
      get => this.DeckLayoutPrivate;
      set
      {
        if (this.DeckLayoutPrivate == value)
          return;
        this.DeckLayoutPrivate = value;
        this.OnPropertyChanged(nameof (DeckLayout));
      }
    }

    public Nest SelectedNest
    {
      get => this.SelectedNestPrivate;
      set
      {
        if (this.SelectedNestPrivate == value)
          return;
        this.SelectedNestPrivate = value;
        this.OnPropertyChanged(nameof (SelectedNest));
      }
    }

    public ObservableCollection<DeckLayout> DefaultDeckLayouts { get; set; }

    public DeckLayout SelectedDeckBackground
    {
      get => this.SelectedDeckBackgroundPrivate;
      set
      {
        if (this.SelectedDeckBackgroundPrivate == value)
          return;
        bool flag = this.SelectedDeckBackgroundPrivate == null;
        this.SelectedDeckBackgroundPrivate = value;
        this.OnPropertyChanged(nameof (SelectedDeckBackground));
        this.OnSelectedBackgroundChanged();
      }
    }

    public bool UpdateDeckParameters { get; set; }

    public DelegateCommand<object> AddNest { get; private set; }

    public DelegateCommand<object> DeleteNest { get; private set; }

    public DelegateCommand<object> Browse { get; private set; }

    public DeckEditorViewModel()
    {
      int number = 1;
      string nameBase = "Position ";
      this.AddNest = new DelegateCommand<object>((Action<object>) (o =>
      {
        while (this.DeckLayout.Nests.Any<Nest>((Func<Nest, bool>) (n => n.Name == nameBase + number.ToString())))
          ++number;
        this.DeckLayout.Nests.Add(new Nest()
        {
          Name = nameBase + number.ToString(),
          Height = this.DeckLayout.NestHeight,
          Width = this.DeckLayout.NestWidth,
          X = 1.0,
          Y = 1.0
        });
      }));
      this.DeleteNest = new DelegateCommand<object>((Action<object>) (o =>
      {
        if (!this.DeckLayout.Nests.Contains(this.SelectedNest))
          return;
        this.DeckLayout.Nests.Remove(this.SelectedNest);
      }));
      this.Browse = new DelegateCommand<object>((Action<object>) (o =>
      {
        OpenFileDialog openFileDialog = new OpenFileDialog();
        bool? nullable = openFileDialog.ShowDialog();
        if (!nullable.HasValue || !nullable.Value)
          return;
        DeckLayout deckLayout = this.DefaultDeckLayouts.FirstOrDefault<DeckLayout>((Func<DeckLayout, bool>) (b => b.Name == "Custom"));
        if (deckLayout == null)
          deckLayout = new DeckLayout()
          {
            HeightInMM = this.SelectedDeckBackground.HeightInMM,
            WidthInMM = this.SelectedDeckBackground.WidthInMM,
            Name = "Custom",
            NestHeight = this.SelectedDeckBackground.NestHeight,
            NestWidth = this.SelectedDeckBackground.NestWidth
          };
        deckLayout.DeckImageUri = openFileDialog.FileName;
        this.SelectedDeckBackground = deckLayout;
        this.OnSelectedBackgroundChanged();
      }));
    }

    private void OnSelectedBackgroundChanged()
    {
      this.DeckLayout.DeckImageUri = this.SelectedDeckBackground.DeckImageUri;
      if (this.UpdateDeckParameters)
      {
        this.DeckLayout.WidthInMM = this.SelectedDeckBackground.WidthInMM;
        this.DeckLayout.HeightInMM = this.SelectedDeckBackground.HeightInMM;
        this.DeckLayout.NestHeight = this.SelectedDeckBackground.NestHeight;
        this.DeckLayout.NestWidth = this.SelectedDeckBackground.NestWidth;
      }

      foreach (BaseViewModel nest in (Collection<Nest>)this.DeckLayout.Nests)
                nest.RaisePropertyChanged("");
        }
  }
}
