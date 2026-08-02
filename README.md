# TaskManage

API REST para gerenciamento de tarefas, desenvolvida em C# com ASP.NET Core. O projeto foi criado como exercício prático de arquitetura em camadas, injeção de dependências, Entity Framework Core, DTOs e regras de negócio.


## Objetivo educacional

Este projeto foi desenvolvido para praticar conceitos fundamentais do ecossistema .NET, incluindo APIs REST, injeção de dependências, operações assíncronas, separação de responsabilidades, model binding e acesso a dados com Entity Framework Core.


## Funcionalidades

- Criar, listar, consultar, atualizar e excluir tarefas.
- Concluir e reabrir tarefas.
- Filtrar tarefas por prioridade, estado de conclusão e data limite.
- Validar título, data limite e identificadores.
- Impedir a alteração de tarefas concluídas.
- Documentar e testar os endpoints com Scalar/OpenAPI.

## Tecnologias

- C# e .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- Entity Framework Core InMemory
- OpenAPI
- Scalar

## Arquitetura

O projeto separa as responsabilidades no seguinte fluxo:

```text
Controller -> Service -> Repository -> DatabaseContext
```

- **Controllers:** recebem as requisições e produzem as respostas HTTP.
- **Services:** aplicam validações e regras de negócio.
- **Repositories:** consultam e modificam os dados.
- **DTOs:** definem os dados aceitos pela API.
- **Models:** representam as entidades da aplicação.

## Estrutura do projeto

```text
TaskManage/
|-- controllers/
|-- DTOs/
|-- enums/
|-- errors/
|-- models/
|-- repositories/
|-- services/
|-- Database.cs
|-- Program.cs
`-- TaskManage.csproj
```

## Como executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Instalação

Clone o repositório e entre na pasta do projeto:

```bash
git clone https://github.com/AbynerRocha/task-api
cd TaskManage
```

Restaure as dependências e execute a aplicação:

```bash
dotnet restore
dotnet run
```

Por padrão, a API fica disponível em:

```text
http://localhost:5280
```

A documentação interativa pode ser acessada em:

```text
http://localhost:5280/scalar/v1
```

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/Tasks` | Lista as tarefas e aceita filtros opcionais |
| `GET` | `/Tasks/{id}` | Consulta uma tarefa pelo ID |
| `POST` | `/Tasks` | Cria uma tarefa |
| `PUT` | `/Tasks` | Atualiza uma tarefa aberta |
| `PATCH` | `/Tasks/{id}/concluded` | Marca uma tarefa como concluída |
| `PATCH` | `/Tasks/{id}/open` | Reabre uma tarefa concluída |
| `DELETE` | `/Tasks/{id}` | Exclui uma tarefa |

## Filtros

O endpoint `GET /Tasks` aceita os seguintes parâmetros de query:

| Parâmetro | Exemplo | Descrição |
|---|---|---|
| `priority` | `High` | Filtra por prioridade (`Low`, `Medium` ou `High`) |
| `concluded` | `false` | Filtra pelo estado de conclusão |
| `deadline` | `2026-08-20` | Filtra pela data limite |

Os filtros podem ser combinados:

```http
GET /Tasks?priority=High&concluded=false&deadline=2026-08-20
```

## Exemplos

### Criar uma tarefa

```http
POST /Tasks
Content-Type: application/json
```

```json
{
  "title": "Estudar ASP.NET Core",
  "description": "Revisar injeção de dependências e Entity Framework",
  "deadline": "2026-08-20T18:00:00",
  "priority": 2
}
```

### Atualizar uma tarefa

```http
PUT /Tasks
Content-Type: application/json
```

```json
{
  "id": 1,
  "title": "Estudar ASP.NET Core e testes",
  "description": "Adicionar testes unitários ao projeto",
  "deadline": "2026-08-21T18:00:00",
  "priority": 1,
  "concluded": false
}
```

## Regras de negócio

- O título é obrigatório e deve possuir entre 3 e 100 caracteres.
- A data limite não pode estar no passado.
- Uma nova tarefa começa como não concluída.
- Uma tarefa concluída não pode ser atualizada.
- Apenas tarefas abertas podem ser concluídas.
- Apenas tarefas concluídas podem ser reabertas.

No corpo JSON, as prioridades são representadas por `0` (`Low`), `1` (`Medium`) e `2` (`High`). Nos filtros da URL, os nomes do enum podem ser utilizados, como em `?priority=High`.

## Armazenamento

O projeto utiliza o provedor InMemory do Entity Framework Core. Os dados existem somente enquanto a aplicação está em execução e são perdidos quando ela é reiniciada.

Para persistência real, uma evolução possível é substituir o InMemory por SQLite ou outro banco de dados compatível com Entity Framework Core.

## Próximos passos

- Centralizar o tratamento de exceções.
- Adicionar testes unitários e de integração.
- Adicionar persistência com SQLite e migrations.
- Implementar paginação e ordenação.
- Adicionar autenticação e tarefas por utilizador.
