using System;

namespace Sagian.SILAS2005
{
	// Token: 0x020000AE RID: 174
	public abstract class BaseMessageList : StructuredMessage
	{
		// Token: 0x060004E7 RID: 1255 RVA: 0x0000DB5E File Offset: 0x0000CB5E
		internal BaseMessageList()
		{
		}

		// Token: 0x1700013A RID: 314
		public StructuredMessage this[int index]
		{
			get
			{
				return (StructuredMessage)((IStructuredMessage)this).Messages[index.ToString()];
			}
			set
			{
				((IStructuredMessage)this).Messages[index.ToString()] = value;
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000DB94 File Offset: 0x0000CB94
		public bool Contains(int index)
		{
			return ((IStructuredMessage)this).Messages.Contains(index.ToString());
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000DBA8 File Offset: 0x0000CBA8
		public int Count
		{
			get
			{
				return ((IStructuredMessage)this).Messages.Count;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000DBB5 File Offset: 0x0000CBB5
		public void Add(StructuredMessage msg)
		{
			this[this.Count + this.BaseOffset] = msg;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004ED RID: 1261
		protected abstract int BaseOffset { get; }
	}
}
