using Microsoft.AspNetCore.Razor.TagHelpers;
using Lab.Models;

namespace Lab.TagHelpers
{
    [HtmlTargetElement("book-availability", Attributes = "book-id")]
    public class BookAvailabilityTagHelper : TagHelper
    {
        private readonly AppDbContext _context;

        public BookAvailabilityTagHelper(AppDbContext context)
        {
            _context = context;
        }

        [HtmlAttributeName("book-id")]
        public int BookId { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var isAvailable = !_context.Loans.Any(l => l.BookId == BookId && l.ReturnDate == null);

            output.TagName = "span";
            output.Attributes.SetAttribute("class", isAvailable ? "text-success" : "text-danger");
            output.Content.SetContent(isAvailable ? "Available" : "On Loan");
        }
    }
}
