using Lab.Models;
using Lab.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using LinqKit;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Lab.Repositories.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAll(string? search, int? categoryId, int? authorId, int? yearMin, int? yearMax)
        {
            var predicate = PredicateBuilder.New<Book>(true);

            if (!string.IsNullOrWhiteSpace(search))
                predicate = predicate.And(b => b.Title.Contains(search) || b.ISBN.Contains(search));

            if (categoryId.HasValue)
                predicate = predicate.And(b => b.CategoryId == categoryId.Value);

            if (authorId.HasValue)
                predicate = predicate.And(b => b.AuthorId == authorId.Value);

            if (yearMin.HasValue)
                predicate = predicate.And(b => b.PublishYear >= yearMin.Value);

            if (yearMax.HasValue)
                predicate = predicate.And(b => b.PublishYear <= yearMax.Value);

            return _context.Books
                           .Include(b => b.Author)
                           .Include(b => b.Category)
                           .AsExpandable()
                           .Where(predicate)
                           .ToList();
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                                 .Include(b => b.Author)
                                 .Include(b => b.Category)
                                 .ToListAsync();
        }

        public Book? GetById(int id)
        {
            return _context.Books
                           .Include(b => b.Author)
                           .Include(b => b.Category)
                           .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
        }

        public void Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
                _context.Books.Remove(book);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
