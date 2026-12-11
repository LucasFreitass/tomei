# 0004 — Stack e arquitetura

- **Data:** 10/12/2026
- **Status:** aceita

## Contexto

O Tomei tem um usuário, um banco e um desenvolvedor, mas é um projeto de portfólio: precisa ter a qualidade de um sistema profissional sem carregar estrutura que só se paga com vários times, vários canais ou vários sistemas externos. O critério foi adotar o que melhora a qualidade do código e dos testes e deixar de fora camadas que hoje não teriam trabalho a fazer.

## Decisão

**Back-end**
- .NET 10 com ASP.NET Core (controllers) e EF Core sobre PostgreSQL; solution no formato `.slnx`.
- `Tomei.Domain` sem dependências: entidades, value objects com unidade, regras e exceções de domínio.
- `Tomei.Api` organizada por feature (`Features/<Feature>/`): controller fino, DTOs e uma classe por caso de uso, injetada por DI.
- O `DbContext` é usado direto pelos casos de uso, sem repository pattern nem abstração genérica de leitura/escrita.
- O domínio lança exceções próprias e não conhece HTTP; um tratador único na Api traduz para ProblemDetails.
- OpenAPI nativo do .NET 10, com interface Scalar só em desenvolvimento.
- Configuração local por User Secrets; o Docker Compose sobe só o Postgres e a Api roda com `dotnet run`.
- Testes: xUnit no domínio; WebApplicationFactory + Testcontainers (Postgres real) na Api. Todo PR que mexe em código tem teste.

**Front-end**
- React 19, TypeScript, Vite, React Router, TanStack Query, Zod e CSS Modules, como PWA mobile first.
- SDK gerado pelo Kubb a partir do OpenAPI da Api (cliente, hooks do TanStack Query e schemas Zod), com `npm run api:sync`.
- Pastas por feature (`features/`), mais `shell/`, `core/api/` (gerado) e `shared/ui/`.
- Vitest + Testing Library; `npm run check` roda format, lint, typecheck e testes, igual no CI.
- Access token só em memória; refresh token em cookie `httpOnly` + `Secure` + `SameSite`. Nunca token em `localStorage`.

**Regras de código:** sem classes `*Helper`; comentários em inglês.

## Alternativas consideradas

- **Biblioteca de mediator com handlers CQRS:** separa bem os casos de uso, mas com cerca de 15 endpoints só adiciona indireção. Classes de caso de uso injetadas direto dão a mesma separação.
- **Repository pattern ou serviços genéricos de leitura/escrita:** o `DbContext` já é unidade de trabalho e os `DbSet` já são repositórios; outra camada por cima esconde o EF sem ganho, e os testes de integração usam Postgres real.
- **Projeto separado de infraestrutura/adapters:** só há um sistema externo (o Postgres). Volta a fazer sentido quando entrarem notificações (Telegram ou push).
- **Worker separado:** nada roda em segundo plano na Fase 1. Lembretes começam como `BackgroundService` na própria Api.
- **Cache (Redis), banco de documentos, armazenamento de arquivos, gerador de PDF:** sem necessidade para o volume e o escopo do app.
- **Kubernetes:** resolve orquestração de muitos containers (escala, autorrecuperação, vários serviços). O Tomei tem uma Api e um banco, e uma plataforma que roda um container com Postgres gerenciado faz o mesmo sem cluster para manter. O Dockerfile da Api continua sendo a base do deploy e funcionaria num cluster se um dia fosse preciso.
- **Gerenciador de estado global no front (Zustand, Redux):** o estado do servidor fica no TanStack Query; a sessão cabe num contexto.
- **Refresh token em `sessionStorage`:** num PWA, obrigaria a logar de novo a cada abertura do app; o cookie `httpOnly` é mais seguro (não é lido por JavaScript) e mantém a sessão.
- **SCSS:** CSS Modules já vêm no Vite sem dependência extra; trocar depois é simples.
- **Tipos do front escritos à mão:** saem de sincronia com a API sem ninguém perceber; o SDK gerado quebra o build quando o contrato muda.

## Consequências

- Menos projetos e menos indireção: cada caso de uso fica num lugar só, fácil de achar e de testar.
- O contrato OpenAPI vira peça central: mudou a API, roda `npm run api:sync` e o compilador do front aponta o que quebrou.
- Sem a camada de repositório, os testes de integração precisam de banco real (Testcontainers), o que deixa o CI um pouco mais lento, mas testa o SQL de verdade.
- Quando surgirem lembretes ou notificações, a decisão sobre worker e adapters é revista em um registro novo.
