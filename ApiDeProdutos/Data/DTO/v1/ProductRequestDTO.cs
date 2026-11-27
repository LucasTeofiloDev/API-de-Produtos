namespace ApiDeProdutos.Data.DTO.v1
{
    public class ProductRequestDTO
    {

        public required string Name { get; set; }

        public decimal Price { get; set; }
        public required string Category { get; set; }
    }
}
