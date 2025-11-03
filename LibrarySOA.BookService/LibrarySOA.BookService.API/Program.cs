using LibrarySOA.BookService.Contracts;
using LibrarySOA.BookService.Implementation;
using LibrarySOA.Common;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryDb")));

builder.Services.AddScoped<IBookService, BookService>();

// 🔹 Thêm Consul
builder.Services.AddConsulConfig(builder.Configuration);

var app = builder.Build();


app.UseHttpsRedirection();
app.MapControllers();

// 🔹 Đăng ký với Consul
app.UseConsul();

app.Run();
