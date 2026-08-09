using System;
using System.Collections;
using System.Diagnostics;
using System.IO;

namespace Sagian.SILAS2005
{
	// Token: 0x020000A9 RID: 169
	public class IncidentReporter : RollingLog
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x0000D801 File Offset: 0x0000C801
		public IncidentReporter(string moduleName)
		{
			this._ModuleName = moduleName;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0000D818 File Offset: 0x0000C818
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0000D820 File Offset: 0x0000C820
		public int MaxIncidentReports
		{
			get
			{
				return this._MaxIncidentReports;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(string.Format("Invalid # of incident reports: {0}", value), "MaxIncidentReports");
				}
				this._MaxIncidentReports = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000D848 File Offset: 0x0000C848
		public string IncidentPath
		{
			get
			{
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
				string text = Path.Combine(folderPath, string.Format("Beckman Coulter{0}SILAS{0}{1}", Path.DirectorySeparatorChar, this._ModuleName));
				Directory.CreateDirectory(text);
				return text;
			}
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0000D888 File Offset: 0x0000C888
		private string MakeFilename()
		{
			DateTime now = DateTime.Now;
			string format = string.Concat(new object[]
			{
				this.IncidentPath,
				Path.DirectorySeparatorChar,
				"Incident{0} on ",
				DateTime.Now.ToString("MMM dd yyyy"),
				" at ",
				now.ToString("HH.mm.ss")
			});
			for (int i = 1; i < 10000; i++)
			{
				string text = string.Format(format, (i > 1) ? (" " + i.ToString()) : "") + ".log";
				if (!File.Exists(text))
				{
					return text;
				}
			}
			throw new IOException("Unable to find a place to put the incident report.");
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x0000D950 File Offset: 0x0000C950
		public void WriteIncident(string info)
		{
			lock (typeof(IncidentReporter))
			{
				try
				{
					using (StreamWriter streamWriter = new StreamWriter(this.MakeFilename(), false))
					{
						base.WriteLine(info);
						streamWriter.Write(base.CurrentContents);
					}
					if (this.MaxIncidentReports > 0)
					{
						this.CleanDirectory(this.IncidentPath, this.MaxIncidentReports);
					}
				}
				catch (Exception x)
				{
					Trace.WriteLine(string.Format("Unable to write incident report: \r\n{0}", Exceptions.FullStrackTrace(x)));
				}
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0000DA00 File Offset: 0x0000CA00
		public void WriteExceptionIncident(Exception x)
		{
			this.WriteIncident("The following exception occured:\r\n " + Exceptions.FullStrackTrace(x));
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0000DA18 File Offset: 0x0000CA18
		private void CleanDirectory(string path, int maxFiles)
		{
			ArrayList arrayList = new ArrayList();
			foreach (string path2 in Directory.GetFiles(path))
			{
				arrayList.Add(new IncidentReporter.LogFileInfo(path2));
			}
			arrayList.Sort();
			while (arrayList.Count > maxFiles)
			{
				IncidentReporter.LogFileInfo logFileInfo = (IncidentReporter.LogFileInfo)arrayList[0];
				arrayList.RemoveAt(0);
				File.Delete(logFileInfo.Path);
			}
		}

		// Token: 0x040001FC RID: 508
		private string _ModuleName;

		// Token: 0x040001FD RID: 509
		private int _MaxIncidentReports = 100;

		// Token: 0x020000AA RID: 170
		private class LogFileInfo : IComparable
		{
			// Token: 0x060004DA RID: 1242 RVA: 0x0000DA86 File Offset: 0x0000CA86
			public LogFileInfo(string path)
			{
				this.Path = path;
				this.Created = File.GetCreationTime(this.Path);
			}

			// Token: 0x060004DB RID: 1243 RVA: 0x0000DAA6 File Offset: 0x0000CAA6
			public int CompareTo(object obj)
			{
				return this.Created.CompareTo(((IncidentReporter.LogFileInfo)obj).Created);
			}

			// Token: 0x040001FE RID: 510
			public string Path;

			// Token: 0x040001FF RID: 511
			public DateTime Created;
		}
	}
}
