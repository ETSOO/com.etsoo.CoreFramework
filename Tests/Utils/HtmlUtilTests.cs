using AngleSharp;
using AngleSharp.Css;
using AngleSharp.Css.Dom;
using AngleSharp.Dom;
using AngleSharp.Html.Dom;
using com.etsoo.HtmlIO;
using com.etsoo.HtmlUtils;
using com.etsoo.Utils;

namespace Tests.Utils
{
    [TestClass]
    public class HtmlUtilTests
    {
        [TestMethod]
        public async Task ManipulateElementsAsyncTests()
        {
            var html = """<p><span class="eo-lock" contenteditable="false">Lock 1</span></p><p><span class="eo-lock" contenteditable="false">Lock 2</span></p>""";
            var htmlUpdated = """<p><span class="eo-lock" contenteditable="false">Lock 1</span></p><p><span class="eo-lock" contenteditable="false">Lock updated</span></p>""";
            await using var stream = SharedUtils.GetStream(html);
            var count = 0;
            var doc = await HtmlParserExtended.CreateAsync(stream);
            await doc.ManipulateElementsAsync("span.eo-lock", async (IHtmlElement element) =>
            {
                if (element.TextContent == "Lock 2") element.TextContent = "Lock updated";
                count++;
                await Task.CompletedTask;
            });
            Assert.AreEqual(2, count);
            Assert.AreEqual(htmlUpdated, doc.Body?.InnerHtml);
        }

        [TestMethod]
        public async Task ManipulateElementsAsyncGenericTests()
        {
            var html = """<p><span class="eo-lock" contenteditable="false">Lock 1</span></p><p><span class="eo-lock" contenteditable="false">Lock 2</span></p>""";
            var htmlUpdated = """<p><span class="eo-lock" contenteditable="false">Lock 1</span></p><p><span class="eo-lock" contenteditable="false">Lock updated</span></p>""";
            await using var stream = SharedUtils.GetStream(html);
            var count = 0;
            var doc = await HtmlParserExtended.CreateAsync(stream);
            await doc.ManipulateElementsAsync<IHtmlSpanElement>("span.eo-lock", async (element) =>
            {
                if (element.TextContent == "Lock 2") element.TextContent = "Lock updated";
                count++;
                await Task.CompletedTask;
            });
            Assert.AreEqual(2, count);
            Assert.AreEqual(htmlUpdated, doc.Body?.InnerHtml);
        }

        [TestMethod]
        public async Task ExternalLinkLoadTests()
        {
            var html = """<html><head><title>External Link Test</title><link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous" /></head><body><h1>Hello, world!</h1></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var doc = await HtmlParserExtended.CreateWithCssAndDownloadAsync(stream, "", (evt) =>
            {
                Assert.IsTrue(evt.Response?.Address.Href.Contains("bootstrap.min.css") ?? false);
                return Task.CompletedTask;
            });
            await doc.WaitForReadyAsync();
            var downloads = doc.GetDownloads();
            var link = doc.Head?.GetElementsByTagName("link").First() as IHtmlLinkElement;
            var h1 = doc.GetElementsByTagName("h1").First() as IHtmlHeadingElement;
            Assert.IsNotNull(h1);
            var h1Style = h1.ComputeCurrentStyle();
            Assert.AreEqual(1, doc.StyleSheets.Length);
            Assert.AreEqual(1, downloads.Count());
            Assert.IsGreaterThanOrEqualTo(10, h1Style.Length);
            Assert.AreEqual("External Link Test", doc.Title);
            Assert.IsNotNull(link);
            Assert.IsNotNull(h1);
        }

        [TestMethod]
        public async Task ExternalLocalLinkLoadTests()
        {
            var html = """<html><head><link href="file:///D:/Etsoo/com.etsoo.EasyPdf/com.etsoo.EasyPdf.Tests/Resources/html/etsoo.css" rel="stylesheet" /></head><body></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var doc = await HtmlParserExtended.CreateWithCssAndDownloadAsync(stream);
            await doc.WaitForReadyAsync();
            var downloads = doc.GetDownloads();
            var docStyle = doc.DocumentElement.ComputeCurrentStyle();
            Assert.AreEqual(1, doc.StyleSheets.Length);
            Assert.AreEqual(1, downloads.Count());
            Assert.IsGreaterThanOrEqualTo(10, docStyle.Length);
        }

