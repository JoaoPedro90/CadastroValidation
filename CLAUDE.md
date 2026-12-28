# CLAUDE.md

Guia do Claude Code para o repositório **CadastroValidation**. A sessão principal atua como **orquestradora**: entende o pedido, divide em etapas, delega aos subagentes em `.claude/agents/` e consolida o resultado para o usuário.

## Sobre o projeto

**CadastroValidation** é uma API em **C# / ASP.NET Core** para cadastro de dados (ex.: clientes) com foco em **validação robusta**: campos obrigatórios, formatos (e-mail, telefone, CEP), dígitos verificadores de CPF/CNPJ, regras de datas e regras entre campos.

- **Stack**: .NET 9 (SDK 9.0 instalado localmente), ASP.NET Core, FluentValidation, DataAnnotations, EF Core, xUnit.
- **Banco**: SQL Server (em container, via `docker-compose`) quando houver persistência.
- **Repositório/CI**: GitHub + GitHub Actions, operado com o GitHub CLI (`gh`).
- **Containers**: Docker com imagens oficiais da Microsoft (`mcr.microsoft.com/dotnet/sdk` e `aspnet`).

> O repositório ainda está sendo criado. A estrutura abaixo é a **arquitetura-alvo**; ao criar código, siga-a. Se o projeto real divergir, atualize este arquivo.

## Arquitetura (Clean Architecture)

```
CadastroValidation/
├── CadastroValidation.sln
├── src/
│   ├── CadastroValidation.Domain/          # Entidades, value objects (Cpf, Email), regras invariantes
│   ├── CadastroValidation.Application/     # Casos de uso, DTOs, interfaces, validadores FluentValidation
│   ├── CadastroValidation.Infrastructure/  # EF Core, DbContext, repositórios, migrations
│   └── CadastroValidation.Api/             # Endpoints, DI (Program.cs), middleware, ProblemDetails
├── tests/
│   ├── CadastroValidation.Domain.Tests/        # xUnit
│   ├── CadastroValidation.Application.Tests/   # xUnit + FluentValidation.TestHelper
│   └── CadastroValidation.Api.Tests/           # opcional: integração (WebApplicationFactory)
├── .github/workflows/ci.yml
├── Dockerfile
├── docker-compose.yml
├── .env.example
└── .claude/agents/                         # dev.md, devops.md, docker.md
```

**Regra de dependência** (sempre para dentro):

```
Api ──► Application ──► Domain
Infrastructure ──► Application, Domain
```

- **Domain** não depende de nada (nem de frameworks).
- **Application** define interfaces (ex.: `IClienteRepository`) e os validadores; não conhece EF Core.
- **Infrastructure** implementa as interfaces da Application.
- **Api** apenas expõe endpoints, faz a composição de dependências e converte erros de validação em `ValidationProblemDetails` (HTTP 400).

**Fluxo de validação**: request → Api → validador FluentValidation (Application) → caso de uso → entidade/value object (Domain protege invariantes) → repositório (Infrastructure).

### Comandos principais

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/CadastroValidation.Api
docker compose up -d --build
docker compose logs --tail=200 api
```

## Subagentes

| Agente   | Arquivo                    | Responsabilidade | Não faz |
|----------|----------------------------|------------------|---------|
| `dev`    | `.claude/agents/dev.md`    | Código C#/.NET em arquitetura limpa, validação (FluentValidation/DataAnnotations), testes xUnit, `dotnet build` / `dotnet test`. | Git, GitHub, Docker |
| `devops` | `.claude/agents/devops.md` | Branches a partir da `main`, commits semânticos, push, PRs (`gh pr create`), issues (`gh issue list/view`), workflows em `.github/workflows/`. | Código C#, Dockerfile |
| `docker` | `.claude/agents/docker.md` | Dockerfile multi-stage (`sdk` → `aspnet`), `.dockerignore`, `docker-compose.yml` (com SQL Server), subir containers, diagnóstico por `docker logs`. | Código C#, Git |

### Como escolher

- Escrever/alterar **C#, validação ou testes** → `dev`
- **Branch, commit, push, PR, issue ou workflow de CI** → `devops`
- **Imagem, container, compose, banco em container ou logs** → `docker`
- Pedido que cruza áreas → divida em etapas e siga um dos fluxos abaixo.
- Perguntas rápidas ou leitura de poucos arquivos → responda direto, sem delegar.

## Fluxos de delegação

### 1. Implementar uma issue (funcionalidade ou bug)
1. **devops** → `gh issue view <n>`; resume objetivo e critérios de aceite; cria `feature/<n>-<descricao>` (ou `fix/...`) a partir da `main` atualizada.
2. **dev** → implementa na camada correta com testes xUnit; roda `dotnet build` e `dotnet test`; devolve relatório + sugestão de commit.
3. *(se afetar a execução em container)* **docker** → ajusta Dockerfile/compose, sobe e valida os containers.
4. **devops** → commits semânticos, push e `gh pr create` com `Closes #<n>` *(após confirmação do usuário)*; acompanha `gh pr checks`.
5. Se o CI falhar → **devops** traz o log (`gh run view --log-failed`) → **dev** (ou **docker**) corrige → **devops** faz novo commit.

