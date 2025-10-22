using Lab.Controllers.DTOS;
using Lab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;

namespace Lab.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        // DI: AppDbContext must be registered in Program.cs
        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Book
        public IActionResult Index()
        {
            var books = _context.Books
                                .Include(b => b.Author)
                                .Include(b => b.Category)
                                .ToList();
            return View(books);
        }

        // GET: /Book/Details/5
        public IActionResult Details(int id)
        {
            var book = _context.Books
                               .Include(b => b.Author)
                               .Include(b => b.Category)
                               .FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // GET: /Book/Create
        public IActionResult Create()
        {
            // Populate dropdowns (SelectList for asp-items) and legacy lists for backward compatibility
            ViewBag.AuthorList = new SelectList(_context.Authors.OrderBy(a => a.Name), "Id", "Name");
            ViewBag.CategoryList = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");

            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.Categories = _context.Categories.ToList();

            return View();
        }

        // POST: /Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookDto bookDto, IFormFile? photo)
        {
            Console.WriteLine(">>> BookController.Create POST called");
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState invalid:");
                foreach (var entry in ModelState)
                {
                    if (entry.Value.Errors.Any())
                        Console.WriteLine($"  {entry.Key} => {entry.Value.Errors.First().ErrorMessage}");
                }


                // repopulate dropdowns and return view so validation errors are visible
                ViewBag.AuthorList = new SelectList(_context.Authors, "Id", "Name", bookDto.AuthorId);
                ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", bookDto.CategoryId);
                ViewBag.Authors = _context.Authors.ToList();
                ViewBag.Categories = _context.Categories.ToList();
                return View(bookDto);
            }

            // handle file upload
            if (photo != null && photo.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                photo.CopyTo(stream);

                bookDto.PhotoPath = "/uploads/" + fileName;
            }
            var book = new Book
            {
                Title = bookDto.Title,
                ISBN = bookDto.ISBN,
                PublishYear = bookDto.PublishYear,
                AuthorId = bookDto.AuthorId,
                CategoryId = bookDto.CategoryId,
                PhotoPath = bookDto.PhotoPath  // set after file upload
            };

            try
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // show exception message in the view's validation summary
                ModelState.AddModelError(string.Empty, "Error saving book: " + ex.Message);
                ViewBag.AuthorList = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
                ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
                ViewBag.Authors = _context.Authors.ToList();
                ViewBag.Categories = _context.Categories.ToList();
                return View(bookDto);
            }
        }


       

        // GET: /Book/Edit/5
        public IActionResult Edit(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
                return NotFound();

            ViewBag.AuthorList = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.Categories = _context.Categories.ToList();

            return View(book);
        }
      
        // POST: /Book/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BookDto book, IFormFile? photo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AuthorList = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
                ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
                ViewBag.Authors = _context.Authors.ToList();
                ViewBag.Categories = _context.Categories.ToList();
                return View(book);
            }

            // fetch existing entity to avoid issues with detached entities and preserve values
            var existing = _context.Books.AsNoTracking().FirstOrDefault(b => b.Id == book.Id);
            if (existing == null)
                return NotFound();

            // update only the fields we expect
            existing.Title = book.Title;
            existing.ISBN = book.ISBN;
            existing.PublishYear = book.PublishYear;
            existing.AuthorId = book.AuthorId;
            existing.CategoryId = book.CategoryId;

            // handle photo: replace if new uploaded, else keep old path
            if (photo != null && photo.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                photo.CopyTo(stream);

                // delete old file if exists
                if (!string.IsNullOrEmpty(existing.PhotoPath))
                {
                    var oldFile = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existing.PhotoPath.TrimStart('/'));
                    try { if (System.IO.File.Exists(oldFile)) System.IO.File.Delete(oldFile); } catch { /* ignore delete errors */ }
                }

                existing.PhotoPath = "/uploads/" + fileName;
            }
            else
            {
                existing.PhotoPath = existing.PhotoPath; // keep old
            }

            try
            {
                // attach and update
                _context.Books.Update(existing);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error updating book: " + ex.Message);
                ViewBag.AuthorList = new SelectList(_context.Authors, "Id", "Name", book.AuthorId);
                ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
                ViewBag.Authors = _context.Authors.ToList();
                ViewBag.Categories = _context.Categories.ToList();
                return View(book);
            }
        }

        // GET: /Book/Delete/5
        public IActionResult Delete(int id)
        {
            var book = _context.Books
                               .Include(b => b.Author)
                               .Include(b => b.Category)
                               .FirstOrDefault(b => b.Id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        // POST: /Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
                return NotFound();

            // delete file if exists
            if (!string.IsNullOrEmpty(book.PhotoPath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.PhotoPath.TrimStart('/'));
                try { if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath); } catch { /* ignore */ }
            }

            try
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error deleting book: " + ex.Message);
                return View(book);
            }

        }



        // Viewmodellist 


        [ActionName("IndexFiltered")]
        public IActionResult IndexFiltered(string search, int? categoryId, int page = 1)
        {
                int pageSize = 10;

                // Base query
                var query = _context.Books
                                    .Include(b => b.Author)
                                    .Include(b => b.Category)
                                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(b => b.Title.Contains(search) || b.ISBN.Contains(search));
                }
                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    query = query.Where(b => b.CategoryId == categoryId.Value);
                }

                // Get total count for pagination
                int totalCount = query.Count();

                // Get paged data
                var books = query
                            .OrderBy(b => b.Title)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToList();

                // Prepare view model
                var vm = new BookListViewModel
                {
                    Search = search,
                    CategoryId = categoryId,
                    PageNumber = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Books = books,
                    CategoryList = _context.Categories
                                           .OrderBy(c => c.Name)
                                           .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                                           {
                                               Value = c.Id.ToString(),
                                               Text = c.Name
                                           }).ToList()
                };

                return View(vm);
            }

        }
    }

