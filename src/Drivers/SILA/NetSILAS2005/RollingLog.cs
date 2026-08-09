using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Sagian.SILAS2005
{
	// Token: 0x020000A8 RID: 168
	public class RollingLog
	{
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0000D599 File Offset: 0x0000C599
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x0000D5A1 File Offset: 0x0000C5A1
		public int MaxSizeInBytes
		{
			get
			{
				return this._MaxSizeInBytes;
			}
			set
			{
				this._MaxSizeInBytes = value;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000D5AA File Offset: 0x0000C5AA
		private static int StringSize(string s)
		{
			return s.Length * 2;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000D5B4 File Offset: 0x0000C5B4
		private static int ApproximateCharCount(int byteCount)
		{
			return byteCount / 2;
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060004CA RID: 1226 RVA: 0x0000D5BC File Offset: 0x0000C5BC
		// (remove) Token: 0x060004CB RID: 1227 RVA: 0x0000D5F4 File Offset: 0x0000C5F4
		public event LineAddedHandler LineAdded;

		// Token: 0x060004CC RID: 1228 RVA: 0x0000D62C File Offset: 0x0000C62C
		public void WriteLine(string toWrite)
		{
			toWrite = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss.fff ") + toWrite;
			this.CurrentLines.Enqueue(toWrite);
			this.CurrentSizeInBytes += RollingLog.StringSize(toWrite);
			while (this.CurrentSizeInBytes > this.MaxSizeInBytes && this.CurrentLines.Count > 0)
			{
				string s = (string)this.CurrentLines.Dequeue();
				this.CurrentSizeInBytes -= RollingLog.StringSize(s);
			}
			if (this.LineAdded != null)
			{
				this.LineAdded(toWrite);
			}
			if (this.WriteLinesAsDebugStrings)
			{
				Trace.WriteLine(toWrite);
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0000D6D6 File Offset: 0x0000C6D6
		public void WriteLine(string formatString, params object[] formatItems)
		{
			this.WriteLine(string.Format(formatString, formatItems));
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0000D6E8 File Offset: 0x0000C6E8
		public string CurrentContents
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(this.CurrentLines.Count * 2 + RollingLog.ApproximateCharCount(this.CurrentSizeInBytes));
				foreach (object obj in this.CurrentLines)
				{
					string value = (string)obj;
					stringBuilder.Append(value);
					stringBuilder.Append("\r\n");
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x0000D774 File Offset: 0x0000C774
		public void WriteToFile(string filename)
		{
			using (StreamWriter streamWriter = new StreamWriter(filename, false))
			{
				foreach (object obj in this.CurrentLines)
				{
					string value = (string)obj;
					streamWriter.WriteLine(value);
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0000D7F0 File Offset: 0x0000C7F0
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0000D7F8 File Offset: 0x0000C7F8
		public bool WriteLinesAsDebugStrings
		{
			get
			{
				return this._WriteLinesAsDebugStrings;
			}
			set
			{
				this._WriteLinesAsDebugStrings = value;
			}
		}

		// Token: 0x040001F7 RID: 503
		private int _MaxSizeInBytes = 30000;

		// Token: 0x040001F8 RID: 504
		private Queue CurrentLines = new Queue();

		// Token: 0x040001F9 RID: 505
		private int CurrentSizeInBytes;

		// Token: 0x040001FB RID: 507
		private bool _WriteLinesAsDebugStrings;
	}
}
