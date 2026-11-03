using ApiDeProdutos.Data.Convert.Implementations;
using ApiDeProdutos.Model;
using ApiDeProdutos.Model.Context;
using ApiDeProdutos.Repository.Interfaces;
using ApiDeProdutos.Services.Interfaces;
using ApiDeProdutos.Data.DTO;

namespace ApiDeProdutos.Services.Implementations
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

        public Product CadastrarProduto(ProductDTO product)
        {
            var productEntity = _converter.Parse(product);
            var entity = _repository.CadastrarProduto(productEntity);
            return entity;
        }

        public List<ProductDTO> BuscarTodos()
        {

            var products = _repository.BuscarTodos();
            var productDTOs = _converter.ParseList(products);
            return productDTOs;
        }

        public Product? BuscarPorId(int id)
        {

            return _repository.BuscarPorId(id);
        }

        public Product AtualizarProduto(ProductDTO product)
        {
            var productEntity = _converter.Parse(product);
            var entity = _repository.AtualizarProduto(productEntity);
            return entity;
        }

        public void ExcluirProduto(int id)
        {
            _repository.ExcluirProduto(id);
        }
    }
}
