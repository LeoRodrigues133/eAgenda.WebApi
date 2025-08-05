namespace eAgenda.Dominio.Compartilhado;
public interface IPersistContext
{
    void UndoContextChanges();
    void SaveContextChanges();
    Task<bool> SaveContextChangesAsync();
}
