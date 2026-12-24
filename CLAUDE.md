# Tomei

Projeto pessoal do Lucas: app mobile first para controlar tratamentos com medicação (doses, lembretes, estoque e previsão de compra), com API em .NET, PostgreSQL e, depois, um servidor MCP para consultar os dados pelo Claude. Começa pela medicação injetável aplicada com ampola e seringa e depois cobre outros remédios de uso contínuo (pressão, colesterol etc.).

O nome vem da pergunta do dia a dia: "tomei o remédio?". Namespaces em C#: `Tomei.Domain`, `Tomei.Api`, `Tomei.Mcp`.

É também o portfólio público do Lucas no GitHub. **Este repositório é público:** tudo aqui deve poder ser visto por recrutadores.

## Regras

- O plano e o status de cada fase ficam em `docs/PLANO.md`. Atualize o status das tarefas ao terminar cada uma, com a data (dd/mm/aaaa).
- Decisões de arquitetura viram um registro curto em `docs/decisoes/` (contexto, decisão, alternativas, consequências).
- **Dados pessoais de saúde do Lucas nunca entram no repositório.** Use dados fictícios em seeds, testes e exemplos. Dados reais só em `dados-pessoais/` (está no `.gitignore`) ou no banco local.
- **Segurança da dose:** o app registra e calcula o que o usuário configurou (dose prescrita, concentração da ampola, seringa). Ele nunca recomenda dose. Todo cálculo de dose tem testes unitários, mostra a conta passo a passo e alerta quando o volume não cai numa marcação da seringa.
- Código e nomes técnicos em inglês (classes, endpoints, commits); textos da interface e documentação em português. O README tem uma versão em inglês em `README.en.md`.
- Commits pequenos e frequentes, mensagens no padrão Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`...). Só fazer commit ou push quando o Lucas pedir.
- Regras de código (decisão em `docs/decisoes/0004-stack-e-arquitetura.md`): sem repository pattern (o `DbContext` é usado direto pelos casos de uso); sem classes `*Helper`; comentários em inglês; todo PR que mexe em código tem teste.
- **O objetivo principal do projeto é o Lucas aprender e ganhar repertório para entrevistas (com foco em IA e MCP).** A cada decisão tomada ou entrega importante, explique o porquê na conversa e registre a explicação em `aprendizado/` (fora do git): o que foi feito, por que, alternativas, conceitos envolvidos e como falar disso numa entrevista. Jeito de trabalhar: por padrão, o Lucas escreve as regras de domínio e os testes, com explicação antes e revisão depois; a infraestrutura repetitiva (CI, compose, configuração) o Claude faz explicando. Quando o Lucas pedir para o Claude fazer (para o projeto andar), faça, mas explique o código entregue e aponte o que vale ele estudar.
- Fluxo de trabalho (detalhes em `docs/PLANO.md`, seção "Fluxo de trabalho"): cada tarefa é uma issue no GitHub; o trabalho é feito numa branch curta (`feat/<nº-da-issue>-<descricao>`) e entra na `main` por PR com o CI verde e `Closes #<nº>`. Enquanto o CI não existir (#22), rode `dotnet test` localmente antes do PR. Não criar branches de ambiente (`develop`, `homolog`): ambiente é configuração, não branch.

## Manter tudo atualizado (para retomar em qualquer chat novo)

O Lucas abre chats novos com frequência para não estourar o contexto. Por isso, **ao terminar qualquer tarefa ou decisão, antes de responder, atualize os arquivos**, sem esperar ele pedir:

1. `docs/PLANO.md`: o status da tarefa (com data e nº da issue), a seção **"Estado atual"** no topo (onde estamos, próximo passo, pendências) e uma linha no **Histórico**.
2. GitHub: comente na issue o que foi feito e mova o card no Project. Quem fecha a issue é o merge do PR (`Closes #<nº>`).
3. `docs/decisoes/`: um registro novo se houve decisão de arquitetura.
4. `aprendizado/`: a explicação do porquê (arquivo novo ou seção nova, e o índice em `aprendizado/README.md`).
5. Pasta de carreira, quando couber (veja abaixo).

**Ao começar um chat novo:** leia este arquivo, a seção "Estado atual" do `docs/PLANO.md` e o `aprendizado/README.md`. Isso basta para continuar de onde parou; não é preciso reler a conversa anterior.

## Ligação com a pasta de carreira

A pasta `~/Documents/Carreira` guarda o material de carreira do Lucas (currículos, LinkedIn, entrevistas). Ela **não** faz parte deste repositório e nada dela deve ser copiado para cá.

Quando uma fase for concluída ou surgir algo bom para entrevista (uma decisão técnica, um problema resolvido, um número), registre também na pasta de carreira:
- em `~/Documents/Carreira/projetos-pessoais.md`: status do projeto, o que foi entregue, link do repositório, histórias para entrevista e ideias de post para o LinkedIn, com data;
- se o projeto mudar o que o Lucas pode afirmar no currículo ou no LinkedIn (ex.: PostgreSQL, xUnit, MCP), anote isso como pendência no `~/Documents/Carreira/CONTEXTO-ENTREVISTAS.md`. Não altere os currículos por conta própria.
- **a cada avanço (fase concluída, entrega relevante na `main`, mudança de stack ou de escopo), atualize também os textos do projeto no LinkedIn e as competências.** O passo a passo e a tabela de competências por fase ficam em `~/Documents/Carreira/projetos-pessoais.md`, seção "No LinkedIn". No fim, diga ao Lucas o que colar no LinkedIn.