        [TestMethod]
        public async Task ExternalLocalAboutLinkLoadTests()
        {
            var html = """<html><head><link href="etsoo.css" rel="stylesheet" /></head><body><img src="etsoo.png"/></body></html>""";
            await using var stream = SharedUtils.GetStream(html);

            var downloaded = 0;
            var doc = await HtmlParserExtended.CreateWithCssAndDownloadAsync(stream, "D:\\Etsoo\\com.etsoo.EasyPdf\\com.etsoo.EasyPdf.Tests\\Resources\\html\\", async (evt) =>
            {
                if (evt.Response == null) return;
                downloaded++;
            });

            doc.Context.GetDownloads<IHtmlImageElement>();

            await doc.WaitForReadyAsync();

            var downloads = doc.GetDownloads();
            var docStyle = doc.DocumentElement.ComputeCurrentStyle();
            Assert.AreEqual(1, doc.StyleSheets.Length);
            Assert.AreEqual(1, downloads.Count());
            Assert.IsGreaterThanOrEqualTo(10, docStyle.Length);

            var img = doc.GetElementsByTagName("img")[0] as IHtmlImageElement;

            var url = img?.GetImageSource()?.Url;
            Assert.IsNotNull(url);

            await img!.LoadAsync(url);

            Assert.AreEqual(2, downloaded);
        }

        [TestMethod]
        public async Task LoadExternalUrlTests()
        {
            var doc = await HtmlParserExtended.CreateAsync("https://www.etsoo.com/");
            Assert.AreEqual("text/html", doc.ContentType);
            Assert.IsTrue(doc.Title?.Contains("亿速") ?? false);
        }

        [TestMethod]
        public void GetIntroduction_NoLookupText_ReturnsIntroductionWithinMaxChars()
        {
            // Arrange
            string html = "<script>var a = 1;</script><p>This is a sample HTML string.</p><p>It contains some content.</p><style>body{}</style>";
            ushort maxChars = 55;

            // Act
            string introduction = HtmlSharedUtils.GetIntroduction(html, maxChars, null, true);

            // Assert
            Assert.AreEqual("This is a sample HTML string. It contains some content.", introduction);
        }

        [TestMethod]
        public void GetIntroduction_NoLookupText_ContentExceedsMaxChars_ReturnsTrimmedIntroduction()
        {
            // Arrange
            string html = "<p>This is a sample HTML string.</p><p>It contains some content.</p>";
            ushort maxChars = 10;

            // Act
            string introduction = HtmlSharedUtils.GetIntroduction(html, maxChars, null, true);

            // Assert
            Assert.AreEqual("This is a...", introduction);
        }

        [TestMethod]
        public void GetIntroduction_LookupTextFound_LessCharsThanMaxChars_ReturnsLookupText()
        {
            // Arrange
            string html = "<p>This is a sample HTML string.</p><p>It contains some content.</p>";
            ushort maxChars = 12;
            string lookupText = "is a";

            // Act
            string introduction = HtmlSharedUtils.GetIntroduction(html, maxChars, lookupText, true);

            // Assert
            Assert.AreEqual("This is a sample...", introduction);
        }

        [TestMethod]
        public void GetIntroduction_LookupTextFound_MoreCharsThanMaxChars_ReturnsLookupText()
        {
            // Arrange
            string html = "<p>This is a sample HTML string.</p><p>It contains some content.</p>";
            ushort maxChars = 10;
            string lookupText = "sample";

            // Act
            string introduction = HtmlSharedUtils.GetIntroduction(html, maxChars, lookupText, true);

            // Assert
            Assert.AreEqual("...is a sample HTML...", introduction);
        }

