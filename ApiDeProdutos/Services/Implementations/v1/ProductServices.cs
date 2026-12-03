using ApiDeProdutos.Data.Convert.Implementations.v1;
using ApiDeProdutos.Data.DTO.v1;
using ApiDeProdutos.Model;
using ApiDeProdutos.Repository.Interfaces;
using ApiDeProdutos.Services.Interfaces.v1;

namespace ApiDeProdutos.Services.Implementations.v1
{
    public class ProductServices : IProductServices
    {

        private readonly IRepository<Product> _repository;
        private readonly ProductConverter _converter;

        public ProductServices(IRepository<Product> repository, ProductConverter converter)
        {
            _repository = repository;
            _converter = converter;
        }

        public ProductResponseDTO CadastrarProduto(ProductRequestDTO product)
        {
            var productEntity = _converter.Parse(product);
            var entity = _repository.CadastrarProduto(productEntity);
            return _converter.Parse(entity);
        }

        public List<ProductResponseDTO> BuscarTodos()
        {

            var products = _repository.BuscarTodos();
            var productDTOs = _converter.ParseList(products);
            return productDTOs;
        }

        public ProductResponseDTO? BuscarPorId(int id)
        {
            var entity = _repository.BuscarPorId(id);
            if (entity == null) return null;

            return _converter.Parse(entity);
        }

        public ProductResponseDTO AtualizarProduto(ProductRequestDTO product)
        {
            var productEntity = _converter.Parse(product);
            var entity = _repository.AtualizarProduto(productEntity);
            return _converter.Parse(entity);
        }

        public void ExcluirProduto(int id)
        {
            _repository.ExcluirProduto(id);
        }
    }
}
