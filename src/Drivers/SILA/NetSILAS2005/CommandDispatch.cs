using System;
using System.Reflection;

namespace Sagian.SILAS2005
{
	// Token: 0x0200000C RID: 12
	public class CommandDispatch
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00003B84 File Offset: 0x00002B84
		public CommandDispatch()
		{
			this.Dispatcher.Validator = new ValidateMethodHandler(CommandDispatch.CheckMethodTypes);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003BB8 File Offset: 0x00002BB8
		public CommandReply Dispatch(Command cmd)
		{
			bool flag;
			MethodInfo methodInfo;
			object[] array;
			CommandReply result = (CommandReply)this.Dispatcher.Dispatch(cmd, cmd.CommandName, out flag, out methodInfo, out array);
			if (!flag)
			{
				throw new CommandDispatchException(string.Format("Command \"{0}\" was not found.", cmd.CommandName));
			}
			return result;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003C02 File Offset: 0x00002C02
		public bool HandlerExists(string commandName)
		{
			return this.Dispatcher.HandlerExists(commandName);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003C10 File Offset: 0x00002C10
		public void AddHandlers(object on)
		{
			this.Dispatcher.AddHandlers(on);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003C20 File Offset: 0x00002C20
		private static void CheckMethodTypes(MethodInfo m, NamedDispatchAttribute att)
		{
			MessageHandlerInvocation.CheckMethodTypes(m);
			if (m.ReturnType != typeof(void) && !typeof(CommandReply).IsAssignableFrom(m.ReturnType))
			{
				throw new CommandDispatchException(string.Format("The return value from the message handler {0}.{1} must be void or derived from CommandReply.", m.DeclaringType.FullName, m.Name));
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003C80 File Offset: 0x00002C80
		public static CommandAttribute[] GetCommands(Type fromType)
		{
			NamedDispatchAttribute[] handlers = NamedDispatch.GetHandlers(fromType, typeof(CommandAttribute), null);
			CommandAttribute[] array = new CommandAttribute[handlers.Length];
			handlers.CopyTo(array, 0);
			return array;
		}

		// Token: 0x04000024 RID: 36
		private NamedDispatch Dispatcher = new NamedDispatch(typeof(CommandAttribute));
	}
}
