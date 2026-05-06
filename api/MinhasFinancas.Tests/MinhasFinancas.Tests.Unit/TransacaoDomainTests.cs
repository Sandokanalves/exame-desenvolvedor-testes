using FluentAssertions;
using MinhasFinancas.Domain.Entities;


namespace MinhasFinancas.Tests.Unit;

public class TransacaoTests
{
    [Fact(DisplayName = "Não deve permitir receita para menor de idade")]
    public void Deve_Gerar_Erro_Quando_For_Menor_De_Idade_Tiver_Receita()
    {
        var pessoaMenor = new Pessoa
        {
            Nome = "Criança Teste",
            DataNascimento = DateTime.Today.AddYears(-10)
        };

        var categoriaReceita = new Categoria
        {
            Descricao = "Salário",
            Finalidade = Categoria.EFinalidade.Receita
        };

        var transacao = new Transacao
        {
            Tipo = Transacao.ETipo.Receita,
            Valor = 100,
            Descricao = "Teste"
        };
    }
}
