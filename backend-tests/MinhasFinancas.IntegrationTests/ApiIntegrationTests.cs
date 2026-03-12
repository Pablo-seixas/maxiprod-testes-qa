using System;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Xunit;

namespace MinhasFinancas.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _fixture;

    public ApiIntegrationTests(ApiFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task GetPessoasDeveRetornar200()
    {
        var response = await _fixture.Client.GetAsync("/api/v1/Pessoas");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetTransacoesDeveRetornar200()
    {
        var response = await _fixture.Client.GetAsync("/api/v1/Transacoes");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CriarReceitaParaMenorDeveRetornar400()
    {
        var pessoas = await _fixture.Client.GetFromJsonAsync<PagedResult<PessoaDto>>("/api/v1/Pessoas");
        var categorias = await _fixture.Client.GetFromJsonAsync<PagedResult<CategoriaDto>>("/api/v1/Categorias");

        Assert.NotNull(pessoas);
        Assert.NotNull(categorias);

        var menor = pessoas!.Items.First(p => p.Nome == "Pedro Oliveira");
        var categoriaReceita = categorias!.Items.First(c => c.Descricao == "Salário");

        var payload = new
        {
            descricao = "Teste receita menor integracao",
            valor = 100,
            tipo = 1,
            categoriaId = categoriaReceita.Id,
            pessoaId = menor.Id,
            data = DateTime.Today.ToString("yyyy-MM-dd")
        };

        var response = await _fixture.Client.PostAsJsonAsync("/api/v1/Transacoes", payload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

public sealed class PagedResult<T>
{
    [JsonPropertyName("items")]
    public T[] Items { get; set; } = Array.Empty<T>();
}

public sealed class PessoaDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("nome")]
    public string Nome { get; set; } = string.Empty;
}

public sealed class CategoriaDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("descricao")]
    public string Descricao { get; set; } = string.Empty;
}
