using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Infrastructure.Auth;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Email;
using TalentoPlus.Infrastructure.Identity;
using TalentoPlus.Infrastructure.Services;
using TalentoPlus.Infrastructure.Pdf;

var builder = WebApplication.CreateBuilder(args);

// Controllers + OpenAPI
builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------------------
// DB (MySQL Aiven / env / local)
// ----------------------------
var conn = builder.Configuration.GetConnectionString("MySql")
           ?? builder.Configuration["MYSQL_CONNECTION"];

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseMySql(conn, ServerVersion.AutoDetect(conn)));

// ----------------------------
// Identity (empleados)
// ----------------------------
builder.Services.AddIdentityCore<ApplicationUser>(opt =>
{
    opt.Password.RequiredLength = 6;
    opt.Password.RequireNonAlphanumeric = false;
    opt.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>();

// ----------------------------
// SMTP
// ----------------------------
builder.Services.Configure<Settings>(
    builder.Configuration.GetSection("Smtp"));

builder.Services.AddScoped<IEmailSender, EmailSender>();

// ----------------------------
// PDF
// ----------------------------
builder.Services.AddScoped<IEmployeeCvPdfGenerator, EmployeeCvPdfGenerator>();

// ----------------------------
// Application Services
// ----------------------------
builder.Services.AddScoped<IEmployeeRegisterService, EmployeeRegisterService>();
builder.Services.AddScoped<IEmployeeProfileService, EmployeeProfileService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IEmployeeAuthService, EmployeeAuthService>();

// ----------------------------
// JWT
// ----------------------------
var secret = builder.Configuration["JWT_SECRET"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT_ISSUER"],
            ValidAudience = builder.Configuration["JWT_AUDIENCE"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ----------------------------
// Pipeline
// ----------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