        [TestMethod]
        public void GetIntroductionChinese_LookupTextFound_MoreCharsThanMaxChars_ReturnsLookupText()
        {
            // Arrange
            string html = "<p>这是样本HTML字符串。</p><p>考虑字符串合并</p>";
            ushort maxChars = 8;
            string lookupText = "样本";

            // Act
            string introduction = HtmlSharedUtils.GetIntroduction(html, maxChars, lookupText);

            // Assert
            Assert.AreEqual("这是样本HTML字符...", introduction);
        }

        [TestMethod]
        public void GetIntroduction_RealCase_ReturnsLookupText()
        {
            // Arrange
            string html = """服务器地址：qd.etsoo.com<p>服务器用户名：administrator</p><p>服务器密码：<span class="eo-lock" contenteditable="false">$EL~10364A37B087CE71093647B200C6031415F9CF6A45F8E2C1AFFCD64D34C3CDADA7+CslGCkWvYrnoNBllHqBpw==</span></p>""";
            ushort maxChars = 20;
            string lookupText = "$EL~10364A37B087CE71093647B200C6031415F9CF6A45F8E2C1AFFCD64D34C3CDADA7+CslGCkWvYrnoNBllHqBpw==";

            // Act
            string introduction = HtmlSharedUtils.GetIntroduction(html, maxChars, lookupText);

            // Assert
            Assert.AreEqual("...ator服务器密码：$EL~10364A37B087CE71093647B200C6031415F9CF6A45F8E2C1AFFCD64D34C3CDADA7+CslGCkWvYrnoNBllHqBpw==", introduction);
        }

        [TestMethod]
        public async Task GetStyleSizeTests()
        {
            var html = """<html><body><img src="a.jpg" style="position: absolute; width: 10%; height: 20%"/><p><img src="b.png" height="240" style="width: 120px"/><img src="c.bmp" width="200" style="height: 100pt;"/></p></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var sizes = new List<HtmlBoundingRect>();
            var doc = await HtmlParserExtended.CreateWithCssAsync(stream);

            await doc.ManipulateElementsAsync<IHtmlImageElement>("img", async (img) =>
            {
                var imgRect = img.GetBoundingRect(true);
                sizes.Add(imgRect);

                await Task.CompletedTask;
            });

            var width = HtmlSharedUtils.DefaultDeviceWidth;
            var height = HtmlSharedUtils.DefaultDeviceHeight;

            Assert.HasCount(3, sizes);
            Assert.AreEqual(width * 0.1, sizes[0].Width);
            Assert.AreEqual(height * 0.2, sizes[0].Height);
            Assert.AreEqual(120, sizes[1].Width);
            Assert.AreEqual(240, sizes[1].Height);
            Assert.AreEqual(200, sizes[2].Width);
            Assert.AreEqual(133.33, Math.Round(sizes[2].Height, 2));
        }

        [TestMethod]
        public async Task TransformTests()
        {
            var html = """<html><head><style>.watermark{position: fixed; right: 8%; top: 70%; transform: translateY(-70%) rotate(-45deg);}</style></head><body><div class="watermark">ETSOO &#174; (亿速思维 &#174;) 2026</div></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var doc = await HtmlParserExtended.CreateWithCssAsync(stream);

            var div = doc.GetElementsByTagName("div")[0] as IHtmlDivElement;
            Assert.IsNotNull(div);

            var rect = div.GetBoundingRect(true, null, 80, 20);
            var rect1 = rect.TransformedRect;
            Assert.IsNotNull(rect1);
            Assert.AreEqual(2, rect.Transforms?.Length);

            Assert.AreEqual(1686.4, rect.X.Round());
            Assert.AreEqual(756, rect.Y.Round());
            Assert.AreEqual(80, rect.Width);
            Assert.AreEqual(20, rect.Height);

            Assert.AreEqual(1691.04, rect1.X.Round());
            Assert.AreEqual(716.64, rect1.Y.Round());
            Assert.AreEqual(70.71, rect1.Width.Round());
            Assert.AreEqual(70.71, rect1.Height.Round());
        }

