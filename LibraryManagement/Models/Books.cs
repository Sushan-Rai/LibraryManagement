using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Books
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Categories? Category { get; set; }
        public ICollection<BookCopies> BookCopies { get; set; } = new List<BookCopies>();

        public override string ToString()
        {
            return $"Book id : {Id}\nTitle {Title}\nAuthor : {Author}\nISBN : {ISBN}\n" +
                $"Category : {Category}";
        }
    }
}
