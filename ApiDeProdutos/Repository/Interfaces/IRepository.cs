using ApiDeProdutos.Model;
using ApiDeProdutos.Model.Base;

namespace ApiDeProdutos.Repository.Interfaces
{
    public interface IRepository<T> where T : BaseEntitiy 
    {
        public T CadastrarProduto(T item);
        public List<T> BuscarTodos();
        public T? BuscarPorId(long id);
        public T AtualizarProduto(T item);
        public void ExcluirProduto(long id);
    }
}
