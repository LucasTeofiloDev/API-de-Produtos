using ApiDeProdutos.Data.Convert.Contract;
using ApiDeProdutos.Model;
using ApiDeProdutos.Data.DTO;




namespace ApiDeProdutos.Data.Convert.Implementations
{
    public class ProductConverter : IParse<ProductDTO, Product>
    {
        public Product Parse(ProductDTO origem)
        {
            return new Product
            {
                Name = origem.Name,
                Price = origem.Price,
                Category = origem.Category

            };
        }

        public ProductDTO Parse(Product origem)
        {
            return new ProductDTO
            {
                Name = origem.Name,
                Price = origem.Price,
                Category = origem.Category

            };
        }

        public List<Product> ParseList(List<ProductDTO> origem)
        {
            return origem.Select(item => Parse(item)).ToList();
        }

        public List<ProductDTO> ParseList(List<Product> origem)
        {
            return origem.Select(item => Parse(item)).ToList();
        }
    }
}
