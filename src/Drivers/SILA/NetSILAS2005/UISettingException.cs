using System;
using System.Windows.Controls;

namespace Sagian.SILAS2005
{
	// Token: 0x0200003A RID: 58
	public class UISettingException : Exception
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00008A45 File Offset: 0x00007A45
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00008A4D File Offset: 0x00007A4D
		public Control ControlWithBadValue
		{
			get
			{
				return this._ControlWithBadValue;
			}
			set
			{
				this._ControlWithBadValue = value;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00008A56 File Offset: 0x00007A56
		public UISettingException(string message, Control controlWithBadValue) : base(message)
		{
			this._ControlWithBadValue = controlWithBadValue;
		}

		// Token: 0x040000B6 RID: 182
		private Control _ControlWithBadValue;
	}
}
