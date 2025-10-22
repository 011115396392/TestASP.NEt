using Lab.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Lab.Repositories.Interfaces
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll(string? search, int? categoryId, int? authorId, int? yearMin, int? yearMax);
        Task<IEnumerable<Book>> GetAllAsync();  // Updated return type to Book instead of object

        Book? GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
        void Save();
    }
}
