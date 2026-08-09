using System;
using System.ComponentModel;
using System.Linq;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using Hitbot.Zarm.Driver.Views;
using Prism.Mvvm;

namespace Hitbot.Zarm.Driver.ViewModels
{
	internal class Z2442MotionProfileTabViewModel : BindableBase, ITeachPendantPage
	{
		private HitbotDriver DriverPrivate;

		private MotionProfile SelectedMotionProfilePrivate;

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

		public MotionProfile SelectedProfile
		{
			get
			{
				return SelectedMotionProfilePrivate;
			}
			set
			{
				SetProperty(ref SelectedMotionProfilePrivate, value);
			}
		}

		public string Title => "Motion Profiles";

		public XRelayCommand Add { get; private set; }

		public XRelayCommand Delete { get; private set; }

		public object Content => new Z2442MotionProfileTabView
        {
			DataContext = this
		};

		public Z2442MotionProfileTabViewModel(HitbotDriver driver)
		{
			Driver = driver;
			Driver.PropertyChanged += Driver_PropertyChanged;
			Add = new XRelayCommand(delegate
			{
				int index = 1;
				while (Driver.MotionProfiles.Any((MotionProfile m) => m.Name.ToLower() == "profile " + index || m.Name == "profile" + index))
				{
					index++;
				}
				MotionProfile motionProfile = new MotionProfile
				{
					Name = "Profile " + index,
					Velocity = 50.0,
					Acceleration = 50.0
				};
				Driver.MotionProfiles.Add(motionProfile);
				SelectedProfile = motionProfile;
			});
			Delete = new XRelayCommand(delegate
			{
				if (Driver.MotionProfiles == null || SelectedProfile == null)
				{
					throw new NullReferenceException("MotionProfiles or SelectedProfile is null");
				}
				Driver.MotionProfiles.Remove(SelectedProfile);
			}, () => SelectedProfile != null);
		}

		private void Driver_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}
	}
}
