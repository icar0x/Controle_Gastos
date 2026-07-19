# Controle de Gastos 

Sistema de controle de gastos  com cadastro de pessoas, lançamento de transações (receitas e despesas) e consulta de totais. Desenvolvido como parte de um processo seletivo técnico.

## Stack

**Backend:** .NET 10, ASP.NET Core Web API (Controllers), Entity Framework Core, PostgreSQL, Swagger.
**Frontend:** React + TypeScript (Vite), CSS puro.

## Por que PostgreSQL?

Optei pelo PostgreSQL principalmente por já ter familiaridade com a ferramenta, o que me permitiu focar o tempo do desafio nas regras de negócio em vez de aprender um banco novo. Como benefício adicional, o Postgres também é um banco relacional robusto o suficiente para uso em produção, diferente de alternativas mais simples como o SQLite.

## Regras de negócio implementadas

| Regra | Descrição | Onde é validada |
|---|---|---|
| R1 | Id único gerado automaticamente (Guid) para Pessoa e Transacao | Banco de dados |
| R2 | Pessoa possui Nome e Idade | — |
| R3 | Transacao possui Descricao, Valor, Tipo (Despesa/Receita) e PessoaId | — |
| R4 | PessoaId da transação precisa existir | Service (retorna 404) |
| R5 | Pessoa menor de 18 anos só pode cadastrar despesa | Service (retorna 400) |
| R6 | Deletar uma pessoa apaga todas as suas transações | Cascade no banco (nível de schema) |
| R7 | Consulta de totais por pessoa (receitas, despesas, saldo) | `GET /api/Pessoa/{id}/totais` |
| R8 | Total geral de todas as pessoas | `GET /api/Pessoa/totais/geral` |
| R9 | Dados persistem após fechar a aplicação | PostgreSQL |

Transações possuem apenas criação e listagem — sem edição ou exclusão, conforme especificado.

## Decisões técnicas

- **Valor sempre positivo**: o sinal usado no cálculo de saldo é derivado do campo `Tipo` (Receita soma, Despesa subtrai), nunca do valor em si. Isso é reforçado em três camadas: validação no frontend, DTO da API e uma constraint `CHECK` no banco.
- **`decimal` em vez de `double`** para representar dinheiro, evitando erros de arredondamento de ponto flutuante.
- **Cascade delete no nível do banco** (não só na aplicação) para a regra R6 — garante integridade mesmo que a exclusão aconteça por outro caminho que não a API.
- **Auditoria assimétrica**: `Pessoa` tem `CriadoEm` e `AtualizadoEm`; `Transacao` tem apenas `CriadoEm`, já que ela não possui edição — um campo `AtualizadoEm` nunca mudaria de valor.
- **Enum `Tipo` serializado como texto** (`"Despesa"`/`"Receita"`) tanto no banco quanto na API, em vez de número — mais legível para quem for consultar o banco ou inspecionar as requisições.
- **DTOs em vez de expor entidades diretamente**: evita que o cliente controle campos que deveriam ser gerados pelo servidor (como `CriadoEm`) e evita ciclos de serialização entre `Pessoa` ↔ `Transacao`.

## Modelagem do banco de dados

```mermaid
erDiagram
    PESSOA ||--o{ TRANSACAO : possui

    PESSOA {
        uuid Id PK
        string Nome
        int Idade
        timestamptz CriadoEm
        timestamptz AtualizadoEm
    }

    TRANSACAO {
        uuid Id PK
        string Descricao
        decimal Valor
        string Tipo
        timestamptz CriadoEm
        uuid PessoaId FK
    }
```

Uma Pessoa pode ter zero ou várias Transacoes; toda Transacao pertence a exatamente uma Pessoa. A exclusão de uma Pessoa remove em cascata todas as suas Transacoes (nível de banco).

## Como rodar o projeto

### Pré-requisitos

- .NET SDK 10
- Node.js 18+
- PostgreSQL rodando localmente (porta padrão 5432)

### Backend

```bash
cd backend/ControleGastos.Api

# Configura a connection string localmente (nunca vai para o Git)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=controlegastos;Username=postgres;Password=SUA_SENHA"

# Aplica as migrations (cria o banco e as tabelas automaticamente)
dotnet ef database update

# Roda a API
dotnet run
```

A API sobe em `http://localhost:5130` (confira a porta exibida no terminal). O Swagger fica disponível em `http://localhost:5130/swagger`.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

A aplicação sobe em `http://localhost:5173`.

> Se a porta da API for diferente de `5130` na sua máquina, ajuste a constante `URL_BASE` em `frontend/src/api.ts`.

## Demonstração

[Assista à demonstração em vídeo](https://canva.link/mcbqy1b4125bpuj)
