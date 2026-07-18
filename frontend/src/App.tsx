import { useState } from "react";
import Pessoas from "./components/Pessoas";
import Transacoes from "./components/Transacoes";
import Totais from "./components/Totais";
import "./App.css";

type Tela = "pessoas" | "transacoes" | "totais";

function App() {
  const [telaAtiva, setTelaAtiva] = useState<Tela>("pessoas");

  return (
    <div>
      <nav>
        <button onClick={() => setTelaAtiva("pessoas")}>Pessoas</button>
        <button onClick={() => setTelaAtiva("transacoes")}>Transações</button>
        <button onClick={() => setTelaAtiva("totais")}>Totais</button>
      </nav>

      <main>
        {telaAtiva === "pessoas" && <Pessoas />}
        {telaAtiva === "transacoes" && <Transacoes />}
        {telaAtiva === "totais" && <Totais />}
      </main>
    </div>
  );
}

export default App;