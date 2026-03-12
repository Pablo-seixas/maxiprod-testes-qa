using System;
using MinhasFinancas.Domain.Entities;
using Xunit;

namespace MinhasFinancas.UnitTests;

public class RegrasPessoaTests
{
    [Fact]
    public void EhMaiorDeIdade_DeveRetornarFalse_QuandoPessoaForMenor()
    {
        var pessoa = new Pessoa
        {
            Nome = "Pedro Oliveira",
            DataNascimento = DateTime.Today.AddYears(-15)
        };

        Assert.False(pessoa.EhMaiorDeIdade());
    }

    [Fact]
    public void EhMaiorDeIdade_DeveRetornarTrue_QuandoPessoaForMaior()
    {
        var pessoa = new Pessoa
        {
            Nome = "Joao Silva",
            DataNascimento = DateTime.Today.AddYears(-20)
        };

        Assert.True(pessoa.EhMaiorDeIdade());
    }
}
