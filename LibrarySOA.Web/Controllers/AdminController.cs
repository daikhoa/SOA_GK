using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySOA.Web.Models;
public class AdminController : BaseController
{
    public AdminController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    private void CheckAdmin()
    {
        if (!IsAdmin())
            throw new UnauthorizedAccessException("Chỉ admin mới được phép.");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        CheckAdmin();
        var client = GetGatewayClient();
        var respBooks = await client.GetAsync("/Book");
        var booksJson = await respBooks.Content.ReadAsStringAsync();
        var books = JsonSerializer.Deserialize<List<Book>>(booksJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var respBorrows = await client.GetAsync("/Borrow");
        var borrowsJson = await respBorrows.Content.ReadAsStringAsync();
        var borrows = JsonSerializer.Deserialize<List<Borrow>>(borrowsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        foreach (var b in borrows)
        {
            var book = books.Find(x => x.Id == b.BookId);
            b.BookTitle = book?.Title ?? "Unknown";
        }

        ViewBag.Borrows = borrows;
        return View(books);
    }

    [HttpPost]
    public async Task<IActionResult> AddBook(Book book)
    {
        CheckAdmin();
        var client = GetGatewayClient();
        var content = new StringContent(JsonSerializer.Serialize(book), Encoding.UTF8, "application/json");
        await client.PostAsync("/Book", content);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteBook(int id)
    {
        CheckAdmin();
        var client = GetGatewayClient();
        await client.DeleteAsync($"/Book/{id}");
        return RedirectToAction("Index");
    }
}
