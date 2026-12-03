# API de Produtos

API REST em C# e ASP.NET Core 10 para gerenciar produtos com SQL Server. O projeto reúne três práticas de backend: organizar um CRUD em camadas, evoluir o contrato HTTP com versões e testar o mapeamento de dados com xUnit.

## O que o projeto demonstra

- **CRUD de produtos** com endpoints para cadastrar, listar, buscar por ID, atualizar e excluir.
- **Versionamento por URL** com controllers, DTOs, serviços e conversores da V1 e da V2 separados por namespace. A V1 também atende a URL original.
- **Persistência compartilhada** com Entity Framework Core 10, SQL Server e `IRepository<Product>`.
- **Injeção de dependência** com registros `Scoped` para os serviços e conversores de cada versão.
- **Migrações e dados de exemplo** executados pelo Evolve na inicialização, com registros da aplicação pelo Serilog.
- **Teste unitário** que verifica se o conversor da V2 preserva o preço de um produto.

## Versões e endpoints

| Versão | Rota base | Campos da resposta |
| --- | --- | --- |
| V1 | `/api/Product/v1` ou `/api/Product` | `id`, `name`, `price`, `category` |
| V2 | `/api/Product/v2` | `id`, `name`, `price` |

As duas versões recebem `name`, `price` e `category` no corpo do cadastro e da atualização. Na V2, a categoria continua sendo recebida e armazenada. Ela foi omitida da resposta para praticar a evolução de um contrato sem modificar o da V1.

| Método | V1 | V2 | Operação |
| --- | --- | --- | --- |
| GET | `/api/Product/v1` | `/api/Product/v2` | Listar produtos |
| GET | `/api/Product/v1/{id}` | `/api/Product/v2/{id}` | Buscar um produto |
| POST | `/api/Product/v1` | `/api/Product/v2` | Cadastrar um produto |
| PUT | `/api/Product/v1/{id}` | `/api/Product/v2/{id}` | Atualizar um produto |
| DELETE | `/api/Product/v1/{id}` | `/api/Product/v2/{id}` | Excluir um produto |

Na V1, os mesmos métodos também estão disponíveis em `/api/Product` e `/api/Product/{id}`, conforme a operação. Uma consulta por ID retorna `200 OK` quando encontra o produto e `404 Not Found` quando ele não existe.

**Exemplo de resposta da V1**

```json
{
  "id": 1,
  "name": "TV",
  "price": 1000,
  "category": "Electronics"
}
```

**Exemplo de resposta da V2 para o mesmo produto**

```json
{
  "id": 1,
  "name": "TV",
  "price": 1000
}
```

## Como o código está organizado

O controller recebe a requisição e chama o serviço da versão correspondente. O serviço usa o repositório para persistir ou buscar entidades `Product`. O conversor traduz essas entidades para o DTO da versão usada, ou transforma o DTO de entrada em uma entidade para gravação.

| Local | Responsabilidade |
| --- | --- |
| [Controllers](ApiDeProdutos/Controllers) | Rotas HTTP, entrada da requisição e status da resposta. |
| [Data/DTO](ApiDeProdutos/Data/DTO) | Contratos de entrada e saída da V1 e da V2. |
| [Data/Convert](ApiDeProdutos/Data/Convert) | Mapeamento manual entre DTOs e a entidade `Product`. |
| [Services](ApiDeProdutos/Services) | Contratos e implementações que coordenam o CRUD de cada versão. |
| [Repository](ApiDeProdutos/Repository) e [Model](ApiDeProdutos/Model) | Repositório genérico, entidade de produto e contexto do EF Core. |
| [Program.cs](ApiDeProdutos/Program.cs) e [Configurations](ApiDeProdutos/Configurations) | Registros de DI, SQL Server, migrações e configuração de logs. |
| [ApiDeProdutos.Tests](ApiDeProdutos.Tests) | Projeto xUnit que referencia a aplicação e testa o conversor da V2. |

## Como executar

Você precisa do SDK do .NET 10 e, para rodar a API, de uma instância acessível do SQL Server. Os comandos abaixo usam PowerShell com autenticação integrada e um banco local chamado `api_produts`. Ajuste a conexão de acordo com sua instância.

```powershell
git clone https://github.com/LucasTeofiloDev/API-de-Produtos.git
cd API-de-Produtos
dotnet restore ApiDeProdutos.slnx

$env:ConnectionStrings__DefaultConnection = 'Server=localhost;Database=api_produts;Trusted_Connection=True;TrustServerCertificate=True'
Set-Location ApiDeProdutos
dotnet run --launch-profile https
```

Crie o banco se ele ainda não existir. Na inicialização, o Evolve aplica [V3, criação da tabela de produtos](ApiDeProdutos/db/migrations/V3__Create_Table_Product.sql) e [V4, dados de exemplo](ApiDeProdutos/db/dataset/V4__Populate_Table_Product.sql). Esses números pertencem ao histórico do banco. As versões públicas da API seguem a numeração das rotas. Execute a partir da pasta `ApiDeProdutos` para que os caminhos relativos dos scripts sejam encontrados.

O perfil `https` usa `https://localhost:7166` e `http://localhost:5093`. Para testar no Postman, liste os produtos, escolha um ID existente e consulte o mesmo produto nas duas versões. Por exemplo, com o ID `1` e o certificado local confiável:

```powershell
curl.exe https://localhost:7166/api/Product/v1/1
curl.exe https://localhost:7166/api/Product/v2/1
```

## Teste unitário

A partir da raiz do repositório:

```powershell
dotnet test ApiDeProdutos.slnx
```

O teste [Parse_DevePreservarPrecoDoProduto](ApiDeProdutos.Tests/ProductConverterTests.cs) segue o padrão **Arrange, Act, Assert**. Ele cria um produto com preço conhecido, chama `Parse` no conversor V2 e compara o preço do DTO com o valor esperado usando `Assert.Equal`. O teste executa em memória, sem iniciar a API ou conectar ao banco.

## Limitações atuais

- O `PUT` está exposto nas duas versões, mas ainda precisa repassar o ID da rota ao serviço para atualizar o produto correto.
- A cobertura automatizada atual se concentra no preço retornado pelo conversor da V2. As rotas e a persistência ficam fora desse teste unitário.

## Autor e licença

Desenvolvido por [Lucas Teofilo](https://github.com/LucasTeofiloDev). Distribuído sob a [licença MIT](LICENSE).
