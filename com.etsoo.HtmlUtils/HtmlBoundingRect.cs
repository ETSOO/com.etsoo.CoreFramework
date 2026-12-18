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
        public double PaddingLeft { get; set; }
        public double PaddingTop { get; set; }
        public double PaddingRight { get; set; }
        public double PaddingBottom { get; set; }
        public double BorderLeft { get; set; }
        public double BorderTop { get; set; }
        public double BorderRight { get; set; }
        public double BorderBottom { get; set; }
        public double MarginLeft { get; set; }
        public double MarginTop { get; set; }
        public double MarginRight { get; set; }
        public double MarginBottom { get; set; }
        public DomRect? TransformedRect { get; set; }
    }
}
