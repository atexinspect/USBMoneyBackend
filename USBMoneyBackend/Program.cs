using CommunityToolkit.Datasync.Server;
using Microsoft.EntityFrameworkCore;
using USBMoneyBackend;
using USBMoneyBackend.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FinanceDatabase");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Connection string 'FinanceDatabase' is not configured. Set ConnectionStrings__FinanceDatabase for the Azure SQL database.");

builder.Services.AddDbContext<FinanceDbContext>(options => options.UseSqlServer(connectionString,
    sql => sql.EnableRetryOnFailure()));
builder.Services.AddDatasyncServices();
builder.Services.AddControllers();

var app = builder.Build();

if (app.Configuration.GetValue("Database:MigrateOnStartup", false))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<FinanceDbContext>().Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseSyncApiKey();
app.MapGet("/", () => "USBMoney sync service is running.");
app.MapControllers();

app.Run();
