# 0002 — Fluxo de trabalho, branches e ambientes

- **Data:** 07/12/2026
- **Status:** aceita

## Contexto

O projeto é desenvolvido por uma pessoa só, mas também é portfólio público: a organização (tarefas, histórico do git, CI) precisa ser visível e parecida com a de um time profissional. No futuro haverá homologação e produção, e a produção vai guardar dados de saúde reais.

## Decisão

1. **Tarefas no GitHub:** cada tarefa do `PLANO.md` é uma issue. As milestones são as fases, as labels indicam a área, e um GitHub Project (Kanban) mostra o andamento. O `PLANO.md` continua sendo a visão geral, com o número da issue em cada linha.
2. **GitHub Flow:** a `main` está sempre funcionando e protegida. Cada issue é feita numa branch curta (`feat/7-dose-calculation`) e entra por PR com o CI verde, `Closes #n` e *squash merge*. Só o primeiro commit vai direto na `main`.
3. **Ambientes são configuração, não branch:** local (Docker Compose), homologação (deploy automático a cada merge na `main`, só com dados fictícios) e produção (deploy por tag `vX.Y.Z` com aprovação manual em GitHub Environments). Cada ambiente tem suas variáveis e segredos.
4. **Versões:** versionamento semântico por tags, com Releases no GitHub geradas a partir dos commits (Conventional Commits).

## Alternativas consideradas

- **Gitflow** (`develop`, `release/*`, `hotfix/*`): feito para times grandes com versões agendadas. Para uma pessoa, só gera merges entre branches que nunca divergem.
- **Uma branch por ambiente** (`homolog`, `prod`): o código de cada ambiente se afasta com o tempo e os merges entre eles viram fonte de erro. Promover uma versão (tag) é mais rastreável.
- **Commits direto na `main`, sem PR:** mais rápido, mas o CI não roda antes de o código entrar e o histórico perde o agrupamento por funcionalidade.

## Consequências

- Todo código passa pelo CI antes de entrar na `main`, e cada PR pode ter revisão automática.
- O histórico e o quadro do Project mostram a evolução do projeto para quem visita o repositório.
- Um pouco mais de trabalho por tarefa (abrir branch e PR), o que é aceitável pelo ganho.
- Homologação nunca recebe dados reais; produção só vai ao ar com autenticação.
