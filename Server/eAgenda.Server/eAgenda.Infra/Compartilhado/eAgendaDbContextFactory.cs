using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace eAgenda.Infra.Compartilhado;

public class eAgendaDbContextFactory : IDesignTimeDbContextFactory<eAgendaDbContext>
{
    public eAgendaDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<eAgendaDbContext>();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        string ConnectionString = configuration.GetConnectionString("Default")!;

        builder.UseNpgsql(ConnectionString); // Precisa da biblioteca Npgsql.EntityFrameworkCore.PostgreSQL

        return new eAgendaDbContext(builder.Options);
    }
}