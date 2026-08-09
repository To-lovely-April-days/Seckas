using System;
using System.Collections;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x02000088 RID: 136
	internal class NamedDispatch
	{
		// Token: 0x0600040D RID: 1037 RVA: 0x0000BC45 File Offset: 0x0000AC45
		public NamedDispatch(Type handlerType)
		{
			this.HandlerType = handlerType;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000BC60 File Offset: 0x0000AC60
		public object Dispatch(SILASMessage msg, string key)
		{
			bool flag;
			MethodInfo methodInfo;
			object[] array;
			return this.Dispatch(msg, key, true, out flag, out methodInfo, out array);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000BC7C File Offset: 0x0000AC7C
		public object Dispatch(SILASMessage msg, string key, out bool found, out MethodInfo method, out object[] invokeParams)
		{
			return this.Dispatch(msg, key, false, out found, out method, out invokeParams);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000BC8C File Offset: 0x0000AC8C
		private object Dispatch(SILASMessage msg, string key, bool throwOnNoHandler, out bool foundHandler, out MethodInfo method, out object[] invokeParams)
		{
			NamedDispatch.Handler handler = (NamedDispatch.Handler)this.KeyToHandler[key];
			if (handler != null)
			{
				try
				{
					foundHandler = true;
					invokeParams = MessageHandlerInvocation.MakeInvokeParams(handler.Method, msg, handler.Target, key);
					method = handler.Method;
					return method.Invoke(handler.Target, invokeParams);
				}
				catch (TargetInvocationException ex)
				{
					throw new MessageHandlerException(ex.InnerException.Message, ex);
				}
			}
			if (throwOnNoHandler)
			{
				throw new Exception(string.Format("Key \"{0}\" was not found.", key));
			}
			foundHandler = false;
			invokeParams = null;
			method = null;
			return null;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000BD2C File Offset: 0x0000AD2C
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x0000BD34 File Offset: 0x0000AD34
		public ValidateMethodHandler Validator
		{
			get
			{
				return this._Validator;
			}
			set
			{
				this._Validator = value;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000BD3D File Offset: 0x0000AD3D
		public bool HandlerExists(string key)
		{
			return this.KeyToHandler.Contains(key);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000BD4B File Offset: 0x0000AD4B
		public void AddHandlers(object on)
		{
			if (on is Type)
			{
				this.AddHandlers(null, (Type)on, this.HandlerType, this.Validator);
				return;
			}
			this.AddHandlers(on, on.GetType(), this.HandlerType, this.Validator);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000BD88 File Offset: 0x0000AD88
		public static ArrayList GetDeclaredHandlers(Type onType, object target, Type handlerType, ValidateMethodHandler validator)
		{
			ArrayList arrayList = new ArrayList();
			foreach (MethodInfo methodInfo in onType.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (Attribute.IsDefined(methodInfo, handlerType, true))
				{
					foreach (NamedDispatchAttribute att in methodInfo.GetCustomAttributes(handlerType, true))
					{
						if (validator != null)
						{
							validator(methodInfo, att);
						}
						arrayList.Add(new NamedDispatch.Handler(att, methodInfo, target));
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000BE08 File Offset: 0x0000AE08
		public static NamedDispatchAttribute[] GetHandlers(Type fromType, Type handlerType, ValidateMethodHandler validator)
		{
			Hashtable hashtable = new Hashtable();
			ArrayList arrayList = new ArrayList();
			for (Type type = fromType; type != typeof(object); type = type.BaseType)
			{
				foreach (object obj in NamedDispatch.GetDeclaredHandlers(type, null, handlerType, null))
				{
					NamedDispatch.Handler handler = (NamedDispatch.Handler)obj;
					if (!hashtable.Contains(handler.Att.Key))
					{
						hashtable[handler.Att.Key] = null;
						arrayList.Add(handler.Att);
					}
				}
			}
			NamedDispatchAttribute[] array = new NamedDispatchAttribute[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000BED4 File Offset: 0x0000AED4
		private void AddHandlers(object on, Type type, Type handlerType, ValidateMethodHandler validator)
		{
			for (Type type2 = type; type2 != typeof(object); type2 = type2.BaseType)
			{
				foreach (object obj in NamedDispatch.GetDeclaredHandlers(type2, on, handlerType, validator))
				{
					NamedDispatch.Handler handler = (NamedDispatch.Handler)obj;
					if (!this.KeyToHandler.Contains(handler.Att.Key))
					{
						this.KeyToHandler[handler.Att.Key] = handler;
					}
				}
			}
		}

		// Token: 0x040001B2 RID: 434
		private const BindingFlags AllDeclared = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		// Token: 0x040001B3 RID: 435
		private Hashtable KeyToHandler = new Hashtable();

		// Token: 0x040001B4 RID: 436
		private Type HandlerType;

		// Token: 0x040001B5 RID: 437
		private ValidateMethodHandler _Validator;

		// Token: 0x02000089 RID: 137
		public class Handler
		{
			// Token: 0x06000418 RID: 1048 RVA: 0x0000BF74 File Offset: 0x0000AF74
			public Handler(NamedDispatchAttribute att, MethodInfo method, object target)
			{
				this.Att = att;
				this.Method = method;
				this.Target = target;
			}

			// Token: 0x040001B6 RID: 438
			public NamedDispatchAttribute Att;

			// Token: 0x040001B7 RID: 439
			public MethodInfo Method;

			// Token: 0x040001B8 RID: 440
			public object Target;
		}
	}
}
