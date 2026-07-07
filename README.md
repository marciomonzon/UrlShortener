# URL Shortener

Uma API de encurtamento de URLs construída com .NET 10, seguindo os princípios de Clean Architecture e padrões CQRS.

## 🎯 Sobre o Projeto

O URL Shortener é uma aplicação backend que permite criar URLs encurtadas e recuperá-las através de um código único. A aplicação segue uma arquitetura limpa, facilitando a manutenção, testes e escalabilidade.

## 🏗️ Arquitetura

O projeto está organizado em camadas:

- **Api** - Camada de apresentação com controllers REST e configuração do Swagger
- **Application** - Lógica de aplicação com commands, queries, handlers e validações
- **Domain** - Entidades e value objects do negócio
- **Infrastructure** - Implementação de persistência, configuração de banco de dados e injeção de dependências

## 🛠️ Tecnologias

- [.NET 10.0](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [ASP.NET Core](https://learn.microsoft.com/aspnet/core) - Framework web
- [Entity Framework Core](https://learn.microsoft.com/ef/core) - ORM
- [PostgreSQL](https://www.postgresql.org/) - Banco de dados
- [MediatR](https://github.com/jbogard/MediatR) - Implementação de CQRS
- [FluentValidation](https://fluentvalidation.net/) - Validação de dados
- [Swagger/OpenAPI](https://swagger.io/) - Documentação da API

## 📋 Pré-requisitos

- [.NET 10.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Docker](https://www.docker.com/) e [Docker Compose](https://docs.docker.com/compose/)

## 🚀 Instalação e Execução

### 1. Clone o repositório

```bash
git clone https://github.com/seu-usuario/UrlShortener.git
cd UrlShortener
```

### 2. Inicie o banco de dados

```bash
docker-compose up -d
```

Isso iniciará um container PostgreSQL com as seguintes credenciais:
- **Usuário:** postgres
- **Senha:** postgres
- **Banco:** urlshortener
- **Porta:** 5432

### 3. Execute as migrações

```bash
cd src/Api
dotnet ef database update
```

### 4. Execute a aplicação

```bash
dotnet run
```

A API estará disponível em `https://localhost:5001` e a documentação Swagger em `https://localhost:5001/swagger`.

## 📚 Endpoints Disponíveis

### Criar URL Encurtada

```http
POST /api/urls
Content-Type: application/json

{
  "originalUrl": "https://www.exemplo.com/pagina-muito-longa"
}
```

**Resposta (201):**
```json
{
  "code": "abc123",
  "originalUrl": "https://www.exemplo.com/pagina-muito-longa",
  "createdAt": "2026-07-07T10:30:00Z"
}
```

### Recuperar URL Original

```http
GET /api/urls/{code}
```

**Resposta (200):**
```json
{
  "code": "abc123",
  "originalUrl": "https://www.exemplo.com/pagina-muito-longa",
  "createdAt": "2026-07-07T10:30:00Z"
}
```

## 🧪 Testes

O projeto inclui testes unitários para validar a lógica da aplicação. Os testes utilizam xUnit e Moq para mocking.

### Executar todos os testes

```bash
dotnet test
```

### Executar testes de um projeto específico

```bash
dotnet test tests/Application.Tests
```

### Executar testes com cobertura de código

```bash
dotnet test /p:CollectCoverageFlag=true
```

### Exemplos de Testes

**CreateShortUrlHandlerTests** - Valida a criação de URLs encurtadas:
- Testa se a URL é criada corretamente
- Verifica se o ID gerado é válido
- Confirma se os dados são salvos no banco de dados
- Valida chamadas aos métodos de persistência

## 📁 Estrutura de Pastas

```
UrlShortener/
├── src/
│   ├── Api/                    # Camada de apresentação
│   │   ├── Controllers/        # Endpoints da API
│   │   ├── Extensions/         # Extensões e configurações
│   │   ├── Middleware/         # Middlewares customizados
│   │   └── Program.cs          # Configuração da aplicação
│   ├── Application/            # Lógica de aplicação
│   │   ├── Commands/           # Commands (CQRS)
│   │   ├── Queries/            # Queries (CQRS)
│   │   ├── DTOs/               # Data Transfer Objects
│   │   ├── Behaviors/          # Behaviors do MediatR
│   │   └── Interfaces/         # Contratos
│   ├── Domain/                 # Modelos de domínio
│   │   ├── Entities/           # Entidades
│   │   ├── ValueObjects/       # Value Objects
│   │   └── Common/             # Abstrações comuns
│   └── Infrastructure/         # Implementação técnica
│       ├── Persistence/        # Banco de dados
│       ├── Repositories/       # Padrão Repository
│       ├── Configurations/     # Configurações do EF Core
│       └── DependencyInjection/# Injeção de dependências
├── tests/
│   └── Application.Tests/      # Testes da camada Application
│       └── CreateShortUrlHandlerTests.cs
├── docker-compose.yml          # Configuração do Docker
├── UrlShortener.slnx           # Solution file
└── README.md                   # Este arquivo
```

## 🔧 Desenvolvimento

### Adicionar uma nova migração

```bash
cd src/Api
dotnet ef migrations add NomeDaMigracao
dotnet ef database update
```

### Estrutura de um novo recurso

1. Criar a entidade em `Domain/Entities`
2. Criar DTOs em `Application/DTOs`
3. Criar Command/Query em `Application/Commands` ou `Application/Queries`
4. Criar Handler correspondente
5. Criar Validator se necessário
6. Criar Controller em `Api/Controllers`

## 📝 Licença

Este projeto está licenciado sob a licença MIT. Veja o arquivo LICENSE para mais detalhes.