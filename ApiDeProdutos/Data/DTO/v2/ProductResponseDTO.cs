namespace ApiDeProdutos.Data.DTO.v2
{
    public class ProductResponseDTO
    {
        public long Id { get; set; }
        public required string Name { get; set; }

        public decimal Price { get; set; }
        
    }
}
