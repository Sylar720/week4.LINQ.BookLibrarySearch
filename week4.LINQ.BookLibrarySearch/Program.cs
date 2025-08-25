using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week4.LINQ.BookLibrarySearch
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>();
            books.Add (new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Year = 1925 });
            books.Add (new Book { Title = "To Kill a Mocking bird", Author = "Harper Lee", Year = 1960 });
            books.Add (new Book { Title = "1984", Author = "George Orwell", Year = 1949 });
            books.Add (new Book { Title = "Pride and Prejudice", Author = "Jane Austen", Year = 1813 });
            books.Add (new Book { Title = "The Catcher in the Rye", Author = "J.D. Salinger", Year = 1951 });
            books.Add (new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien", Year = 1937 });
            // LINQ query to find books published before 1950
            var oldBooks = from book in books
                           where book.Year < 1950
                           select book;
            Console.WriteLine("These are all the books i have: ");
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Title}");
            }
            Console.WriteLine("Books published before 1950:");
            foreach (var book in oldBooks)
            {
                Console.WriteLine($"{book.Title} by {book.Author} ({book.Year})");
            }

        }
    }
}
