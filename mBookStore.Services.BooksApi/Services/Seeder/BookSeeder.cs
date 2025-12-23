using mBookStore.Services.BooksApi.Data;
using mBookStore.Services.BooksApi.Model;
using Microsoft.EntityFrameworkCore;

namespace mBookStore.Services.BooksApi.Services.Seeder
{
    public class BookSeeder
    {
        public void BookSeed(BooksDbContext _context)
        {
            if (!_context.Books.Any())
            {
                var books = new List<Book>
                {
                    new Book
                    {
                        Id = 1,
                        Title = "Clean Code",
                        Author = "Robert C. Martin",
                        Genre = "Programming",
                        Publisher = "Prentice Hall",
                        ISBN = "9780132350884",
                        Language = "English",
                        Brand = "Pearson",
                        Price = 499,
                        CoverImageUrl = "/images/books/cleancode.jpg",
                        ContentUrl = "/content/cleancode.pdf",
                        Content = "A handbook of agile software craftsmanship",
                        publicationDate = "2008-08-01",
                        Edition = "1st",
                        Pages = "464",
                        availability = "In Stock",
                        Format = "Paperback",
                        SubTitle = "Agile Software Craftsmanship",
                        Description = "Best practices for clean code.",
                        Vector = "0.12,0.45,0.67"
                    },
                    new Book
                    {
                        Id = 2,
                        Title = "The Pragmatic Programmer",
                        Author = "Andrew Hunt",
                        Genre = "Programming",
                        Publisher = "Addison-Wesley",
                        ISBN = "9780201616224",
                        Language = "English",
                        Brand = "Pearson",
                        Price = 550,
                        CoverImageUrl = "/images/books/pragmatic.jpg",
                        ContentUrl = "/content/pragmatic.pdf",
                        Content = "From journeyman to master",
                        publicationDate = "1999-10-30",
                        Edition = "1st",
                        Pages = "352",
                        availability = "In Stock",
                        Format = "Hardcover",
                        SubTitle = "Your Journey to Mastery",
                        Description = "Pragmatic software development guide.",
                        Vector = "0.22,0.18,0.91"
                    },
                    new Book
                    {
                        Id = 3,
                        Title = "Design Patterns",
                        Author = "Erich Gamma",
                        Genre = "Software Engineering",
                        Publisher = "Addison-Wesley",
                        ISBN = "9780201633610",
                        Language = "English",
                        Brand = "Pearson",
                        Price = 620m,
                        CoverImageUrl = "/images/books/designpatterns.jpg",
                        ContentUrl = "/content/designpatterns.pdf",
                        Content = "Elements of reusable object-oriented software",
                        publicationDate = "1994-11-10",
                        Edition = "1st",
                        Pages = "395",
                        availability = "In Stock",
                        Format = "Hardcover",
                        SubTitle = "Elements of Reusable Object-Oriented Software",
                        Description = "The famous GoF design patterns book.",
                        Vector = "0.34,0.76,0.12"
                    },
                    new Book
                    {
                        Id = 4,
                        Title = "Refactoring",
                        Author = "Martin Fowler",
                        Genre = "Programming",
                        Publisher = "Addison-Wesley",
                        ISBN = "9780201485677",
                        Language = "English",
                        Brand = "Pearson",
                        Price = 580m,
                        CoverImageUrl = "/images/books/refactoring.jpg",
                        ContentUrl = "/content/refactoring.pdf",
                        Content = "Improving the design of existing code",
                        publicationDate = "1999-07-08",
                        Edition = "1st",
                        Pages = "448",
                        availability = "In Stock",
                        Format = "Paperback",
                        SubTitle = "Improving the Design of Existing Code",
                        Description = "Refactoring techniques and principles.",
                        Vector = "0.77,0.31,0.44"
                    },
                    new Book
                    {
                        Id = 5,
                        Title = "You Don't Know JS",
                        Author = "Kyle Simpson",
                        Genre = "JavaScript",
                        Publisher = "O'Reilly Media",
                        ISBN = "9781491904244",
                        Language = "English",
                        Brand = "O'Reilly",
                        Price = 399m,
                        CoverImageUrl = "/images/books/ydkjs.jpg",
                        ContentUrl = "/content/ydkjs.pdf",
                        Content = "Deep dive into JavaScript",
                        publicationDate = "2015-12-27",
                        Edition = "2nd",
                        Pages = "278",
                        availability = "In Stock",
                        Format = "Paperback",
                        SubTitle = "ES6 & Beyond",
                        Description = "In-depth understanding of JavaScript.",
                        Vector = "0.19,0.62,0.88"
                    },
                    new Book
                    {
                        Id = 6,
                        Title = "Effective Java",
                        Author = "Joshua Bloch",
                        Genre = "Programming",
                        Publisher = "Addison-Wesley",
                        ISBN = "9780134685991",
                        Language = "English",
                        Brand = "Pearson",
                        Price = 610m,
                        CoverImageUrl = "/images/books/effectivejava.jpg",
                        ContentUrl = "/content/effectivejava.pdf",
                        Content = "Best practices for Java programming",
                        publicationDate = "2018-01-06",
                        Edition = "3rd",
                        Pages = "416",
                        availability = "In Stock",
                        Format = "Hardcover",
                        SubTitle = "Best Practices for the Java Platform",
                        Description = "Guidelines for writing robust Java code.",
                        Vector = "0.56,0.22,0.73"
                    }
                };
                _context.Books.AddRange(books);
                _context.SaveChanges();

            }
        }
    }
}
