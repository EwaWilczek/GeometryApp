var builder = WebApplication.CreateBuilder(args);

// Dodaj usugi
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline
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

Console.WriteLine("========================================");
Console.WriteLine("Resource Manager UI uruchomiony!");
Console.WriteLine("Otwórz: https://localhost:7002");
Console.WriteLine("========================================");

app.Run();
