
using BioFoundry.LiquidHandler.Deck;
using System;
using System.Linq;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class DeckState
    {
        public RuntimeDeckView2Model DeckViewModel = new RuntimeDeckView2Model();

        public void UpdateValue(string position, string value)
        {
            RuntimeNestInfo runtimeNestInfo = this.DeckViewModel.Nests.FirstOrDefault<RuntimeNestInfo>((Func<RuntimeNestInfo, bool>)(n => n.Name == position));
            if (runtimeNestInfo == null)
                throw new InvalidOperationException("Sequence DeckState could not find the following nest: '" + position + "'");
            runtimeNestInfo.Barcode = value;
        }

        public string GetValue(string position) => (this.DeckViewModel.Nests.FirstOrDefault<RuntimeNestInfo>((Func<RuntimeNestInfo, bool>)(n => n.Name == position)) ?? throw new InvalidOperationException("Sequence DeckState could not find the following nest: '" + position + "'")).Barcode;
    }
}
