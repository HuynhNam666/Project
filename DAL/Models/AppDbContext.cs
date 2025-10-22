using System.Data.Entity;
using Project.DAL.Entities;

namespace Project.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base("name=QLTCConnectionString") // tên trong App.config
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
