using ApiDeProdutos.Model;
using ApiDeProdutos.Data.DTO;

namespace ApiDeProdutos.Services.Interfaces
{
    public interface IProductServices
    {

        public Product CadastrarProduto(ProductDTO product);
        public List<ProductDTO> BuscarTodos();
        public Product? BuscarPorId(int id);
        public Product AtualizarProduto(ProductDTO product);
        public void ExcluirProduto(int id);


    }
}
