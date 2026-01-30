using EPcore.configuration;
using Microsoft.EntityFrameworkCore;
using api.Models;

namespace EPcore.Data;

public class DBconfiguration : DbContext
{
    public DBconfiguration(DbContextOptions<DBconfiguration> options) : base(options)
    {
    }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Comment> Comments { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.ApplyConfiguration(new StockConfiguration());
        //modelBuilder.ApplyConfiguration(new CommentConfiguration());
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DBconfiguration).Assembly);
        // this will fetch all configurations from the assembly where BDconfiguration is defined,
        // ie. from configuration folder it will fetch all the configurations.
    }
}