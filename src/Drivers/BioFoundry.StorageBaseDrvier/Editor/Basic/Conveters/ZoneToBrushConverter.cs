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

    public class ZoneToBrushConverter : IValueConverter
    {
        private static Brush DefaultBrush;

        private static List<Brush> Palette;

        private static List<Brush> DefaultPalette;

        private static Dictionary<string, Brush> ZoneLookup;

        private static int Index;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return Brushes.Transparent;
            }
            string key = value as string;
            if (!ZoneLookup.ContainsKey(key))
            {
                ZoneLookup.Add(key, Palette[Index]);
                Index++;
                if (Index > Palette.Count - 1)
                {
                    Index = 0;
                }
            }
            return ZoneLookup[key];
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        static ZoneToBrushConverter()
        {
            DefaultBrush = new SolidColorBrush(Colors.LightBlue);
            DefaultPalette = new List<Brush>
            {
                new SolidColorBrush(Colors.DarkGray),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 65, 108, 133)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 175, 209, 234)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 171, 160, 205)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 89, 90, 109)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 154, 160, 153)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 171, 201, 189)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 215, 162, 158)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 232, 216, 191)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 160, 52, 78)),
                new SolidColorBrush(Color.FromArgb(byte.MaxValue, 140, 172, 144))
            };
            ZoneLookup = new Dictionary<string, Brush>();
            Index = 0;
            try
            {
                string text = ConfigurationManager. AppDataFolder  + "\\Storage Zone Palette.xml";
                if (!File.Exists(text))
                {
                    Serializer.SerializeToXmlFile<List<Color>>(text, new List<Color>(DefaultPalette.Select((Brush b) => (b as SolidColorBrush).Color)));
                }
                List<Color> list = Serializer.DeserializeFromXmlFile<List<Color>>(text);
                Palette = new List<Brush>();
                foreach (Color item in list)
                {
                    Palette.Add(new SolidColorBrush(item));
                }
                string text2 = ConfigurationManager. AppDataFolder + "\\Storage Zone Color Preferences.xml";
                if (!File.Exists(text2))
                {
                    Serializer.SerializeToXmlFile<List<ZoneColorPreference>>(text2, new List<ZoneColorPreference>
                    {
                        new ZoneColorPreference
                        {
                            Zone = "Example",
                            Color = Colors.LightBlue
                        }
                    });
                }
                List<ZoneColorPreference> list2 = Serializer.DeserializeFromXmlFile<List<ZoneColorPreference>>(text2);
                ZoneLookup.Clear();
                foreach (ZoneColorPreference item2 in list2)
                {
                    ZoneLookup.Add(item2.Zone, new SolidColorBrush(item2.Color));
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "storage editor loading zone palette file");
                Palette = DefaultPalette;
            }
        }
    }
}
