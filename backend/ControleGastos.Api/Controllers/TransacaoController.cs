using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Domain;
using ControleGastos.Api.Dtos;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransacaoController : ControllerBase
{
    private readonly TransacaoService _service;

    public TransacaoController(TransacaoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<RespostaTransacaoDto>> Criar(CriarTransacaoDto dto)
    {
        var transacao = new Transacao
        {
            Id = Guid.NewGuid(),
            Descricao = dto.Descricao,
            Valor = dto.Valor,
            Tipo = dto.Tipo,
            PessoaId = dto.PessoaId
        };

        var (sucesso, erro, codigoStatus, criada) = await _service.CriarTransacaoAsync(transacao);

        if (!sucesso)
            return StatusCode(codigoStatus, new { mensagem = erro });

        var resposta = new RespostaTransacaoDto(
            criada!.Id, criada.Descricao, criada.Valor, criada.Tipo, criada.CriadoEm, criada.PessoaId);

        return StatusCode(201, resposta);
    }

    [HttpGet]
    public async Task<ActionResult<List<RespostaTransacaoDto>>> Listar()
    {
        var transacoes = await _service.ListarTransacoesAsync();

        var resposta = transacoes
            .Select(t => new RespostaTransacaoDto(t.Id, t.Descricao, t.Valor, t.Tipo, t.CriadoEm, t.PessoaId))
            .ToList();

        return Ok(resposta);
    }
}