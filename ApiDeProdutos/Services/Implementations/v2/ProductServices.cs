using ApiDeProdutos.Data.DTO.v2;
using ApiDeProdutos.Repository.Interfaces;
using ApiDeProdutos.Services.Interfaces.v2;
using ApiDeProdutos.Model;
using ApiDeProdutos.Data.Convert.Implementations.v2;

namespace ApiDeProdutos.Services.Implementations.v2;

public class ProductServices : IProductServices
{
    private readonly IRepository<Product> _productRepository;
    private readonly ProductConverter _converter;

    public ProductServices(IRepository<Product> productRepository, ProductConverter converter)
    {
        _productRepository = productRepository;
        _converter = converter;
    }

    public ProductResponseDTO AtualizarProduto(ProductRequestDTO product)
    {
        var productEntity = _converter.Parse(product);
        _productRepository.AtualizarProduto(productEntity);
        return _converter.Parse(productEntity);
    }

    public ProductResponseDTO? BuscarPorId(int id)
    {
        var entity = _productRepository.BuscarPorId(id);
        if (entity == null) return null;
        return _converter.Parse(entity);
        
    }

    public List<ProductResponseDTO> BuscarTodos()
    {
       var products = _productRepository.BuscarTodos();
        return _converter.ParseList(products);
    }

    public ProductResponseDTO CadastrarProduto(ProductRequestDTO product)
    {
        var productEntity = _converter.Parse(product);
        var entity = _productRepository.CadastrarProduto(productEntity);  
        return _converter.Parse(entity);
    }

    public void ExcluirProduto(int id)
    {
        var BuscarID = _productRepository.BuscarPorId(id);
        if (BuscarID == null)
        {
            throw new Exception("Produto não encontrado");
        }
        var productEntity = _converter.Parse(BuscarID);
        _productRepository.ExcluirProduto(productEntity.Id);
    }
}
