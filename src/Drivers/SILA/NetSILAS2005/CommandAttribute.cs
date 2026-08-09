using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200000D RID: 13
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class CommandAttribute : NamedDispatchAttribute, IComparable
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003CB1 File Offset: 0x00002CB1
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00003CB9 File Offset: 0x00002CB9
		public string CommandName
		{
			get
			{
				return base.Key;
			}
			set
			{
				base.Key = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003CC2 File Offset: 0x00002CC2
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003CCA File Offset: 0x00002CCA
		public bool ActionConfigCommand
		{
			get
			{
				return this._ActionConfigCommand;
			}
			set
			{
				this._ActionConfigCommand = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003CD3 File Offset: 0x00002CD3
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003CEA File Offset: 0x00002CEA
		public string ActionConfigCommandText
		{
			get
			{
				if (this._ActionConfigCommandText != null)
				{
					return this._ActionConfigCommandText;
				}
				return this.CommandName;
			}
			set
			{
				this._ActionConfigCommandText = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003CF3 File Offset: 0x00002CF3
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003CFB File Offset: 0x00002CFB
		public bool DefaultCommand
		{
			get
			{
				return this._DefaultCommand;
			}
			set
			{
				this._DefaultCommand = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003D04 File Offset: 0x00002D04
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003D0C File Offset: 0x00002D0C
		public double UIOrder
		{
			get
			{
				return this._UIOrder;
			}
			set
			{
				this._UIOrder = value;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003D18 File Offset: 0x00002D18
		public new int CompareTo(object other)
		{
			CommandAttribute commandAttribute = (CommandAttribute)other;
			if (commandAttribute.UIOrder > this.UIOrder)
			{
				return -1;
			}
			if (commandAttribute.UIOrder < this.UIOrder)
			{
				return 1;
			}
			return string.Compare(commandAttribute.CommandName, this.CommandName, true);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003D5E File Offset: 0x00002D5E
		public CommandAttribute(string commandName, bool actionConfigCommand) : base(commandName)
		{
			this._ActionConfigCommand = actionConfigCommand;
		}

		// Token: 0x04000025 RID: 37
		private bool _ActionConfigCommand;

		// Token: 0x04000026 RID: 38
		private string _ActionConfigCommandText;

		// Token: 0x04000027 RID: 39
		private bool _DefaultCommand;

		// Token: 0x04000028 RID: 40
		private double _UIOrder;
	}
}
