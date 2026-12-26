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
    public record struct HtmlBorderSide(
        float Width,
        HtmlBorderStyle Style,
        HtmlColor Color)
    {
        public static HtmlBorderSide None => new(0, HtmlBorderStyle.None);

        public HtmlBorderSide(float width, HtmlBorderStyle? style = null, HtmlColor? color = null)
            : this(width, style ?? HtmlBorderStyle.Solid, color ?? HtmlColor.Black)
        {
        }

        public readonly bool HasBorder => Style != HtmlBorderStyle.None && Width > 0;

        public readonly bool Equals(HtmlBorderSide other)
        {
            return Width.Equals(other.Width)
                && Style == other.Style
                && Color.Equals(other.Color);
        }

        public override readonly int GetHashCode()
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

        private static HtmlBorderSide? ParseSide(ICssStyleDeclaration style, IRenderDimensions dimensions, bool isPx, (string widthName, string styleName, string colorName) names, RenderMode mode = RenderMode.Horizontal)
        {
            var (widthName, styleName, colorName) = names;

            var borderWidth = style.GetSizeF(widthName, isPx, dimensions, mode);
            var borderStyle = ParseBorderStyle(style.GetPropertyValue(styleName));
            var borderColor = style.GetColor(colorName);

            if (borderWidth.HasValue || borderStyle.HasValue || borderColor.HasValue)
            {
                return new HtmlBorderSide(borderWidth.GetValueOrDefault(1), borderStyle.GetValueOrDefault(), borderColor);
            }

            return null;
        }

        /// <summary>
        /// Parse border
        /// </summary>
        /// <param name="style">Style from  from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <param name="isPx">Unit is pixel</param>
        /// <returns>Result</returns>
        public static HtmlBorder Parse(ICssStyleDeclaration style, IRenderDimensions dimensions, bool isPx = true)
        {
            var borderLeft = ParseSide(style, dimensions, isPx, (PropertyNames.BorderLeftWidth, PropertyNames.BorderLeftStyle, PropertyNames.BorderLeftColor));
            var borderTop = ParseSide(style, dimensions, isPx, (PropertyNames.BorderTopWidth, PropertyNames.BorderTopStyle, PropertyNames.BorderTopColor), RenderMode.Vertical);
            var borderRight = ParseSide(style, dimensions, isPx, (PropertyNames.BorderRightWidth, PropertyNames.BorderRightStyle, PropertyNames.BorderRightColor));
            var borderBottom = ParseSide(style, dimensions, isPx, (PropertyNames.BorderBottomWidth, PropertyNames.BorderBottomStyle, PropertyNames.BorderBottomColor), RenderMode.Vertical);

            var radius = HtmlBorderRadius.Parse(style, dimensions, isPx);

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
        public float? Width
        {
            get
            {
                return Left.Width.Equals(Top.Width)
                    && Top.Width.Equals(Right.Width)
                    && Right.Width.Equals(Bottom.Width) ? Left.Width : null;
            }
            set
            {
                if (value.HasValue && value.Value >= 0)
                {
                    var w = value.Value;
                    Left = Left with { Width = w };
                    Top = Top with { Width = w };
                    Right = Right with { Width = w };
                    Bottom = Bottom with { Width = w };
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(Width));
                }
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
            set
            {
                if (value.HasValue)
                {
                    var s = value.Value;
                    Left = Left with { Style = s };
                    Top = Top with { Style = s };
                    Right = Right with { Style = s };
                    Bottom = Bottom with { Style = s };
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(Style));
                }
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
            set
            {
                if (value.HasValue)
                {
                    var c = value.Value;
                    Left = Left with { Color = c };
                    Top = Top with { Color = c };
                    Right = Right with { Color = c };
                    Bottom = Bottom with { Color = c };
                }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(Color));
                }
            }
        }

        public HtmlBorder()
        {

        }

        public HtmlBorder(float width, HtmlBorderStyle? style = null, string? color = null)
            : this (width, style, HtmlColor.Parse(color))
        {
        }

        public HtmlBorder(float width, HtmlBorderStyle? style = null, HtmlColor? color = null)
            : this(new HtmlBorderSide(width, style ?? HtmlBorderStyle.Solid, color))
        {
        }

        public HtmlBorder(float width, HtmlColor color)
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
