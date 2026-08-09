using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class Colorz
    {
        private static Random TheRandom = new Random();

        public static Dictionary<string, uint> ColorsTable = new Dictionary<string, uint>
        {
            { "AliceBlue", 4293982463u },
            { "AntiqueWhite", 4294634455u },
            { "Aqua", 4278255615u },
            { "Aquamarine", 4286578644u },
            { "Azure", 4293984255u },
            { "Beige", 4294309340u },
            { "Bisque", 4294960324u },
            { "Black", 4278190080u },
            { "BlanchedAlmond", 4294962125u },
            { "Blue", 4278190335u },
            { "BlueViolet", 4287245282u },
            { "Brown", 4289014314u },
            { "BurlyWood", 4292786311u },
            { "CadetBlue", 4284456608u },
            { "Chartreuse", 4286578432u },
            { "Chocolate", 4291979550u },
            { "Coral", 4294934352u },
            { "CornflowerBlue", 4284782061u },
            { "Cornsilk", 4294965468u },
            { "Crimson", 4292613180u },
            { "Cyan", 4278255615u },
            { "DarkBlue", 4278190219u },
            { "DarkCyan", 4278225803u },
            { "DarkGoldenrod", 4290283019u },
            { "DarkGray", 4289309097u },
            { "DarkGreen", 4278215680u },
            { "DarkKhaki", 4290623339u },
            { "DarkMagenta", 4287299723u },
            { "DarkOliveGreen", 4283788079u },
            { "DarkOrange", 4294937600u },
            { "DarkOrchid", 4288230092u },
            { "DarkRed", 4287299584u },
            { "DarkSalmon", 4293498490u },
            { "DarkSeaGreen", 4287609999u },
            { "DarkSlateBlue", 4282924427u },
            { "DarkSlateGray", 4281290575u },
            { "DarkTurquoise", 4278243025u },
            { "DarkViolet", 4287889619u },
            { "DeepPink", 4294907027u },
            { "DeepSkyBlue", 4278239231u },
            { "DimGray", 4285098345u },
            { "DodgerBlue", 4280193279u },
            { "Firebrick", 4289864226u },
            { "FloralWhite", 4294966000u },
            { "ForestGreen", 4280453922u },
            { "Fuchsia", 4294902015u },
            { "Gainsboro", 4292664540u },
            { "GhostWhite", 4294506751u },
            { "Gold", 4294956800u },
            { "Goldenrod", 4292519200u },
            { "Gray", 4286611584u },
            { "Green", 4278222848u },
            { "GreenYellow", 4289593135u },
            { "Honeydew", 4293984240u },
            { "HotPink", 4294928820u },
            { "IndianRed", 4291648604u },
            { "Indigo", 4283105410u },
            { "Ivory", 4294967280u },
            { "Khaki", 4293977740u },
            { "Lavender", 4293322490u },
            { "LavenderBlush", 4294963445u },
            { "LawnGreen", 4286381056u },
            { "LemonChiffon", 4294965965u },
            { "LightBlue", 4289583334u },
            { "LightCoral", 4293951616u },
            { "LightCyan", 4292935679u },
            { "LightGoldenrodYellow", 4294638290u },
            { "LightGray", 4292072403u },
            { "LightGreen", 4287688336u },
            { "LightPink", 4294948545u },
            { "LightSalmon", 4294942842u },
            { "LightSeaGreen", 4280332970u },
            { "LightSkyBlue", 4287090426u },
            { "LightSlateGray", 4286023833u },
            { "LightSteelBlue", 4289774814u },
            { "LightYellow", 4294967264u },
            { "Lime", 4278255360u },
            { "LimeGreen", 4281519410u },
            { "Linen", 4294635750u },
            { "Magenta", 4294902015u },
            { "Maroon", 4286578688u },
            { "MediumAquamarine", 4284927402u },
            { "MediumBlue", 4278190285u },
            { "MediumOrchid", 4290401747u },
            { "MediumPurple", 4287852763u },
            { "MediumSeaGreen", 4282168177u },
            { "MediumSlateBlue", 4286277870u },
            { "MediumSpringGreen", 4278254234u },
            { "MediumTurquoise", 4282962380u },
            { "MediumVioletRed", 4291237253u },
            { "MidnightBlue", 4279834992u },
            { "MintCream", 4294311930u },
            { "MistyRose", 4294960353u },
            { "Moccasin", 4294960309u },
            { "NavajoWhite", 4294958765u },
            { "Navy", 4278190208u },
            { "OldLace", 4294833638u },
            { "Olive", 4286611456u },
            { "OliveDrab", 4285238819u },
            { "Orange", 4294944000u },
            { "OrangeRed", 4294919424u },
            { "Orchid", 4292505814u },
            { "PaleGoldenrod", 4293847210u },
            { "PaleGreen", 4288215960u },
            { "PaleTurquoise", 4289720046u },
            { "PaleVioletRed", 4292571283u },
            { "PapayaWhip", 4294963157u },
            { "PeachPuff", 4294957753u },
            { "Peru", 4291659071u },
            { "Pink", 4294951115u },
            { "Plum", 4292714717u },
            { "PowderBlue", 4289781990u },
            { "Purple", 4286578816u },
            { "Red", 4294901760u },
            { "RosyBrown", 4290547599u },
            { "RoyalBlue", 4282477025u },
            { "SaddleBrown", 4287317267u },
            { "Salmon", 4294606962u },
            { "SandyBrown", 4294222944u },
            { "SeaGreen", 4281240407u },
            { "SeaShell", 4294964718u },
            { "Sienna", 4288696877u },
            { "Silver", 4290822336u },
            { "SkyBlue", 4287090411u },
            { "SlateBlue", 4285160141u },
            { "SlateGray", 4285563024u },
            { "Snow", 4294966010u },
            { "SpringGreen", 4278255487u },
            { "SteelBlue", 4282811060u },
            { "Tan", 4291998860u },
            { "Teal", 4278222976u },
            { "Thistle", 4292394968u },
            { "Tomato", 4294927175u },
            { "Transparent", 16777215u },
            { "Turquoise", 4282441936u },
            { "Violet", 4293821166u },
            { "Wheat", 4294303411u },
            {
                "White",
                uint.MaxValue
            },
            { "WhiteSmoke", 4294309365u },
            { "Yellow", 4294967040u },
            { "YellowGreen", 4288335154u }
        };

        public static Color ActiveBorder => Color.FromArgb(byte.MaxValue, 180, 180, 180);

        public static Color ActiveCaption => Color.FromArgb(byte.MaxValue, 153, 180, 209);

        public static Color ActiveCaptionText => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color AppWorkspace => Color.FromArgb(byte.MaxValue, 171, 171, 171);

        public static Color Control => Color.FromArgb(byte.MaxValue, 240, 240, 240);

        public static Color ControlDark => Color.FromArgb(byte.MaxValue, 160, 160, 160);

        public static Color ControlDarkDark => Color.FromArgb(byte.MaxValue, 105, 105, 105);

        public static Color ControlLight => Color.FromArgb(byte.MaxValue, 227, 227, 227);

        public static Color ControlLightLight => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        public static Color ControlText => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color Desktop => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color GrayText => Color.FromArgb(byte.MaxValue, 128, 128, 128);

        public static Color Highlight => Color.FromArgb(byte.MaxValue, 51, 153, byte.MaxValue);

        public static Color HighlightText => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        public static Color HotTrack => Color.FromArgb(byte.MaxValue, 0, 102, 204);

        public static Color InactiveBorder => Color.FromArgb(byte.MaxValue, 244, 247, 252);

        public static Color InactiveCaption => Color.FromArgb(byte.MaxValue, 191, 205, 219);

        public static Color InactiveCaptionText => Color.FromArgb(byte.MaxValue, 67, 78, 84);

        public static Color Info => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, 225);

        public static Color InfoText => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color Menu => Color.FromArgb(byte.MaxValue, 240, 240, 240);

        public static Color MenuText => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color ScrollBar => Color.FromArgb(byte.MaxValue, 200, 200, 200);

        public static Color Window => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        public static Color WindowFrame => Color.FromArgb(byte.MaxValue, 100, 100, 100);

        public static Color WindowText => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color Transparent => Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        public static Color AliceBlue => Color.FromArgb(byte.MaxValue, 240, 248, byte.MaxValue);

        public static Color AntiqueWhite => Color.FromArgb(byte.MaxValue, 250, 235, 215);

        public static Color Aqua => Color.FromArgb(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);

        public static Color Aquamarine => Color.FromArgb(byte.MaxValue, 127, byte.MaxValue, 212);

        public static Color Azure => Color.FromArgb(byte.MaxValue, 240, byte.MaxValue, byte.MaxValue);

        public static Color Beige => Color.FromArgb(byte.MaxValue, 245, 245, 220);

        public static Color Bisque => Color.FromArgb(byte.MaxValue, byte.MaxValue, 228, 196);

        public static Color Black => Color.FromArgb(byte.MaxValue, 0, 0, 0);

        public static Color BlanchedAlmond => Color.FromArgb(byte.MaxValue, byte.MaxValue, 235, 205);

        public static Color Blue => Color.FromArgb(byte.MaxValue, 0, 0, byte.MaxValue);

        public static Color BlueViolet => Color.FromArgb(byte.MaxValue, 138, 43, 226);

        public static Color Brown => Color.FromArgb(byte.MaxValue, 165, 42, 42);

        public static Color BurlyWood => Color.FromArgb(byte.MaxValue, 222, 184, 135);

        public static Color CadetBlue => Color.FromArgb(byte.MaxValue, 95, 158, 160);

        public static Color Chartreuse => Color.FromArgb(byte.MaxValue, 127, byte.MaxValue, 0);

        public static Color Chocolate => Color.FromArgb(byte.MaxValue, 210, 105, 30);

        public static Color Coral => Color.FromArgb(byte.MaxValue, byte.MaxValue, 127, 80);

        public static Color CornflowerBlue => Color.FromArgb(byte.MaxValue, 100, 149, 237);

        public static Color Cornsilk => Color.FromArgb(byte.MaxValue, byte.MaxValue, 248, 220);

        public static Color Crimson => Color.FromArgb(byte.MaxValue, 220, 20, 60);

        public static Color Cyan => Color.FromArgb(byte.MaxValue, 0, byte.MaxValue, byte.MaxValue);

        public static Color DarkBlue => Color.FromArgb(byte.MaxValue, 0, 0, 139);

        public static Color DarkCyan => Color.FromArgb(byte.MaxValue, 0, 139, 139);

        public static Color DarkGoldenrod => Color.FromArgb(byte.MaxValue, 184, 134, 11);

        public static Color DarkGray => Color.FromArgb(byte.MaxValue, 169, 169, 169);

        public static Color DarkGreen => Color.FromArgb(byte.MaxValue, 0, 100, 0);

        public static Color DarkKhaki => Color.FromArgb(byte.MaxValue, 189, 183, 107);

        public static Color DarkMagenta => Color.FromArgb(byte.MaxValue, 139, 0, 139);

        public static Color DarkOliveGreen => Color.FromArgb(byte.MaxValue, 85, 107, 47);

        public static Color DarkOrange => Color.FromArgb(byte.MaxValue, byte.MaxValue, 140, 0);

        public static Color DarkOrchid => Color.FromArgb(byte.MaxValue, 153, 50, 204);

        public static Color DarkRed => Color.FromArgb(byte.MaxValue, 139, 0, 0);

        public static Color DarkSalmon => Color.FromArgb(byte.MaxValue, 233, 150, 122);

        public static Color DarkSeaGreen => Color.FromArgb(byte.MaxValue, 143, 188, 139);

        public static Color DarkSlateBlue => Color.FromArgb(byte.MaxValue, 72, 61, 139);

        public static Color DarkSlateGray => Color.FromArgb(byte.MaxValue, 47, 79, 79);

        public static Color DarkTurquoise => Color.FromArgb(byte.MaxValue, 0, 206, 209);

        public static Color DarkViolet => Color.FromArgb(byte.MaxValue, 148, 0, 211);

        public static Color DeepPink => Color.FromArgb(byte.MaxValue, byte.MaxValue, 20, 147);

        public static Color DeepSkyBlue => Color.FromArgb(byte.MaxValue, 0, 191, byte.MaxValue);

        public static Color DimGray => Color.FromArgb(byte.MaxValue, 105, 105, 105);

        public static Color DodgerBlue => Color.FromArgb(byte.MaxValue, 30, 144, byte.MaxValue);

        public static Color Firebrick => Color.FromArgb(byte.MaxValue, 178, 34, 34);

        public static Color FloralWhite => Color.FromArgb(byte.MaxValue, byte.MaxValue, 250, 240);

        public static Color ForestGreen => Color.FromArgb(byte.MaxValue, 34, 139, 34);

        public static Color Fuchsia => Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);

        public static Color Gainsboro => Color.FromArgb(byte.MaxValue, 220, 220, 220);

        public static Color GhostWhite => Color.FromArgb(byte.MaxValue, 248, 248, byte.MaxValue);

        public static Color Gold => Color.FromArgb(byte.MaxValue, byte.MaxValue, 215, 0);

        public static Color Goldenrod => Color.FromArgb(byte.MaxValue, 218, 165, 32);

        public static Color Gray => Color.FromArgb(byte.MaxValue, 128, 128, 128);

        public static Color Green => Color.FromArgb(byte.MaxValue, 0, 128, 0);

        public static Color GreenYellow => Color.FromArgb(byte.MaxValue, 173, byte.MaxValue, 47);

        public static Color Honeydew => Color.FromArgb(byte.MaxValue, 240, byte.MaxValue, 240);

        public static Color HotPink => Color.FromArgb(byte.MaxValue, byte.MaxValue, 105, 180);

        public static Color IndianRed => Color.FromArgb(byte.MaxValue, 205, 92, 92);

        public static Color Indigo => Color.FromArgb(byte.MaxValue, 75, 0, 130);

        public static Color Ivory => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, 240);

        public static Color Khaki => Color.FromArgb(byte.MaxValue, 240, 230, 140);

        public static Color Lavender => Color.FromArgb(byte.MaxValue, 230, 230, 250);

        public static Color LavenderBlush => Color.FromArgb(byte.MaxValue, byte.MaxValue, 240, 245);

        public static Color LawnGreen => Color.FromArgb(byte.MaxValue, 124, 252, 0);

        public static Color LemonChiffon => Color.FromArgb(byte.MaxValue, byte.MaxValue, 250, 205);

        public static Color LightBlue => Color.FromArgb(byte.MaxValue, 173, 216, 230);

        public static Color LightCoral => Color.FromArgb(byte.MaxValue, 240, 128, 128);

        public static Color LightCyan => Color.FromArgb(byte.MaxValue, 224, byte.MaxValue, byte.MaxValue);

        public static Color LightGoldenrodYellow => Color.FromArgb(byte.MaxValue, 250, 250, 210);

        public static Color LightGray => Color.FromArgb(byte.MaxValue, 211, 211, 211);

        public static Color LightGreen => Color.FromArgb(byte.MaxValue, 144, 238, 144);

        public static Color LightPink => Color.FromArgb(byte.MaxValue, byte.MaxValue, 182, 193);

        public static Color LightSalmon => Color.FromArgb(byte.MaxValue, byte.MaxValue, 160, 122);

        public static Color LightSeaGreen => Color.FromArgb(byte.MaxValue, 32, 178, 170);

        public static Color LightSkyBlue => Color.FromArgb(byte.MaxValue, 135, 206, 250);

        public static Color LightSlateGray => Color.FromArgb(byte.MaxValue, 119, 136, 153);

        public static Color LightSteelBlue => Color.FromArgb(byte.MaxValue, 176, 196, 222);

        public static Color LightYellow => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, 224);

        public static Color Lime => Color.FromArgb(byte.MaxValue, 0, byte.MaxValue, 0);

        public static Color LimeGreen => Color.FromArgb(byte.MaxValue, 50, 205, 50);

        public static Color Linen => Color.FromArgb(byte.MaxValue, 250, 240, 230);

        public static Color Magenta => Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, byte.MaxValue);

        public static Color Maroon => Color.FromArgb(byte.MaxValue, 128, 0, 0);

        public static Color MediumAquamarine => Color.FromArgb(byte.MaxValue, 102, 205, 170);

        public static Color MediumBlue => Color.FromArgb(byte.MaxValue, 0, 0, 205);

        public static Color MediumOrchid => Color.FromArgb(byte.MaxValue, 186, 85, 211);

        public static Color MediumPurple => Color.FromArgb(byte.MaxValue, 147, 112, 219);

        public static Color MediumSeaGreen => Color.FromArgb(byte.MaxValue, 60, 179, 113);

        public static Color MediumSlateBlue => Color.FromArgb(byte.MaxValue, 123, 104, 238);

        public static Color MediumSpringGreen => Color.FromArgb(byte.MaxValue, 0, 250, 154);

        public static Color MediumTurquoise => Color.FromArgb(byte.MaxValue, 72, 209, 204);

        public static Color MediumVioletRed => Color.FromArgb(byte.MaxValue, 199, 21, 133);

        public static Color MidnightBlue => Color.FromArgb(byte.MaxValue, 25, 25, 112);

        public static Color MintCream => Color.FromArgb(byte.MaxValue, 245, byte.MaxValue, 250);

        public static Color MistyRose => Color.FromArgb(byte.MaxValue, byte.MaxValue, 228, 225);

        public static Color Moccasin => Color.FromArgb(byte.MaxValue, byte.MaxValue, 228, 181);

        public static Color NavajoWhite => Color.FromArgb(byte.MaxValue, byte.MaxValue, 222, 173);

        public static Color Navy => Color.FromArgb(byte.MaxValue, 0, 0, 128);

        public static Color OldLace => Color.FromArgb(byte.MaxValue, 253, 245, 230);

        public static Color Olive => Color.FromArgb(byte.MaxValue, 128, 128, 0);

        public static Color OliveDrab => Color.FromArgb(byte.MaxValue, 107, 142, 35);

        public static Color Orange => Color.FromArgb(byte.MaxValue, byte.MaxValue, 165, 0);

        public static Color OrangeRed => Color.FromArgb(byte.MaxValue, byte.MaxValue, 69, 0);

        public static Color Orchid => Color.FromArgb(byte.MaxValue, 218, 112, 214);

        public static Color PaleGoldenrod => Color.FromArgb(byte.MaxValue, 238, 232, 170);

        public static Color PaleGreen => Color.FromArgb(byte.MaxValue, 152, 251, 152);

        public static Color PaleTurquoise => Color.FromArgb(byte.MaxValue, 175, 238, 238);

        public static Color PaleVioletRed => Color.FromArgb(byte.MaxValue, 219, 112, 147);

        public static Color PapayaWhip => Color.FromArgb(byte.MaxValue, byte.MaxValue, 239, 213);

        public static Color PeachPuff => Color.FromArgb(byte.MaxValue, byte.MaxValue, 218, 185);

        public static Color Peru => Color.FromArgb(byte.MaxValue, 205, 133, 63);

        public static Color Pink => Color.FromArgb(byte.MaxValue, byte.MaxValue, 192, 203);

        public static Color Plum => Color.FromArgb(byte.MaxValue, 221, 160, 221);

        public static Color PowderBlue => Color.FromArgb(byte.MaxValue, 176, 224, 230);

        public static Color Purple => Color.FromArgb(byte.MaxValue, 128, 0, 128);

        public static Color Red => Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0);

        public static Color RosyBrown => Color.FromArgb(byte.MaxValue, 188, 143, 143);

        public static Color RoyalBlue => Color.FromArgb(byte.MaxValue, 65, 105, 225);

        public static Color SaddleBrown => Color.FromArgb(byte.MaxValue, 139, 69, 19);

        public static Color Salmon => Color.FromArgb(byte.MaxValue, 250, 128, 114);

        public static Color SandyBrown => Color.FromArgb(byte.MaxValue, 244, 164, 96);

        public static Color SeaGreen => Color.FromArgb(byte.MaxValue, 46, 139, 87);

        public static Color SeaShell => Color.FromArgb(byte.MaxValue, byte.MaxValue, 245, 238);

        public static Color Sienna => Color.FromArgb(byte.MaxValue, 160, 82, 45);

        public static Color Silver => Color.FromArgb(byte.MaxValue, 192, 192, 192);

        public static Color SkyBlue => Color.FromArgb(byte.MaxValue, 135, 206, 235);

        public static Color SlateBlue => Color.FromArgb(byte.MaxValue, 106, 90, 205);

        public static Color SlateGray => Color.FromArgb(byte.MaxValue, 112, 128, 144);

        public static Color Snow => Color.FromArgb(byte.MaxValue, byte.MaxValue, 250, 250);

        public static Color SpringGreen => Color.FromArgb(byte.MaxValue, 0, byte.MaxValue, 127);

        public static Color SteelBlue => Color.FromArgb(byte.MaxValue, 70, 130, 180);

        public static Color Tan => Color.FromArgb(byte.MaxValue, 210, 180, 140);

        public static Color Teal => Color.FromArgb(byte.MaxValue, 0, 128, 128);

        public static Color Thistle => Color.FromArgb(byte.MaxValue, 216, 191, 216);

        public static Color Tomato => Color.FromArgb(byte.MaxValue, byte.MaxValue, 99, 71);

        public static Color Turquoise => Color.FromArgb(byte.MaxValue, 64, 224, 208);

        public static Color Violet => Color.FromArgb(byte.MaxValue, 238, 130, 238);

        public static Color Wheat => Color.FromArgb(byte.MaxValue, 245, 222, 179);

        public static Color White => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        public static Color WhiteSmoke => Color.FromArgb(byte.MaxValue, 245, 245, 245);

        public static Color Yellow => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);

        public static Color YellowGreen => Color.FromArgb(byte.MaxValue, 154, 205, 50);

        public static Color ButtonFace => Color.FromArgb(byte.MaxValue, 240, 240, 240);

        public static Color ButtonHighlight => Color.FromArgb(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

        public static Color ButtonShadow => Color.FromArgb(byte.MaxValue, 160, 160, 160);

        public static Color GradientActiveCaption => Color.FromArgb(byte.MaxValue, 185, 209, 234);

        public static Color GradientInactiveCaption => Color.FromArgb(byte.MaxValue, 215, 228, 242);

        public static Color MenuBar => Color.FromArgb(byte.MaxValue, 240, 240, 240);

        public static Color MenuHighlight => Color.FromArgb(byte.MaxValue, 51, 153, byte.MaxValue);

        public static int Brightness(this Color c)
        {
            return (int)Math.Sqrt((double)(c.R * c.R) * 0.241 + (double)(c.G * c.G) * 0.691 + (double)(c.B * c.B) * 0.068);
        }

        public static bool IsLight(this Color color)
        {
            return color.Brightness() >= 128;
        }

        public static bool IsDark(this Color color)
        {
            return !color.IsLight();
        }

        public static Color Random()
        {
            return Color.FromArgb(byte.MaxValue, (byte)TheRandom.Next(0, 256), (byte)TheRandom.Next(0, 256), (byte)TheRandom.Next(0, 256));
        }

        public static Color RandomDarkerThan(byte brightness)
        {
            Color color;
            do
            {
                color = Random();
            }
            while (color.Brightness() >= brightness);
            return color;
        }

        public static Color RandomLighterThan(byte brightness)
        {
            Color color;
            do
            {
                color = Random();
            }
            while (color.Brightness() <= brightness);
            return color;
        }

        public static Color FromArgbText(string text)
        {
            int num = 0;
            if (text.StartsWith("#"))
            {
                num = 1;
            }

            byte a = byte.Parse(text.Substring(num, 2), NumberStyles.HexNumber);
            byte r = byte.Parse(text.Substring(num + 2, 2), NumberStyles.HexNumber);
            byte g = byte.Parse(text.Substring(num + 4, 2), NumberStyles.HexNumber);
            byte b = byte.Parse(text.Substring(num + 6, 2), NumberStyles.HexNumber);
            return Color.FromArgb(a, r, g, b);
        }

        public static string ToHexString(this Color color)
        {
            return "#" + color.A.ToString("X2") + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }

        public static Color FromRgb(byte r, byte g, byte b)
        {
            return Color.FromArgb(byte.MaxValue, r, g, b);
        }

        public static void SetAlpha(this Color color, byte alpha)
        {
            color.A = alpha;
        }

        public static Color UIntToColor(uint color)
        {
            byte a = (byte)(color >> 24);
            byte r = (byte)(color >> 16);
            byte g = (byte)(color >> 8);
            byte b = (byte)color;
            return Color.FromArgb(a, r, g, b);
        }

        public static uint ColorToUInt(Color color)
        {
            return (uint)((color.A << 24) | (color.R << 16) | (color.G << 8) | color.B);
        }

        public static Color Darker(Color color, uint howMuch = 20u)
        {
            byte r = color.R;
            int g = color.G;
            return FromRgb(b: (byte)Math.Max((int)color.B - howMuch, 0L), r: (byte)Math.Max((int)r - howMuch, 0L), g: (byte)Math.Max(g - howMuch, 0L));
        }

        public static Color Lighter(Color color, uint howMuch = 20u)
        {
            byte r = color.R;
            int g = color.G;
            return FromRgb(b: (byte)Math.Min((int)color.B + howMuch, 255L), r: (byte)Math.Min((int)r + howMuch, 255L), g: (byte)Math.Min(g + howMuch, 255L));
        }

        public static Color FromColorsTable(string colorName)
        {
            if (!ColorsTable.ContainsKey(colorName))
            {
                throw new InvalidOperationException("The color table does not contain a color called '" + colorName + "'.");
            }

            uint num = ColorsTable[colorName];
            byte a = (byte)(num >> 24);
            byte r = (byte)(num >> 16);
            byte g = (byte)(num >> 8);
            byte b = (byte)num;
            return Color.FromArgb(a, r, g, b);
        }
    }
}
