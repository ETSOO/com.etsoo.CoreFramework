using AngleSharp.Css;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// Represents the render settings for an element, used to calculate relative sizes (E.G. %, rem)
    /// 表示元素的渲染设置，用于计算相对尺寸（例如 %、rem）
    /// </summary>
    public readonly record struct HtmlRenderDimensions(
        double RenderWidth,
        double RenderHeight,
        double FontSize
    ) : IRenderDimensions;
}