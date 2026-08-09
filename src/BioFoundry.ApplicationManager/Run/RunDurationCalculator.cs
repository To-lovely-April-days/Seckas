using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Run
{
    public class RunDurationCalculator : BindableBase
    {
        private int NumberOfPlatesPrivate;

        private string ResultsPrivate;

        private WorkcellProcess WorkcellProcess;

        public int NumberOfPlates
        {
            get
            {
                return NumberOfPlatesPrivate;
            }
            set
            {
             SetProperty(ref NumberOfPlatesPrivate, value);
            }
        }

        public string Results
        {
            get
            {
                return ResultsPrivate;
            }
            set
            {
             SetProperty(ref ResultsPrivate, value);
            }
        }

        public TimeSpan EstimatedDuration { get; set; } = TimeSpan.Zero;


        public XRelayCommand Calculate { get; private set; }

        public RunDurationCalculator()
        {
            Calculate = new XRelayCommand(delegate
            {
                DoCalculation();
            });
        }

        public void Start(WorkcellProcess workcellProcess, bool modal = false)
        {
            WorkcellProcess = workcellProcess;
            RunDurationCalculatorWindow runDurationCalculatorWindow = new RunDurationCalculatorWindow
            {
                DataContext = this
            };
            runDurationCalculatorWindow.Owner = Application.Current.MainWindow;
            runDurationCalculatorWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            if (modal)
            {
                runDurationCalculatorWindow.ShowDialog();
            }
            else
            {
                runDurationCalculatorWindow.Show();
            }
        }

        private void DoCalculation()
        {
            IRunTimingCalculator runTimingCalculator = BootStrapper.GetInstances<IRunTimingCalculator>().FirstOrDefault();
            if (runTimingCalculator == null)
            {
                MessageBox.Show("No run timing data plugins are installed.");
                Results = string.Empty;
                return;
            }
            if (NumberOfPlates <= 0)
            {
                MessageBox.Show("Number of plates must be > 0");
                Results = string.Empty;
                return;
            }
            TimeSpan timeSpan = TimeSpan.Zero;
            try
            {
                timeSpan = runTimingCalculator.CalculateRunTime(WorkcellProcess, NumberOfPlates);
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not calculate run time:") + ex.Message);
            }
            if (timeSpan <= TimeSpan.Zero)
            {
                timeSpan = TimeSpan.Zero;
            }
            EstimatedDuration = timeSpan;
            Results = $"Estimated Run Time: {timeSpan.Days}:{timeSpan.Hours}:{timeSpan.Minutes}:{timeSpan.Seconds}  (D:H:M:S)";
        }
    }
}
