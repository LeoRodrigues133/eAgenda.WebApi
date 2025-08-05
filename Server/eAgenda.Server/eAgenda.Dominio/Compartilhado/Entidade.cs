using eAgenda.Dominio.ModuloAutenticacao;
using Taikandi;

namespace eAgenda.Dominio.Compartilhado
{
    public abstract class Entidade<T>
    {
        public Guid Id { get; set; }
        public Entidade()
        {
            Id = SequentialGuid.NewGuid(); // Gera guid sequencial, mais performático para banco;
            //Id = Guid.NewGuid(); // Gera guid fragmentado, o banco tem que reorganizar constantemente;
        }

        public Usuario Usuario { get; set; }
        public Guid UsuarioId { get; set; }

        public abstract void Atualizar();
    }
}
