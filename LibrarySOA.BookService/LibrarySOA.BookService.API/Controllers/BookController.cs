using Microsoft.AspNetCore.Mvc;
using LibrarySOA.BookService.Contracts;
using LibrarySOA.BookService.Contracts.Models;

namespace LibrarySOA.BookService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_bookService.GetAllBooks());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetBookById(id);
            return book != null ? Ok(book) : NotFound();
        }

        [HttpPost]
        public IActionResult Add(Book book)
        {
            _bookService.AddBook(book);
            return Ok(new { message = "Book added successfully" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Book book)
        {
            book.Id = id;
            _bookService.UpdateBook(book);
            return Ok(new { message = "Book updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _bookService.DeleteBook(id);
            return Ok(new { message = "Book deleted successfully" });
        }

        [HttpPost("{id}/borrow")]
        public IActionResult BorrowBook(int id)
        {
            _bookService.BorrowBook(id);
            return Ok(new { message = "Book borrowed successfully" });
        }

        [HttpPost("{id}/return")]
        public IActionResult ReturnBook(int id)
        {
            _bookService.ReturnBook(id);
            return Ok(new { message = "Book returned successfully" });
        }

    }
}
