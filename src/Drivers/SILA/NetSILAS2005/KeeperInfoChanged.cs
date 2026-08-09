using System;

namespace Sagian.SILAS2005
{
	// Token: 0x0200007D RID: 125
	public class KeeperInfoChanged : AddressedMessage
	{
		// Token: 0x060003C9 RID: 969 RVA: 0x0000B6D9 File Offset: 0x0000A6D9
		public  static explicit operator KeeperInfoChanged(SILASMessage msg)
		{
			return (KeeperInfoChanged)StructuredMessage.LoadFrom(msg, typeof(KeeperInfoChanged));
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000B6F0 File Offset: 0x0000A6F0
		public KeeperInfoChanged()
		{
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000B703 File Offset: 0x0000A703
		public KeeperInfoChanged(string module)
		{
			this.ModuleName = module;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000B71D File Offset: 0x0000A71D
		// (set) Token: 0x060003CD RID: 973 RVA: 0x0000B725 File Offset: 0x0000A725
		public string ModuleName
		{
			get
			{
				return this._ModuleName;
			}
			set
			{
				this._ModuleName = value;
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000B72E File Offset: 0x0000A72E
		public static void SendKeeperInfoChanged(SILASPortal portal, string modulename)
		{
			KeeperInfoChanged.SendKeeperInfoChanged(portal, modulename, false);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000B738 File Offset: 0x0000A738
		public static void SendKeeperInfoChanged(SILASPortal portal, string modulename, bool waitForReply)
		{
			KeeperInfoChanged d = new KeeperInfoChanged(modulename);
			string translation;
			string translation2;
			if (modulename == portal.ModuleName)
			{
				translation = "Keeper Info Changed To Self";
				translation2 = "Keeper Info Changed Reply From Self";
			}
			else
			{
				translation = "Keeper Info Changed";
				translation2 = "Keeper Info Changed Reply";
			}
			if (waitForReply)
			{
				Translation waitFor = portal.Translations[translation2];
				portal.Translations[translation].SendExpect(d, modulename, waitFor, 20000);
				return;
			}
			portal.Translations[translation].SendTo(d, modulename);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000B7BC File Offset: 0x0000A7BC
		public static void SendKeeperInfoChanged(SILASPortal portal)
		{
			KeeperInfoChanged.SendKeeperInfoChanged(portal, portal.ModuleName);
		}

		// Token: 0x04000194 RID: 404
		public const string MessageType = "Keeper Info Changed";

		// Token: 0x04000195 RID: 405
		[StructuredMessage.KeyNameAttribute("Module Name")]
		private string _ModuleName = "";
	}
}
