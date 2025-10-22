using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Models
{
    public static class DataSeeder
    {
        public static void SeedAuthors(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "George Orwell" },
                new Author { Id = 2, Name = "Jane Austen" }
            );
        }
        /*
        public static void SeedRole( this ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Role>().HasData(
                new Role { Role = "Admin" },
                new Role { Role = "Seller" },
                new Role { Role = "Buyer" }

                );
        }
        */
        public static void SeedCategories(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction" },
                new Category { Id = 2, Name = "Classic" },
                new Category { Id = 3, Name = "Science" }
            );
        }

        public static void SeedBooks(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", ISBN = "978-0451524935", PublishYear = 1949, AuthorId = 1, CategoryId = 1 },
                new Book { Id = 2, Title = "Pride and Prejudice", ISBN = "978-0141439518", PublishYear = 1813, AuthorId = 2, CategoryId = 2 }
            );
        }

        public static void SeedLoans(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Loan>().HasData(
                new Loan { Id = 1, BorrowerName = "Ali", LoanDate = new DateTime(2025, 1, 15), ReturnDate = new DateTime(2025, 2, 1), BookId = 1 },
                new Loan { Id = 2, BorrowerName = "Mona", LoanDate = new DateTime(2025, 3, 10), ReturnDate = null, BookId = 2 }
            );
        }
    }
}
