import type { Pessoa, Transacao, Totais } from "./types";

const URL_BASE = "http://localhost:5130/api";

export async function listarPessoas(): Promise<Pessoa[]> {
  const resposta = await fetch(`${URL_BASE}/Pessoa`);
  return resposta.json();
}

export async function criarPessoa(nome: string, idade: number): Promise<Pessoa> {
  const resposta = await fetch(`${URL_BASE}/Pessoa`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ nome, idade }),
  });
  return resposta.json();
}

export async function deletarPessoa(id: string): Promise<void> {
  await fetch(`${URL_BASE}/Pessoa/${id}`, { method: "DELETE" });
}

export async function obterTotaisPorPessoa(id: string): Promise<Totais> {
  const resposta = await fetch(`${URL_BASE}/Pessoa/${id}/totais`);
  return resposta.json();
}

export async function obterTotalGeral(): Promise<Totais> {
  const resposta = await fetch(`${URL_BASE}/Pessoa/totais/geral`);
  return resposta.json();
}

export async function listarTransacoes(): Promise<Transacao[]> {
  const resposta = await fetch(`${URL_BASE}/Transacao`);
  return resposta.json();
}

export async function criarTransacao(
  descricao: string,
  valor: number,
  tipo: string,
  pessoaId: string
): Promise<Transacao> {
  const resposta = await fetch(`${URL_BASE}/Transacao`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ descricao, valor, tipo, pessoaId }),
  });
  return resposta.json();
}