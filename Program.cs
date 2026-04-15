using System;
using System.Linq;

namespace G_Net_40_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                if (!db.Categories.Any())
                {
                    var cat = new Category { Name = "General", Description = "General books", IsActive = true };
                    var author = new Author { FirstName = "Pola", LastName = "talaat", Email = "pola.sui@hmail.com", Bio = "An author.", DateOfBirth = new DateTime(1980,7,1) };
                    var book = new Book
                    {
                        Title = "Getting Started",
                        ISBN = "300-0-00-0045000-0",
                        Price = 9.99m,
                        Year = 2021,
                        NumberOfPages = 107,
                        InStock = true
                    };

                    db.Categories.Add(cat);
                    db.Authors.Add(author);
                    db.Books.Add(book);
                    db.SaveChanges();

                    Console.WriteLine("database created");
                }
                else
                {
                    Console.WriteLine("database already exists");
                }
            }
        }
    }
}
