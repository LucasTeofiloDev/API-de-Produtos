using ApiDeProdutos.Model;
using ApiDeProdutos.Model.Base;
using ApiDeProdutos.Model.Context;
using ApiDeProdutos.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiDeProdutos.Repository.Implementations
{
    public class Repository<T> : IRepository<T> where T : BaseEntitiy
    {

        private readonly MSSQLContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(MSSQLContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public T CadastrarProduto(T item)
        {
             _dbSet.Add(item); // Marca a entidade para inserção
            _context.SaveChanges(); // Persiste a alteração no banco
            return item;
        }

        public List<T> BuscarTodos()
        {
            return _dbSet.ToList();
        }

        public T? BuscarPorId(long id)
        {
            return _dbSet.Find(id);
            
        }

        public T AtualizarProduto(T item)
        {
            _dbSet.Update(item);
            _context.SaveChanges();
            return item;
        }

        public void ExcluirProduto(long id)
        {
           var excluirProduto =  _dbSet.Find(id);
            if (excluirProduto == null) throw new Exception("Não existe esse produto");
           
            _dbSet.Remove(excluirProduto);
            _context.SaveChanges();
        }
    }
}
