using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

public class BaseController : Controller
{
    protected readonly IHttpClientFactory _httpClientFactory;

    public BaseController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    protected HttpClient GetGatewayClient()
    {
        var client = _httpClientFactory.CreateClient("GatewayClient");
        var token = HttpContext.Session.GetString("JWToken");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /*protected int GetCurrentUserId()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
            throw new Exception("User not logged in.");
        return userId.Value;
    }*/

    protected int GetCurrentUserId()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
            return 0; // 0 nghĩa là chưa đăng nhập
        return userId.Value;
    }



    protected bool IsAdmin()
    {
        var roles = HttpContext.Session.GetString("Roles");
        return roles != null && roles.Contains("Admin");
    }
}
