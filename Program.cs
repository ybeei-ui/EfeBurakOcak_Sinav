using Microsoft.EntityFrameworkCore;
using AdSoyad_Sinav;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Sınav Yönergesi: builder.Build(); satırından ÖNCE Context'i tanıtıyoruz.
builder.Services.AddDbContext<KampusContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SomeeBaglantisi")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();