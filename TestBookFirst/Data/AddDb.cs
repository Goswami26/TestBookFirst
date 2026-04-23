using Microsoft.EntityFrameworkCore;
using TestBookFirst.Models;

namespace TestBookFirst.Data
{
    public class AddDb : DbContext
    {
        public AddDb(DbContextOptions options) : base(options) 
        {

        }

        public DbSet<Book> books { get; set; }
    }
}
 