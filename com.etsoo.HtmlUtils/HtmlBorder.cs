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
        string? Color = null)
    {
        public static HtmlBorderSide None => new(0, HtmlBorderStyle.None);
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
                return new HtmlBorderSide(borderWidth.GetValueOrDefault(1), borderStyle.GetValueOrDefault(), borderColor);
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

            return new HtmlBorder
            {
                Left = borderLeft ?? HtmlBorderSide.None,
                Top = borderTop ?? HtmlBorderSide.None,
                Right = borderRight ?? HtmlBorderSide.None,
                Bottom = borderBottom ?? HtmlBorderSide.None
            };
        }

        public HtmlBorderSide Left { get; init; }

        public HtmlBorderSide Top { get; init; }

        public HtmlBorderSide Right { get; init; }

        public HtmlBorderSide Bottom { get; init; }

        public HtmlBorder()
        {

        }

        public HtmlBorder(double width, HtmlBorderStyle? style = null, string? color = null)
            : this (new HtmlBorderSide(width, style ?? HtmlBorderStyle.Solid, color ?? "#000"))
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
