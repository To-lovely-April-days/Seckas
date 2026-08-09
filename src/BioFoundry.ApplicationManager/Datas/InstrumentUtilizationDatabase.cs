using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Datas
{
    [Export]
    public class InstrumentUtilizationDatabase : DatabaseManager
    {
        public const string TableName = "Instrument_Utilization";

        public void Initialize()
        {
            try
            {
                string fileName = ConfigurationManager.AppDataFolder + "\\InstrumentUtilization.db";
                Connect(fileName);
                if (!ContainsTable("Instrument_Utilization"))
                {
                    CreateOrClearTable("Instrument_Utilization", new string[6] { "Instrument", "Start", "End", "Command", "Parameters", "Error" });
                }
                base.MessagingService.Subscribe<ApplicationClosingMessage>(delegate
                {
                    Shutdown();
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Error loading/creating labware database:") + ex.Message);
            }
        }
    }
}
