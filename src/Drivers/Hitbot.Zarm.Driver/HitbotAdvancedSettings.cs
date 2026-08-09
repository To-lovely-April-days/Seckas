using Prism.Mvvm;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Hitbot.Zarm.Driver
{
	public class HitbotAdvancedSettings : BindableBase
	{
		private bool UseWarningAlarmPrivate;

		private DateTime LastSettingsSaveTimePrivate;

		private bool SaveOperationalDataPrivate;

		public bool UseWarningAlarm
		{
			get
			{
				return UseWarningAlarmPrivate;
			}
			set
			{
				SetProperty(ref UseWarningAlarmPrivate, value);
			}
		}

		public DateTime LastSettingsSaveTime
		{
			get
			{
				return LastSettingsSaveTimePrivate;
			}
			set
			{
				SetProperty(ref LastSettingsSaveTimePrivate, value);
			}
		}

		public bool SaveOperationalData
		{
			get
			{
				return SaveOperationalDataPrivate;
			}
			set
			{
				SetProperty(ref SaveOperationalDataPrivate, value);
			}
		}
 
	}
}
