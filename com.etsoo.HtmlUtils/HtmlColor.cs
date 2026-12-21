using System.Globalization;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// HTML color
    /// 网页 颜色
    /// </summary>
    public readonly struct HtmlColor
    {
        /// <summary>
        /// White
        /// 白色
        /// </summary>
        public static readonly HtmlColor White = new(255, 255, 255);

        /// <summary>
        /// Black
        /// 黑色
        /// </summary>
        public static readonly HtmlColor Black = new(0, 0, 0);

        /// <summary>
        /// Red
        /// 红色
        /// </summary>
        public static readonly HtmlColor Red = new(255, 0, 0);

        /// <summary>
        /// Green
        /// 绿色
        /// </summary>
        public static readonly HtmlColor Green = new(0, 255, 0);

        /// <summary>
        /// Blue
        /// 蓝色
        /// </summary>
        public static readonly HtmlColor Blue = new(0, 0, 255);

        /// <summary>
        /// Yellow
        /// 黄色
        /// </summary>
        public static readonly HtmlColor Yellow = new(255, 255, 0);

        /// <summary>
        /// Orange
        /// 橙色
        /// </summary>
        public static readonly HtmlColor Orange = new(255, 200, 0);

        /// <summary>
        /// Pink
        /// 粉色
        /// </summary>
        public static readonly HtmlColor Pink = new(255, 175, 175);

        /// <summary>
        /// Gray
        /// 灰色
        /// </summary>
        public static readonly HtmlColor Gray = new(128, 128, 128);

        /// <summary>
        /// Purple
        /// 紫色
        /// </summary>
        public static readonly HtmlColor Purple = new(160, 32, 240);

        /// <summary>
        /// Brown
        /// 棕色
        /// </summary>
        public static readonly HtmlColor Brown = new(150, 75, 128);

        /// <summary>
        /// Red component value
        /// </summary>
        public byte R { get; }

        /// <summary>
        /// Green component value
        /// </summary>
        public byte G { get; }

        /// <summary>
        /// Blue component value
        /// </summary>
        public byte B { get; }

        /// <summary>
        /// Alpha component value
        /// </summary>
        public float? A { get; }

        private static readonly char[] separators = [' ', ','];

        private static byte ParseColor(string part, byte multiplier = 255)
        {
            if (part.EndsWith('%'))
            {
                return (byte)(multiplier * float.Parse(part[..^1]) / 100);
            }
            else if (byte.TryParse(part, out var result))
            {
                return result;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Parse color
        /// 解析颜色
        /// </summary>
        /// <param name="colorText">Color text</param>
        /// <returns>Result</returns>
        public static HtmlColor? Parse(string? colorText)
        {
            if (string.IsNullOrEmpty(colorText))
            {
                return null;
            }

            colorText = colorText.Trim().ToLower();

            bool shortCase;
            if (colorText.StartsWith('#') && ((shortCase = colorText.Length == 4) || colorText.Length == 7))
            {
                colorText = colorText[1..];
                if (shortCase) colorText += colorText;
                var r = Convert.ToByte(colorText[..2], 16);
                var g = Convert.ToByte(colorText[2..4], 16);
                var b = Convert.ToByte(colorText[4..6], 16);
                return new HtmlColor(r, g, b);
            }

            if (colorText.StartsWith("rgb(") || colorText.StartsWith("rgba("))
            {
                var start = colorText.IndexOf('(') + 1;
                var parts = colorText[start..^1].Split(separators, StringSplitOptions.RemoveEmptyEntries);
                var len = parts.Length;
                if (len is >= 3 and <= 5)
                {
                    var r = ParseColor(parts[0]);
                    var g = ParseColor(parts[1]);
                    var b = ParseColor(parts[2]);
                    if (len == 3)
                    {
                        return new HtmlColor(r, g, b);
                    }
                    else
                    {
                        var a = ParseColor(len == 4 ? parts[3] : parts[4], 1);
                        return new HtmlColor(r, g, b, a);
                    }
                }

                return null;
            }

            return colorText switch
            {
                "white" => White,
                "black" => Black,
                "red" => Red,
                "green" => Green,
                "blue" => Blue,
                "yellow" => Yellow,
                "orange" => Orange,
                "pink" => Pink,
                "gray" => Gray,
                "purple" => Purple,
                "brown" => Brown,
                _ => null
            };
        }

        /// <summary>
        /// Constructor
        /// 构造函数
        /// </summary>
        /// <param name="r">Red</param>
        /// <param name="g">Green</param>
        /// <param name="b">Blue</param>
        /// <param name="a">Alpha</param>
        public HtmlColor(byte r, byte g, byte b, float? a = null)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        /// <summary>
        /// To Hex string
        /// </summary>
        public override string ToString() => ToHexString();

        /// <summary>
        /// To RGB string
        /// </summary>
        public string ToRgbString() => ToString("rgb");

        /// <summary>
        /// To RGBA string
        /// </summary>
        public string ToRgbaString() => ToString("rgba");

        /// <summary>
        /// To PDF string
        /// </summary>
        public string ToPdfString() => ToString("pdf");

        private string ToString(string format)
        {
            return format.ToLowerInvariant() switch
            {
                "rgb" => $"rgb({R}, {G}, {B})",
                "rgba" => $"rgba({R}, {G}, {B}, {(A ?? 1f).ToString("G", CultureInfo.InvariantCulture)})",
                "pdf" => $"{R / 255.0f} {G / 255.0f} {B / 255.0f}",
                _ => ToHexString()
            };
        }

        private string ToHexString()
        {
            byte? alpha = A.HasValue
                ? (byte)Math.Round(Math.Clamp(A.Value, 0f, 1f) * byte.MaxValue)
                : null;

            var isShort = (R >> 4) == (R & 0xF)
                && (G >> 4) == (G & 0xF)
                && (B >> 4) == (B & 0xF)
                && (!alpha.HasValue || (alpha.Value >> 4) == (alpha.Value & 0xF));

            if (isShort)
            {
                return $"#{R >> 4:X}{G >> 4:X}{B >> 4:X}{(alpha.HasValue ? (alpha.Value >> 4).ToString("X", CultureInfo.InvariantCulture) : string.Empty)}";
            }

            return $"#{R:X2}{G:X2}{B:X2}{(alpha.HasValue ? alpha.Value.ToString("X2", CultureInfo.InvariantCulture) : string.Empty)}";
        }

        public bool Equals(HtmlColor other)
        {
            return R.Equals(other.R)
                && G.Equals(other.G)
                && B.Equals(other.B)
                && A.Equals(other.A);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(R, G, B, A);
        }
    }
}
