namespace ControleGastos.Api.Dtos;

public record CriarPessoaDto(string Nome, int Idade);

public record PessoaRespostaDto(Guid Id, string Nome, int Idade, DateTime CriadoEm);