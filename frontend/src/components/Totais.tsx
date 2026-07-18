import { useState, useEffect } from "react";
import type { Pessoa, Totais as TotaisType } from "../types";
import { listarPessoas, obterTotaisPorPessoa, obterTotalGeral } from "../api";

export default function Totais() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [pessoaId, setPessoaId] = useState("");
  const [totaisPessoa, setTotaisPessoa] = useState<TotaisType | null>(null);
  const [totalGeral, setTotalGeral] = useState<TotaisType | null>(null);

  useEffect(() => {
    carregarDadosIniciais();
  }, []);

  async function carregarDadosIniciais() {
    const dadosPessoas = await listarPessoas();
    setPessoas(dadosPessoas);

    const geral = await obterTotalGeral();
    setTotalGeral(geral);
  }

  async function handleSelecionarPessoa(id: string) {
    setPessoaId(id);

    if (id === "") {
      setTotaisPessoa(null);
      return;
    }

    const totais = await obterTotaisPorPessoa(id);
    setTotaisPessoa(totais);
  }

  return (
    <div>
      <h2>Totais</h2>

      <section>
        <h3>Total geral</h3>
        {totalGeral && (
          <p>
            Receitas: R$ {totalGeral.receitas.toFixed(2)} | Despesas: R${" "}
            {totalGeral.despesas.toFixed(2)} | Saldo: R$ {totalGeral.saldo.toFixed(2)}
          </p>
        )}
      </section>

      <section>
        <h3>Total por pessoa</h3>
        <select value={pessoaId} onChange={(e) => handleSelecionarPessoa(e.target.value)}>
          <option value="">Selecione a pessoa</option>
          {pessoas.map((pessoa) => (
            <option key={pessoa.id} value={pessoa.id}>
              {pessoa.nome}
            </option>
          ))}
        </select>

        {totaisPessoa && (
          <p>
            Receitas: R$ {totaisPessoa.receitas.toFixed(2)} | Despesas: R${" "}
            {totaisPessoa.despesas.toFixed(2)} | Saldo: R$ {totaisPessoa.saldo.toFixed(2)}
          </p>
        )}
      </section>
    </div>
  );
}