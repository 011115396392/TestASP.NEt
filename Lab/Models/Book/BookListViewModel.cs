namespace Lab.Models
{
    public class BookListViewModel
    {
        // Filter inputs
        public string? Search { get; set; }
        public int? CategoryId { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }

        // Data
        public List<Lab.Models.Book> Books { get; set; } = new List<Lab.Models.Book>();

        // For generating categories drop‑down
        public IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>? CategoryList { get; set; }
    }
}
