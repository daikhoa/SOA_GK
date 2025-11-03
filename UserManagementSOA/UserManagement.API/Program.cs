using LibrarySOA.Common; // 🔹 Dùng ConsulExtensions
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UserManagement.API;
using UserManagement.Contracts.Interfaces;
using UserManagement.Contracts.Models;
using UserManagement.Implementation.Data;
using UserManagement.Implementation.Repositories;
using UserManagement.Implementation.Services;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣  DỊCH VỤ CƠ BẢN
builder.Services.AddControllers();
/*builder.Services.AddEndpointsApiExplorer();*/
/*builder.Services.AddSwaggerGen();*/

// 2️⃣  DATABASE CONTEXT
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryDb")));

// 3️⃣  REPOSITORY + SERVICE
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// 4️⃣  JWT AUTHENTICATION
var jwtSecret = builder.Configuration["Jwt:Secret"]
                ?? "YourSuperSecretKeyHereThatIsAtLeast32CharactersLong";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization();

// 5️⃣  CONSUL CONFIGURATION (dùng chung cho SOA)
builder.Services.AddConsulConfig(builder.Configuration);

var app = builder.Build();

// 6️⃣  MIDDLEWARE PIPELINE
/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 🔹 Tự động đăng ký Consul (không cần code thủ công)
app.UseConsul();


app.Run();
