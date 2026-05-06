using Microsoft.EntityFrameworkCore;
using MinhasFinancas.Infrastructure.Data;
using MinhasFinancas.Infrastructure.Repositories;
using MinhasFinancas.Domain.Entities;
using FluentAssertions;

namespace MinhasFinancas.Tests.Integration;

public class PessoaRepositoryTests
{
    private MinhasFinancasDbContext GetContext()
    {
        var options = new DbContextOptionsBuilder<MinhasFinancasDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new MinhasFinancasDbContext(options);
    }

    [Fact]
    public async Task Deve_Excluir_Transacoes_Ao_Excluir_Pessoa()
    {
        var options = new DbContextOptionsBuilder<MinhasFinancasDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new MinhasFinancasDbContext(options);
        var repo = new PessoaRepository(context);

        var pessoa = new Pessoa { Nome = "João", DataNascimento = new DateTime(1990, 1, 1) };
        context.Pessoas.Add(pessoa);

        var categoria = new Categoria { Descricao = "Lazer", Finalidade = Categoria.EFinalidade.Despesa };
        context.Categorias.Add(categoria);

        await context.SaveChangesAsync();

        var transacao = new Transacao
        {
            Valor = 50,
            Descricao = "Cinema",
            Tipo = Transacao.ETipo.Despesa,
            Data = DateTime.Now
        };

        transacao.GetType().GetProperty("PessoaId")?.SetValue(transacao, pessoa.Id);
        transacao.GetType().GetProperty("CategoriaId")?.SetValue(transacao, categoria.Id);

        context.Transacoes.Add(transacao);
        await context.SaveChangesAsync();

        await repo.DeleteAsync(pessoa.Id);
        await context.SaveChangesAsync();

        var totalTransacoes = await context.Transacoes.CountAsync();
        var pessoaExiste = await context.Pessoas.AnyAsync(p => p.Id == pessoa.Id);

        totalTransacoes.Should().Be(0);
        pessoaExiste.Should().BeFalse();
    }
}
