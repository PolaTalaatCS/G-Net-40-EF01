using System;
using System.Linq;

namespace G_Net_40_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new AppdbContext())
            {
                db.Database.EnsureCreated();

                if (!db.categories.Any())
                {
                    var cat = new Category { name = "General", description = "General books", isActive = true };
                    var author = new Author { firstName = "Pola", lastName = "talaat",email = "pola.sui@hmail.com", bio = "An author.", dateOfBirth = new DateTime(1980,7,1) };
                    var book = new Book
                    {
                        Title = "getting Started",
                        ISBN = "320-0-00-0045000-0",
                        Price = 9.91m,
                        Year = 2011,
                        NumberOfPages = 207,
                        InStock = true
                    };

                    db.categories.Add(cat);
                    db.authors.Add(author);
                    db.books.Add(book);
                    db.SaveChanges();

                    Console.WriteLine("Database created");
                }
                else
                {
                    Console.WriteLine("Database already exists");
                }
            }
        }
    }
}
