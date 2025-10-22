using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Models
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string ISBN { get; set; }
        public int PublishYear { get; set; }

        public string? PhotoPath { get; set; }

        // relationships
        public int AuthorId { get; set; }
        public virtual Author Author { get; set; }    // Book -> Author (many-to-one)

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } // Book -> Category (many-to-one)

        public virtual ICollection<Loan> Loans { get; set; } // Book -> Loans (one-to-many)


    }
}
