using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣  Add MVC services
builder.Services.AddControllersWithViews();


// 2️⃣  Add Session để lưu JWT token
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


//  Add HttpClient để gọi Gateway (Ocelot)
builder.Services.AddHttpClient("GatewayClient", client =>
{
    client.BaseAddress = new Uri("https://localhost:5001"); // Ocelot Gateway
})
.ConfigurePrimaryHttpMessageHandler(() =>
{
    // ⚠️ Bỏ kiểm tra chứng chỉ SSL khi chạy local
    return new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
});

var app = builder.Build();


// 4️⃣  Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ⚠️ Phải có Session trước Authorization
app.UseSession();
app.UseMiddleware<AuthMiddleware>();

app.UseAuthorization();

// 5️⃣  Route mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
