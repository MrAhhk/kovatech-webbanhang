using Microsoft.AspNetCore.Razor.TagHelpers;
using WebBanHang.Helpers;

namespace WebBanHang.TagHelpers;

[HtmlTargetElement("price", TagStructure = TagStructure.NormalOrSelfClosing)]
public class PriceTagHelper : TagHelper
{
    public decimal Value { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        var existingClass = output.Attributes["class"]?.Value?.ToString() ?? string.Empty;
        output.Attributes.SetAttribute("class", $"{existingClass} price-tag".Trim());
        output.Content.SetContent(Value.ToVnd());
    }
}
