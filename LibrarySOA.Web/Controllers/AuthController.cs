using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using LibrarySOA.Web.Models;

public class AuthController : BaseController
{
    public AuthController(IHttpClientFactory httpClientFactory) : base(httpClientFactory) { }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string loginUsername, string loginPassword)
    {
        var client = GetGatewayClient();

        var content = new StringContent(JsonSerializer.Serialize(new
        {
            Username = loginUsername,
            Password = loginPassword
        }), Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/Auth/login", content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Đăng nhập thất bại!";
            return View();
        }

        var json = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<AuthResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        // Lưu JWT + Roles + UserId vào Session
        HttpContext.Session.SetString("JWToken", result.Token);
        HttpContext.Session.SetString("Roles", string.Join(",", result.User.Roles));
        HttpContext.Session.SetInt32("UserId", result.User.Id);

        // Điều hướng theo role
        if (result.User.Roles.Contains("Admin"))
            return RedirectToAction("Index", "Admin"); // Trang Admin
        else
            return RedirectToAction("Index", "Book"); // Trang User
    }

    [HttpGet]
    public IActionResult Register() => View("~/Views/Auth/Register.cshtml");

    [HttpPost]
    public async Task<IActionResult> Register(string username, string password)
    {
        var client = GetGatewayClient();

        var content = new StringContent(JsonSerializer.Serialize(new
        {
            Username = username,
            Password = password
        }), Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/Auth/register", content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Đăng ký thất bại!";
            return View();
        }

        return RedirectToAction("Login");
    }
    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear(); 
        return RedirectToAction("Login"); // Quay lại trang đăng nhập
    }

}
