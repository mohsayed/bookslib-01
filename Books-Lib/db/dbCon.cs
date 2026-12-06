using System;
using Books_Lib.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
namespace Books_Lib.db;

public class dbCon : DbContext
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var configuration = new ConfigurationBuilder()
        .AddUserSecrets<dbCon>()
        .Build();

        var connectionString = configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

        //base.OnConfiguring(optionsBuilder);
        //optionsBuilder.UseSqlite("Data Source=Library.db")
        optionsBuilder.UseSqlite(connectionString)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging();
    }

}
