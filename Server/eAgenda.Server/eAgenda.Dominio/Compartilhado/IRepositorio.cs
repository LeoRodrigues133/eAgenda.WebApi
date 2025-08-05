namespace eAgenda.Dominio.Compartilhado;
public interface IRepositorio<T> where T : Entidade<T>
{
    void Inserir(T entidade);
    void Editar(T entidade);
    void Excluir(T entidade);
    List<T> SelecionarTodos();
    T SelecionarPorId(Guid Id);

    Task<bool> InserirAsync();
    Task<List<T>> SelecionarTodosAsync();
    Task<T> SelecionarPorIdAsync(Guid Id);

}
