using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    public AuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();

        // Cho phép truy cập trang đăng nhập, đăng ký, file tĩnh
        if (path!.Contains("/auth/login") || path.Contains("/auth/register") ||
            path.Contains("/css") || path.Contains("/js") || path.Contains("/images"))
        {
            await _next(context);
            return;
        }

        // Nếu chưa đăng nhập thì chuyển hướng về trang Login
        if (context.Session.GetInt32("UserId") == null)
        {
            context.Response.Redirect("/Auth/Login");
            return;
        }

        await _next(context);
    }
}
