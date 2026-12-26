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
        static private HtmlSpace Parse(ICssStyleDeclaration style, IRenderDimensions dimensions, (string main, string left, string top, string right, string bottom) names, bool isPx)
        {
            var (main, left, top, right, bottom) = names;
            var cssMain = string.IsNullOrEmpty(main) ? null : style.GetSizeF(main, isPx, dimensions);
            if (cssMain.HasValue)
            {
                return new HtmlSpace(cssMain);
            }
            else
            {
                var cssLeft = style.GetSizeF(left, isPx, dimensions);
                var cssTop = style.GetSizeF(top, isPx, dimensions, RenderMode.Vertical);
                var cssRight = style.GetSizeF(right, isPx, dimensions);
                var cssBottom = style.GetSizeF(bottom, isPx, dimensions, RenderMode.Vertical);

                return new HtmlSpace(cssLeft, cssTop, cssRight, cssBottom);
            }
        }

        /// <summary>
        /// Is all parts are null or not
        /// </summary>
        public readonly bool IsEmpty => Left == null && Top == null && Right == null && Bottom == null;

        /// <summary>
        /// Parse position
        /// </summary>
        /// <param name="style">Style from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <param name="isPx">Unit is pixel</param>
        /// <returns>Result</returns>
        public static HtmlSpace ParsePosition(ICssStyleDeclaration style, IRenderDimensions dimensions, bool isPx = true)
        {
            return Parse(style, dimensions, (string.Empty, PropertyNames.Left, PropertyNames.Top, PropertyNames.Right, PropertyNames.Bottom), isPx);
        }

        /// <summary>
        /// Parse margin
        /// </summary>
        /// <param name="style">Style from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <param name="isPx">Unit is pixel</param>
        /// <returns>Result</returns>
        public static HtmlSpace ParseMargin(ICssStyleDeclaration style, IRenderDimensions dimensions, bool isPx = true)
        {
            return Parse(style, dimensions, (PropertyNames.Margin, PropertyNames.MarginLeft, PropertyNames.MarginTop, PropertyNames.MarginRight, PropertyNames.MarginBottom), isPx);
        }

        /// <summary>
        /// Parse padding
        /// </summary>
        /// <param name="style">Style from ComputeCurrentStyle</param>
        /// <param name="dimensions">Dimensions</param>
        /// <param name="isPx">Unit is pixel</param>
        /// <returns>Result</returns>
        public static HtmlSpace ParsePadding(ICssStyleDeclaration style, IRenderDimensions dimensions, bool isPx = true)
        {
            return Parse(style, dimensions, (PropertyNames.Padding, PropertyNames.PaddingLeft, PropertyNames.PaddingTop, PropertyNames.PaddingRight, PropertyNames.PaddingBottom), isPx);
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="value">Same space</param>
        public HtmlSpace(float? value = null)
            : this(value, value, value, value)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="vertical">Vertical space</param>
        /// <param name="horizontal">Horizontal space</param>
        public HtmlSpace(float vertical, float horizontal)
            : this(horizontal, vertical, horizontal, vertical)
        {
        }
    }
}
