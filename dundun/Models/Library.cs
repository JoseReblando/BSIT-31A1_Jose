using dundun.Models;

namespace dundun.Models
{
    public class Library
    {
        public List<Book> Books { get; set; }

        public Library()
        {
            Books = new List<Book>(); 
        }

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void ListBooks()
        {
            foreach (var book in Books)
            {
                Console.WriteLine($"Title: {book.Title}, Author: {book.Author.Name}");
            }
        }
    }

}
