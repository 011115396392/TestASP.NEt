using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // one-to-many: Author -> Books
        public virtual ICollection<Book> Books { get; set; }
    }
}
