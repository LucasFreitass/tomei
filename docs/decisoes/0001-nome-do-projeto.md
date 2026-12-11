# 0001 — Nome do projeto: Tomei

- **Data:** 07/12/2026
- **Status:** aceita

## Contexto

O projeto começou com o nome provisório "dose-tracker". O escopo, porém, vai além de registrar doses: vários medicamentos (injetáveis e comprimidos de uso contínuo, como os de pressão e colesterol), lembretes, controle de estoque, previsão de compra e um servidor MCP. "Tracker" passa a ideia de um app que só anota, e nomes como `dose-tracker` ou `med-tracker` são muito comuns no GitHub.

## Decisão

O projeto se chama **Tomei**, da pergunta do dia a dia: "tomei o remédio?".

- Repositório: `tomei`.
- Namespaces em C#: `Tomei.Domain`, `Tomei.Api`, `Tomei.Mcp`.
- Descrição do repositório (em inglês): *"Tomei — medication tracking app: doses, reminders, stock and refill forecast. .NET + PostgreSQL + React PWA + MCP."*

Verificação de conflito em 07/12/2026: não há app com esse nome na App Store nem na Play Store, nem startup de saúde com esse nome. No GitHub, os repositórios chamados `tomei` são pequenos e de outras áreas. O mais parecido é o app "TOM Medication & Pill Reminder", que tem outro nome. Não foi consultado o registro de marca no INPI; isso só é necessário se o app virar produto comercial.

## Alternativas consideradas

- **dose-tracker:** descritivo, mas limitado à dose e genérico demais.
- **Posologia:** termo técnico preciso, mas longo e ainda centrado em dose.
- **MedCadence:** em inglês e amplo, mas sem personalidade.
- **Regimen:** é o nome de uma entidade do domínio, o que confundiria no código.

## Consequências

- O nome cobre a evolução para vários medicamentos e lembretes sem precisar trocar de novo.
- Quem não fala português não entende o nome sozinho; o README (com versão em inglês) explica o significado em uma frase.
- A pasta local precisa ser renomeada de `dose-tracker` para `tomei`, fora de uma sessão do Claude Code aberta nela.
