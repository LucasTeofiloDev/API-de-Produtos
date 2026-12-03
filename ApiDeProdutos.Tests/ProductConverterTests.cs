using System;
using System.Collections.Generic;
using System.Text;
using ApiDeProdutos.Model;
using ApiDeProdutos.Tests;
using ApiDeProdutos.Data.Convert.Implementations.v2;
using FluentAssertions;

namespace ApiDeProdutos.Tests
{
    public class ProductConverterTests
    {
        // O xUnit usa [Fact] para descobrir e executar este método como teste.
        [Fact]
        public void Parse_DevePreservarPrecoDoProduto()
        {
            // Arrange: criamos um produto com um preço conhecido para usar como entrada.
            var product = new Product
            {
                Name = "Teclado",
                Category = "Periféricos",
                // O sufixo m indica que 149.90 é um valor do tipo decimal.
                Price = 149.90m
            };
            // O using da V2 indica qual ProductConverter estamos instanciando.
            var convert = new ProductConverter();
            // Act: convertemos o produto e guardamos o DTO retornado.
            var productDto = convert.Parse(product);
            // Assert: comparamos o preço esperado (primeiro argumento) com o recebido no DTO.
            Assert.Equal(149.90m, productDto.Price);
        }

    }
}
