using Microsoft.EntityFrameworkCore;
using WellRoundedHost.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<HostDbContext>(options =>
    options.UseSqlite("Data Source=wellroundedhost.db"));

var app = builder.Build();

// Ensure Database and Seed Initial Data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HostDbContext>();
    db.Database.EnsureCreated();
    db.SeedInitialData();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
