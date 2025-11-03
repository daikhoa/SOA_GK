using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibrarySOA.Web.Models;

public class BookController : BaseController
{
    public BookController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var client = GetGatewayClient();
        var response = await client.GetAsync("/Book");
        var json = await response.Content.ReadAsStringAsync();
        var books = JsonSerializer.Deserialize<List<Book>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return View(books);
    }

    [HttpPost]
    public async Task<IActionResult> Borrow(int id)
    {
        int userId = GetCurrentUserId();
        var client = GetGatewayClient();

        // 1️⃣ Gọi BookService giảm Quantity
        var borrowBookResp = await client.PostAsync($"/Book/{id}/borrow", null);
        if (!borrowBookResp.IsSuccessStatusCode)
            return BadRequest("Không thể mượn sách.");

        // 2️⃣ Gọi BorrowService tạo record mượn
        var borrowData = new { UserId = userId, BookId = id, BorrowDate = System.DateTime.Now };
        var content = new StringContent(JsonSerializer.Serialize(borrowData), Encoding.UTF8, "application/json");
        await client.PostAsync("/Borrow", content);

        return RedirectToAction("Index");
    }

    /*[HttpPost]
    public async Task<IActionResult> Return(int id)
    {
        int userId = GetCurrentUserId();
        var client = GetGatewayClient();

        // 1️⃣ Gọi BookService tăng Quantity
        await client.PostAsync($"/Book/{id}/return", null);

        // 2️⃣ Update BorrowService record
        var updateBorrow = new { ReturnDate = System.DateTime.Now, IsReturned = true };
        var content = new StringContent(JsonSerializer.Serialize(updateBorrow), Encoding.UTF8, "application/json");
        await client.PutAsync($"/Borrow/{id}", content);

        return RedirectToAction("Index");
    }*//*
    [HttpPost]
    public async Task<IActionResult> Return(int bookId)
    {
        int userId = GetCurrentUserId();
        var client = GetGatewayClient();

        // 1️⃣ Gọi BookService tăng Quantity
        var bookResp = await client.PostAsync($"/Book/{bookId}/return", null);
        if (!bookResp.IsSuccessStatusCode)
            return BadRequest("Không thể trả sách.");

        // 2️⃣ Lấy tất cả Borrow record của user
        var borrowResp = await client.GetAsync("/Borrow");
        var borrowJson = await borrowResp.Content.ReadAsStringAsync();
        var borrows = JsonSerializer.Deserialize<List<Borrow>>(borrowJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // 3️⃣ Tìm record chưa trả của user với book này
        var borrow = borrows.Find(b => b.BookId == bookId && b.UserId == userId && !b.IsReturned);
        if (borrow == null)
            return BadRequest("Không tìm thấy record mượn để trả.");

        // 4️⃣ Update Borrow record
        var updateBorrow = new { ReturnDate = DateTime.Now, IsReturned = true };
        var content = new StringContent(JsonSerializer.Serialize(updateBorrow), Encoding.UTF8, "application/json");
        await client.PutAsync($"/Borrow/{borrow.Id}", content);

        return RedirectToAction("Index");
    }*/
    [HttpPost]
    public async Task<IActionResult> Return(int id)
    {
        int userId = GetCurrentUserId();
        var client = GetGatewayClient();

        // 1️⃣ Lấy Borrow record theo BorrowId
        var borrowResp = await client.GetAsync($"/Borrow/{id}");
        if (!borrowResp.IsSuccessStatusCode)
            return BadRequest("Không tìm thấy record mượn để trả.");

        var borrowJson = await borrowResp.Content.ReadAsStringAsync();
        var borrow = JsonSerializer.Deserialize<Borrow>(borrowJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (borrow == null || borrow.IsReturned)
            return BadRequest("Record mượn đã được trả.");

        // 2️⃣ Gọi BookService tăng Quantity
        var bookResp = await client.PostAsync($"/Book/{borrow.BookId}/return", null);
        if (!bookResp.IsSuccessStatusCode)
            return BadRequest("Không thể trả sách.");

        // 3️⃣ Update Borrow record
        var updateBorrow = new { ReturnDate = DateTime.Now, IsReturned = true };
        var content = new StringContent(JsonSerializer.Serialize(updateBorrow), Encoding.UTF8, "application/json");
        await client.PutAsync($"/Borrow/{borrow.Id}", content);

        return RedirectToAction("Index");
    }


}
