# Plano do projeto — Tomei

> Criado em 07/12/2026. Status das tarefas: [ ] a fazer · [~] em andamento · [x] feito (com data) · (#n) = issue no GitHub.
> Nome: **Tomei**, de "tomei o remédio?" (decisão em `docs/decisoes/0001-nome-do-projeto.md`).

## Estado atual

> Atualizado em 24/12/2026. Ao retomar num chat novo, comece por aqui.

- **Fase:** 1 — Núcleo. Solution na `main` (#7, PR #43). Value objects de unidade na `main` (#30, PR #44), escritos pelo Lucas a partir do `Milligrams` (decisão 0007).
- **Próximo passo:** a conversão de dose (#9), que traz a entidade `Syringe` e a concentração da ampola.
- **Atenção:** daqui para frente, tudo entra na `main` por branch + PR (GitHub Flow). Nem o Lucas consegue mais dar push direto na `main`: cada tarefa é uma branch `tipo/<nº>-descricao` e um PR com `Closes #<nº>`.
- **Pendências do Lucas (no navegador):** no Project, trocar a visualização para Board (View → Layout → Board) e ligar os workflows (Project → ⋯ → Workflows): "Item closed" e "Pull request merged" → **Feito**, "Pull request linked to issue" → **Em revisão**. Na #7 nenhum deles moveu o card; foi movido à mão.
- **LinkedIn:** a cada avanço (fase concluída, entrega relevante na `main`, mudança de stack ou de escopo), atualizar também os textos do projeto no LinkedIn e as competências (regra no `CLAUDE.md`, #41).
- **Jeito de trabalhar:** o Lucas escreve as regras de domínio e os testes, com explicação e revisão; quando ele pedir, o Claude faz e explica. Explicações em `aprendizado/` (fora do git).

## Objetivo

Substituir as anotações no Notion por um app de controle de tratamentos com medicação. A primeira versão cobre a medicação injetável aplicada com **ampola e seringa**; depois, outros remédios de uso contínuo (comprimidos de pressão, colesterol etc.), com lembretes. Para a ampola com seringa, o app:
- registra cada aplicação (data, dose, volume, local do corpo);
- diz quando é a próxima dose;
- controla o estoque de ampolas e prevê quando comprar mais;
- converte a dose prescrita (mg) em volume (mL) e em unidades na seringa, mostrando a conta.

### Visão: tudo configurável

Onde o app quer chegar: **nenhum medicamento, marca, ampola ou seringa fica fixo no código**. O usuário cadastra a marca, a apresentação da ampola (quantos mg, qual volume, qual concentração), as seringas que usa (U-100, U-40, capacidade, menor marcação) e os esquemas que o médico passou, e o app faz as contas a partir disso. A primeira ampola e a seringa U-100 usadas no desenvolvimento são só o primeiro caso de uso, não uma regra. A Fase 1 já nasce com esses valores vindo do cadastro; o que fica para depois é a comodidade (catálogo de apresentações e seringas salvas, vários medicamentos). Decisão em `docs/decisoes/0003-tudo-configuravel.md`.

E, como portfólio, mostrar: API bem feita em .NET, PostgreSQL, testes unitários e de integração, Docker, CI/CD e integração com IA (MCP).

## Stack

| Parte | Escolha | Por quê |
| --- | --- | --- |
| API | .NET 10 (LTS), ASP.NET Core com controllers, EF Core, solution `.slnx` | Stack principal do Lucas; mostra profundidade |
| Contrato | OpenAPI nativo do .NET 10 + interface Scalar (só em desenvolvimento) | O contrato da API gera o SDK do front |
| Banco | PostgreSQL | Fecha uma lacuna do currículo |
| Testes | xUnit (unitários) + WebApplicationFactory e Testcontainers (Postgres real nos testes de integração) | Fecha a lacuna de testes unitários em C# |
| Front | React 19 + TypeScript + Vite, React Router, TanStack Query, Zod, CSS Modules, PWA mobile first | Já conhece React/TS; PWA instala no celular sem app nativo |
| SDK do front | Kubb gerando cliente, hooks do TanStack Query e schemas Zod a partir do OpenAPI | Tipos do front sempre iguais aos do back |
| Testes do front | Vitest + Testing Library; `npm run check` (format, lint, typecheck, testes) | Mesmo comando local e no CI |
| Infra | Docker Compose (Postgres local), User Secrets, GitHub Actions (CI) | Pedido em várias vagas |
| IA | Servidor MCP com o SDK oficial em C# | Integra a IA com dados reais do domínio |

Decisão completa, com o que ficou de fora e por quê, em `docs/decisoes/0004-stack-e-arquitetura.md`.

### Arquitetura

- **Domain** não depende de nada: entidades, value objects, regras e exceções de domínio. Não conhece HTTP nem banco.
- **Api** depende do Domain e é organizada por feature: `Features/<Feature>/` tem o controller (fino), os DTOs e uma classe por caso de uso (ex.: `RegisterAdministration`), injetada por DI. Sem biblioteca de mediator.
- **Persistência:** o `DbContext` do EF Core é usado direto pelos casos de uso, sem repository pattern nem camada genérica por cima.
- **Erros:** o domínio lança exceções próprias (regra violada, não encontrado); um tratador único na Api as traduz para ProblemDetails (422, 404...).
- **Front** depende só do contrato OpenAPI, por meio do SDK gerado.
- **Autenticação:** access token só em memória no front e refresh token em cookie `httpOnly` + `Secure` + `SameSite`. Token nunca em `localStorage`.
- **Segundo plano:** nada na Fase 1 (tudo é calculado na hora). Lembretes, quando vierem, começam como `BackgroundService` dentro da Api.

## Modelo de domínio (primeira versão)

- **Medication**: nome comercial, marca/fabricante, princípio ativo.
- **Purchase (compra)**: data, medicamento, quantidade de ampolas, valor pago, observações. As ampolas entram no estoque a partir da compra.
- **Vial (ampola)**: compra de origem, medicamento, quantidade total do princípio ativo (mg), volume (mL), **concentração (mg/mL) digitada a partir do rótulo**, validade, data em que foi aberta, status (fechada, em uso, acabou, descartada).
- **Syringe (seringa)**: nome/marca, capacidade (mL), unidades por mL (ex.: U-100 = 100 unidades/mL), menor marcação (ex.: 1 unidade).
- **Regimen (esquema)**: medicamento, dose prescrita (mg), intervalo (dias), data de início, quantidade de aplicações nessa dose (opcional), observações. Guarda histórico: quando a dose muda, cria-se um esquema novo. O usuário pode **cadastrar com antecedência os próximos esquemas que o médico passou** (ex.: 4 aplicações de uma dose, depois 4 de outra); o app só mostra o que foi cadastrado, nunca sugere aumentar ou mudar a dose.
- **Administration (aplicação)**: data e hora, esquema, ampola usada, dose (mg), volume (mL), unidades na seringa, local do corpo (abdômen, coxa, braço; esquerdo/direito), observações.
- **StockAdjustment (ajuste de estoque)**: ampola, data, quantidade que realmente sobrou (mg ou mL), motivo. Para quando o que está na ampola não bate com a conta (sobra de fábrica, perda na aplicação, ampola descartada).
- **WeightEntry (pesagem)**: data, peso (kg), onde pesou (ex.: "balança da academia"), observações. Separada da aplicação, porque a pesagem não acontece no dia da dose.
- **StockSettings**: margem de compra (quantos dias antes de acabar avisar; padrão 7).

### Unidades explícitas

Nas anotações manuais, mg e mL se misturavam (a dose era escrita como "mL", e a sobra da ampola também), e a conta da sobra deixou de bater sem ninguém perceber. Por isso:
- no domínio, as quantidades são *value objects* com unidade (`Milligrams`, `Milliliters`, `SyringeUnits`), e o compilador impede somar mg com mL;
- na interface, todo número aparece com a unidade ao lado, e a dose sempre aparece nas três formas: mg, mL e unidades na seringa.

### Regras de negócio (todas com teste unitário)

1. **Conversão de dose:** volume (mL) = dose (mg) ÷ concentração (mg/mL); unidades = volume × unidades por mL da seringa. Arredonda para a menor marcação da seringa e **alerta** quando o arredondamento muda a dose (mostrando a dose real que será aplicada). Bloqueia se o volume passar da capacidade da seringa. Concentração e seringa vêm sempre do cadastro (os testes cobrem mais de um tipo de seringa, como U-100 e U-40).
2. **Próxima dose e agenda:** última aplicação + intervalo do esquema. Indica se está atrasada. Gera a agenda das próximas aplicações a partir dos esquemas cadastrados (dose e data de cada uma), no formato da lista que era feita à mão. Ao registrar uma aplicação antes do intervalo do esquema, pede confirmação mostrando quantos dias se passaram desde a última.
3. **Estoque:** quanto resta em cada ampola em uso (mg e mL), quantas ampolas fechadas, quantas doses o estoque cobre. A conta é feita pelo sistema a partir das compras, aplicações e ajustes, nunca digitada; quando o ajuste informado difere da conta, mostra a diferença. Se a conta indicar que o estoque acabou e o usuário seguir registrando aplicações, pergunta se falta registrar uma compra (foi o que aconteceu nas anotações manuais). Uma ampola por vez: usa a ampola em uso até acabar e só então abre a próxima fechada (a mais antiga ou a de validade mais próxima). Quando a dose é maior que o que sobrou na ampola em uso, o usuário escolhe no registro: completar com a próxima ampola (a aplicação fica ligada às duas) ou descartar a sobra.
4. **Previsão de compra:** data em que o estoque acaba, considerando as próximas doses da agenda (inclusive as que mudam de dose); data para comprar = essa data − margem. Avisa quando a próxima dose não cabe no que sobrou.
5. **Validade:** alerta de ampola vencida ou perto de vencer; não deixa registrar aplicação com ampola vencida sem confirmação.
6. **Rodízio do local:** sugere um local diferente do da última aplicação.
7. **Custo:** custo por mg e por aplicação a partir do valor pago em cada compra; gasto por mês e previsão de gasto para as aplicações da agenda.

> O app só faz contas com os valores que o usuário configurou. Não sugere dose nem substitui orientação médica; isso aparece na interface e no README.

## Estrutura do repositório

```
tomei/
├── src/
│   ├── Tomei.Domain/           # entidades e regras puras (sem EF, sem HTTP)
│   ├── Tomei.Api/              # Features/ (controllers + casos de uso), Persistence/ (EF Core, migrations)
│   └── Tomei.Mcp/              # servidor MCP (fase 2)
├── tests/
│   ├── Tomei.Domain.Tests/     # xUnit, regras de negócio
│   └── Tomei.Api.Tests/        # integração com Testcontainers
├── web/                        # React + TS (PWA): src/features, src/shell, src/core/api (gerado), src/shared/ui
├── docs/
│   ├── PLANO.md
│   └── decisoes/
├── docker-compose.yml          # só o Postgres; a Api roda com dotnet run
├── .github/workflows/ci.yml
├── Tomei.slnx
└── README.md
```

## Fluxo de trabalho

Decisão completa em `docs/decisoes/0002-fluxo-de-trabalho-e-ambientes.md`.

### Organização das tarefas (GitHub)

- **Issue = card.** Cada tarefa deste plano vira uma issue; aqui fica o resumo com o número (`(#7)`), na issue fica o detalhe.
- **Milestone = fase** (Fase 0 a Fase 4).
- **Labels:** `backend`, `frontend`, `infra`, `docs`, `test`, `business-rule`.
- **Project (Kanban):** A fazer → Em andamento → Em revisão → Feito. O card anda sozinho quando o PR é aberto e quando é mergeado.

### Branches (GitHub Flow)

```
main  ●────────●────────●────────●──── sempre funcionando, protegida
        \      /  \      /
         feat/7-dose-calculation   fix/12-stock-rounding
```

1. Pegar uma issue (ex.: #7).
2. Criar a branch a partir da `main`: `feat/7-dose-calculation` (prefixos: `feat/`, `fix/`, `test/`, `docs/`, `chore/`).
3. Commits pequenos no padrão Conventional Commits.
4. Abrir PR para a `main` com `Closes #7`. O CI roda build e testes.
5. CI verde → *squash merge* → a branch é apagada, a issue fecha e o PLANO.md é atualizado.

Só o primeiro commit (esqueleto do repositório) vai direto na `main`. Depois dele, a `main` fica protegida: só recebe código por PR com o CI passando.

### Ambientes

Ambiente é **configuração** (variáveis de ambiente, `appsettings.{Ambiente}.json`, banco), não branch.

| Ambiente | Quando o código chega lá | Banco |
| --- | --- | --- |
| Local | `docker compose up` | Postgres no Docker, seed fictícia |
| Homologação | automático a cada merge na `main` | Postgres gerenciado, **só dados fictícios** |
| Produção | tag de versão (`v0.1.0`) + aprovação manual no GitHub Environments | Postgres gerenciado, dados reais |

Homologação e produção entram junto com a tarefa de deploy da Fase 1. Produção só vai ao ar com autenticação.

### Versões

- Versionamento semântico com tags: `v0.1.0` no fim da Fase 2 (núcleo + MCP), `v0.2.0` no fim da Fase 3 (app publicado).
- Cada tag gera uma Release no GitHub com as mudanças (notas geradas a partir dos commits).

## Fase 0 — Ambiente (1 dia)

- [x] Instalar .NET 10 SDK, Docker Desktop e Node.js LTS (10/12/2026): .NET SDK 10.0.405 (fixado pelo `global.json`), Docker 29.10.1 + Compose v5.8.1, Node 26.15.0 + npm 11.21.3 (#1)
- [x] Renomear a pasta local de `dose-tracker` para `tomei` (07/12/2026) (#2)
- [x] Criar o repositório público `tomei` no GitHub e ligar ao repositório local (07/12/2026) (#3)
- [x] Configurar o GitHub: milestones, labels, issues das Fases 0 e 1, quadro do Project (07/12/2026) (#4)
- [x] README inicial em PT e EN: o problema, o objetivo, a stack, a arquitetura, o roadmap e o aviso de saúde; licença MIT (10/12/2026) (#5). A issue fecha com o primeiro commit (`Closes #5`).
- [x] Primeiro commit (esqueleto) direto na `main` (`a669000`) e proteção da `main` por ruleset: PR obrigatório, só squash merge, sem force push nem exclusão (10/12/2026). O check do CI entra na regra com a #22 (#6)

## Fase 1 — Núcleo: domínio, API e banco (cerca de 2 semanas)

**Domínio** (escrito junto com os testes unitários; começar pela conversão de dose)
- [x] Solution `Tomei.slnx` com os projetos Domain, Api e os dois de testes (16/12/2026): configuração comum em `Directory.Build.props`, versões centralizadas, xUnit v3 no Microsoft.Testing.Platform, teste de arquitetura do Domain e health check com teste de fumaça (decisão 0006) (#7)
- [x] Value objects de unidade (22/12/2026): `Milligrams`, `Milliliters` e `SyringeUnits` como `readonly record struct` com `decimal`, nunca negativos; `SyringeUnits` sem soma, porque a unidade depende da escala da seringa (decisão 0007) (#30)
- [ ] Entidades (#8)
- [ ] Regra 1: conversão de dose (#9)
- [ ] Regra 2: próxima dose e agenda (#10)
- [ ] Regra 3: estoque (#11)
- [ ] Regra 4: previsão de compra (#12)
- [ ] Regra 5: validade (#13)
- [ ] Regra 6: rodízio do local (#14)
- [ ] Regra 7: custo (#31)

**API e banco**
- [ ] EF Core + PostgreSQL + migrations; seed com dados fictícios (#15)
- [ ] Endpoints REST: medicamentos, compras, ampolas, seringas, esquemas, aplicações, pesagens; `GET /dashboard` (próxima dose, estoque, data de compra) (#16)
- [ ] `POST /dose-calculation` (calcula sem salvar, para mostrar a conta antes de registrar) (#17)
- [ ] Validação de entrada, exceções de domínio traduzidas para ProblemDetails, OpenAPI + Scalar só em desenvolvimento (#18)
- [ ] Testes de integração com Testcontainers (#20)
- [ ] `docker-compose.yml` com o Postgres e User Secrets para a configuração local (#21)
- [ ] GitHub Actions: build + testes em cada push e PR (#22)
- [ ] Importar o histórico real do Notion para o banco local (fora do repositório; sem issue, porque envolve dados pessoais)

## Fase 2 — Servidor MCP (cerca de 1 semana) → `v0.1.0`

O MCP vem antes do front (decisão em `docs/decisoes/0005-mcp-antes-do-front.md`): é a primeira interface de uso real ("Claude, tomei 5 mg hoje no abdômen esquerdo").

- [ ] Projeto `Tomei.Mcp` com o SDK oficial em C#, transporte stdio, chamando a API (#35)
- [ ] Tools de leitura: `get_next_dose`, `get_stock`, `get_purchase_forecast`, `calculate_dose` (#36)
- [ ] Tool de escrita `log_administration`, com resumo do que vai gravar e confirmação (#37)
- [ ] Testes do servidor MCP (#38)
- [ ] Seção no README sobre o MCP e como configurar no Claude Code/Claude Desktop; GIF ("quando preciso comprar a próxima ampola?") (#39)
- [ ] Post no LinkedIn (sem issue; acompanhado na pasta de carreira)

## Fase 3 — App (PWA) e publicação (cerca de 2 semanas) → `v0.2.0`

**Front-end (mobile first)**
- [ ] Projeto do front e SDK gerado pelo Kubb a partir do OpenAPI (`npm run api:sync`); `npm run check` no CI (#34)
- [ ] Tela inicial: próxima dose (com contagem de dias), estoque, data para comprar (#23). No dia da dose, mostra em destaque "Hoje: X mg = Y mL = Z unidades na seringa S" e o botão **Tomei**.
- [ ] Registrar aplicação: o botão **Tomei** já vem preenchido (data de hoje, ampola em uso, seringa padrão, local sugerido); mostra a conta mg → mL → unidades e confirma em um toque, com opção de editar (#24)
- [ ] Agenda e histórico: a lista de aplicações feitas (✓) e das próximas, agrupada por esquema, com a sobra de estoque depois de cada uma (#25)
- [ ] Cadastro de compras, ampolas, seringas e esquemas (#26)
- [ ] Pesagens: registrar peso e ver a lista (o gráfico fica na Fase 4) (#32)
- [ ] PWA (instalável no celular) (#27)

**Publicação**
- [ ] Autenticação simples (um usuário): access token em memória, refresh token em cookie httpOnly (#19)
- [ ] README com prints, GIF, como rodar (`docker compose up -d` + `dotnet run` + `npm run dev`) e as decisões de arquitetura (#28)
- [ ] Deploy (a decidir: Render, Fly.io ou Railway + Postgres gerenciado) (#29)
- [ ] Post no LinkedIn (sem issue; acompanhado na pasta de carreira)

## Fase 4 — Depois, se der

- [ ] RAG sobre a bula: responde perguntas citando o trecho de onde tirou a resposta
- [ ] Lembretes de dose e de compra (push no PWA ou Telegram)
- [ ] Gráfico de peso ao longo do tempo
- [ ] Mais de um medicamento e mais de um usuário
- [ ] Catálogo configurável: apresentações salvas (marca + mg + mL da ampola) e seringas salvas, para cadastrar uma compra nova em poucos toques; seringa padrão por usuário (#33)

## Histórico

- 07/12/2026 — Projeto criado: pasta, git, plano. Decidido: .NET, ampola com seringa, repositório separado da pasta de carreira.
- 07/12/2026 — Nome definido: **Tomei** (antes "dose-tracker"), pensando na evolução para vários medicamentos e lembretes. Definido o fluxo de trabalho: issues + Project, GitHub Flow, ambientes por configuração.
- 07/12/2026 — GitHub configurado: repositório público `tomei`, labels, milestones das Fases 0 a 3, issues #1 a #29 (a regra de negócio virou uma issue por regra) e o Project público "Tomei" (https://github.com/users/LucasFreitass/projects/1). Merge só por squash, com a branch apagada depois.
- 10/12/2026 — Plano refinado a partir das anotações manuais do Notion: compras com valor pago (regra de custo), pesagens separadas das aplicações, esquemas futuros cadastrados pelo usuário, agenda no formato da lista manual, ajuste de estoque, botão "Tomei" em um toque e unidades explícitas (a anotação manual misturava mg e mL, e a conta da sobra não fechava).
- 10/12/2026 — Stack e arquitetura detalhadas (decisão 0004): Api por feature com casos de uso sem mediator, `DbContext` direto, exceções de domínio → ProblemDetails, OpenAPI nativo + Scalar, SDK do front gerado pelo Kubb, refresh token em cookie httpOnly, compose só com o Postgres.
- 10/12/2026 — Visão registrada: tudo configurável pelo usuário (marca, ampola, concentração, seringa, esquemas), sem valores fixos no código (decisão 0003). Estoque usa uma ampola por vez; a diferença nas anotações manuais era uma compra não registrada, então o app passa a perguntar por compras faltando.
- 10/12/2026 — Fases reordenadas: o MCP (Fase 2) vem antes do front e do deploy (Fase 3), como primeira interface de uso real (decisão 0005). Jeito de trabalhar: o Lucas escreve as regras de domínio e os testes com revisão, e pode pedir ao Claude para fazer quando quiser que o projeto ande.
- 10/12/2026 — Ferramentas instaladas (#1): .NET SDK 10.0.405 fixado por `global.json` (o SDK 11 também está no Mac), Docker 29.10.1, Node 26.15.0. Decidido não usar Kubernetes (registrado na decisão 0004). Criada a seção "Estado atual" e a regra de atualizar os arquivos ao fim de cada tarefa, para retomar em chats novos.
- 10/12/2026 — Rascunho do README em português e inglês (#5): problema, funcionalidades, aviso de saúde, stack, arquitetura, roadmap. Sem o nome do medicamento nem dados pessoais.
- 10/12/2026 — README revisado pelo Lucas: mantém o LinkedIn, licença MIT. O nome do medicamento saiu do `CLAUDE.md` e do `PLANO.md` antes do primeiro commit (o repositório público fala só em "medicação injetável com ampola e seringa").
- 10/12/2026 — Primeiro commit na `main` (`a669000`) e push: plano, decisões 0001 a 0005, README em PT e EN, licença MIT, `global.json`. A #5 fechou pelo `Closes #5`.
- 10/12/2026 — `main` protegida por ruleset (#6): PR obrigatório (sem aprovação mínima, porque é um dev só), só squash merge, conversas resolvidas, sem force push nem exclusão, sem exceção para admin.
- 10/12/2026 — Primeiro PR (branch `docs/6-phase-0-status`) com o status da Fase 0 e `Closes #6`.
- 14/12/2026 — Regra nova no `CLAUDE.md` (#41): a cada avanço do projeto, atualizar também os textos do projeto no LinkedIn e as competências vinculadas. O passo a passo e a tabela de competências por fase ficam na pasta de carreira, fora do repositório.
- 16/12/2026 — Solution criada (#7): Domain, Api e os dois projetos de teste; avisos como erro, Central Package Management, xUnit v3 no Microsoft.Testing.Platform, teste que impede o Domain de depender de pacotes e `/health` com teste via `WebApplicationFactory` (decisão 0006).
- 16/12/2026 — PR #43 mergeado, #7 fechada. As automações do Project não moveram o card (ficou como pendência). Começada a #30 (value objects de unidade), com o Lucas escrevendo o código e os testes.
- 22/12/2026 — Value objects de unidade (#30): o Claude escreveu o `Milligrams` e um teste; o Lucas escreveu os demais testes, o `Milliliters` e o `SyringeUnits`. A revisão tirou `+` e `-` do `SyringeUnits` (unidade relativa à escala da seringa). 37 testes no domínio (decisão 0007).
- 24/12/2026 — Revisão do `CLAUDE.md` (#45): a issue é fechada pelo merge do PR (não à mão), `dotnet test` local enquanto o CI não existe (#22) e README em inglês já citado como existente. "Estado atual" corrigido: a #30 entrou na `main` em 22/12/2026 pelo PR #44.
