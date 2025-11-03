using LibrarySOA.BorrowService.Contracts.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LibrarySOA.BorrowService.Implementation
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Borrow> Borrows { get; set; }
    }
}
