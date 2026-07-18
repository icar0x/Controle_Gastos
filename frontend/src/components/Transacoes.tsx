import { useState, useEffect } from "react";
import type { Pessoa, Transacao, TipoTransacao } from "../types";
import { listarPessoas, listarTransacoes } from "../api";

export default function Transacoes() {
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<TipoTransacao>("Despesa");
  const [pessoaId, setPessoaId] = useState("");
  const [erro, setErro] = useState("");

  useEffect(() => {
    carregarDados();
  }, []);

  async function carregarDados() {
    const [dadosTransacoes, dadosPessoas] = await Promise.all([
      listarTransacoes(),
      listarPessoas(),
    ]);
    setTransacoes(dadosTransacoes);
    setPessoas(dadosPessoas);
  }

  async function handleCriar(evento: React.FormEvent) {
    evento.preventDefault();
    setErro("");

    const resposta = await fetch("http://localhost:5130/api/Transacao", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ descricao, valor: Number(valor), tipo, pessoaId }),
    });

    if (!resposta.ok) {
      const corpo = await resposta.json();
      setErro(corpo.mensagem ?? "Erro ao criar transacao.");
      return;
    }

    setDescricao("");
    setValor("");
    await carregarDados();
  }

  return (
    <div>
      <h2>Transações</h2>

      <form onSubmit={handleCriar}>
        <input
          type="text"
          placeholder="Descrição"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
          required
        />
        <input
          type="number"
          step="0.01"
          placeholder="Valor"
          value={valor}
          onChange={(e) => setValor(e.target.value)}
          required
        />
        <select value={tipo} onChange={(e) => setTipo(e.target.value as TipoTransacao)}>
          <option value="Despesa">Despesa</option>
          <option value="Receita">Receita</option>
        </select>
        <select value={pessoaId} onChange={(e) => setPessoaId(e.target.value)} required>
          <option value="">Selecione a pessoa</option>
          {pessoas.map((pessoa) => (
            <option key={pessoa.id} value={pessoa.id}>
              {pessoa.nome}
            </option>
          ))}
        </select>
        <button type="submit">Cadastrar</button>
      </form>

      {erro && <p style={{ color: "red" }}>{erro}</p>}

      <ul>
        {transacoes.map((t) => (
          <li key={t.id}>
            {t.descricao} — {t.tipo} — R$ {t.valor.toFixed(2)}
          </li>
        ))}
      </ul>
    </div>
  );
}