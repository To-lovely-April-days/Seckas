using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000084 RID: 132
	public class StatusProperties : StructuredMessage
	{
		// Token: 0x06000405 RID: 1029 RVA: 0x0000BC0C File Offset: 0x0000AC0C
		public void AddProperty(string Key, string Value)
		{
			this.Values.Add(Key, Value);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000BC1B File Offset: 0x0000AC1B
		public void ClearProperties()
		{
			this.Values.Clear();
			this.Messages.Clear();
		}
	}
}
