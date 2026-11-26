using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UTB.Utulek.Application.Abstraction;
using UTB.Utulek.Application.Implementation;
using UTB.Utulek.Domain.Interfaces;
using UTB.Utulek.Domain.Repositories;
using UTB.Utulek.Infrastructure.Database;
using UTB.Utulek.Infrastructure.Identity;
using UTB.Utulek.Infrastructure.Repositories;
using UTB.Utulek.Infrastructure.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("MySQL");
var serverVersion = ServerVersion.AutoDetect(connectionString);
builder.Services.AddDbContext<UtulekDbContext>
    (optionBuilder => optionBuilder.UseMySql(connectionString, serverVersion));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<UtulekDbContext>()
    .AddDefaultTokenProviders();

// Pravidla hesla zůstávají výchozí.
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 10;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);

    options.User.RequireUniqueEmail = true;
});

// AccessDeniedPath se záměrně nenastavuje: přístup bez oprávnění má dál končit 404.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.LoginPath = "/Security/Account/Login";
    options.LogoutPath = "/Security/Account/Logout";
});

builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<ISpeciesRepository, SpeciesRepository>();
builder.Services.AddScoped<IVirtualAdoptionRepository, VirtualAdoptionRepository>();
builder.Services.AddScoped<IAnimalUpdateRepository, AnimalUpdateRepository>();
builder.Services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
builder.Services.AddScoped<IAuthManager, AuthManager>();

builder.Services.AddSingleton<IImageStorage>(new ImageStorage(builder.Environment.WebRootPath));
builder.Services.AddScoped<IAnimalAppService, AnimalAppService>();
builder.Services.AddScoped<ISpeciesAppService, SpeciesAppService>();
builder.Services.AddScoped<IVirtualAdoptionAppService, VirtualAdoptionAppService>();
builder.Services.AddScoped<IAnimalUpdateAppService, AnimalUpdateAppService>();
builder.Services.AddScoped<IUserAppService, UserAppService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
// Fotky nahrané za běhu (wwwroot/img/animals) MapStaticAssets nezná, ty obslouží UseStaticFiles.
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "Areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
