using Microsoft.EntityFrameworkCore;
using Web_API_CRUD.Entities;

namespace Web_API_CRUD.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
