using AngleSharp.Css;
using AngleSharp.Css.Dom;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// HTML space, for pading and margin
    /// </summary>
    /// <param name="Left">Left</param>
    /// <param name="Top">Top</param>
    /// <param name="Right">Right</param>
    /// <param name="Bottom">Bottom</param>
    public readonly record struct HtmlSpace(double? Left, double? Top, double? Right, double? Bottom)
    {
        static private HtmlSpace Parse(ICssStyleDeclaration style, IRenderDimensions dimensions, (string main, string left, string top, string right, string bottom) names)
        {
            var (main, left, top, right, bottom) = names;
            var cssMain = string.IsNullOrEmpty(main) ? null : style.GetPixel(main, dimensions);
            if (cssMain.HasValue)
            {
                return new HtmlSpace(cssMain);
            }
            else
            {
                var cssLeft = style.GetPixel(left, dimensions);
                var cssTop = style.GetPixel(top, dimensions, RenderMode.Vertical);
                var cssRight = style.GetPixel(right, dimensions);
                var cssBottom = style.GetPixel(bottom, dimensions, RenderMode.Vertical);

                return new HtmlSpace(cssLeft, cssTop, cssRight, cssBottom);
            }
        }

        /// <summary>
        /// Parse position
        /// </summary>
        /// <param name="style">Style from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <returns>Result</returns>
        public static HtmlSpace ParsePosition(ICssStyleDeclaration style, IRenderDimensions dimensions)
        {
            return Parse(style, dimensions, (string.Empty, PropertyNames.Left, PropertyNames.Top, PropertyNames.Right, PropertyNames.Bottom));
        }

        /// <summary>
        /// Parse margin
        /// </summary>
        /// <param name="style">Style from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <returns>Result</returns>
        public static HtmlSpace ParseMargin(ICssStyleDeclaration style, IRenderDimensions dimensions)
        {
            return Parse(style, dimensions, (PropertyNames.Margin, PropertyNames.MarginLeft, PropertyNames.MarginTop, PropertyNames.MarginRight, PropertyNames.MarginBottom));
        }

        /// <summary>
        /// Parse padding
        /// </summary>
        /// <param name="style">Style from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <returns>Result</returns>
        public static HtmlSpace ParsePadding(ICssStyleDeclaration style, IRenderDimensions dimensions)
        {
            return Parse(style, dimensions, (PropertyNames.Padding, PropertyNames.PaddingLeft, PropertyNames.PaddingTop, PropertyNames.PaddingRight, PropertyNames.PaddingBottom));
        }

        public HtmlSpace(double? value = null)
            : this(value, value, value, value)
        {
        }

        public HtmlSpace(double horizontal, double vertical)
            : this(horizontal, vertical, horizontal, vertical)
        {
        }
    }
}
