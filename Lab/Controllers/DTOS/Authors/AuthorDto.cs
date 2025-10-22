using Lab.Models;
using System.ComponentModel.DataAnnotations;

namespace Lab.Controllers.DTOS
{
    public class Author
    {
        [Required(ErrorMessage = "Please Numbers Only")]
        public int Id { get; set; }
        [Required, StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }

        // one-to-many: Author -> Books
        public virtual ICollection<Book> Books { get; set; }


        public IFormFileCollection? Images { get; set; }

        // 
        //
        //
        //
        //
    }
}
