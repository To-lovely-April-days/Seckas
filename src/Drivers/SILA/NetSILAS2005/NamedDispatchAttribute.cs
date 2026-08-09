using System;

namespace Sagian.SILAS2005
{
	// Token: 0x02000006 RID: 6
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class NamedDispatchAttribute : Attribute, IComparable
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003AFC File Offset: 0x00002AFC
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003B04 File Offset: 0x00002B04
		public string Key
		{
			get
			{
				return this._Key;
			}
			set
			{
				this._Key = value;
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003B0D File Offset: 0x00002B0D
		internal NamedDispatchAttribute(string key)
		{
			this._Key = key;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003B1C File Offset: 0x00002B1C
		public int CompareTo(object obj)
		{
			return string.Compare(this.Key, ((NamedDispatchAttribute)obj).Key, true);
		}

		// Token: 0x0400001F RID: 31
		private string _Key;
	}
}
