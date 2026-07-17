namespace ControleGastos.Api.Domain;


public class Pessoa
{
    public Guid Id {get; set;}
    public string Nome {get; set;} = string.Empty;
    public int Idade {get; set;}

    public DateTime CriadoEm {get; set;}
    public DateTime AtualizadoEm {get; set;}

    public ICollection<Transacao> Transacoes {get; set;} =  new List<Transacao>();

}