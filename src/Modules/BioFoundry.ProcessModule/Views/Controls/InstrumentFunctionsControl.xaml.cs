using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using System.Windows;
using System.Windows.Controls;

namespace BioFoundry.ProcessModule.Views
{
    public partial class InstrumentFunctionsControl : UserControl
    {
        private readonly IMessagingService _messagingService;


        public InstrumentFunctionsControl()
        {
            InitializeComponent();
            _messagingService = BootStrapper.GetInstance<IMessagingService>();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _messagingService.Publish(new CloseInstrumentFunctionsPopupMessage(this));
        }


    }
}
