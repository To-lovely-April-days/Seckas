using System;
using System.Collections;

namespace Sagian.SILAS2005
{
	// Token: 0x020000BE RID: 190
	public class TranslationCollection : IEnumerable
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x0000E88D File Offset: 0x0000D88D
		internal TranslationCollection(SILASPortal portal)
		{
			this.Portal = portal;
		}

		// Token: 0x1700014D RID: 333
		public Translation this[string translation]
		{
			get
			{
				return (Translation)this._Translations[translation];
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0000E8BF File Offset: 0x0000D8BF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._Translations.Values.GetEnumerator();
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0000E8D4 File Offset: 0x0000D8D4
		public Translation NeedTranslation(string translation)
		{
			Translation translation2 = this[translation];
			if (translation2 == null)
			{
				throw new Exception(string.Format("Translation {0} was not found.", translation));
			}
			return translation2;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0000E8FE File Offset: 0x0000D8FE
		public Translation Add(string toName, string fromName, string msgType)
		{
			toName = this.DoNameReplacement(toName);
			fromName = this.DoNameReplacement(fromName);
			msgType = this.DoNameReplacement(msgType);
			return new Translation("", toName, fromName, msgType, this.Portal);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x0000E930 File Offset: 0x0000D930
		internal void CopyTo(TranslationCollection to)
		{
			lock (this._Translations.SyncRoot)
			{
				foreach (object obj in this._Translations.Values)
				{
					Translation translation = (Translation)obj;
					to.Add(translation.Name, translation.ToName, translation.FromName, translation.MsgType);
				}
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0000E9D0 File Offset: 0x0000D9D0
		private void ErrorIfNotRegistered(string Error)
		{
			if (!this.Portal.Registered)
			{
				throw new Exception(Error);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000E9E8 File Offset: 0x0000D9E8
		internal string DoNameReplacement(string s)
		{
			if (s == "%MN")
			{
				this.ErrorIfNotRegistered("Cannot use %MN before registering.");
				return this.Portal.ModuleName;
			}
			if (s == "%MT")
			{
				this.ErrorIfNotRegistered("Cannot use %MT before registering.");
				return "*";
			}
			return s;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000EA38 File Offset: 0x0000DA38
		public Translation Add(string translationName, string toName, string fromName, string msgType)
		{
			Translation translation = this[translationName];
			toName = this.DoNameReplacement(toName);
			fromName = this.DoNameReplacement(fromName);
			msgType = this.DoNameReplacement(msgType);
			if (translation == null)
			{
				translation = new Translation(translationName, toName, fromName, msgType, this.Portal);
				this._Translations[translationName] = translation;
			}
			else if (translation.ToName != toName || translation.FromName != fromName || translation.MsgType != msgType)
			{
				throw new Exception(string.Format("Translation {0} already exists with a different definition: To={1}, From={2}, MsgType={3}", new object[]
				{
					translationName,
					toName,
					fromName,
					msgType
				}));
			}
			return translation;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000EAE1 File Offset: 0x0000DAE1
		public bool Contains(string translationName)
		{
			return this[translationName] != null;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000EAF0 File Offset: 0x0000DAF0
		public void Remove(Translation toRemove)
		{
			toRemove.Remove();
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0000EAF8 File Offset: 0x0000DAF8
		internal void Remove(string translationName)
		{
			this._Translations.Remove(translationName);
		}

		// Token: 0x04000225 RID: 549
		private SILASPortal Portal;

		// Token: 0x04000226 RID: 550
		private Hashtable _Translations = Hashtable.Synchronized(new Hashtable());
	}
}
