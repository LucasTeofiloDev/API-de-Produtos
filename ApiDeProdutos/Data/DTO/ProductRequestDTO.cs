namespace ApiDeProdutos.Data.DTO
{
    public class ProductRequestDTO
    {

        public required string Name { get; set; }

        public decimal Price { get; set; }
        public required string Category { get; set; }
    }
}
