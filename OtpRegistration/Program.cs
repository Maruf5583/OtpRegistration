using Microsoft.EntityFrameworkCore;
using OtpRegistration.Services.Interfaces;
using OtpRegistration.Web.Data;
using OtpRegistration.Web.Services;
using OtpRegistration.Web.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ✅ Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("db-connection")));

// ✅ Dependency Injection (VERY IMPORTANT)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<ISmsService, FakeSmsService>();

// ✅ OTP Settings bind
builder.Services.Configure<OtpSettings>(
    builder.Configuration.GetSection("OtpSettings"));

// ✅ Authentication (cookie)
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Auth/Login";
    });

var app = builder.Build();

// Middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // must
app.UseAuthorization();    // must

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Register}/{id?}");

app.Run();
