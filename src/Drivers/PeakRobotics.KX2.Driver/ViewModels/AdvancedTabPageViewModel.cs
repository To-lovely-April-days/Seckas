using System;
using System.ComponentModel;
using System.Windows;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using PeakRobotics.KX2.Driver.Views;
using Prism.Commands;
using Prism.Mvvm;

namespace PeakRobotics.KX2.Driver.ViewModels
{
	public class AdvancedTabPageViewModel : BindableBase, ITeachPendantPage
    {
        private KX2Driver DriverPrivate;
        public TeachPendantViewModel MasterTeachPendantViewModel { get; set; }

		public KX2Driver Driver
		{
			get
			{
				return this.DriverPrivate;
			}
			set
			{
				SetProperty(ref DriverPrivate, value);
			}
		}

		public string Title
		{
			get
			{
				return "Advanced";
			}
		}

		public bool HasBeenInitialized
		{
			get
			{
				return this.Driver != null && this.Driver.HasBeenInitialized;
			}
		}

		public bool UseWarningAlarm
		{
			get
			{
				return this.Driver.AdvancedSettings.UseWarningAlarm;
			}
			set
			{
				this.Driver.AdvancedSettings.UseWarningAlarm = value;
			}
		}

		public bool SaveOperationalData
		{
			get
			{
				return this.Driver.AdvancedSettings.SaveOperationalData;
			}
			set
			{
				this.Driver.AdvancedSettings.SaveOperationalData = value;
			}
		}

		public XRelayCommand Home { get; private set; }

		public AdvancedTabPageViewModel(KX2Driver driver)
		{
			this.Driver = driver;
			this.Driver.PropertyChanged += this.Driver_PropertyChanged;
			this.Home = new XRelayCommand(delegate()
			{
				try
				{
					this.Driver.Home();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error: " + ex.Message);
				}
			}, () => this.Driver.HasBeenInitialized);
		}

		private void Driver_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "HasBeenInitialized")
			{
				RaisePropertyChanged("HasBeenInitialized");
				if ((sender as KX2Driver).HasBeenInitialized)
				{
					this.Driver.AdvancedSettings.UseWarningAlarm = this.UseWarningAlarm;
				}
			}
		}

		public object Content
		{
			get
			{
				return new AdvancedTabPageView
				{
					DataContext = this
				};
			}
		}

	}
}
