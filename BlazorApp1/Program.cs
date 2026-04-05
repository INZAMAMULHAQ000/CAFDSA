using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR();

builder.Services.AddDbContextFactory<CafmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<BlazorApp1.Services.NotificationService>();
builder.Services.AddScoped<BlazorApp1.Services.NotificationDispatcher>();
builder.Services.AddScoped<BlazorApp1.Services.AuthService>();
builder.Services.AddScoped<BlazorApp1.Services.SlaService>();


var app = builder.Build();

// Initialize Development Seed Data
if (app.Environment.IsDevelopment())
{
    var contextFactory = app.Services.GetRequiredService<IDbContextFactory<CafmDbContext>>();
    using var context = contextFactory.CreateDbContext();
    BlazorApp1.Data.DevDataSeeder.Seed(context);
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<BlazorApp1.Hubs.NotificationHub>("/notificationHub");

app.Run();
