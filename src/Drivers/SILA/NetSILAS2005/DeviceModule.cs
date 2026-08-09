using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x0200002C RID: 44
	public class DeviceModule : LoadableModule
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x000079CA File Offset: 0x000069CA
		protected DeviceModule()
		{
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000079D2 File Offset: 0x000069D2
		public static ArrayList GetActiveParts()
		{
			return (ArrayList)DeviceModule.Parts.Clone();
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000079E4 File Offset: 0x000069E4
		public static object FindByType(Type t)
		{
			foreach (object obj in DeviceModule.GetActiveParts())
			{
				if (t.IsInstanceOfType(obj))
				{
					return obj;
				}
			}
			return null;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00007A40 File Offset: 0x00006A40
		public static CommandHandler FindCommandHandler()
		{
			return (CommandHandler)DeviceModule.FindByType(typeof(CommandHandler));
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00007A58 File Offset: 0x00006A58
		protected override bool AdmitExistence
		{
			get
			{
				bool admitExistence;
				lock (this)
				{
					admitExistence = this._AdmitExistence;
				}
				return admitExistence;
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00007A90 File Offset: 0x00006A90
		protected virtual void AdmitExistenceNow()
		{
			lock (this)
			{
				this._AdmitExistence = true;
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00007AC8 File Offset: 0x00006AC8
		private static Type ExtractDeviceModuleType(ArrayList parts)
		{
			for (int i = 0; i < parts.Count; i++)
			{
				Type type = (Type)parts[i];
				if (typeof(DeviceModule).IsAssignableFrom(type))
				{
					parts.RemoveAt(i);
					return type;
				}
			}
			return typeof(DeviceModule);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00007B18 File Offset: 0x00006B18
		private static void NeedPart(ArrayList existingPartTypes, Type neededPartType)
		{
			DeviceModule.NeedPart(existingPartTypes, neededPartType, neededPartType);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007B24 File Offset: 0x00006B24
		private static void NeedPart(ArrayList existingPartTypes, Type neededPartType, Type defaultPartType)
		{
			foreach (object obj in existingPartTypes)
			{
				Type c = (Type)obj;
				if (neededPartType.IsAssignableFrom(c))
				{
					return;
				}
			}
			Type value = ReflectionHelpers.FindClassInEntryAssembly(neededPartType, defaultPartType, "call DeviceModule.Start with a specific one to use.");
			existingPartTypes.Add(value);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00007B94 File Offset: 0x00006B94
		public static int Start(params Type[] parts)
		{
			//Application.EnableVisualStyles();
			ArrayList arrayList = new ArrayList(parts);
			DeviceModule.NeedPart(arrayList, typeof(CommandHandler));
			DeviceModule.NeedPart(arrayList, typeof(DeviceModuleUI));
			Type loadableModuleType = DeviceModule.ExtractDeviceModuleType(arrayList);
			DeviceModule deviceModule;
			try
			{
				deviceModule = (DeviceModule)LoadableModule.StartOnNewThread(loadableModuleType);
				DeviceModule.Parts.Add(deviceModule);
			}
			catch (UnableToRegisterException)
			{
				return -2;
			}
			try
			{
				for (int i = 1; i < arrayList.Count; i++)
				{
					Type type = (Type)arrayList[i];
					if (!typeof(DeviceModulePart).IsAssignableFrom(type))
					{
						throw new Exception(string.Format("The class {0} is not derived from DeviceModulePart.", type.FullName));
					}
					new DeviceModule.DeviceModuleThreadStarter(type, deviceModule.Portal).StartThread();
				}
				new DeviceModule.DeviceModuleThreadStarter((Type)arrayList[0], deviceModule.Portal).Run(false);
				deviceModule.AdmitExistenceNow();
			}
			catch (Exception ex)
			{
				//MessageBox.Show(string.Format("Unable to start {0}: {1}", deviceModule.Portal.ModuleName, ex.Message));
				//Application.Exit();
				return -3;
			}
			//Application.Run();
			return 0;
		}

		// Token: 0x04000093 RID: 147
		private static ArrayList Parts = ArrayList.Synchronized(new ArrayList());

		// Token: 0x04000094 RID: 148
		private bool _AdmitExistence;

		// Token: 0x0200002E RID: 46
		private class DeviceModuleThreadStarter : ThreadStarter
		{
			// Token: 0x060001B8 RID: 440 RVA: 0x00007DB0 File Offset: 0x00006DB0
			public DeviceModuleThreadStarter(Type partType, SILASPortal portal) 
			{
				this.PartType = partType;
				this.Portal = portal;
				//this.Startup = new MethodInvoker(this.DMStartup);
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x00007DDC File Offset: 0x00006DDC
			private void DMStartup()
			{
				DeviceModulePart deviceModulePart = (DeviceModulePart)Activator.CreateInstance(this.PartType);
				DeviceModule.Parts.Add(deviceModulePart);
				deviceModulePart.Initialize(this.Portal);
			}

			// Token: 0x04000098 RID: 152
			private Type PartType;

			// Token: 0x04000099 RID: 153
			private SILASPortal Portal;
		}
	}
}
