using dundun.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace dundun.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var lib = new Library();

            var author1 = new Author { Name = "J.K. Rowling" };
            var author2 = new Author { Name = "George Orwell" };
            var author3 = new Author { Name = "J.R.R. Tolkien" };
            var author4 = new Author { Name = "Jane Austen" };
            var author5 = new Author { Name = "Mark Twain" };

            var book1 = new Book
            {
                Title = "Harry Potter and the Sorcerer's Stone",
                Author = author1,
                LastBorrowed = DateTime.Now.AddDays(-10),
                LastReturned = DateTime.Now.AddDays(-5)
            };

            var book2 = new Book
            {
                Title = "1984",
                Author = author2,
                LastBorrowed = DateTime.Now.AddDays(-15),
                LastReturned = DateTime.Now.AddDays(-7)
            };

            var book3 = new Book
            {
                Title = "The Hobbit",
                Author = author3,
                LastBorrowed = DateTime.Now.AddDays(-20),
                LastReturned = DateTime.Now.AddDays(-10)
            };

            var book4 = new Book
            {
                Title = "Pride and Prejudice",
                Author = author4,
                LastBorrowed = DateTime.Now.AddDays(-8),
                LastReturned = DateTime.Now.AddDays(-4)
            };

            var book5 = new Book
            {
                Title = "Adventures of Huckleberry Finn",
                Author = author5,
                LastBorrowed = DateTime.Now.AddDays(-12),
                LastReturned = DateTime.Now.AddDays(-6)
            };

            lib.AddBook(book1);
            lib.AddBook(book2);
            lib.AddBook(book3);
            lib.AddBook(book4);
            lib.AddBook(book5);

            return View(lib);
        }
    }
}
