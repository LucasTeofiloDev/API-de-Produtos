namespace ApiDeProdutos.Data.DTO.v1
{
    public class ProductResponseDTO
    {
        public long Id { get; set; }
        public required string Name { get; set; }

        public decimal Price { get; set; }
        public required string Category { get; set; }
    }
}
