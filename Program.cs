using CardPortal.Data;
var b = WebApplication.CreateBuilder(args);
b.Services.AddControllersWithViews();
b.Services.AddSingleton<Db>();
b.Services.AddAuthentication("Cookies").AddCookie("Cookies", o => {
    o.LoginPath = "/Account/Login"; o.ExpireTimeSpan = TimeSpan.FromHours(8); o.SlidingExpiration = true;
});
b.Services.AddAuthorization(o => o.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser().Build());
var app = b.Build();
app.Services.GetRequiredService<Db>().SeedAdmin();
app.UseStaticFiles();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute("default", "{controller=CardHolders}/{action=Index}/{id?}");
app.Run();
