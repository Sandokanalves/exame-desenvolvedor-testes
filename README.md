# Minhas Finanças

Sistema de controle de gastos residenciais com Clean Architecture.

## Arquitetura

- **Backend**: .NET 9 Web API (Clean Architecture)
- **Application**: `MinhasFinancas.Application` (serviços, DTOs, validações)
- **Domain**: `MinhasFinancas.Domain` (entidades, interfaces, regras de negócio)
- **Infrastructure**: `MinhasFinancas.Infrastructure` (EF Core, repositórios, seed)
- **Frontend**: React com TypeScript (pasta `web/`)
- **Banco de Dados**: SQLite por padrão (configurável)

## Quickstart — Desenvolvimento local

Pré-requisitos:

- Docker & Docker Compose
- .NET 9 SDK (se quiser rodar API local sem containers)
- `bun` (para rodar o frontend localmente sem Docker)

Com Docker (recomendado):

```bash
docker-compose up --build
```

Isso expõe por padrão:

- API: http://localhost:5000 (Swagger UI em `/swagger`)
- Frontend: http://localhost:5173

Rodando apenas a API localmente (sem Docker):

```bash
cd api/MinhasFinancas.API
dotnet build
dotnet run --project MinhasFinancas.API.csproj
```

Rodando o frontend localmente (sem Docker):

```bash
cd web
bun install
bunx vite
```

Gerar migrations (quando alterar modelos):

```powershell
dotnet ef migrations add <Name> --project MinhasFinancas.Infrastructure --startup-project MinhasFinancas.API
```

## Documentação da API

- Swagger/OpenAPI já habilitado. Acesse `http://localhost:5000/swagger` quando a API estiver rodando.
- Endpoints principais estão em `api/MinhasFinancas.API/Controllers`.

## Qualidade de Código / Análise Estática

- Regras de análise .NET estão ativadas via `Directory.Build.props`.
- Para executar análise localmente use `dotnet build` e verifique warnings/errores.
- Arquivo `sonar-project.properties` está no repositório para integração com SonarQube/SonarCloud.

Exemplo (SonarScanner):

```bash
# Assumindo SonarScanner instalado e configurado
sonar-scanner \
	-Dsonar.projectKey=minhas-financas \
	-Dsonar.sources=. \
	-Dsonar.host.url=<SONAR_URL> \
	-Dsonar.login=<TOKEN>
```

## 🧪Estratégia de Testes

O projeto implementa uma pirâmide de testes completa, garantindo a qualidade desde a lógica de domínio até a interface do usuário.

1. Backend (.NET 9)

Os testes de servidor estão localizados no projeto MinhasFinancas.Tests e utilizam as bibliotecas xUnit, Moq e FluentAssertions.

Testes Unitários: Validam o núcleo do sistema (camadas de Domain e Application). Focam em garantir que as regras de negócio, como validações de campos e lógica de transações, funcionem perfeitamente de forma isolada.

Testes de Integração: Validam a camada de Infrastructure. Testam a integração real com o banco de dados SQLite via Entity Framework Core, garantindo que repositórios, consultas complexas e configurações de banco (como Cascade Delete) estejam operacionais.

### Como executar:

```bash
dotnet test
```

2. Frontend e E2E (Playwright)

Suíte de testes de interface que validam o fluxo completo de ponta a ponta no navegador.

Fluxo de Categorias: Valida o cadastro de novas finalidades de gastos.

Validação de Regras de Negócio: Garante que o sistema bloqueia receitas para usuários menores de 18 anos diretamente na UI.

Como executar:

### Como executar:

1. Certifique-se de que o sistema está rodando (via Docker ou local).
2. Entre na pasta do frontend: `cd web`.
3. Execute o comando: `npx playwright test --ui`.

### Cobertura de Testes:

- **Fluxo de Categorias:** Valida o cadastro de novas finalidades de gastos.
- **Validação de Regras de Negócio:** Garante que o sistema bloqueia receitas para usuários menores de 18 anos.

## 🐞 Relatório de Inconsistências

Para uma análise detalhada sobre bugs de domínio e infraestrutura encontrados durante o desenvolvimento, consulte o arquivo [Bugs.md](./Bugs.md).

---

Desenvolvido por **Sandokan** - Júnior/Pleno .NET Developer (2026).

## Notas úteis

- Arquivos importantes:
  - API entry: [api/MinhasFinancas.API/Program.cs](api/MinhasFinancas.API/Program.cs#L1)
  - Application services: [api/MinhasFinancas.Application/Services](api/MinhasFinancas.Application/Services)
  - Domain entities: [api/MinhasFinancas.Domain/Entities](api/MinhasFinancas.Domain/Entities)
  - Infrastructure: [api/MinhasFinancas.Infrastructure](api/MinhasFinancas.Infrastructure)
  - Projetos de Teste: [api/MinhasFinancas.Tests](api/MinhasFinancas.Tests)

---

Arquivo de configurações de análise: `Directory.Build.props` e `sonar-project.properties`.