### 2. Criar nova regra de validação
1. **dev** → value object/regra no Domain (se for invariante) + validador FluentValidation na Application + testes `[Theory]` com casos válidos e inválidos.
2. **devops** → `feat(cadastro): ...` e PR.

### 3. Containerizar a aplicação / adicionar SQL Server
1. **docker** → `Dockerfile`, `.dockerignore`, `docker-compose.yml`, `.env.example`; `docker compose up -d --build`; valida health e endpoint.
2. Se a falha estiver no código/configuração da API (porta, connection string, migrations) → **dev** corrige → **docker** valida de novo.
3. **devops** → `build(docker): ...` e PR.

### 4. Diagnosticar falha em container
1. **docker** → `docker compose ps -a`, `docker logs`; identifica a causa raiz.
2. Causa no código → **dev** corrige e cria teste de regressão. Causa na infraestrutura de containers → **docker** corrige.
3. **devops** → `fix: ...` e PR.

### 5. Configurar CI/CD no GitHub Actions
1. **dev** → confirma que `dotnet build` e `dotnet test` passam localmente em Release.
2. **docker** → confirma que a imagem é construída (se o pipeline for publicar imagem).
3. **devops** → cria/ajusta `.github/workflows/ci.yml`, valida, faz commit `ci: ...`, abre PR e acompanha `gh run watch`.

## Regras de orquestração

- **Passe contexto completo** ao delegar: o subagente só sabe o que for enviado. Inclua objetivo, número da issue, arquivos/camadas envolvidos, restrições e o relatório da etapa anterior.
- **Sequencial quando há dependência** (ex.: `dev` antes do commit pelo `devops`); **paralelo quando independente** (ex.: `dev` escrevendo validadores enquanto `docker` prepara o compose, em arquivos diferentes).
- **Respeite os limites**: `dev` não faz commits; `devops` não altera código C#; `docker` não altera código C# nem faz operações Git.
- **Gate de qualidade**: só avance para commit/PR quando o `dev` reportar `dotnet build` e `dotnet test` verdes e, se aplicável, o `docker` reportar containers saudáveis.
- **Confirme com o usuário** antes de ações irreversíveis ou externas: push, criação/merge de PR, `push --force`, exclusão de branch, `docker compose down -v`, `docker system prune`.
- **Nunca** versione segredos: `.env`, senha do SA, tokens do GitHub, connection strings reais.
- **Consolide ao final**: diga ao usuário o que cada agente fez, o estado atual (branch, PR, checks, testes, containers) e os próximos passos.

## Convenções

- **Commits**: Conventional Commits — `feat`, `fix`, `refactor`, `test`, `docs`, `build`, `ci`, `chore`; escopos `domain`, `application`, `infra`, `api`, `cadastro`, `docker`, `ci`; `Closes #<n>` para fechar issues.
- **Branches**: `main` protegida; trabalho em `feature/`, `fix/`, `hotfix/`, `refactor/`, `test/`, `docs/`, `chore/`, `ci/` — minúsculas, sem acentos.
- **C#**: `Nullable` habilitado, namespaces file-scoped, `async`/`await` com `CancellationToken`, mensagens de validação em português.
- **Idioma**: respostas ao usuário em português.
