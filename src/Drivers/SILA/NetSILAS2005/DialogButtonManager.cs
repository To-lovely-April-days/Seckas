using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Controls;

namespace Sagian.SILAS2005
{
	// Token: 0x02000034 RID: 52
	public class DialogButtonManager : Component, ISupportInitialize
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00008258 File Offset: 0x00007258
		public DialogButtonManager(IContainer container)
		{
			if (container != null)
			{
				container.Add(this);
			}
			this._Buttons = new DialogButtonCollection(this);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x000082A7 File Offset: 0x000072A7
		public DialogButtonManager() : this(null)
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000082B0 File Offset: 0x000072B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public DialogButtonCollection Buttons
		{
			get
			{
				return this._Buttons;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000082B8 File Offset: 0x000072B8
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x000082C0 File Offset: 0x000072C0
		public Point Margins
		{
			get
			{
				return this._Margins;
			}
			set
			{
				if (value != this._Margins)
				{
					this._Margins = value;
					this.PerformLayout();
				}
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000082DD File Offset: 0x000072DD
		protected bool ShouldSerializeMargins()
		{
			return this._Margins != new Point(8, 8);
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000082F1 File Offset: 0x000072F1
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000082F9 File Offset: 0x000072F9
		[DefaultValue(StringAlignment.Center)]
		public StringAlignment Alignment
		{
			get
			{
				return this._Alignment;
			}
			set
			{
				if (value != this._Alignment)
				{
					this._Alignment = value;
					this.PerformLayout();
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00008311 File Offset: 0x00007311
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00008319 File Offset: 0x00007319
		[DefaultValue(true)]
		public bool UseDialogResult
		{
			get
			{
				return this._UseDialogResult;
			}
			set
			{
				this._UseDialogResult = value;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00008322 File Offset: 0x00007322
		void ISupportInitialize.BeginInit()
		{
			this._Initializing = true;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000832C File Offset: 0x0000732C
		void ISupportInitialize.EndInit()
		{
			this._Initializing = false;
			foreach (object obj in this.Buttons)
			{
				DialogButton dialogButton = (DialogButton)obj;
				//this.AddButton(dialogButton.Button);
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00008394 File Offset: 0x00007394
		//internal void AddButton(Button button)
		//{
		//	if (base.DesignMode || this._Initializing || button == null || button.Parent == null)
		//	{
		//		return;
		//	}
		//	Control parent = button.Parent;
		//	ArrayList arrayList = (ArrayList)this.forms[parent];
		//	if (arrayList == null)
		//	{
		//		arrayList = new ArrayList();
		//		this.forms[parent] = arrayList;
		//		parent.Layout += this.LayoutButtons;
		//	}
		//	arrayList.Add(button);
		//}

		// Token: 0x060001F0 RID: 496 RVA: 0x00008408 File Offset: 0x00007408
		//internal void RemoveButton(Button button)
		//{
		//	if (base.DesignMode || this._Initializing || button == null || button.Parent == null)
		//	{
		//		return;
		//	}
		//	Control parent = button.Parent;
		//	ArrayList arrayList = (ArrayList)this.forms[parent];
		//	if (arrayList == null)
		//	{
		//		return;
		//	}
		//	arrayList.Remove(button);
		//	if (arrayList.Count == 0)
		//	{
		//		parent.Layout -= this.LayoutButtons;
		//		this.forms.Remove(parent);
		//	}
		//}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000847C File Offset: 0x0000747C
		public void PerformLayout()
		{
			foreach (object sender in this.forms.Keys)
			{
				//this.LayoutButtons(sender, null);
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x000084D8 File Offset: 0x000074D8
		//private void LayoutButtons(object sender, LayoutEventArgs e)
		//{
		//	ArrayList arrayList = (ArrayList)this.forms[sender];
		//	DialogButtonManager.ButtonSorter.Default.UseDialogResult = this.UseDialogResult;
		//	arrayList.Sort(DialogButtonManager.ButtonSorter.Default);
		//	Control control = sender as Control;
		//	int num = this.Margins.X;
		//	int y = control.ClientSize.Height - 23 - this.Margins.Y;
		//	int num2 = -this.Margins.X;
		//	foreach (object obj in arrayList)
		//	{
		//		Button button = (Button)obj;
		//		num2 += button.Width + this.Margins.X;
		//		button.Height = 23;
		//	}
		//	switch (this.Alignment)
		//	{
		//	case StringAlignment.Center:
		//		num = (control.ClientSize.Width - num2) / 2;
		//		break;
		//	case StringAlignment.Far:
		//		num = control.ClientSize.Width - num2 - this.Margins.X;
		//		break;
		//	}
		//	foreach (object obj2 in arrayList)
		//	{
		//		Button button2 = (Button)obj2;
		//		button2.Location = new Point(num, y);
		//		num += button2.Width + this.Margins.X;
		//	}
		//}

		// Token: 0x040000AB RID: 171
		private DialogButtonCollection _Buttons;

		// Token: 0x040000AC RID: 172
		private Point _Margins = new Point(8, 8);

		// Token: 0x040000AD RID: 173
		private StringAlignment _Alignment = StringAlignment.Center;

		// Token: 0x040000AE RID: 174
		private bool _UseDialogResult = true;

		// Token: 0x040000AF RID: 175
		private bool _Initializing;

		// Token: 0x040000B0 RID: 176
		private Hashtable forms = new Hashtable();

		// Token: 0x02000035 RID: 53
		//private class ButtonSorter : IComparer
		//{
		//	// Token: 0x060001F3 RID: 499 RVA: 0x0000868C File Offset: 0x0000768C
		//	int IComparer.Compare(object obj1, object obj2)
		//	{
		//		Button button = (Button)obj1;
		//		Button button2 = (Button)obj2;
		//		if (!this.UseDialogResult)
		//		{
		//			return button.Left - button2.Left;
		//		}
		//		int num = button.DialogResult - button2.DialogResult;
		//		if (num == 0)
		//		{
		//			return button.Left - button2.Left;
		//		}
		//		if (button2.DialogResult == DialogResult.Cancel)
		//		{
		//			return -1;
		//		}
		//		if (button.DialogResult == DialogResult.Cancel)
		//		{
		//			return 1;
		//		}
		//		return num;
		//	}

		//	// Token: 0x040000B1 RID: 177
		//	//public static DialogButtonManager.ButtonSorter Default = new DialogButtonManager.ButtonSorter();

		//	// Token: 0x040000B2 RID: 178
		//	public bool UseDialogResult = true;
		//}
	}
}
