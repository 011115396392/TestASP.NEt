using Microsoft.EntityFrameworkCore;

namespace Lab.Models
{
    public class AppDbContext : DbContext
    {
        // DI-friendly constructor
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AuthorConfiguration());
            modelBuilder.ApplyConfiguration(new BookConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new LoanConfiguration());

            // seed
            modelBuilder.SeedAuthors();
            modelBuilder.SeedCategories();
            modelBuilder.SeedBooks();
            modelBuilder.SeedLoans();

            base.OnModelCreating(modelBuilder);
        }
    }
}
