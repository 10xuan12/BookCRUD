using Microsoft.EntityFrameworkCore;
using BookCRUD.Models;

namespace BookCRUD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .Property(b => b.Price)
                .HasColumnType("decimal(18,2)"); // 指定 SQL Server decimal 型別

            base.OnModelCreating(modelBuilder);
        }

    }
}
