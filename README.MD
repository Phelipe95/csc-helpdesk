<div align="center">

# CSC Helpdesk

### Central de Suporte e Chamados

API REST para registrar e acompanhar solicitações de suporte técnico.

<br>

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-API-239120?logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)
![Status](https://img.shields.io/badge/status-em%20desenvolvimento-orange)

</div>

---

## Sobre o projeto

O **CSC Helpdesk** é um projeto de portfólio para praticar desenvolvimento backend com C#, ASP.NET Core Web API, Entity Framework Core e PostgreSQL.

A proposta é construir uma API para gerenciar chamados de suporte, desde a abertura até a resolução, com atenção à organização do código, persistência de dados, validação e diagnóstico de problemas por logs.

> O projeto está em desenvolvimento. No momento, a API possui o endpoint para listar chamados. Os demais recursos serão adicionados ao longo da construção.

## Funcionalidades

- [x] Listar chamados cadastrados
- [x] Consultar um chamado por ID
- [x] Criar um chamado
- [x] Atualizar um chamado
- [x] Excluir um chamado
- [x] Persistir dados no PostgreSQL
- [x] Gerenciar alterações do banco com migrations
- [x] Validar dados de entrada
- [x] Padronizar respostas de erro
- [x] Melhorar o diagnóstico de falhas usando logs

## Tecnologias

- **C# 14**
- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core 10**
- **Npgsql**
- **PostgreSQL 17**
- **Docker Compose**
- **Git e GitHub**

## Estrutura atual

```text
csc-helpdesk/
├── CSCHelpdesk.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── Data/Migrations/
│   ├── Models/
│   ├── Program.cs
│   └── CSCHelpdesk.Api.csproj
├── compose.yaml
├── dotnet-tools.json
└── README.md
```

A API usa o `CscHelpdeskDbContext` para acessar o PostgreSQL. O modelo `Chamado` representa os dados de um chamado, e as migrations registram as alterações necessárias no esquema do banco.

## Como executar localmente

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Git

### 1. Clone o repositório

```powershell
git clone https://github.com/Phelipe95/csc-helpdesk.git
cd csc-helpdesk
```

### 2. Configure as variáveis do PostgreSQL

Na raiz do projeto, crie um arquivo chamado `.env`:

```env
POSTGRES_DB=csc_helpdesk
POSTGRES_USER=csc_user
POSTGRES_PASSWORD=defina_uma_senha_local
```

Use uma senha local de sua escolha. O arquivo `.env` é ignorado pelo Git e não deve ser enviado ao repositório.

### 3. Inicie o banco de dados

```powershell
docker compose up -d
```

Confira se o container está saudável:

```powershell
docker compose ps
```

### 4. Restaure a ferramenta local do Entity Framework

```powershell
dotnet tool restore
```

### 5. Configure a conexão usando User Secrets

Substitua `SUA_SENHA_LOCAL` pela mesma senha definida no `.env`:

```powershell
dotnet user-secrets set "ConnectionStrings:CscDatabase" "Host=localhost;Port=5435;Database=csc_helpdesk;Username=csc_user;Password=SUA_SENHA_LOCAL" --project .\CSCHelpdesk.Api\CSCHelpdesk.Api.csproj
```

A senha fica armazenada localmente, fora do código-fonte e do repositório.

### 6. Aplique as migrations

No PowerShell, defina o ambiente de desenvolvimento para esta sessão:

```powershell
$env:DOTNET_ENVIRONMENT = "Development"
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

Depois, atualize o banco:

```powershell
dotnet dotnet-ef database update --project .\CSCHelpdesk.Api\CSCHelpdesk.Api.csproj --startup-project .\CSCHelpdesk.Api\CSCHelpdesk.Api.csproj
```

### 7. Inicie a API

```powershell
dotnet run --project .\CSCHelpdesk.Api\CSCHelpdesk.Api.csproj
```

A aplicação informa no terminal o endereço local em que está ouvindo.

## Endpoint disponível

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/chamados` | Lista os chamados cadastrados |
| `GET` | `/api/chamados/{id}` | Busca um chamado pelo ID |
| `POST` | `/api/chamados` | Cria um chamado |
| `PUT` | `/api/chamados/{id}` | Atualiza um chamado existente |
| `DELETE` | `/api/chamados/{id}` | Exclui um chamado |

Se não houver chamados cadastrados, a API retorna uma lista vazia:

```json
[]
```

## Modelo de chamado

O modelo atual contém:

| Campo | Tipo | Descrição |
|---|---|---|
| `id` | Número inteiro | Identificador do chamado |
| `titulo` | Texto | Resumo do problema |
| `descricao` | Texto | Detalhes da solicitação |
| `solicitante` | Texto | Pessoa que abriu o chamado |
| `prioridade` | Texto | Prioridade do atendimento |
| `status` | Texto | Situação atual do chamado |
| `dataAbertura` | Data e hora | Momento em que o chamado foi aberto |

## Objetivo de aprendizado

Este projeto está sendo desenvolvido passo a passo para praticar:

- construção de APIs REST com ASP.NET Core;
- operações CRUD;
- persistência com Entity Framework Core;
- uso de PostgreSQL em container Docker;
- migrations para evolução do banco;
- validação e tratamento de erros;
- leitura de logs para identificar falhas.

## Autor

**Phelipe Bessa**

- GitHub: [@Phelipe95](https://github.com/Phelipe95)