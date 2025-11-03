using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySOA.Web.Models;

public class BorrowController : BaseController
{
    public BorrowController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    [HttpGet]
    public async Task<IActionResult> MyBorrowed()
    {
        int userId = GetCurrentUserId();
        var client = GetGatewayClient();

        // Lấy danh sách Borrow
        var response = await client.GetAsync("/Borrow");
        var json = await response.Content.ReadAsStringAsync();
        var borrows = JsonSerializer.Deserialize<List<Borrow>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var myBorrows = borrows.FindAll(b => b.UserId == userId && b.IsReturned == false);


        // Lấy tất cả sách
        var respBooks = await client.GetAsync("/Book");
        var booksJson = await respBooks.Content.ReadAsStringAsync();
        var books = JsonSerializer.Deserialize<List<Book>>(booksJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Gán BookTitle vào Borrow
        foreach (var b in myBorrows)
        {
            var book = books.Find(x => x.Id == b.BookId);
            b.BookTitle = book?.Title ?? "Unknown";
        }

        return View(myBorrows);
    }

}
