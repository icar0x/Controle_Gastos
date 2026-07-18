export type TipoTransacao = "Despesa" | "Receita";

export interface Pessoa{
    id: string;
    nome: string;
    idade: number;
    criadoEm: string;
}

export interface Transacao{
    id: string;
    descricao: string;
    valor: number;
    tipo: TipoTransacao;
    criadoEm: string;
    pessoaId: string;
}

export interface Totais{
    receitas: number;
    despesas: number;
    saldo: number;
}