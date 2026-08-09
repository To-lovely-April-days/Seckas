using System;
using System.ComponentModel;
using System.Windows.Controls;

namespace Sagian.SILAS2005
{
	// Token: 0x02000037 RID: 55
	[TypeConverter(typeof(DialogButtonConverter))]
	public class DialogButton
	{
		// Token: 0x06000203 RID: 515 RVA: 0x000088F5 File Offset: 0x000078F5
		public DialogButton()
		{
			this._Button = null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00008904 File Offset: 0x00007904
		public DialogButton(Button button)
		{
			this._Button = button;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00008913 File Offset: 0x00007913
		// (set) Token: 0x06000206 RID: 518 RVA: 0x0000891B File Offset: 0x0000791B
		public Button Button
		{
			get
			{
				return this._Button;
			}
			set
			{
				if (value != this._Button)
				{
					this._Button = value;
				}
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000892D File Offset: 0x0000792D
		//protected virtual void OnButtonChanged(Button oldButton, Button newButton)
		//{
		//	if (this.owner != null)
		//	{
		//		this.owner.ButtonChanged(oldButton, newButton);
		//	}
		//}

		// Token: 0x040000B4 RID: 180
		private Button _Button;

		// Token: 0x040000B5 RID: 181
		internal DialogButtonCollection owner;
	}
}
