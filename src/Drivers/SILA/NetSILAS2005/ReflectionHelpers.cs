using System;
using System.Collections;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x020000A6 RID: 166
	internal class ReflectionHelpers
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0000D49B File Offset: 0x0000C49B
		private ReflectionHelpers()
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000D4A4 File Offset: 0x0000C4A4
		public static Type FindClassInEntryAssembly(Type derivedFrom, Type defaultType, string errorSuffix)
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			if (entryAssembly == null)
			{
				throw new Exception("Unable to find entry assembly!");
			}
			Type type = null;
			foreach (Type type2 in entryAssembly.GetTypes())
			{
				if (derivedFrom.IsAssignableFrom(type2))
				{
					if (type != null)
					{
						if (errorSuffix != null)
						{
							throw new Exception(string.Format("There are too many {0}-derived classes; ", derivedFrom.Name) + errorSuffix);
						}
						return null;
					}
					else
					{
						type = type2;
					}
				}
			}
			if (type == null)
			{
				type = defaultType;
			}
			return type;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000D524 File Offset: 0x0000C524
		public static ArrayList FindClassesInEntryAssembly(Type derivedFrom)
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			if (entryAssembly == null)
			{
				throw new Exception("Unable to find entry assembly!");
			}
			ArrayList arrayList = new ArrayList();
			foreach (Type type in entryAssembly.GetTypes())
			{
				if (derivedFrom.IsAssignableFrom(type))
				{
					arrayList.Add(type);
				}
			}
			return arrayList;
		}

		// Token: 0x040001F6 RID: 502
		private const string ERR_PREFIX_TOO_MANY = "There are too many {0}-derived classes; ";
	}
}
