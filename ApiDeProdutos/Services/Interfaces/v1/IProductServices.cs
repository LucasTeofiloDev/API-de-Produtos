using ApiDeProdutos.Data.DTO.v1;

namespace ApiDeProdutos.Services.Interfaces.v1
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
