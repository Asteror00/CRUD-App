using Microsoft.EntityFrameworkCore;
using MvcCrudApp.Models;
using System.Collections.Generic;

namespace MvcCrudApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}