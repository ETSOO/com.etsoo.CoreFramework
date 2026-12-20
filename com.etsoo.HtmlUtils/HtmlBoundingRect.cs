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
        public double ActualWidth { get; set; }
        public double ActualHeight { get; set; }
        public HtmlSpace Padding { get; set; }
        public HtmlSpace Margin { get; set; }
        public required HtmlBorder Border { get; set; }

        public ICssTransformFunctionValue[]? Transforms { get; set; }
        public DomRect? TransformedRect { get; set; }
    }
}
