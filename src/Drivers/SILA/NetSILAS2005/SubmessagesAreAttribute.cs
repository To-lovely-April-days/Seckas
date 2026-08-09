using System;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x020000B1 RID: 177
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Field, AllowMultiple = false)]
	public class SubmessagesAreAttribute : Attribute
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0000DBE1 File Offset: 0x0000CBE1
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0000DBE9 File Offset: 0x0000CBE9
		public Type Type
		{
			get
			{
				return this._Type;
			}
			set
			{
				this._Type = value;
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0000DBF2 File Offset: 0x0000CBF2
		public SubmessagesAreAttribute(Type type)
		{
			this._Type = type;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000DC01 File Offset: 0x0000CC01
		internal static Type Get(FieldInfo onField)
		{
			if (onField.IsDefined(typeof(SubmessagesAreAttribute), true))
			{
				return ((SubmessagesAreAttribute)Attribute.GetCustomAttribute(onField, typeof(SubmessagesAreAttribute), true)).Type;
			}
			return null;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000DC33 File Offset: 0x0000CC33
		internal static Type Get(Type type)
		{
			if (type.IsDefined(typeof(SubmessagesAreAttribute), true))
			{
				return ((SubmessagesAreAttribute)Attribute.GetCustomAttribute(type, typeof(SubmessagesAreAttribute), true)).Type;
			}
			return null;
		}

		// Token: 0x04000200 RID: 512
		private Type _Type;
	}
}
