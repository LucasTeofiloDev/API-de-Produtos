using ApiDeProdutos.Data.DTO;

namespace ApiDeProdutos.Services.Interfaces
{
    public interface IProductServices
    {

        public ProductResponseDTO CadastrarProduto(ProductRequestDTO product);
        public List<ProductResponseDTO> BuscarTodos();
        public ProductResponseDTO? BuscarPorId(int id);
        public ProductResponseDTO AtualizarProduto(ProductRequestDTO product);
        public void ExcluirProduto(int id);


    }
}
