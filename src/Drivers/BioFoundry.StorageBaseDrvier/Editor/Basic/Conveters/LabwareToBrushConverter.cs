using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Labwares;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Data;
using System.Windows.Media; 

namespace BioFoundry.StorageBaseDrvier.Editor.Basic
{
	public class LabwareToBrushConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			string labware = values[0] as string;
			string value = "dummy value";
			if (values.Length > 1)
			{
				if (!(values[1] is bool))
				{
					value = (values[1] as string);
				}
				else if (!(bool)values[1])
				{
					value = string.Empty;
				}
			}
			if (string.IsNullOrEmpty(value))
			{
				return Brushes.LightGray;
			}
			if (string.IsNullOrWhiteSpace(labware))
			{
				labware = LabwareToBrushConverter.Undefined;
			}
			if (LabwareToBrushConverter.LabwareLookup.ContainsKey(labware))
			{
				return LabwareToBrushConverter.LabwareLookup[labware];
			}
			LabwareManager labwareManager = BootStrapCache.LabwareManager;
			LabwareDefinition labwareDefinition = labwareManager.Labware.FirstOrDefault((LabwareDefinition l) => l.Name == labware);
			if (labwareDefinition != null)
			{
				int i;
				for (i = labwareManager.Labware.IndexOf(labwareDefinition); i > LabwareToBrushConverter.Palette.Count - 1; i -= LabwareToBrushConverter.Palette.Count)
				{
				}
				LabwareToBrushConverter.LabwareLookup.Add(labware, LabwareToBrushConverter.Palette[i]);
				return LabwareToBrushConverter.Palette[i];
			}
			if (LabwareToBrushConverter.LabwareLookup.ContainsKey(LabwareToBrushConverter.Undefined))
			{
				return LabwareToBrushConverter.LabwareLookup[LabwareToBrushConverter.Undefined];
			}
			return LabwareToBrushConverter.DefaultBrush;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		static LabwareToBrushConverter()
		{
			try
			{
				string path = ConfigurationManager.AppDataFolder + "\\Storage Labware Palette.xml";
				if (!File.Exists(path))
				{
					Serializer.SerializeToXmlFile<List<Color>>(path, new List<Color>(from b in LabwareToBrushConverter.DefaultPalette
					select (b as SolidColorBrush).Color));
				}
				List<Color> list = Serializer.DeserializeFromXmlFile<List<Color>>(path);
				LabwareToBrushConverter.Palette = new List<Brush>();
				foreach (Color color in list)
				{
					LabwareToBrushConverter.Palette.Add(new SolidColorBrush(color));
				}
				string path2 = ConfigurationManager.AppDataFolder + "\\Storage Labware Color Preferences.xml";
				if (!File.Exists(path2))
				{
					Serializer.SerializeToXmlFile<List<LabwareColorPreference>>(path2, new List<LabwareColorPreference>
					{
						new LabwareColorPreference
						{
							Labware = "Example",
							Color = Colors.Green
						},
						new LabwareColorPreference
						{
							Labware = LabwareToBrushConverter.Undefined,
							Color = Colors.LightBlue
						}
					});
				}
				List<LabwareColorPreference> list2 = Serializer.DeserializeFromXmlFile<List<LabwareColorPreference>>(path2);
				LabwareToBrushConverter.LabwareLookup.Clear();
				foreach (LabwareColorPreference labwareColorPreference in list2)
				{
					LabwareToBrushConverter.LabwareLookup.Add(labwareColorPreference.Labware, new SolidColorBrush(labwareColorPreference.Color));
				}
			}
			catch (Exception exception)
			{
				Log.LogException(exception, "storage editor loading labware palette file");
				LabwareToBrushConverter.Palette = LabwareToBrushConverter.DefaultPalette;
			}
		}

		private static string Undefined = "Undefined";

		private static Brush DefaultBrush = new SolidColorBrush(Colors.LightBlue);

		private static List<Brush> Palette;

		private static List<Brush> DefaultPalette = new List<Brush>
		{
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 65, 108, 133)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 171, 160, 205)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 89, 90, 109)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 154, 160, 153)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 171, 201, 189)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 215, 162, 158)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 232, 216, 191)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 160, 52, 78)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 140, 172, 144)),
			new SolidColorBrush(Color.FromArgb(byte.MaxValue, 175, 209, 234))
		};

		private static Dictionary<string, Brush> LabwareLookup = new Dictionary<string, Brush>();
	}
}
