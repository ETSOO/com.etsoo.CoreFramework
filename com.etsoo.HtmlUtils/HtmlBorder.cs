using AngleSharp.Css;
using AngleSharp.Css.Dom;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// Border style
    /// </summary>
    public enum HtmlBorderStyle
    {
        None,
        Hidden,
        Dotted,
        Dashed,
        Solid,
        Double,
        Groove,
        Ridge,
        Inset,
        Outset
    }

    /// <summary>
    /// Border side
    /// </summary>
    /// <param name="Width">Width</param>
    /// <param name="Style">Style</param>
    /// <param name="Color">Color</param>
    public readonly record struct HtmlBorderSide(
        double Width,
        HtmlBorderStyle Style,
        HtmlColor Color)
    {
        public static HtmlBorderSide None => new(0, HtmlBorderStyle.None);

        public HtmlBorderSide(double width, HtmlBorderStyle? style = null, HtmlColor? color = null)
            : this(width, style ?? HtmlBorderStyle.Solid, color ?? HtmlColor.Black)
        {
        }

        public bool HasBorder => Style != HtmlBorderStyle.None && Width > 0;

        public bool Equals(HtmlBorderSide other)
        {
            return Width.Equals(other.Width)
                && Style == other.Style
                && Color.Equals(other.Color);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Width, Style, Color);
        }
    }

    /// <summary>
    /// Border
    /// </summary>
    public sealed class HtmlBorder
    {
        private static HtmlBorderStyle? ParseBorderStyle(string? value)
        {
            return value?.Trim().ToLowerInvariant() switch
            {
                "none" => HtmlBorderStyle.None,
                "hidden" => HtmlBorderStyle.Hidden,
                "dotted" => HtmlBorderStyle.Dotted,
                "dashed" => HtmlBorderStyle.Dashed,
                "solid" => HtmlBorderStyle.Solid,
                "double" => HtmlBorderStyle.Double,
                "groove" => HtmlBorderStyle.Groove,
                "ridge" => HtmlBorderStyle.Ridge,
                "inset" => HtmlBorderStyle.Inset,
                "outset" => HtmlBorderStyle.Outset,
                _ => null
            };
        }

        private static HtmlBorderSide? ParseSide(ICssStyleDeclaration style, IRenderDimensions dimensions, (string widthName, string styleName, string colorName) names, RenderMode mode = RenderMode.Horizontal)
        {
            var (widthName, styleName, colorName) = names;

            var borderWidth = style.GetPixel(widthName, dimensions, mode);
            var borderStyle = ParseBorderStyle(style.GetPropertyValue(styleName));
            var borderColor = style.GetPropertyValue(colorName);

            if (borderWidth.HasValue || borderStyle.HasValue || !string.IsNullOrEmpty(borderColor))
            {
                return new HtmlBorderSide(borderWidth.GetValueOrDefault(1), borderStyle.GetValueOrDefault(), HtmlColor.Parse(borderColor));
            }

            return null;
        }

        /// <summary>
        /// Parse border
        /// </summary>
        /// <param name="style">Style from  from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <returns>Result</returns>
        public static HtmlBorder Parse(ICssStyleDeclaration style, IRenderDimensions dimensions)
        {
            var borderLeft = ParseSide(style, dimensions, (PropertyNames.BorderLeftWidth, PropertyNames.BorderLeftStyle, PropertyNames.BorderLeftColor));
            var borderTop = ParseSide(style, dimensions, (PropertyNames.BorderTopWidth, PropertyNames.BorderTopStyle, PropertyNames.BorderTopColor), RenderMode.Vertical);
            var borderRight = ParseSide(style, dimensions, (PropertyNames.BorderRightWidth, PropertyNames.BorderRightStyle, PropertyNames.BorderRightColor));
            var borderBottom = ParseSide(style, dimensions, (PropertyNames.BorderBottomWidth, PropertyNames.BorderBottomStyle, PropertyNames.BorderBottomColor), RenderMode.Vertical);

            var radius = HtmlBorderRadius.Parse(style, dimensions);

            return new HtmlBorder
            {
                Left = borderLeft ?? HtmlBorderSide.None,
                Top = borderTop ?? HtmlBorderSide.None,
                Right = borderRight ?? HtmlBorderSide.None,
                Bottom = borderBottom ?? HtmlBorderSide.None,

                Radius = radius
            };
        }

        public HtmlBorderSide Left { get; set; }

        public HtmlBorderSide Top { get; set; }

        public HtmlBorderSide Right { get; set; }

        public HtmlBorderSide Bottom { get; set; }

        public HtmlBorderRadius? Radius { get; set; }

        public bool HasBorder => Left.HasBorder || Top.HasBorder || Right.HasBorder || Bottom.HasBorder;

        public bool SameStyle => Left.Equals(Top) && Top.Equals(Right) && Right.Equals(Bottom);

        /// <summary>
        /// Same width
        /// </summary>
        public double? Width
        {
            get
            {
                return Left.Width.Equals(Top.Width)
                    && Top.Width.Equals(Right.Width)
                    && Right.Width.Equals(Bottom.Width) ? Left.Width : null;
            }
        }

        /// <summary>
        /// Same style
        /// </summary>
        public HtmlBorderStyle? Style
        {
            get
            {
                return Left.Style.Equals(Top.Style)
                    && Top.Style.Equals(Right.Style)
                    && Right.Style.Equals(Bottom.Style) ? Left.Style : null;
            }
        }

        /// <summary>
        /// Same color
        /// </summary>
        public HtmlColor? Color
        {
            get
            {
                return Left.Color.Equals(Top.Color)
                    && Top.Color.Equals(Right.Color)
                    && Right.Color.Equals(Bottom.Color) ? Left.Color : null;
            }
        }

        public HtmlBorder()
        {

        }

        public HtmlBorder(double width, HtmlBorderStyle? style = null, string? color = null)
            : this (width, style, HtmlColor.Parse(color))
        {
        }

        public HtmlBorder(double width, HtmlBorderStyle? style = null, HtmlColor? color = null)
            : this(new HtmlBorderSide(width, style ?? HtmlBorderStyle.Solid, color))
        {
        }

        public HtmlBorder(double width, HtmlColor color)
            : this(new HtmlBorderSide(width, HtmlBorderStyle.Solid, color))
        {
        }

        public HtmlBorder(HtmlBorderSide same)
        {
            Left = same;
            Top = same;
            Right = same;
            Bottom = same;
        }
    }
}
