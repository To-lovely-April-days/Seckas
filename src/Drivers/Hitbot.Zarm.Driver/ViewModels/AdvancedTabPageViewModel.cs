using System;
using System.ComponentModel;
using System.Windows;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Base.Common;
using Hitbot.Zarm.Driver.Views;
using Prism.Mvvm;

namespace Hitbot.Zarm.Driver.ViewModels
{
	public class AdvancedTabPageViewModel : BindableBase, ITeachPendantPage
	{
		private HitbotDriver DriverPrivate;

		public TeachPendantViewModel MasterTeachPendantViewModel { get; set; }

		public HitbotDriver Driver
		{
			get
			{
				return DriverPrivate;
			}
			set
			{
			SetProperty(ref DriverPrivate, value);
			}
		}

		public string Title => "Advanced";

		public bool HasBeenInitialized
		{
			get
			{
				if (Driver == null)
				{
					return false;
				}
				return Driver.HasBeenInitialized;
			}
		}

		public bool UseWarningAlarm
		{
			get
			{
				return Driver.AdvancedSettings.UseWarningAlarm;
			}
			set
			{
				Driver.AdvancedSettings.UseWarningAlarm = value;
			}
		}

		public bool SaveOperationalData
		{
			get
			{
				return Driver.AdvancedSettings.SaveOperationalData;
			}
			set
			{
				Driver.AdvancedSettings.SaveOperationalData = value;
			}
		}

		public XRelayCommand Home { get; private set; }

		public object Content => new AdvancedTabPageView
		{
			DataContext = this
		};

		public AdvancedTabPageViewModel(HitbotDriver driver)
		{
			Driver = driver;
			Driver.PropertyChanged += Driver_PropertyChanged;
			Home = new XRelayCommand(delegate
			{
				try
				{
					Driver.Home();
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error: " + ex.Message);
				}
			}, () => Driver.HasBeenInitialized);
		}

		private void Driver_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "HasBeenInitialized")
			{
				RaisePropertyChanged("HasBeenInitialized");
				if ((sender as HitbotDriver).HasBeenInitialized)
				{
					Driver.AdvancedSettings.UseWarningAlarm = UseWarningAlarm;
				}
			}
		}

	}
}
