using System;
using System.Globalization;

namespace Sagian.SILAS2005
{
	// Token: 0x020000AB RID: 171
	public abstract class BaseValueList : StructuredMessage
	{
		// Token: 0x060004DC RID: 1244 RVA: 0x0000DABE File Offset: 0x0000CABE
		internal BaseValueList()
		{
		}

		// Token: 0x17000135 RID: 309
		public string this[int index]
		{
			get
			{
				string text = (string)((IStructuredMessage)this).Values[index.ToString(CultureInfo.InvariantCulture)];
				if (text == null)
				{
					return "";
				}
				return text;
			}
			set
			{
				((IStructuredMessage)this).Values[index.ToString()] = value;
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0000DB11 File Offset: 0x0000CB11
		public bool Contains(int index)
		{
			return ((IStructuredMessage)this).Values.Contains(index.ToString());
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0000DB25 File Offset: 0x0000CB25
		public int Count
		{
			get
			{
				return ((IStructuredMessage)this).Values.Count;
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0000DB32 File Offset: 0x0000CB32
		public void Add(string value)
		{
			this[this.Count + this.BaseOffset] = value;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004E2 RID: 1250
		protected abstract int BaseOffset { get; }
	}
}
