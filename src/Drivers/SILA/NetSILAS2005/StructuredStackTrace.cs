using System;
using System.Collections.Specialized;

namespace Sagian.SILAS2005
{
	// Token: 0x02000080 RID: 128
	public class StructuredStackTrace : StructuredMessage
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000B8AA File Offset: 0x0000A8AA
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000B8B2 File Offset: 0x0000A8B2
		public string FullText
		{
			get
			{
				return this._FullText;
			}
			set
			{
				this._FullText = value;
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000B8BB File Offset: 0x0000A8BB
		public StructuredStackTrace()
		{
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000B8D0 File Offset: 0x0000A8D0
		public StructuredStackTrace(Exception buildFrom)
		{
			if (buildFrom == null)
			{
				return;
			}
			this.FullText = Exceptions.FullStrackTrace(buildFrom);
			StringCollection stringCollection = new StringCollection();
			foreach (string text in this.FullText.Split(new char[]
			{
				'\r',
				'\n'
			}))
			{
				string text2 = text.Trim();
				if (text2 != "")
				{
					stringCollection.Add(text2);
				}
			}
			string format = new string('0', (int)Math.Log((double)stringCollection.Count, 10.0) + 1);
			int num = 1;
			foreach (string value in stringCollection)
			{
				((IStructuredMessage)this).Values.Add(num.ToString(format), value);
				num++;
			}
		}

		// Token: 0x0400019C RID: 412
		[StructuredMessage.KeyNameAttribute("FullText")]
		private string _FullText = "";
	}
}
