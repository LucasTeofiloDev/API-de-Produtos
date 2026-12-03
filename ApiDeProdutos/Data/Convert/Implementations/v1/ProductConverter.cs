using ApiDeProdutos.Data.Convert.Contract;
using ApiDeProdutos.Data.DTO.v1;
using ApiDeProdutos.Model;




namespace ApiDeProdutos.Data.Convert.Implementations.v1
{
    public class ProductConverter : IParse<ProductRequestDTO, Product>
    {
        public Product Parse(ProductRequestDTO origem)
        {
            return new Product
            {

                Name = origem.Name,
                Price = origem.Price,
                Category = origem.Category

            };
        }

        public ProductResponseDTO Parse(Product origem)
        {
            return new ProductResponseDTO
            {
                Id = origem.Id,
                Name = origem.Name,
                Price = origem.Price,
                Category = origem.Category

            };
        }

        public List<Product> ParseList(List<ProductRequestDTO> origem)
        {
            return origem.Select(item => Parse(item)).ToList();
        }

        public List<ProductResponseDTO> ParseList(List<Product> origem)
        {
            return origem.Select(item => Parse(item)).ToList();
        }
    }
}
