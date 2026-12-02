using PortfolioOrderApp.Test.Infrastructure;
using PortfolioOrderApp.Test.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<InstrumentCatalogService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<OrderTicketService>();
//builder.Services.AddSingleton<ComplianceAuditLogger>();
builder.Services.AddSingleton<ComplianceAuditLogger>();

builder.Services.AddSingleton<DepositRequestService>();
var app = builder.Build();

app.UseMiddleware<ComplianceTraceMiddleware>();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Instruments}/{action=Index}/{id?}");

app.Run();
