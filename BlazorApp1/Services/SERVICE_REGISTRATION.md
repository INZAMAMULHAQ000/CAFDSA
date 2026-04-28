# Service Registration Guide

## Register PersonService in Program.cs

Add the following line to your `Program.cs` file to register the PersonService:

```csharp
// Add this with your other service registrations
builder.Services.AddScoped<PersonService>();
```

## Complete Example

```csharp
using BlazorApp1.Components;
using BlazorApp1.Data;
using BlazorApp1.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Database Context
builder.Services.AddDbContext<CafmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Services
builder.Services.AddScoped<PersonService>();  // ← Add this line

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
```

## Usage in Razor Components

```razor
@page "/people"
@inject PersonService PersonService

<h3>People Management</h3>

@code {
    private List<Person> people = new();

    protected override async Task OnInitializedAsync()
    {
        people = await PersonService.GetAllPeopleAsync();
    }
}
```

## Usage in Code-Behind

```csharp
public partial class PeopleLookup
{
    [Inject]
    private PersonService PersonService { get; set; } = default!;

    private List<Person> people = new();

    protected override async Task OnInitializedAsync()
    {
        people = await PersonService.GetAllPeopleAsync();
    }
}
```

## Additional Services to Consider

You may want to create additional specialized services:

```csharp
// In Program.cs
builder.Services.AddScoped<PersonService>();
builder.Services.AddScoped<AuthenticationService>();  // For login/logout
builder.Services.AddScoped<EmployeeService>();        // Employee-specific operations
builder.Services.AddScoped<CustomerService>();        // Customer-specific operations
builder.Services.AddScoped<VendorService>();          // Vendor-specific operations
```
