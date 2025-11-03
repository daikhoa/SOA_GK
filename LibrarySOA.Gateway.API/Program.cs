using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Consul;

var builder = WebApplication.CreateBuilder(args);



//   Đọc file cấu hình Ocelot
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);


// Cho phép Ocelot bỏ qua xác thực SSL self-signed (chỉ cho dev)
var handler = new HttpClientHandler
{
    // Không dùng trong môi trường production!
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};
builder.Services.AddSingleton(handler);

//   Đăng ký Ocelot + Consul
builder.Services
    .AddOcelot(builder.Configuration)
    .AddConsul()
    .AddDelegatingHandler<ForceLocalhostHandler>(true);

//   Cấu hình Logging (in lỗi chi tiết khi gặp 502)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();


//   Middleware Ocelot (phải có await)

await app.UseOcelot();

// 8️⃣  Chạy ứng dụng
app.Run();
