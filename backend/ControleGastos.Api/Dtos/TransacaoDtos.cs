using ControleGastos.Api.Domain;

namespace ControleGastos.Api.Dtos;

public record CriarTransacaoDto(string Descricao, decimal Valor, TipoTransacao Tipo, Guid PessoaId);

public record RespostaTransacaoDto(Guid Id, string Descricao, decimal Valor, TipoTransacao Tipo, DateTime CriadoEm, Guid PessoaId);