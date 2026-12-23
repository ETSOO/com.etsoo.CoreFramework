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
    public record struct HtmlSpace(float? Left, float? Top, float? Right, float? Bottom)
    {
        static private HtmlSpace Parse(ICssStyleDeclaration style, IRenderDimensions dimensions, (string main, string left, string top, string right, string bottom) names)
        {
            var (main, left, top, right, bottom) = names;
            var cssMain = string.IsNullOrEmpty(main) ? null : style.GetPixelF(main, dimensions);
            if (cssMain.HasValue)
            {
                return new HtmlSpace(cssMain);
            }
            else
            {
                var cssLeft = style.GetPixelF(left, dimensions);
                var cssTop = style.GetPixelF(top, dimensions, RenderMode.Vertical);
                var cssRight = style.GetPixelF(right, dimensions);
                var cssBottom = style.GetPixelF(bottom, dimensions, RenderMode.Vertical);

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

        public HtmlSpace(float? value = null)
            : this(value, value, value, value)
        {
        }

        public HtmlSpace(float horizontal, float vertical)
            : this(horizontal, vertical, horizontal, vertical)
        {
        }
    }
}
