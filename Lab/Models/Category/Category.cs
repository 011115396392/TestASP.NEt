using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Models
{
    public class Category
    {

        public int Id { get; set; }
        public string Name { get; set; }

        // one-to-many: Category -> Books
        public virtual ICollection<Book> Books { get; set; }
    }
}
