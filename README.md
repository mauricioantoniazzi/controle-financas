# Controle de Finanças API

API robusta de Controle Financeiro Pessoal desenvolvida em **.NET 8 / C#**, aplicando conceitos avançados de engenharia de software exigidos em posições sênior: **Domain-Driven Design (DDD)**, **Clean Architecture**, **SOLID**, **CQRS com MediatR**, **Entity Framework Core (Escrita)**, **Dapper (Leitura de alta performance)**, **PostgreSQL com Docker**, e **Testes Unitários com xUnit, Moq e FluentAssertions**.

---

## 🏛️ Arquitetura da Solução

```
ControleFinancas.sln
│
├── 📁 src/
│   ├── 📁 ControleFinancas.Domain/          -> Núcleo (Entidades Ricas, Value Objects, Enums, Exceptions, Interfaces de Repositórios)
│   │   ├── Common/                         -> Entity, ValueObject, IAggregateRoot
│   │   ├── Entities/                       -> Account, Category, Transaction
│   │   ├── ValueObjects/                   -> Money (imutável com suporte a moeda e operações aritméticas)
│   │   ├── Enums/                          -> TransactionType, TransactionStatus, AccountType
│   │   ├── Exceptions/                     -> DomainException, InsufficientBalanceException, EntityNotFoundException
│   │   └── Repositories/                   -> IAccountRepository, ICategoryRepository, ITransactionRepository, IUnitOfWork
│   │
│   ├── 📁 ControleFinancas.Application/     -> Casos de Uso e Orquestração (CQRS com MediatR)
│   │   ├── Behaviors/                      -> Pipeline Behaviors (LoggingBehavior, ValidationBehavior com FluentValidation)
│   │   ├── Commands/                       -> CreateAccount, CreateCategory, CreateTransaction, CompleteTransaction, CancelTransaction
│   │   ├── Queries/                        -> GetAccounts, GetAccountById, GetCategories, GetTransactions, GetFinancialSummary (Dapper)
│   │   ├── DTOs/                           -> AccountDto, CategoryDto, TransactionDto, FinancialSummaryDto
│   │   └── Interfaces/                     -> ISqlConnectionFactory
│   │
│   ├── 📁 ControleFinancas.Infrastructure/  -> Acesso a Dados e Tecnologias Externas
│   │   ├── Data/
│   │   │   ├── Context/                    -> FinanceDbContext (EF Core)
│   │   │   ├── Mappings/                   -> Fluent API Configurations (OwnsOne para Value Objects)
│   │   │   ├── Migrations/                 -> Histórico de Migrações do PostgreSQL
│   │   │   └── Dapper/                     -> NpgsqlSqlConnectionFactory
│   │   └── Repositories/                   -> Implementações com EF Core
│   │
│   └── 📁 ControleFinancas.Api/             -> Ponto de Entrada HTTP (REST API)
│       ├── Controllers/                    -> AccountsController, CategoriesController, TransactionsController, ReportsController
│       ├── Middlewares/                    -> GlobalExceptionHandlerMiddleware (Erros padronizados e mapeamento de DomainException)
│       └── Program.cs                      -> Injeção de dependências limpa e Swagger UI
│
├── 📁 tests/
│   └── 📁 ControleFinancas.UnitTests/       -> Testes Unitários de Domínio e Handlers com xUnit, Moq e FluentAssertions
│
└── 📁 docker/
    └── docker-compose.yml                  -> PostgreSQL 16 e pgAdmin 4 com volume persistente
```

---

## 🚀 Tecnologias Utilizadas

- **.NET 8 (LTS)** & **C# 12**
- **MediatR 12** (Padrão CQRS e Pipeline Behaviors)
- **FluentValidation 11** (Validação declarativa de entrada)
- **Entity Framework Core 8 (Npgsql)** (Comandos de escrita, mapeamento relacional e migrações)
- **Dapper 2.1** (Consultas analíticas e relatórios de máxima performance)
- **PostgreSQL 16** via **Docker & Docker Compose** (com persistência de dados em volumes dedicados)
- **pgAdmin 4** (Interface visual de gerenciamento do banco)
- **Swagger / OpenAPI** (Documentação interativa da API)
- **xUnit**, **Moq** e **FluentAssertions** (Testes unitários)

---

## 🛠️ Como Executar o Projeto

### 1. Iniciar o Banco de Dados e pgAdmin (Docker)

```bash
docker-compose -f docker/docker-compose.yml up -d
```

- **PostgreSQL**: `localhost:5432` (Usuário: `financas_user` | Senha: `financas_password` | Banco: `financas_db`)
- **pgAdmin**: `http://localhost:5050` (Email: `admin@financas.com` | Senha: `admin`)

> [!NOTE]
> Os dados do banco e configurações do pgAdmin são gravados nos volumes nomeados `financas_postgres_data` e `financas_pgadmin_data`, garantindo que **nenhum dado seja perdido ao reiniciar os containers**.

### 2. Aplicar as Migrações do EF Core

```bash
dotnet dotnet-ef database update --project src/ControleFinancas.Infrastructure --startup-project src/ControleFinancas.Api
```

### 3. Executar os Testes Unitários

```bash
dotnet test
```

### 4. Iniciar a API

```bash
dotnet run --project src/ControleFinancas.Api
```

Acesse o Swagger interativo em:
👉 **`http://localhost:5000/swagger`** ou **`https://localhost:5001/swagger`**

---

## 📊 Principais Endpoints da API

### Contas (`/api/accounts`)
- `GET /api/accounts` — Lista todas as contas (com filtro `?onlyActive=true`).
- `GET /api/accounts/{id}` — Detalhes de uma conta específica.
- `POST /api/accounts` — Cadastra uma nova conta/carteira com saldo inicial.

### Categorias (`/api/categories`)
- `GET /api/categories` — Lista todas as categorias de receitas e despesas.
- `POST /api/categories` — Cadastra uma nova categoria com cor e ícone.

### Transações (`/api/transactions`)
- `GET /api/transactions` — Lista transações com filtros (período `startDate`/`endDate`, conta, categoria, tipo e status).
- `POST /api/transactions` — Cria uma transação (ao criar como concluída, debita/credita o saldo da conta automaticamente).
- `PUT /api/transactions/{id}/complete` — Conclui uma transação pendente e atualiza o saldo da conta vinculada.
- `PUT /api/transactions/{id}/cancel` — Cancela uma transação (com estorno automático do saldo se já havia sido liquidada).

### Relatórios e Dashboard (`/api/reports`)
- `GET /api/reports/summary?year=2026&month=8` — Relatório mensal consolidado com total de receitas, despesas, saldo líquido e distribuição percentual de gastos por categoria (via Dapper).
