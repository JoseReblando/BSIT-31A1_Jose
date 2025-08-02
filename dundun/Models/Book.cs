using dundun.Models;
using System;

namespace dundun.Models
{
    public class Book
    {
        public string Title { get; set; }

        public Author Author { get; set; }

        public DateTime? LastBorrowed { get; set; }

        public DateTime? LastReturned { get; set; }
    }

}
