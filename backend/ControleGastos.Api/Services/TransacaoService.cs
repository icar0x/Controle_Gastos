using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.Domain;

namespace ControleGastos.Api.Services;

public class TransacaoService
{
    private readonly AppDbContext _contexto;

    public TransacaoService(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<(bool Sucesso, string? Erro, int CodigoStatus, Transacao? Transacao)> CriarTransacaoAsync(Transacao transacao)
    {
        var pessoa = await _contexto.Pessoas.FindAsync(transacao.PessoaId);

        // RF: a pessoa referenciada precisa existir
        if (pessoa is null)
            return (false, "Pessoa nao encontrada.", 404, null);

        // RF: menor de 18 anos so pode cadastrar despesa
        if (pessoa.Idade < 18 && transacao.Tipo == TipoTransacao.Receita)
            return (false, "Pessoa menor de idade nao pode cadastrar receita.", 400, null);

        _contexto.Transacoes.Add(transacao);
        await _contexto.SaveChangesAsync();

        return (true, null, 201, transacao);

    }
    public async Task<List<Transacao>> ListarTransacoesAsync()
    {
        return await _contexto.Transacoes.ToListAsync();
    }
}