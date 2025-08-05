using eAgenda.Dominio.Compartilhado;
using eAgenda.Dominio.ModuloAutenticacao;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Reflection;

namespace eAgenda.Infra.Compartilhado;

public class eAgendaDbContext : IdentityDbContext<Usuario, IdentityRole<Guid>, Guid>, IPersistContext
{
    private Guid UsuarioId;

    public eAgendaDbContext(DbContextOptions options, ITenantProvider provider = null)
    {
        if (provider is not null)
            UsuarioId = provider.UsuarioId;
    }
    public eAgendaDbContext()
    {

    }

    public async Task<bool> SaveContextChangesAsync()
    {
        int registrosAfetados = await SaveChangesAsync();

        return registrosAfetados > 0;
    }

    public void SaveContextChanges()
    {
        SaveChanges();
    }

    public void UndoContextChanges()
    {
        var registrosAfetados = ChangeTracker.Entries()
            .Where(x => x.State != EntityState.Unchanged)
            .ToList();

        foreach (var registro in registrosAfetados)
        {
            switch (registro.State)
            {
                case EntityState.Added:
                    registro.State = EntityState.Detached;
                    break;

                case EntityState.Deleted:
                    registro.State = EntityState.Unchanged;
                    break;

                case EntityState.Modified:
                    registro.State = EntityState.Unchanged;
                    registro.CurrentValues.SetValues(registro.CurrentValues);
                    break;

                default:
                    break;
            }
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        ILoggerFactory loggerFactory = LoggerFactory.Create((x) =>
        {
            x.AddSerilog(Log.Logger);
        });

        optionsBuilder.UseLoggerFactory(loggerFactory);

        optionsBuilder.EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        Type tipo = typeof(eAgendaDbContext);

        Assembly dllConfigurationOrm = tipo.Assembly;

        builder.ApplyConfigurationsFromAssembly(dllConfigurationOrm);

        builder.Entity<Entidade<Usuario>>().HasQueryFilter(x => x.UsuarioId == UsuarioId);
    }
}