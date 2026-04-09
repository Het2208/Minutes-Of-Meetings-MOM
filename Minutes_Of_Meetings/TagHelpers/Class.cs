using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Minutes_Of_Meetings
{
    [HtmlTargetElement("cute")]
    public class Class : TagHelper
    {
        [HtmlAttributeName("image-link")]
        public string ImageLink { get; set; }

        [HtmlAttributeName("alternative-text")]
        public string AlternativeText { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "img";
            output.TagMode = TagMode.SelfClosing;

            output.Attributes.SetAttribute("src", ImageLink);
            output.Attributes.SetAttribute("alt", AlternativeText);
        }
    }
}