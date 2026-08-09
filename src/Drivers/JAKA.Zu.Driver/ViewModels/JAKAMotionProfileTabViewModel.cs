using System;
using System.ComponentModel;
using System.Linq;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.Controls.Languages;
using JAKA.Zu.Driver.Views;
using Prism.Commands;
using Prism.Mvvm;

namespace JAKA.Zu.Driver.ViewModels
{
	internal class JAKAMotionProfileTabViewModel : BindableBase, ITeachPendantPage
    {

        private JAKADriver DriverPrivate; 
        private MotionProfile SelectedMotionProfilePrivate;

        public TeachPendantViewModel MasterTeachPendantViewModel { get; set; }

		public JAKADriver Driver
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

		public MotionProfile SelectedProfile
		{
			get
			{
				return this.SelectedMotionProfilePrivate;
			}
			set
			{
			SetProperty(ref SelectedMotionProfilePrivate, value);
            }
		}

		public string Title
		{
			get
			{
				return LanguageManager.Instance.GetLangValue("MotionProfiles");
			}
		}

		public XRelayCommand Add { get; private set; }

		public XRelayCommand Delete { get; private set; }

		public JAKAMotionProfileTabViewModel(JAKADriver driver)
		{
			this.Driver = driver;
			this.Driver.PropertyChanged += this.Driver_PropertyChanged;
			this.Add = new XRelayCommand(delegate()
			{
				int index = 1;
				while (this.Driver.MotionProfiles.Any((MotionProfile m) => m.Name.ToLower() == "profile " + index.ToString() || m.Name == "profile" + index.ToString()))
				{
					int index2 = index;
					index = index2 + 1;
				}
				MotionProfile motionProfile = new MotionProfile
				{
					Name = "Profile " + index.ToString(),
					Velocity = 50.0,
					Acceleration = 50.0
				};
				this.Driver.MotionProfiles.Add(motionProfile);
				this.SelectedProfile = motionProfile;
			});
			this.Delete = new XRelayCommand(delegate()
			{
				if (this.Driver.MotionProfiles == null || this.SelectedProfile == null)
				{
					throw new NullReferenceException("MotionProfiles or SelectedProfile is null");
				}
				this.Driver.MotionProfiles.Remove(this.SelectedProfile);
			}, () => this.SelectedProfile != null);
		}

		private void Driver_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
		}

		public object Content
		{
			get
			{
				return new JAKAMotionProfileTabView
				{
					DataContext = this
				};
			}
		}
	}
}
