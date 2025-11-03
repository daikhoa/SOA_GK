using System.Collections.Generic;
using LibrarySOA.BookService.Contracts.Models;

namespace LibrarySOA.BookService.Contracts
{
    public interface IBookService
    {
        IEnumerable<Book> GetAllBooks();
        Book? GetBookById(int id);
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int id);
        void BorrowBook(int id);
        void ReturnBook(int id);
    }
}
