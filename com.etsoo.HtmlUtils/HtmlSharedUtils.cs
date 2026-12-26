using AngleSharp.Css;
using AngleSharp.Css.Dom;
using AngleSharp.Css.Parser;
using AngleSharp.Css.Values;
using AngleSharp.Dom;
using AngleSharp.Dom.Geometry;
using AngleSharp.Html.Dom;
using AngleSharp.Text;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// HTML shared utils
    /// HTML共享的工具
    /// </summary>
    public static partial class HtmlSharedUtils
    {
        /// <summary>
        /// Default device height
        /// 默认设备高度
        /// </summary>
        public const int DefaultDeviceHeight = 1080;

        /// <summary>
        /// Default device width
        /// 默认设备宽度
        /// </summary>
        public const int DefaultDeviceWidth = 1920;

        /// <summary>
        /// Default font size
        /// 默认字体大小
        /// </summary>
        public const float DefaultFontSize = 16;

        /// <summary>
        /// Create render device
        /// 创建渲染设备
        /// </summary>
        /// <param name="width">Width</param>
        /// <param name="height">Height</param>
        /// <param name="fontSize">Default font size</param>
        /// <returns>Result</returns>
        public static DefaultRenderDevice CreateRenderDevice(int width = DefaultDeviceWidth, int height = DefaultDeviceHeight, double fontSize = DefaultFontSize)
        {
            return new DefaultRenderDevice
            {
                DeviceHeight = height,
                DeviceWidth = width,
                ViewPortHeight = height,
                ViewPortWidth = width,
                FontSize = fontSize
            };
        }

        private static readonly ConditionalWeakTable<IElement, HtmlBoundingRect> RectCache = [];

        /// <summary>
        /// Multiply two 2D CSS TransformMatrices (A * B)
        /// </summary>
        private static TransformMatrix Multiply(TransformMatrix a, TransformMatrix b)
        {
            var m1 = ToMatrix3x2(a);
            var m2 = ToMatrix3x2(b);

            // CSS transform: A B => column-vector A * B => row-vector m2 * m1
            var r = m2 * m1;

            // AngleSharp TransformMatrix 15-param constructor:
            // (m11, m12, m13, m21, m22, m23, m31, m32, m33, tx, ty, tz, px, py, pz)
            return new TransformMatrix(
                r.M11, r.M21, 0.0,
                r.M12, r.M22, 0.0,
                0.0, 0.0, 1.0,
                r.M31, r.M32, 0.0,
                0.0, 0.0, 0.0
            );
        }

        /// <summary>
        /// Convert AngleSharp TransformMatrix to System.Numerics.Matrix3x2
        /// </summary>
        private static Matrix3x2 ToMatrix3x2(TransformMatrix m)
        {
            return new Matrix3x2(
                (float)m.M11, (float)m.M21,
                (float)m.M12, (float)m.M22,
                (float)m.Tx, (float)m.Ty
            );
        }

        private static DomRect GetTransformedBounds(DomRect source, TransformMatrix matrix, Vector2? transformOrigin = null)
        {
            var x = source.X;
            var y = source.Y;
            var width = source.Width;
            var height = source.Height;

            // Default is '50% 50%' relative to the element
            var origin = transformOrigin ?? new Vector2((float)(width / 2), (float)(height / 2));

            // Convert local transform-origin to viewport coordinates
            var ox = x + origin.X;
            var oy = y + origin.Y;

            var points = new[]
            {
                Transform(x, y, matrix, ox, oy),
                Transform(x + width, y, matrix, ox, oy),
                Transform(x, y + height, matrix, ox, oy),
                Transform(x + width, y + height, matrix, ox, oy)
            };

            var minX = points.Min(p => p.X);
            var minY = points.Min(p => p.Y);
            var maxX = points.Max(p => p.X);
            var maxY = points.Max(p => p.Y);

            return new DomRect(
                minX,
                minY,
                maxX - minX,
                maxY - minY
            );
        }

        private static (double X, double Y) Transform(
            double x,
            double y,
            TransformMatrix m,
            double ox,
            double oy)
        {
            x -= ox;
            y -= oy;

            var tx = m.M11 * x + m.M12 * y + m.Tx;
            var ty = m.M21 * x + m.M22 * y + m.Ty;

            return (tx + ox, ty + oy);
        }

        private static (double position, double size) CalculateDimension(
            string cssSize,
            double? cssSizeValue,
            double? start,
            double? end,
            double parentSize,
            double? calculatedSize)
        {
            double position, size;

            if (string.IsNullOrEmpty(cssSize) || cssSize == CssKeywords.Auto)
            {
                if (start.HasValue && end.HasValue)
                {
                    position = start.Value;
                    size = parentSize - start.Value - end.Value;
                }
                else
                {
                    size = calculatedSize.GetValueOrDefault(parentSize);
                    position = start ?? (end.HasValue ? parentSize - end.Value - size : 0);
                }
            }
            else
            {
                size = cssSizeValue.GetValueOrDefault();
                position = start ?? (end.HasValue ? parentSize - end.Value - size : 0);
            }

            return (position, size);
        }

        /// <summary>
        /// Is static position
        /// 是否为静态位置
        /// </summary>
        /// <param name="position">CSS position value</param>
        /// <returns>Result</returns>
        public static bool IsStaticPosition(string? position)
        {
            return string.IsNullOrEmpty(position) || position == CssKeywords.Static;
        }

        /// <summary>
        /// Get renderer device
        /// 获取渲染设备
        /// </summary>
        /// <param name="element">Element</param>
        /// <returns>Result</returns>
        public static IRenderDevice? GetRenderDevice(this IElement element)
        {
            return element.Owner?.Context.GetService<IRenderDevice>();
        }

        /// <summary>
        /// Returns the element's rectangle in viewport coordinates
        /// 返回该元素在视口坐标系下的矩形
        /// </summary>
        /// <param name="element">Current element</param>
        /// <param name="isPx">Is pixel or not, make sure render device size is the same unit</param>
        /// <param name="style">Calculated style</param>
        /// <param name="calculatedWidth">Calculated width</param>
        /// <param name="calculatedHeight">Calculated height</param>
        /// <returns>Result</returns>
        public static HtmlBoundingRect GetBoundingRect(this IElement element, bool isPx, ICssStyleDeclaration? style = null, double? calculatedWidth = null, double? calculatedHeight = null)
        {
            if (RectCache.TryGetValue(element, out var cachedRect))
            {
                return cachedRect;
            }

            style ??= element.ComputeCurrentStyle();

            var position = style.GetPosition();

            var renderDevice = element.GetRenderDevice() ?? CreateRenderDevice();

            var fontSize = style.GetPixel(PropertyNames.FontSize) ?? renderDevice.FontSize;
            double pWidth, pHeight;

            if (position == CssKeywords.Fixed)
            {
                pWidth = renderDevice.RenderWidth;
                pHeight = renderDevice.RenderHeight;
            }
            else
            {
                var parent = element.ParentElement;

                var isStatic = IsStaticPosition(position);

                if (!isStatic && parent != null)
                {
                    // Find the nearest non-static positioned ancestor
                    do
                    {
                        var parentStyle = parent.GetStyle();
                        var parentPosition = parentStyle.GetPosition();
                        if (!IsStaticPosition(parentPosition))
                        {
                            break;
                        }
                        else
                        {
                            parent = parent.ParentElement;
                        }
                    } while (parent != null);
                }

                if (parent == null)
                {
                    // DocumentElement
                    pWidth = renderDevice.RenderWidth;
                    pHeight = renderDevice.RenderHeight;
                }
                else
                {
                    var parentRect = parent.GetBoundingRect(isPx);
                    pWidth = parentRect.Width;
                    pHeight = parentRect.Height;
                }
            }

            var pDimentions = new HtmlRenderDimensions(pWidth, pHeight, fontSize);

            var space = HtmlSpace.ParsePosition(style, pDimentions, isPx);

            var cssWidth = isPx ? style.GetPixel(PropertyNames.Width, pDimentions) : style.GetPoint(PropertyNames.Width, pDimentions);
            var cssHeight = isPx ? style.GetPixel(PropertyNames.Height, pDimentions, RenderMode.Vertical) : style.GetPoint(PropertyNames.Height, pDimentions, RenderMode.Vertical);

            var (x, width) = CalculateDimension(
                style.GetWidth(), cssWidth, space.Left, space.Right, pWidth, calculatedWidth);

            var (y, height) = CalculateDimension(
                style.GetHeight(), cssHeight, space.Top, space.Bottom, pHeight, calculatedHeight);

            var padding = HtmlSpace.ParsePadding(style, pDimentions, isPx);
            var margin = HtmlSpace.ParseMargin(style, pDimentions, isPx);

            var border = HtmlBorder.Parse(style, pDimentions, isPx);

            var boxSizing = style.GetBoxSizing();

            var actualWidth = width;
            var actualHeight = height;
            if (boxSizing != CssKeywords.BorderBox)
            {
                actualWidth += padding.Left.GetValueOrDefault() + padding.Right.GetValueOrDefault() + border.Left.Width + border.Right.Width;
                actualHeight += padding.Top.GetValueOrDefault() + padding.Bottom.GetValueOrDefault() + border.Top.Width + border.Bottom.Width;
            }

            var transform = style.GetTransform();

            var transforms = new List<ICssTransformFunctionValue>();
            DomRect? transformed = null;

            if (!string.IsNullOrEmpty(transform))
            {
                var source = new StringSource(transform);

                var dimensions = new HtmlRenderDimensions(actualWidth, actualHeight, fontSize);

                var transformOrigin = new Vector2((float)(actualWidth / 2), (float)(actualHeight / 2));

                var originValue = style.GetProperty(PropertyNames.TransformOrigin)?.RawValue;
                if (originValue is CssPoint2D origin)
                {
                    var ox = origin.X.GetSizeF(isPx, dimensions, RenderMode.Horizontal).GetValueOrDefault();
                    var oy = origin.Y.GetSizeF(isPx, dimensions, RenderMode.Vertical).GetValueOrDefault();
                    transformOrigin = new Vector2(ox, oy);
                }

                TransformMatrix? matrix = null;

                while (!source.IsDone)
                {
                    source.SkipSpaces();
                    var transformValue = source.ParseTransform();

                    if (transformValue == null)
                        break;

                    transforms.Add(transformValue);

                    var value = transformValue.ComputeMatrix(dimensions);

                    matrix = matrix == null ? value : Multiply(matrix, value);
                }

                if (matrix != null)
                {
                    transformed = GetTransformedBounds(new DomRect(x, y, actualWidth, actualHeight), matrix, transformOrigin);
                }
            }

            var rect = new HtmlBoundingRect
            {
                X = x,
                Y = y,
                Width = width,
                Height = height,
                ActualWidth = actualWidth,
                ActualHeight = actualHeight,

                Padding = padding,
                Margin = margin,

                Border = border,

                Transforms = [.. transforms],
                TransformedRect = transformed
            };

            RectCache.AddOrUpdate(element, rect);

            return rect;
        }

        /// <summary>
        /// Get color
        /// 获取颜色
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Color property name</param>
        /// <returns>Result</returns>
        public static HtmlColor? GetColor(this ICssStyleDeclaration css, string name)
        {
            return HtmlColor.Parse(css.GetPropertyValue(name));
        }

        /// <summary>
        /// Get double value
        /// 获取双精度值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <returns>Result</returns>
        public static double? GetDoubleValue(this ICssStyleDeclaration css, string name)
        {
            var value = css.GetProperty(name)?.RawValue;

            if (value is CssNumberValue n)
            {
                return n.Value;
            }

            return default;
        }

        /// <summary>
        /// Get float value
        /// 获取浮点值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <returns>Result</returns>
        public static float? GetFloatValue(this ICssStyleDeclaration css, string name)
        {
            var value = css.GetDoubleValue(name);
            if (value.HasValue)
            {
                return (float)value.Value;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get integer value
        /// 获取整数值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <returns>Result</returns>
        public static int? GetIntValue(this ICssStyleDeclaration css, string name)
        {
            var value = css.GetProperty(name)?.RawValue;

            if (value is CssIntegerValue n)
            {
                return n.IntValue;
            }

            return default;
        }

        /// <summary>
        /// Get pixel value
        /// For computed current style, the value is in px
        /// 获取像素值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <param name="renderDimensions">Render dimensions</param>
        /// <param name="mode">Render mode</param>
        /// <returns>Result</returns>
        public static double? GetPixel(this ICssStyleDeclaration css, string name, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            var value = css.GetProperty(name)?.RawValue;
            return value?.GetPixel(renderDimensions, mode);
        }

        public static float? GetPixelF(this ICssStyleDeclaration css, string name, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            var value = css.GetProperty(name)?.RawValue;
            return value?.GetPixelF(renderDimensions, mode);
        }

        /// <summary>
        /// Get pixel or point value
        /// For computed current style
        /// 获取像素值或者点值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <param name="isPx">Is pixel or not</param>
        /// <param name="renderDimensions">Render dimensions</param>
        /// <param name="mode">Render mode</param>
        /// <returns>Result</returns>
        public static float? GetSizeF(this ICssStyleDeclaration css, string name, bool isPx, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            var value = css.GetProperty(name)?.RawValue;
            return value?.GetSizeF(isPx, renderDimensions, mode);
        }

        public static float? GetSizeF(this ICssValue value, bool isPx, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            if (value is CssLengthValue l && (l.IsAbsolute || renderDimensions != null))
            {
                return (float)(isPx ? l.ToPixel(renderDimensions, mode) : l.To(CssLengthValue.Unit.Pt, renderDimensions, mode));
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get pixel value
        /// For computed current style, the value is in px
        /// 获取像素值
        /// </summary>
        /// <param name="value">Css value</param>
        /// <param name="renderDimensions">Render dimensions</param>
        /// <param name="mode">Render mode</param>
        /// <returns>Result</returns>
        public static double? GetPixel(this ICssValue value, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            if (value is CssLengthValue l && (l.IsAbsolute || renderDimensions != null))
            {
                return l.ToPixel(renderDimensions, mode);
            }
            else
            {
                return null;
            }
        }

        public static float? GetPixelF(this ICssValue value, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            if (value is CssLengthValue l && (l.IsAbsolute || renderDimensions != null))
            {
                return (float)l.ToPixel(renderDimensions, mode);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get point value
        /// 获取点值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <param name="renderDimensions">Render dimensions</param>
        /// <param name="mode">Render mode</param>
        /// <returns>Result</returns>
        public static double? GetPoint(this ICssStyleDeclaration css, string name, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            var value = css.GetProperty(name)?.RawValue;

            if (value is CssLengthValue l && (l.IsAbsolute || renderDimensions != null))
            {
                return l.To(CssLengthValue.Unit.Pt, renderDimensions, mode);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get float point value
        /// 获取浮点值
        /// </summary>
        /// <param name="css">Css declaration</param>
        /// <param name="name">Property name</param>
        /// <param name="renderDimensions">Render dimensions</param>
        /// <param name="mode">Render mode</param>
        /// <returns>Result</returns>
        public static float? GetPointF(this ICssStyleDeclaration css, string name, IRenderDimensions? renderDimensions = null, RenderMode mode = RenderMode.Horizontal)
        {
            var value = css.GetPoint(name, renderDimensions, mode);

            return value.HasValue ? (float)value.Value : null;
        }

        /// <summary>
        /// Get image size
        /// 获取图片尺寸
        /// </summary>
        /// <param name="image">Image</param>
        /// <returns>Result</returns>
        public static (float Width, float Height) GetSize(this IHtmlImageElement image)
        {
            // When image loaded successfully
            float width = image.DisplayWidth;
            float height = image.DisplayHeight;

            if (width == 0 || height == 0)
            {
                // CSS size
                var renderDevice = image.GetRenderDevice();
                var style = image.ComputeCurrentStyle();
                width = style.GetPixelF(PropertyNames.Width, renderDevice, RenderMode.Horizontal) ?? 0;
                height = style.GetPixelF(PropertyNames.Height, renderDevice, RenderMode.Horizontal) ?? 0;
            }

            return (width, height);
        }

        /// <summary>
        /// Remove all tags but keep its content
        /// 删除所有标签但是保留内容
        /// </summary>
        /// <param name="html">HTML string</param>
        /// <returns>Result</returns>
        public static string RemoveAllTags(string html)
        {
            return MyRegex2().Replace(html, string.Empty);
        }

        /// <summary>
        /// Remove line breaks
        /// 删除换行符
        /// </summary>
        /// <param name="input">Input string</param>
        /// <returns>Result</returns>
        public static string RemoveLineBreaks(string input)
        {
            return MyRegex3().Replace(input, string.Empty);
        }

        /// <summary>
        /// Remove script tags and its content
        /// 删除脚本标签和其内容
        /// </summary>
        /// <param name="html">HTML string</param>
        /// <returns>Result</returns>
        public static string RemoveScripts(string html)
        {
            return MyRegex().Replace(html, string.Empty);
        }

        /// <summary>
        /// Remove style tags and its content
        /// 删除样式标签和其内容
        /// </summary>
        /// <param name="html">HTML string</param>
        /// <returns>Result</returns>
        public static string RemoveStyles(string html)
        {
            return MyRegex1().Replace(html, string.Empty);
        }

        /// <summary>
        /// Get introduction
        /// 获取简介
        /// </summary>
        /// <param name="html">HTML string</param>
        /// <param name="maxChars">Max characters excluding lookupText length for the introduction</param>
        /// <param name="lookupText">Lookup text</param>
        /// <param name="isWord">Is English word style</param>
        /// <returns>Result</returns>
        public static string GetIntroduction(string html, int maxChars, string? lookupText = null, bool isWord = false)
        {
            // Remove scripts
            var scriptRemoved = RemoveScripts(html);

            // Remove styles
            var styleRemoved = RemoveStyles(scriptRemoved);

            // All tags
            var tagRemoved = RemoveAllTags(styleRemoved);

            // Remove line breaks
            var content = RemoveLineBreaks(tagRemoved);

            if (isWord)
            {
                // Add blanks
                content = MyRegex4().Replace(content, " ");
            }

            // Remove trailing blanks
            content = content.Trim();

            // Len
            var len = content.Length;

            // Auto increase
            if (lookupText != null)
            {
                maxChars += lookupText.Length;
            }

            if (maxChars >= len)
            {
                return content;
            }

            // Index
            var index = string.IsNullOrEmpty(lookupText) ? -1 : content.IndexOf(lookupText);
            int left, right;

            if (index == -1)
            {
                left = 0;
                right = maxChars;
            }
            else
            {
                left = index - (maxChars - lookupText!.Length) / 2;
                if (left < 0) left = 0;

                right = left+ maxChars;
                if (right > len) right = len;
            }

            if (isWord)
            {
                // Adjust right index for word case
                var wordIndex = content.IndexOf(" ", right - 1);
                if (wordIndex == -1)
                {
                    if (len - right < 10) right = len;
                }
                else
                {
                    right = wordIndex;
                }
            }

            var part = content[left..right];
            return (left > 0 ? "..." : string.Empty) + part + (right < len ? "..." : string.Empty);
        }

        /// <summary>
        /// Manipulate HTML elements
        /// 操作HTML元素
        /// </summary>
        /// <param name="document">HTML Document</param>
        /// <param name="selector">Selector</param>
        /// <param name="action">Action</param>
        /// <returns>Document</returns>
        public static Task ManipulateElementsAsync(this IDocument document, string selector, Func<IHtmlElement, Task> action)
        {
            return ManipulateElementsAsync<IHtmlElement>(document, selector, action);
        }

        /// <summary>
        /// Manipulate HTML elements
        /// 操作HTML元素
        /// </summary>
        /// <param name="document">HTML Document</param>
        /// <param name="selector">Selector</param>
        /// <param name="action">Action</param>
        /// <returns>Document</returns>
        public static async Task ManipulateElementsAsync<T>(this IDocument document, string selector, Func<T, Task> action)
            where T : IHtmlElement
        {
            var elements = document.QuerySelectorAll<T>(selector);
            foreach (var element in elements)
            {
                await action(element);
            }
        }

        /// <summary>
        /// Parse table data
        /// 解析表格数据
        /// </summary>
        /// <typeparam name="T">Row data</typeparam>
        /// <param name="document">HTML Document</param>
        /// <param name="selector">Selector</param>
        /// <param name="creator">Row data creator</param>
        /// <param name="titleRowIndex">Title row index, -1 means no titles</param>
        /// <returns>Parsed data and continue or not</returns>
        public static List<T> ParseTable<T>(this IDocument document, string selector, Func<List<string>?, List<string>, int, (T?, bool)> creator, int titleRowIndex = 0)
        {
            var items = new List<T>();

            var element = document.QuerySelector(selector);

            var startIndex = titleRowIndex + 1;
            if (element is IHtmlTableElement table && table.Rows.Length > startIndex)
            {
                var titles = titleRowIndex < 0 ? null : table.Rows[titleRowIndex].Cells.Select(cell => cell.Text().Trim()).ToList();
                for (var i = startIndex; i < table.Rows.Length; i++)
                {
                    // Row data
                    var data = table.Rows[i].Cells.Select(cell => cell.Text().Trim()).ToList();

                    // Create item
                    // Also could break when pass the index
                    var (item, continueProcess) = creator(titles, data, i - startIndex);

                    // Add to the collection
                    if (item != null)
                        items.Add(item);

                    // Break
                    if (!continueProcess) break;
                }
            }

            return items;
        }

        [GeneratedRegex("<script.*?</script>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
        private static partial Regex MyRegex();

        [GeneratedRegex("<style.*?</style>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
        private static partial Regex MyRegex1();

        [GeneratedRegex("<.*?>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
        private static partial Regex MyRegex2();

        [GeneratedRegex("\r\n?|\n", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
        private static partial Regex MyRegex3();

        [GeneratedRegex("(?<=[.\\?!])(?=[^\\s])")]
        private static partial Regex MyRegex4();
    }
}
