using AngleSharp.Css;
using AngleSharp.Css.Dom;
using AngleSharp.Css.Values;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// Border Radius
    /// </summary>
    public readonly record struct HtmlBorderRadius(HtmlVector2 TopLeft, HtmlVector2 TopRight, HtmlVector2 BottomLeft, HtmlVector2 BottomRight)
    {
        private static HtmlVector2? ParsePoint(ICssStyleDeclaration style, IRenderDimensions dimensions, string name, bool isPx)
        {
            var raw = style.GetProperty(name)?.RawValue;
            if (raw is CssRadiusValue<ICssValue> pt)
            {
                var rx = pt.Width.GetSizeF(isPx, dimensions, RenderMode.Horizontal);
                var ry = pt.Height.GetSizeF(isPx, dimensions, RenderMode.Vertical);

                if (rx.HasValue || ry.HasValue)
                {
                    return new HtmlVector2(rx.GetValueOrDefault(), ry.GetValueOrDefault());
                }
            }

            return null;
        }

        public static HtmlBorderRadius? Parse(ICssStyleDeclaration style, IRenderDimensions dimensions, bool isPx = true)
        {
            var topLeft = ParsePoint(style, dimensions, PropertyNames.BorderTopLeftRadius, isPx);
            var topRight = ParsePoint(style, dimensions, PropertyNames.BorderTopRightRadius, isPx);
            var bottomLeft = ParsePoint(style, dimensions, PropertyNames.BorderBottomLeftRadius, isPx);
            var bottomRight = ParsePoint(style, dimensions, PropertyNames.BorderBottomRightRadius, isPx);

            if(topLeft == null && topRight == null && bottomLeft == null && bottomRight == null)
            {
                return null;
            }
            else
            {
                var zero = new HtmlVector2(0);
                return new HtmlBorderRadius(topLeft ?? zero, topRight ?? zero, bottomLeft ?? zero, bottomRight ?? zero);
            }
        }

        public HtmlBorderRadius(float width)
            : this(new HtmlVector2(width), new HtmlVector2(width), new HtmlVector2(width), new HtmlVector2(width))
        {
        }

        /// <summary>
        /// Same size value
        /// </summary>
        public float? Size => TopLeft.Equals(TopRight) && TopRight.Equals(BottomLeft) && BottomLeft.Equals(BottomRight) ? TopLeft.X : null;
    }
}
