using System;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x0200003E RID: 62
	internal class MessageHandlerInvocation
	{
		// Token: 0x06000223 RID: 547 RVA: 0x00008CF1 File Offset: 0x00007CF1
		private MessageHandlerInvocation()
		{
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00008CFC File Offset: 0x00007CFC
		public static object[] MakeInvokeParams(MethodInfo info, SILASMessage msg, object objParam, string stringParam)
		{
			ParameterInfo[] parameters = info.GetParameters();
			object[] array = new object[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo.ParameterType == typeof(object))
				{
					array[i] = objParam;
				}
				else if (parameterInfo.ParameterType == typeof(string))
				{
					array[i] = stringParam;
				}
				else if (parameterInfo.ParameterType == typeof(SILASMessage))
				{
					array[i] = msg;
				}
				else if (parameterInfo.ParameterType == typeof(MessageEventArgs))
				{
					array[i] = new MessageEventArgs(msg);
				}
				else
				{
					if (!typeof(StructuredMessage).IsAssignableFrom(parameterInfo.ParameterType))
					{
						throw new Exception(string.Format("Parameter {0} of method {1}.{2} is of type {3};  message handlers can only take objects, SILASMessages, StructuredMessages and strings.", new object[]
						{
							parameterInfo.Name,
							info.DeclaringType.FullName,
							info.Name,
							parameterInfo.ParameterType.FullName
						}));
					}
					string[] array2 = PathInMessagesAttribute.Get(parameterInfo.ParameterType);
					SILASMessage msg2 = (array2.Length == 0) ? msg : msg.AddMessage(array2);
					array[i] = StructuredMessage.LoadFrom(msg2, parameterInfo.ParameterType);
				}
			}
			return array;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00008E38 File Offset: 0x00007E38
		public static void MarshalParamsBack(MethodInfo info, object[] parms, SILASMessage marshalTo)
		{
			ParameterInfo[] parameters = info.GetParameters();
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (typeof(StructuredMessage).IsAssignableFrom(parameterInfo.ParameterType))
				{
					string[] array = PathInMessagesAttribute.Get(parameterInfo.ParameterType);
					SILASMessage silasmessage = (array.Length == 0) ? marshalTo : marshalTo.AddMessage(array);
					silasmessage.Clear();
					StructuredMessage structuredMessage = (StructuredMessage)parms[i];
					((IStructuredMessage)structuredMessage).ToSILASMessage(silasmessage);
				}
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00008EAC File Offset: 0x00007EAC
		public static void CheckMethodTypes(MethodInfo m)
		{
			foreach (ParameterInfo parameterInfo in m.GetParameters())
			{
				if (parameterInfo.ParameterType != typeof(object) && parameterInfo.ParameterType != typeof(string) && parameterInfo.ParameterType != typeof(SILASMessage) && parameterInfo.ParameterType != typeof(MessageEventArgs) && !typeof(StructuredMessage).IsAssignableFrom(parameterInfo.ParameterType))
				{
					throw new Exception(string.Format("Parameter {0} of method {1}.{2} is of type {3};  message handlers can only take objects, SILASMessages, StructuredMessages and strings.", new object[]
					{
						parameterInfo.Name,
						m.DeclaringType.FullName,
						m.Name,
						parameterInfo.ParameterType.FullName
					}));
				}
			}
		}
	}
}
