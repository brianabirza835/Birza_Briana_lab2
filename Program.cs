using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Birza_Briana_lab2.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<Birza_Briana_lab2Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Birza_Briana_lab2Context") ?? throw new InvalidOperationException("Connection string 'Birza_Briana_lab2Context' not found.")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
