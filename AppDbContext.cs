using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF01
{
    public class AppdbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder dbContext)
        {
           dbContext.UseSqlServer(
                 "Server=.;Database=EfCoreConsoleDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
        public DbSet<Book> books { get; set; }
        public DbSet<Author> authors { get; set; }
        public DbSet<Category> categories { get; set; }
    }
}
    