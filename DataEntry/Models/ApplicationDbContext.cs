using Microsoft.EntityFrameworkCore;

namespace DataEntry.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        { 
     
        } 
        public DbSet<WebUser> webUsers { get; set; }
    }
}
