using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using EfCoreAssign01.Entities;

namespace EfCoreAssign01
{
    internal class BookLibraryDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder OptionBuilder)
        {
            OptionBuilder.UseSqlServer("Server=.;Database=BookLibraryDb;Trusted_Connection=True;TrustServerCertificate=true;");
        }

        DbSet<Book> Books { get; set; }
        DbSet<Authors> Authors { get; set; }
        DbSet<Category> Categories { get; set; }

    }
}
