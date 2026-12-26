using AngleSharp.Css.Values;
using AngleSharp.Dom.Geometry;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// HTML element bounding rect and size data in pixel
    /// HTML 元素边界矩形及以像素为单位的尺寸数据
    /// </summary>
    public class HtmlBoundingRect : DomRect
    {
        public float? FontSize { get; init; }
        public HtmlSpace Padding { get; init; }
        public HtmlSpace Margin { get; init; }
        public required HtmlBorder Border { get; init; }

        public ICssTransformFunctionValue[]? Transforms { get; init; }
        public DomRect? TransformedRect { get; init; }
    }
}
