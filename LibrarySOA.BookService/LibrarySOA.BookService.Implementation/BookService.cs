using System.Collections.Generic;
using System.Linq;
using LibrarySOA.BookService.Contracts;
using LibrarySOA.BookService.Contracts.Models;

namespace LibrarySOA.BookService.Implementation
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAllBooks()
        {
            return _context.Books.ToList();
        }

        public Book? GetBookById(int id)
        {
            return _context.Books.Find(id);
        }

        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void UpdateBook(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

        public void BorrowBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null) return;

            if (book.Quantity > 0)
            {
                book.Quantity -= 1;
                _context.SaveChanges();
            }
        }

        public void ReturnBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null) return;

            book.Quantity += 1;
            _context.SaveChanges();
        }
    }
}
