import { useState, useEffect } from "react";
import type { Pessoa } from "../types";
import { listarPessoas, criarPessoa, deletarPessoa } from "../api";

export default function Pessoas() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");

  useEffect(() => {
    carregarPessoas();
  }, []);

  async function carregarPessoas() {
    const dados = await listarPessoas();
    setPessoas(dados);
  }

  async function handleCriar(evento: React.FormEvent) {
    evento.preventDefault();
    await criarPessoa(nome, Number(idade));
    setNome("");
    setIdade("");
    await carregarPessoas();
  }

  async function handleDeletar(id: string) {
    await deletarPessoa(id);
    await carregarPessoas();
  }

  return (
    <div>
      <h2>Pessoas</h2>

      <form onSubmit={handleCriar}>
        <input
          type="text"
          placeholder="Nome"
          value={nome}
          onChange={(e) => setNome(e.target.value)}
          required
        />
        <input
          type="number"
          placeholder="Idade"
          value={idade}
          onChange={(e) => setIdade(e.target.value)}
          required
        />
        <button type="submit">Cadastrar</button>
      </form>

      <ul>
        {pessoas.map((pessoa) => (
          <li key={pessoa.id}>
            {pessoa.nome} ({pessoa.idade} anos)
            <button onClick={() => handleDeletar(pessoa.id)}>Deletar</button>
          </li>
        ))}
      </ul>
    </div>
  );
}