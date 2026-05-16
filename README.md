# DeveloperStore — API de Gerenciamento de Vendas

API REST para gerenciamento de registros de vendas, desenvolvida com DDD, CQRS e Clean Architecture em .NET 10.

## Arquitetura

```
Domain        ← Entidades, Value Objects, Aggregate Root (Sale), Eventos de Domínio, Interfaces
Application   ← Commands/Queries (CQRS via MediatR), Handlers, DTOs, AutoMapper, FluentValidation
ORM           ← EF Core + PostgreSQL, MongoDB, Redis — implementações de repositório
IoC           ← Registro de todas as dependências
WebApi        ← Controllers REST, Middleware de erros, Scalar (OpenAPI)
```

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Docker](https://www.docker.com/) (para os serviços de infra)

## Configuração e Execução

### 1. Subir a infraestrutura

```bash
docker-compose up -d
```

Isso inicia:
- **PostgreSQL** na porta `5432` (banco principal)
- **MongoDB** na porta `27017`
- **Redis** na porta `6379`

### 2. Executar a API

```bash
dotnet run --project src/Ambev.DeveloperEvaluation.WebApi
```

As migrations do banco são aplicadas automaticamente na inicialização.

A API estará disponível em `https://localhost:7000` (ou `http://localhost:5000`).

Documentação interativa (Scalar): `http://localhost:5000/openapi/v1.json`

## Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/api/sales` | Criar venda |
| `GET` | `/api/sales/{id}` | Buscar venda por ID |
| `GET` | `/api/sales?page=1&pageSize=10` | Listar vendas (paginado) |
| `PUT` | `/api/sales/{id}` | Atualizar venda |
| `DELETE` | `/api/sales/{id}` | Cancelar venda |
| `DELETE` | `/api/sales/{saleId}/items/{itemId}` | Cancelar item da venda |

### Exemplo de criação de venda

```json
POST /api/sales
{
  "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "customerName": "Empresa ABC",
  "branchId": "3fa85f64-5717-4562-b3fc-2c963f66afa7",
  "branchName": "Filial São Paulo",
  "saleDate": "2024-01-15T10:00:00Z",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa8",
      "productName": "Produto X",
      "quantity": 5,
      "unitPrice": 100.00
    }
  ]
}
```

## Regras de Negócio

| Quantidade de itens idênticos | Desconto |
|-------------------------------|----------|
| Menos de 4 | Sem desconto |
| 4 a 9 | 10% |
| 10 a 20 | 20% |
| Acima de 20 | **Venda não permitida** |

## Eventos de Domínio

Os seguintes eventos são publicados e registrados no log após cada operação:

- `VendaCriada` — ao criar uma venda
- `VendaModificada` — ao atualizar uma venda
- `VendaCancelada` — ao cancelar uma venda
- `ItemCancelado` — ao cancelar um item da venda

## Executar Testes

```bash
# Testes unitários
dotnet test tests/Ambev.DeveloperEvaluation.Unit

# Todos os testes
dotnet test
```
