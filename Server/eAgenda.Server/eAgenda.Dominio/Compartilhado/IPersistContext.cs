namespace eAgenda.Dominio.Compartilhado;
public interface IPersistContext
{
    void UndoChanges();
    void SaveChanges();
    Task<bool> SaveChangesAsync();
}
