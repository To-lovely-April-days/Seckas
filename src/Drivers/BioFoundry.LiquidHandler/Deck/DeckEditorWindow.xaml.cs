
using BioFoundry.Controls.Ctrs;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BioFoundry.LiquidHandler.Deck
{
    public partial class DeckEditorWindow: System.Windows.Window
    {
        private void OkayButton_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this).DialogResult = new bool?(true);
            ((Window)this).Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            ((Window)this).DialogResult = new bool?(false);
            ((Window)this).Close();
        }

    }
}
