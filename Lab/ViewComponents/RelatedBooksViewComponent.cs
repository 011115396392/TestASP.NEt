using Lab.Controllers.DTOS;
using Lab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab.ViewComponents
{
    public class RelatedBooksViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public RelatedBooksViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int bookId)
        {
            var currentBook = _context.Books.Include(b => b.Author).Include(b => b.Category)
                                .FirstOrDefault(b => b.Id == bookId);

            if (currentBook == null) return Content("No related books.");

            var relatedBooks = _context.Books
                .Where(b => b.Id != bookId &&
                            (b.AuthorId == currentBook.AuthorId ||
                             b.CategoryId == currentBook.CategoryId ||
                             b.PublishYear == currentBook.PublishYear))
                .Take(5)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    PhotoPath = b.PhotoPath,
                    AuthorName = b.Author.Name,
                    CategoryName = b.Category.Name,
                    PublishYear = b.PublishYear
                })
                .ToList();

            return View("Default", relatedBooks);
        }
    }
}
