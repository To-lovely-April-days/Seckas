using System;
using System.Collections;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x020000B7 RID: 183
	public class TranslationBinder
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x0000E0C4 File Offset: 0x0000D0C4
		public void Unbind()
		{
			foreach (object obj in this.Bindings)
			{
				TranslationBinder.BoundItem boundItem = (TranslationBinder.BoundItem)obj;
				boundItem.Unbind();
			}
			this.Bindings.Clear();
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0000E128 File Offset: 0x0000D128
		public static void PermanentBind(object target, SILASPortal portal)
		{
			new TranslationBinder().Bind(target, portal);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000E138 File Offset: 0x0000D138
		public void Bind(object target, SILASPortal portal)
		{
			Type targetType;
			if (target is Type)
			{
				targetType = (Type)target;
				target = null;
			}
			else
			{
				targetType = target.GetType();
			}
			this.AddInputs(target, portal, targetType);
			this.AddOutputs(target, portal, targetType);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000E174 File Offset: 0x0000D174
		private void AddInputs(object target, SILASPortal portal, Type targetType)
		{
			foreach (object obj in SILASInputAttribute.GetInputs(targetType))
			{
				SILASInputAttribute.AttInfo attInfo = (SILASInputAttribute.AttInfo)obj;
				this.ApplyMethodAttribute(attInfo.Att, attInfo.Method, target, portal);
			}
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000E1DC File Offset: 0x0000D1DC
		private void AddOutputs(object target, SILASPortal portal, Type targetType)
		{
			FieldInfo[] array = TranslationBinder.DeepGetFields(targetType, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in array)
			{
				if (fieldInfo.IsDefined(typeof(SILASOutputAttribute), true))
				{
					SILASOutputAttribute silasoutputAttribute = (SILASOutputAttribute)Attribute.GetCustomAttribute(fieldInfo, typeof(SILASOutputAttribute), true);
					Translation value = silasoutputAttribute.MakeTranslation(portal);
					fieldInfo.SetValue(target, value);
					this.Bindings.Add(new TranslationBinder.OutputBinding(fieldInfo, target));
				}
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000E25C File Offset: 0x0000D25C
		private static FieldInfo[] DeepGetFields(Type on, BindingFlags flags)
		{
			flags |= BindingFlags.DeclaredOnly;
			ArrayList arrayList = new ArrayList();
			while (on != TranslationBinder.Object_Type)
			{
				arrayList.AddRange(on.GetFields(flags));
				on = on.BaseType;
			}
			FieldInfo[] array = new FieldInfo[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0000E2A8 File Offset: 0x0000D2A8
		private void ApplyMethodAttribute(SILASInputAttribute att, MethodInfo toMethod, object toObject, SILASPortal portal)
		{
			try
			{
				Translation translation = att.MakeTranslation(portal);
				if (translation == null)
				{
					throw new Exception("Translation not found: " + att.TranslationName);
				}
				toMethod.GetParameters();
				translation.AddTypedHandler(toMethod, toObject);
				this.Bindings.Add(new TranslationBinder.HookedTypedHandler(translation, toMethod, toObject, att.InitiallyRequested));
				if (att.InitiallyRequested)
				{
					translation.Request();
				}
			}
			catch (Exception ex)
			{
				throw new Exception(string.Format("Unable to hook translation to method {0}.{1}: {2}", toMethod.DeclaringType.FullName, toMethod.Name, ex.Message));
			}
		}

		// Token: 0x0400020D RID: 525
		private const BindingFlags AllDeclared = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x0400020E RID: 526
		private ArrayList Bindings = new ArrayList();

		// Token: 0x0400020F RID: 527
		private static readonly Type Object_Type = typeof(object);

		// Token: 0x020000B8 RID: 184
		private abstract class BoundItem
		{
			// Token: 0x0600051F RID: 1311
			public abstract void Unbind();
		}

		// Token: 0x020000B9 RID: 185
		private class OutputBinding : TranslationBinder.BoundItem
		{
			// Token: 0x06000521 RID: 1313 RVA: 0x0000E361 File Offset: 0x0000D361
			public OutputBinding(FieldInfo field, object target)
			{
				this.Field = field;
				this.Target = target;
			}

			// Token: 0x06000522 RID: 1314 RVA: 0x0000E377 File Offset: 0x0000D377
			public override void Unbind()
			{
				this.Field.SetValue(this.Target, null);
			}

			// Token: 0x04000210 RID: 528
			private object Target;

			// Token: 0x04000211 RID: 529
			private FieldInfo Field;
		}

		// Token: 0x020000BA RID: 186
		private class HookedTypedHandler : TranslationBinder.BoundItem
		{
			// Token: 0x06000523 RID: 1315 RVA: 0x0000E38B File Offset: 0x0000D38B
			public HookedTypedHandler(Translation translation, MethodInfo method, object target, bool requested)
			{
				this.Method = method;
				this.Target = target;
				this.Requested = requested;
				this.Translation = translation;
			}

			// Token: 0x06000524 RID: 1316 RVA: 0x0000E3B0 File Offset: 0x0000D3B0
			public override void Unbind()
			{
				if (this.Requested)
				{
					this.Translation.CancelRequest();
				}
				this.Translation.RemoveTypedHandler(this.Method, this.Target);
			}

			// Token: 0x04000212 RID: 530
			private bool Requested;

			// Token: 0x04000213 RID: 531
			private Translation Translation;

			// Token: 0x04000214 RID: 532
			private MethodInfo Method;

			// Token: 0x04000215 RID: 533
			private object Target;
		}
	}
}
