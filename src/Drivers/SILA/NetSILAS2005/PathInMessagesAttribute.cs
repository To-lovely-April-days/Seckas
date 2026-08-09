using System;

namespace Sagian.SILAS2005
{
	// Token: 0x020000B2 RID: 178
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class PathInMessagesAttribute : Attribute
	{
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000DC65 File Offset: 0x0000CC65
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0000DC6D File Offset: 0x0000CC6D
		public string[] Path
		{
			get
			{
				return this._Path;
			}
			set
			{
				this._Path = value;
			}
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000DC76 File Offset: 0x0000CC76
		public PathInMessagesAttribute(params string[] path)
		{
			this._Path = path;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000DC88 File Offset: 0x0000CC88
		internal static string[] Get(Type type)
		{
			for (Type type2 = type; type2 != typeof(object); type2 = type2.BaseType)
			{
				if (type2.IsDefined(typeof(PathInMessagesAttribute), false))
				{
					PathInMessagesAttribute pathInMessagesAttribute = (PathInMessagesAttribute)Attribute.GetCustomAttribute(type2, typeof(PathInMessagesAttribute), false);
					return pathInMessagesAttribute.Path;
				}
			}
			return new string[0];
		}

		// Token: 0x04000201 RID: 513
		private string[] _Path;
	}
}
