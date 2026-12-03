using ApiDeProdutos.Data.DTO.v1;
using ApiDeProdutos.Services.Interfaces.v1;
using Microsoft.AspNetCore.Mvc;

namespace ApiDeProdutos.Controllers.v1
{
    [ApiController]
    [Route("api/[controller]/v1")]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices _productServices;

        private readonly ILogger<ProductController> _logger;

        public ProductController(
            IProductServices productServices,
            ILogger<ProductController> logger)
        {
            _productServices = productServices;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public IActionResult ProdutoPorId(int id)
        {
            var product = _productServices.BuscarPorId(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpGet]
        public IActionResult TodosProdutos()
        {
            var product = _productServices.BuscarTodos();
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public IActionResult CriarProduto([FromBody] ProductRequestDTO product)
        {
            if (product == null)
            {
                throw new Exception("Product na CriarProduto é nulo");
            }
            var createProduct = _productServices.CadastrarProduto(product);
            if (createProduct == null) return NotFound();
            return Ok(createProduct);
        }

        [HttpPut("{id}")]
        public IActionResult AtualizarProdutos(int id, [FromBody] ProductRequestDTO product)
        {
            var updateProduct = _productServices.AtualizarProduto(product);
            if (updateProduct == null) return NotFound();
            return Ok(updateProduct);
        }

        [HttpDelete("{id}")]
        public IActionResult DeletarProduto(int id)
        {

            _productServices.ExcluirProduto(id);
            return NoContent();


        }
    }
}
