using eAgenda.Dominio.Compartilhado;
using Microsoft.EntityFrameworkCore;

namespace eAgenda.Infra.Compartilhado;

public class RepositorioBase<TEntity> where TEntity : Entidade<TEntity>
{
    protected DbSet<TEntity> entities;
    public virtual void Inserir(TEntity entity)
    {
        entities.Add(entity);
    }

    public virtual void Editar(TEntity entity)
    {
        entities.Update(entity);
    }

    public virtual void Excluir(TEntity entity)
    {
        entities.Remove(entity);
    }

    public virtual List<TEntity> SelecionarTodos()
    {
        return entities.ToList();
    }

    public virtual TEntity SelecionarPoId(Guid Id)
    {
        return entities.SingleOrDefault(x => x.Id == Id)!;
    }

    public virtual async Task<TEntity> SelecionarPorIdAsync(Guid Id)
    {
        return await entities.SingleOrDefaultAsync(x => x.Id == Id);
    }

    public virtual async Task<List<TEntity>> SelecionarTodosAsync()
    {
        return await entities.ToListAsync();
    }

    public virtual async Task<bool> InserirAsync(TEntity entity)
    {
        entities.Add(entity);

        return true;
    }
}