        [TestMethod]
        public async Task DefaultValueTests()
        {
            var html = """<html><body><p>Hello</p><h1>H1</h1><h3>H3</h3><h5>H5</h5><hr/></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var doc = await HtmlParserExtended.CreateWithCssAsync(stream);

            var device = doc.DocumentElement.GetRenderDevice()!;

            var body = doc.GetElementsByTagName("body")[0];
            var bodyStyle = body.ComputeCurrentStyle();
            Assert.AreEqual("block", bodyStyle.GetDisplay());
            Assert.AreEqual("8px", bodyStyle.GetMarginTop());

            var p = doc.GetElementsByTagName("p")[0];
            var pStyle = p.ComputeCurrentStyle();
            var pMargin = pStyle.GetPixel(PropertyNames.MarginTop);
            var pMarginP = pStyle.GetSizeF(PropertyNames.MarginTop, false);
            Assert.AreEqual(device.FontSize, pMargin);
            Assert.AreEqual((float)(device.FontSize * 0.75), pMarginP);

            var h1 = doc.GetElementsByTagName("h1")[0];
            var h1Style = h1.ComputeCurrentStyle();
            var h1FontSize = h1Style.GetPixel(PropertyNames.FontSize);
            var h1Margin = h1Style.GetPixel(PropertyNames.MarginTop);
            Assert.AreEqual(device.FontSize * 2, h1FontSize);
            Assert.AreEqual(h1FontSize * 0.67, h1Margin);

            var h3 = doc.GetElementsByTagName("h3")[0];
            var h3Style = h3.ComputeCurrentStyle();

            var h3Rect = h3.GetBoundingRect(true);
            Assert.IsTrue(h3Rect.Padding.IsEmpty);

            // Default values
            // https://github.com/AngleSharp/AngleSharp.Css/blob/main/src/AngleSharp.Css/CssDefaultStyleSheetProvider.cs
            var h3FontSize = h3Style.GetPixel(PropertyNames.FontSize).GetValueOrDefault().Round();
            var h3Margin = h3Style.GetPixel(PropertyNames.MarginTop)?.Round();
            Assert.AreEqual(device.FontSize * 1.17, h3FontSize);
            Assert.AreEqual(h3FontSize, Math.Round(h3Rect.FontSize.GetValueOrDefault(), 2));
            Assert.AreEqual((h3FontSize * 0.83).Round(), h3Margin);
            Assert.AreEqual(h3Margin, Math.Round(h3Rect.Margin.Top.GetValueOrDefault(), 2));

            var h5 = doc.GetElementsByTagName("h5")[0];
            var h5Style = h5.ComputeCurrentStyle();
            var h5FontSize = h5Style.GetPixel(PropertyNames.FontSize).GetValueOrDefault().Round();
            var h5Margin = h5Style.GetPixel(PropertyNames.MarginTop).GetValueOrDefault().Round();
            Assert.AreEqual((device.FontSize * 0.83).Round(), h5FontSize);
            Assert.AreEqual((h5FontSize * 1.5).Round(), h5Margin);

            var hr = doc.GetElementsByTagName("hr")[0];
            var hrStyle = hr.ComputeCurrentStyle();
            var hrMargin = hrStyle.GetPixel(PropertyNames.MarginTop);
            Assert.AreEqual(device.FontSize * 0.5, hrMargin);
        }

        [TestMethod]
        public async Task BorderTests()
        {
            var html = """<html><head><style>.watermark{border-left-width: 2px; border: 1px solid #ff0000; border-top: 3pt; border-radius: 4px}</style></head><body><div class="watermark">ETSOO &#174; (亿速思维 &#174;) 2026</div></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var doc = await HtmlParserExtended.CreateWithCssAsync(stream);

            var div = doc.GetElementsByTagName("div")[0] as IHtmlDivElement;
            Assert.IsNotNull(div);

            var style = div.ComputeCurrentStyle();
            var border = HtmlBorder.Parse(style, new HtmlRenderDimensions(HtmlSharedUtils.DefaultDeviceWidth, HtmlSharedUtils.DefaultDeviceHeight, HtmlSharedUtils.DefaultFontSize));

            Assert.AreEqual(1, border.Left.Width);
            Assert.AreEqual(4, border.Top.Width);
            Assert.IsTrue(border.HasBorder);
            Assert.IsFalse(border.SameStyle);
            Assert.AreEqual(4, border.Radius?.TopLeft.X);
            Assert.AreEqual(4, border.Radius?.Size);

            var borderPT = HtmlBorder.Parse(style, new HtmlRenderDimensions(HtmlSharedUtils.DefaultDeviceWidth, HtmlSharedUtils.DefaultDeviceHeight, HtmlSharedUtils.DefaultFontSize), false);
            Assert.AreEqual(3, borderPT.Top.Width);
            Assert.AreEqual(3, borderPT.Radius?.TopLeft.X);
        }

        [TestMethod]
        public async Task SizeUnitTests()
        {
            var html = """<html><head><style>body {margin: 0; padding: 0; font-size: 12pt;} img { width: 10%; height: 50em; opacity: 0.85;}</style></head><body><p><img src="a.jpg"/></p></body></html>""";
            await using var stream = SharedUtils.GetStream(html);
            var doc = await HtmlParserExtended.CreateWithCssAsync(stream);
            var img = doc.GetElementsByTagName("img").First() as IHtmlImageElement;
            Assert.IsNotNull(img);

            var rect = img.GetBoundingRect(true);
            var css = img.ComputeStyle();
            var width = HtmlSharedUtils.DefaultDeviceWidth;
            Assert.AreEqual(0.85f, css.GetFloatValue(PropertyNames.Opacity));
            Assert.AreEqual($"10%", css.GetPropertyValue("width"));
            Assert.AreEqual(width * 0.1, rect.Width);
            Assert.AreEqual("800px", css.GetPropertyValue("height"));
            Assert.AreEqual(800, css.GetPixel(PropertyNames.Height));
            Assert.AreEqual(600, css.GetPoint(PropertyNames.Height));
            Assert.AreEqual("16px", css.GetPropertyValue(PropertyNames.FontSize));
        }

        [TestMethod]
        public void HtmlColor_ToString_FormatsCssColors()
        {
            Assert.AreEqual("#000", HtmlColor.Black.ToString());
            Assert.AreEqual("#123456", new HtmlColor(0x12, 0x34, 0x56).ToString());
            Assert.AreEqual("rgb(255, 0, 0)", HtmlColor.Red.ToRgbString());
            Assert.AreEqual("rgba(255, 0, 0, 0.5)", new HtmlColor(255, 0, 0, 0.5f).ToRgbaString());
            Assert.AreEqual("#FF000080", new HtmlColor(255, 0, 0, 0.5f).ToString());
        }

        [TestMethod]
        public void ClearTagsTests()
        {
            var html = " Hello, world! ";
            var result = HtmlIOUtils.ClearTags(html);
            Assert.AreEqual("<p>Hello, world!</p>", result);
        }

        [TestMethod]
        public void ClearTagsAddBlockTests()
        {
            var html = " <b>Hello, world! </b><p>Facilities Offered:</p><hr>";
            var result = HtmlIOUtils.ClearTags(html);
            Assert.AreEqual("<p><b>Hello, world! </b></p><p>Facilities Offered:</p><hr>", result);
        }

        [TestMethod]
        public void ClearTagsRemoveTests()
        {
            var html = "<p><br></p><ul><li>Guest laundry facility</li></ul><p><br></p><p><br></p><p><br></p>";
            var result = HtmlIOUtils.ClearTags(html);
            Assert.AreEqual("<ul><li>Guest laundry facility</li></ul>", result);
        }
    }
}
