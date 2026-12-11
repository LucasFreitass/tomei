# 0005 — Servidor MCP antes do front

- **Data:** 10/12/2026
- **Status:** aceita

## Contexto

O plano original entregava a Fase 1 inteira (API, front, autenticação e deploy) antes do servidor MCP. Mas a API sozinha já tem tudo o que o MCP precisa, e o caso de uso principal — no dia da dose, ver quanto aplicar e registrar que tomou — cabe numa conversa com o Claude. Esperar o front atrasaria em semanas o primeiro uso real do app e a parte de integração com IA, que é o foco do projeto.

## Decisão

As fases passam a ser:

1. **Núcleo:** domínio com testes, API, PostgreSQL, testes de integração e CI.
2. **Servidor MCP** (`v0.1.0`): tools de leitura e a tool de registro de aplicação, rodando localmente por stdio. É a primeira interface de uso.
3. **App (PWA) e publicação** (`v0.2.0`): front, autenticação, README final e deploy.
4. **Depois, se der.**

## Alternativas consideradas

- **Front antes do MCP (plano original):** o app só seria usado depois de cerca de 3 semanas, e a parte de IA ficaria para o fim.
- **MCP direto no banco, sem API:** mais rápido de começar, mas duplicaria regras e validação fora do domínio.

## Consequências

- O app é usado de verdade logo depois da Fase 2, com dados reais apenas no banco local.
- Sem autenticação até a Fase 3: tudo roda só na máquina local (stdio e API em localhost); nada é publicado antes da autenticação.
- A API precisa responder bem a um cliente sem tela: mensagens de erro e alertas claros, todo número com unidade.
- O front chega depois, aproveitando os endpoints já testados pelo uso via MCP.
