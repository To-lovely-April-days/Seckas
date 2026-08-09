using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000069 RID: 105
	public class ActionConfig : DialogMessage
	{
		// Token: 0x06000333 RID: 819 RVA: 0x0000AC85 File Offset: 0x00009C85
		public  static explicit operator ActionConfig(SILASMessage msg)
		{
			return (ActionConfig)StructuredMessage.LoadFrom(msg, typeof(ActionConfig));
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000AC9C File Offset: 0x00009C9C
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0000ACA4 File Offset: 0x00009CA4
		public virtual Command Command
		{
			get
			{
				return this._Command;
			}
			set
			{
				this._Command = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0000ACAD File Offset: 0x00009CAD
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0000ACB5 File Offset: 0x00009CB5
		public string ModuleParameter
		{
			get
			{
				return this._ModuleParameter;
			}
			set
			{
				this._ModuleParameter = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000ACBE File Offset: 0x00009CBE
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0000ACD0 File Offset: 0x00009CD0
		public bool Visible
		{
			get
			{
				return this._Visible == "True";
			}
			set
			{
				this._Visible = (value ? "True" : "False");
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000ACE7 File Offset: 0x00009CE7
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000AD14 File Offset: 0x00009D14
		public ActionConfigUsageMode UsageMode
		{
			get
			{
				if (this._ManualControlOnly == "True")
				{
					return ActionConfigUsageMode.ManualControlOnly;
				}
				if (this._ManualControlOnly == "False")
				{
					return ActionConfigUsageMode.ActionConfiguration;
				}
				return ActionConfigUsageMode.Uncertain;
			}
			set
			{
				switch (value)
				{
				case ActionConfigUsageMode.ActionConfiguration:
					this._ManualControlOnly = "True";
					return;
				case ActionConfigUsageMode.ManualControlOnly:
					this._ManualControlOnly = "False";
					return;
				}
				this._ManualControlOnly = "";
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000AD5A File Offset: 0x00009D5A
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000AD62 File Offset: 0x00009D62
		public ActionConfig.TagsMessage Tags
		{
			get
			{
				return this._Tags;
			}
			set
			{
				this._Tags = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000AD6B File Offset: 0x00009D6B
		public string Controller
		{
			get
			{
				if (this.Tags != null)
				{
					return this.Tags.Controller;
				}
				return "";
			}
		}

		// Token: 0x04000141 RID: 321
		public const string MessageType = "Action Config";

		// Token: 0x04000142 RID: 322
		[StructuredMessage.KeyNameAttribute("Command")]
		private Command _Command = new Command();

		// Token: 0x04000143 RID: 323
		[StructuredMessage.KeyNameAttribute("Module Parameter")]
		private string _ModuleParameter = "";

		// Token: 0x04000144 RID: 324
		[StructuredMessage.KeyNameAttribute("Visible?")]
		protected string _Visible = "True";

		// Token: 0x04000145 RID: 325
		[StructuredMessage.KeyNameAttribute("ManualControlOnly")]
		private string _ManualControlOnly = "";

		// Token: 0x04000146 RID: 326
		[StructuredMessage.KeyNameAttribute("Tags")]
		private ActionConfig.TagsMessage _Tags;

		// Token: 0x0200006A RID: 106
		public class TagsMessage : DialogMessage
		{
			// Token: 0x06000340 RID: 832 RVA: 0x0000ADBA File Offset: 0x00009DBA
			public  static explicit operator ActionConfig.TagsMessage(SILASMessage msg)
			{
				return (ActionConfig.TagsMessage)StructuredMessage.LoadFrom(msg, typeof(Tags));
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x06000341 RID: 833 RVA: 0x0000ADD1 File Offset: 0x00009DD1
			// (set) Token: 0x06000342 RID: 834 RVA: 0x0000ADD9 File Offset: 0x00009DD9
			public string Controller
			{
				get
				{
					return this._Controller;
				}
				set
				{
					this._Controller = value;
				}
			}

			// Token: 0x04000147 RID: 327
			[StructuredMessage.KeyNameAttribute("Controller")]
			private string _Controller = "";
		}
	}
}
