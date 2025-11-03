using Microsoft.EntityFrameworkCore;
using LibrarySOA.BookService.Contracts.Models;

namespace LibrarySOA.BookService.Implementation
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        // ✅ Constructor mặc định để EF dùng khi chạy lệnh Add-Migration
        public LibraryContext()
        {
        }

        public DbSet<Book> Books { get; set; }

        // ✅ Cấu hình cho EF khi chạy ở design-time (migration)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 👇 Giống chuỗi trong appsettings.json
                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LibrarySOA_DB;Trusted_Connection=True;");
            }
        }
    }
}
