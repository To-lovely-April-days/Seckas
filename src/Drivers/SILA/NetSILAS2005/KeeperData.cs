using Interop.SILASMessages;
using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200003C RID: 60
	public class KeeperData
	{
		// Token: 0x06000212 RID: 530 RVA: 0x00008A79 File Offset: 0x00007A79
		private KeeperData()
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00008A84 File Offset: 0x00007A84
		public static ModuleDataReply RequestData(SILASPortal portal, string pathFromRoot)
		{
			string uniqueModuleName = portal.UniqueModuleName;
			Translation translation = portal.Translations.Add("Keeper", uniqueModuleName, "Get Module Data");
			Translation waitFor = portal.Translations.Add(uniqueModuleName, "Keeper", "Module Data Reply");
			ModuleDataReply moduleDataReply = (ModuleDataReply)translation.SendExpect(new GetModuleData(pathFromRoot), null, waitFor, 30000);
			if (moduleDataReply == null)
			{
				throw new KeeperException(string.Format("The keeper did not respond to a request for the data at \"{0}\"", pathFromRoot));
			}
			if (!moduleDataReply.Success)
			{
				throw new KeeperException(string.Format("The keeper failed during a request for the data at \"{0}\": {1}", pathFromRoot, moduleDataReply.ErrorReason));
			}
			return moduleDataReply;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00008B18 File Offset: 0x00007B18
		public static string GetString(SILASPortal portal, string pathFromRoot)
		{
			return KeeperData.RequestData(portal, pathFromRoot).StringData;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00008B26 File Offset: 0x00007B26
		public static StructuredMessage GetMessage(SILASPortal portal, string pathFromRoot)
		{
			return KeeperData.RequestData(portal, pathFromRoot).MessageData;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00008B34 File Offset: 0x00007B34
		public static void LoadData(SILASPortal portal, string pathFromRoot, StructuredMessage toLoad)
		{
			StructuredMessage message = KeeperData.GetMessage(portal, pathFromRoot);
			StructuredMessage.Load(toLoad, (message == null) ? new SILASMessage() : message, null);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00008B60 File Offset: 0x00007B60
		private static string PrefixModuleName(SILASPortal portal, string to)
		{
			return portal.ModuleName + "\\" + to;
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008B73 File Offset: 0x00007B73
		public static string GetModuleString(SILASPortal portal, string pathFromModuleRoot)
		{
			return KeeperData.GetString(portal, KeeperData.PrefixModuleName(portal, pathFromModuleRoot));
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008B82 File Offset: 0x00007B82
		public static StructuredMessage GetModuleMessage(SILASPortal portal, string pathFromModuleRoot)
		{
			return KeeperData.GetMessage(portal, KeeperData.PrefixModuleName(portal, pathFromModuleRoot));
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00008B91 File Offset: 0x00007B91
		public static void LoadModuleData(SILASPortal portal, string pathFromModuleRoot, StructuredMessage toLoad)
		{
			KeeperData.LoadData(portal, KeeperData.PrefixModuleName(portal, pathFromModuleRoot), toLoad);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00008BA4 File Offset: 0x00007BA4
		private static void SetData(SILASPortal portal, string pathFromRoot, StructuredMessage messageData, string stringData)
		{
			string uniqueModuleName = portal.UniqueModuleName;
			Translation translation = portal.Translations.Add("Keeper", uniqueModuleName, "Set Module Data");
			Translation waitFor = portal.Translations.Add(uniqueModuleName, "Keeper", "Set Module Data Reply");
			SetModuleData d = (messageData == null) ? new SetModuleData(pathFromRoot, stringData) : new SetModuleData(pathFromRoot, messageData);
			SetModuleDataReply setModuleDataReply = (SetModuleDataReply)translation.SendExpect(d, waitFor, 30000);
			if (setModuleDataReply == null)
			{
				throw new KeeperException(string.Format("The keeper did not respond to a request to set the data at \"{0}\"", pathFromRoot));
			}
			if (!setModuleDataReply.Success)
			{
				throw new KeeperException(string.Format("The keeper failed during a request to change the data at \"{0}\": {1}", pathFromRoot, setModuleDataReply.ErrorReason));
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008C49 File Offset: 0x00007C49
		public static void SetMessage(SILASPortal portal, string pathFromRoot, StructuredMessage messageData)
		{
			KeeperData.SetData(portal, pathFromRoot, messageData, "");
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00008C58 File Offset: 0x00007C58
		public static void SetString(SILASPortal portal, string pathFromRoot, string stringData)
		{
			KeeperData.SetData(portal, pathFromRoot, null, stringData);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00008C63 File Offset: 0x00007C63
		public static void SetModuleMessage(SILASPortal portal, string pathFromModuleRoot, StructuredMessage messageData)
		{
			KeeperData.SetData(portal, KeeperData.PrefixModuleName(portal, pathFromModuleRoot), messageData, "");
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00008C78 File Offset: 0x00007C78
		public static void SetModuleString(SILASPortal portal, string pathFromModuleRoot, string stringData)
		{
			KeeperData.SetData(portal, KeeperData.PrefixModuleName(portal, pathFromModuleRoot), null, stringData);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00008C8C File Offset: 0x00007C8C
		public static void MergeData(SILASPortal portal, StructuredMessage newData, string pathFromRoot)
		{
			if (pathFromRoot == "")
			{
				throw new KeeperException("You must provide a path to merge data into;  it cannot be merged into the root.");
			}
			SILASMessage silasmessage = KeeperData.GetMessage(portal, pathFromRoot);
			//newData.MergeInto(silasmessage, false);
            ((SILASMessage)newData).MergeInto(silasmessage, false);
            KeeperData.SetMessage(portal, pathFromRoot, StructuredMessage.LoadFrom(silasmessage));
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00008CD8 File Offset: 0x00007CD8
		public static void MergeModuleData(SILASPortal portal, string pathFromModuleRoot, StructuredMessage newData)
		{
			KeeperData.MergeData(portal, newData, KeeperData.PrefixModuleName(portal, pathFromModuleRoot));
		}
	}
}
