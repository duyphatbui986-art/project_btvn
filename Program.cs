var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//?? s? d?ng bi?n session, b?n c?n thêm d?ch v? session vào DI container
builder.Services.AddSession();//Khi này các tham s? s? m?c ??nh ???c l?u trong b? nh? c?a server, và s? b? m?t khi server kh?i ??ng l?i. N?u mu?n l?u session lâu dài h?n, b?n có th? c?u hình session ?? l?u vào c? s? d? li?u ho?c cache.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
//Kích ho?t session
app.UseSession();
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
