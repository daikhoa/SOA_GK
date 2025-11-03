using LibrarySOA.BorrowService.Contracts;
using LibrarySOA.BorrowService.Implementation;
using LibrarySOA.Common;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
/*builder.Services.AddEndpointsApiExplorer();*/
/*builder.Services.AddSwaggerGen();*/
builder.Services.AddHttpClient();
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryDb")));

builder.Services.AddScoped<IBorrowService, BorrowService>();

// 🔹 Thêm Consul
builder.Services.AddConsulConfig(builder.Configuration);

var app = builder.Build();

/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/

app.UseHttpsRedirection();
app.MapControllers();
// 🔹 Đăng ký với Consul
app.UseConsul();

app.Run();
