using System;
using System.Collections;
using System.Windows.Controls;


namespace Sagian.SILAS2005
{
	// Token: 0x02000036 RID: 54
	public class DialogButtonCollection : CollectionBase
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x0000870E File Offset: 0x0000770E
		//public DialogButtonCollection(DialogButtonManager owner)
		//{
		//	this.owner = owner;
		//}

		// Token: 0x1700006C RID: 108
		public DialogButton this[int index]
		{
			get
			{
				return (DialogButton)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00008740 File Offset: 0x00007740
		public void AddRange(DialogButton[] buttons)
		{
			foreach (DialogButton button in buttons)
			{
				this.Add(button);
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00008769 File Offset: 0x00007769
		public int Add(DialogButton button)
		{
			if (button == null)
			{
				throw new ArgumentNullException("button");
			}
			//this.owner.AddButton(button.Button);
			return base.InnerList.Add(button);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00008796 File Offset: 0x00007796
		public int Add(Button button)
		{
			return this.Add(new DialogButton(button));
		}

		// Token: 0x060001FC RID: 508 RVA: 0x000087A4 File Offset: 0x000077A4
		public void Remove(Button button)
		{
			int num = this.IndexOf(button);
			if (num >= 0)
			{
				//this.owner.RemoveButton(button);
				base.RemoveAt(num);
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x000087D0 File Offset: 0x000077D0
		public void Remove(DialogButton button)
		{
			//this.owner.RemoveButton(button.Button);
			base.InnerList.Remove(button);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x000087F0 File Offset: 0x000077F0
		public int IndexOf(Button button)
		{
			int num = 0;
			foreach (object obj in base.InnerList)
			{
				DialogButton dialogButton = (DialogButton)obj;
				if (dialogButton.Button == button)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000885C File Offset: 0x0000785C
		public int IndexOf(DialogButton button)
		{
			return base.InnerList.IndexOf(button);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000886C File Offset: 0x0000786C
		protected override void OnInsert(int index, object value)
		{
			DialogButton dialogButton = value as DialogButton;
			if (dialogButton != null)
			{
				dialogButton.owner = this;
				//this.owner.AddButton(dialogButton.Button);
			}
			base.OnInsert(index, value);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000088A4 File Offset: 0x000078A4
		protected override void OnRemove(int index, object value)
		{
			DialogButton dialogButton = value as DialogButton;
			if (dialogButton != null)
			{
				dialogButton.owner = null;
				//this.owner.RemoveButton(dialogButton.Button);
			}
			base.OnRemove(index, value);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000088DB File Offset: 0x000078DB
		internal void ButtonChanged(Button oldButton, Button newButton)
		{
			//this.owner.RemoveButton(oldButton);
			//this.owner.AddButton(newButton);
		}

		// Token: 0x040000B3 RID: 179
		//private DialogButtonManager owner;
	}
}
