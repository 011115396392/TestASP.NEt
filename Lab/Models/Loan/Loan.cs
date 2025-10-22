using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Models
{
    public class Loan
    {

        public int Id { get; set; }

        public string BorrowerName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // relationship
        public int BookId { get; set; }
        public virtual Book Book { get; set; } // many-to-one: many Loans -> one Book
    }
}
