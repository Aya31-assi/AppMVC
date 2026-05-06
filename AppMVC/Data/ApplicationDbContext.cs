using AppMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace AppMVC.Data
{
    public class ApplicationDbContext :DbContext
    {
        public DbSet<User> User {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Asp_EF;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
