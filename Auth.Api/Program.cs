using Auth.Api.Data;
using Auth.Api.Models;
using Auth.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); builder.Services.AddOpenApi();
builder.Services.AddDbContext<AuthDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("AuthConnection")));
builder.Services.AddIdentityCore<ApplicationUser>(o => { o.Password.RequiredLength = 8; o.Password.RequireDigit = true; o.Password.RequireUppercase = true; o.User.RequireUniqueEmail = true; o.Lockout.MaxFailedAccessAttempts = 5; })
    .AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<AuthDbContext>().AddDefaultTokenProviders();
var jwt = builder.Configuration.GetSection("Jwt"); var key = jwt["Key"] ?? throw new InvalidOperationException("Configure Jwt:Key in User Secrets or environment variables.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(key))
    };
    o.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            if (context.AuthenticateFailure is SecurityTokenExpiredException)
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsync(JsonSerializer.Serialize(new { message = "El token ha expirado." }));
            }

            return Task.CompletedTask;
        }
    };
});
var googleId = builder.Configuration["Authentication:Google:ClientId"];
var googleSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleId) && !string.IsNullOrWhiteSpace(googleSecret))
{
    builder.Services.AddAuthentication().AddCookie("External").AddGoogle("Google", o =>
    {
        o.ClientId = googleId; o.ClientSecret = googleSecret;
        o.SignInScheme = "External"; o.CallbackPath = "/signin-google";
        o.Scope.Add("profile"); o.Scope.Add("email");
    });
}
builder.Services.AddAuthorization();
builder.Services.AddHttpClient("usuarios", c => { c.BaseAddress = new Uri(builder.Configuration["Services:UsuariosUrl"] ?? "https://localhost:7002/"); c.Timeout = TimeSpan.FromSeconds(10); });
builder.Services.AddHttpClient("notificaciones", c => { c.BaseAddress = new Uri(builder.Configuration["Services:NotificacionesUrl"] ?? "https://localhost:7003/"); c.Timeout = TimeSpan.FromSeconds(10); });
builder.Services.AddScoped<TokenService>();
var app = builder.Build(); if (app.Environment.IsDevelopment()) app.MapOpenApi(); app.UseHttpsRedirection(); app.UseStaticFiles(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.Run();
