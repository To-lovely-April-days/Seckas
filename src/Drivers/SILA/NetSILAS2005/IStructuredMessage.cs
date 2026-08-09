using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x02000015 RID: 21
	public interface IStructuredMessage
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E2 RID: 226
		IDictionary Values { get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E3 RID: 227
		IDictionary Messages { get; }

		// Token: 0x060000E4 RID: 228
		bool CanRemoveValue(string key);

		// Token: 0x060000E5 RID: 229
		bool CanRemoveMessage(string key);

		// Token: 0x060000E6 RID: 230
		SILASMessage ToSILASMessage();

		// Token: 0x060000E7 RID: 231
		void ToSILASMessage(SILASMessage loadInto);
	}
}
