using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.Domain;
using ControleGastos.Api.Dtos;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PessoaController : ControllerBase
{
    private readonly PessoaService _service;

    public PessoaController(PessoaService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<PessoaRespostaDto>> Criar(CriarPessoaDto dto)
    {
        var pessoa = new Pessoa
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome,
            Idade = dto.Idade
        };

        var criada = await _service.CriarPessoaAsync(pessoa);

        var resposta = new PessoaRespostaDto(criada.Id, criada.Nome, criada.Idade, criada.CriadoEm);

        return CreatedAtAction(nameof(Listar), new { id = criada.Id }, resposta);
    }

    [HttpGet]
    public async Task<ActionResult<List<PessoaRespostaDto>>> Listar()
    {
        var pessoas = await _service.ListarPessoasAsync();

        var resposta = pessoas
            .Select(p => new PessoaRespostaDto(p.Id, p.Nome, p.Idade, p.CriadoEm))
            .ToList();

        return Ok(resposta);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var (sucesso, codigoStatus) = await _service.DeletarPessoaAsync(id);

        if (!sucesso)
            return NotFound();

        return NoContent();
    }

    [HttpGet("{id}/totais")]
    public async Task<IActionResult> ObterTotais(Guid id)
    {
        var (sucesso, receitas, despesas, saldo) = await _service.ObterTotaisPorPessoaAsync(id);

        if (!sucesso)
            return NotFound();

        return Ok(new { Receitas = receitas, Despesas = despesas, Saldo = saldo });
    }

    [HttpGet("totais/geral")]
    public async Task<ActionResult> ObterTotalGeral()
    {
        var (receitas, despesas, saldo) = await _service.ObterTotalGeralAsync();

        return Ok(new { Receitas = receitas, Despesas = despesas, Saldo = saldo });
    }
}