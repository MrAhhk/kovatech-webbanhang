using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace WebBanHang.TagHelpers;

[HtmlTargetElement("a", Attributes = "active-route")]
public class ActiveRouteTagHelper : TagHelper
{
    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = null!;

    public string? ActiveRoute { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var currentController = ViewContext.RouteData.Values["controller"]?.ToString();
        var currentArea = ViewContext.RouteData.Values["area"]?.ToString() ?? string.Empty;
        var target = ActiveRoute ?? string.Empty;

        var isMatch = string.Equals($"{currentArea}/{currentController}".Trim('/'), target.Trim('/'), StringComparison.OrdinalIgnoreCase)
                   || string.Equals(currentController, target, StringComparison.OrdinalIgnoreCase);

        if (isMatch)
        {
            var existing = output.Attributes["class"]?.Value?.ToString() ?? string.Empty;
            output.Attributes.SetAttribute("class", $"{existing} active".Trim());
        }
    }
}
