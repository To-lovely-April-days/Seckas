using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Sagian.SILAS2005.Properties
{
	// Token: 0x02000093 RID: 147
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x0000C8FD File Offset: 0x0000B8FD
		internal Resources()
		{
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000C908 File Offset: 0x0000B908
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Sagian.SILAS2005.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000C947 File Offset: 0x0000B947
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0000C94E File Offset: 0x0000B94E
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000C958 File Offset: 0x0000B958
		internal static Bitmap media_play_green
		{
			get
			{
				object @object = Resources.ResourceManager.GetObject("media_play_green", Resources.resourceCulture);
				return (Bitmap)@object;
			}
		}

		// Token: 0x040001E4 RID: 484
		private static ResourceManager resourceMan;

		// Token: 0x040001E5 RID: 485
		private static CultureInfo resourceCulture;
	}
}
