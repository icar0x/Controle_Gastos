using ControleGastos.Api.Data;
using ControleGastos.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Api.Services;

public class PessoaService
{
    private readonly AppDbContext _contexto;

    public PessoaService(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<Pessoa> CriarPessoaAsync(Pessoa pessoa)
    {
        _contexto.Pessoas.Add(pessoa);
        await _contexto.SaveChangesAsync();
        return pessoa;
    }

    public async Task<List<Pessoa>> ListarPessoasAsync()
    {
        return await _contexto.Pessoas.ToListAsync();
    }

    public async Task<(bool Sucesso, int CodigoStatus)> DeletarPessoaAsync(Guid id)
    {
        var pessoa = await _contexto.Pessoas.FindAsync(id);

        if (pessoa is null)
            return (false, 404);

        _contexto.Pessoas.Remove(pessoa);
        await _contexto.SaveChangesAsync();

        return (true, 204);
    }

    // RF: totais de uma pessoa especifica
    public async Task<(bool Sucesso, decimal Receitas, decimal Despesas, decimal Saldo)> ObterTotaisPorPessoaAsync(Guid pessoaId)
    {
        var pessoaExiste = await _contexto.Pessoas.AnyAsync(p => p.Id == pessoaId);
        if (!pessoaExiste)
            return (false, 0, 0, 0);

        var receitas = await _contexto.Transacoes
            .Where(t => t.PessoaId == pessoaId && t.Tipo == TipoTransacao.Receita)
            .SumAsync(t => t.Valor);

        var despesas = await _contexto.Transacoes
            .Where(t => t.PessoaId == pessoaId && t.Tipo == TipoTransacao.Despesa)
            .SumAsync(t => t.Valor);

        return (true, receitas, despesas, receitas - despesas);
    }

    // RF: total geral de todas as pessoas
    public async Task<(decimal Receitas, decimal Despesas, decimal Saldo)> ObterTotalGeralAsync()
    {
        var receitas = await _contexto.Transacoes
            .Where(t => t.Tipo == TipoTransacao.Receita)
            .SumAsync(t => t.Valor);

        var despesas = await _contexto.Transacoes
            .Where(t => t.Tipo == TipoTransacao.Despesa)
            .SumAsync(t => t.Valor);

        return (receitas, despesas, receitas - despesas);
    }
}