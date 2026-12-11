# Tomei

> **"Tomei o remédio?"** — controle de tratamentos com medicação: doses, agenda, estoque e previsão de compra.

🇺🇸 [Read in English](README.en.md)

![status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1) ![React](https://img.shields.io/badge/React-19-61DAFB) ![MCP](https://img.shields.io/badge/MCP-server-black)

## O problema

Quem faz tratamento com medicação injetável aplicada com **ampola e seringa** costuma controlar tudo à mão, numa planilha ou num app de notas: o dia de cada dose, quanto aplicar, quantas unidades puxar na seringa, quanto sobrou em cada ampola e quando comprar mais.

O controle manual falha de jeitos previsíveis:

- **Unidades misturadas.** A dose é prescrita em mg, a ampola é medida em mL e a seringa é marcada em unidades. Na anotação, os três viram "um número".
- **Saldo que deixa de bater.** A sobra é subtraída à mão a cada dose; basta esquecer de anotar uma compra para a conta errar sem ninguém perceber.
- **Conversão refeita toda vez.** mg → mL → unidades na seringa, com arredondamento para a marcação mais próxima.

## O que o Tomei faz

- **No dia da dose:** mostra quanto aplicar em mg, mL e unidades na seringa, com a conta passo a passo, e registra a aplicação com um toque ("Tomei").
- **Agenda:** gera as próximas aplicações a partir dos esquemas cadastrados e avisa quando uma dose está atrasada ou adiantada.
- **Estoque calculado, nunca digitado:** a sobra de cada ampola sai das compras e aplicações registradas.
- **Previsão de compra e custo:** quando o estoque acaba, quando comprar e quanto custa cada aplicação.
- **Tudo configurável:** medicamento, marca, ampola (mg, mL, concentração do rótulo) e seringa (U-100, U-40...) vêm do cadastro do usuário, nunca de valores fixos no código.
- **Integração com IA:** um servidor [MCP](https://modelcontextprotocol.io) permite consultar e registrar pelo Claude ("quando preciso comprar a próxima ampola?").

> ⚠️ **Aviso de saúde.** O Tomei registra e calcula a partir dos valores que o próprio usuário cadastra (dose prescrita, concentração da ampola, seringa). **Ele não recomenda dose e não substitui orientação médica.** Todo cálculo de dose tem testes unitários, mostra a conta e alerta quando o volume não cai numa marcação da seringa.

## Stack

| Parte | Tecnologia |
| --- | --- |
| API | .NET 10, ASP.NET Core, EF Core, OpenAPI |
| Banco | PostgreSQL |
| Testes | xUnit, WebApplicationFactory, Testcontainers |
| Front | React 19, TypeScript, Vite, TanStack Query, Zod — PWA mobile first |
| SDK do front | Kubb, gerado a partir do OpenAPI |
| IA | Servidor MCP com o SDK oficial em C# |
| Infra | Docker Compose, GitHub Actions |

## Arquitetura

```
web (PWA) ──SDK gerado do OpenAPI──▶ Tomei.Api ──▶ Tomei.Domain
                                         │
Tomei.Mcp (Claude) ───── HTTP ───────────┤
                                         ▼
                                     PostgreSQL
```

- **`Tomei.Domain`** não depende de nada: entidades, value objects com unidade (mg, mL, unidades de seringa) e as regras de negócio, testadas sem banco nem HTTP.
- **`Tomei.Api`** organizada por feature, com uma classe por caso de uso e o `DbContext` do EF Core usado direto.
- **`Tomei.Mcp`** é mais um cliente da API: as regras ficam num lugar só.

As decisões, com as alternativas descartadas, estão em [`docs/decisoes/`](docs/decisoes/).

## Roadmap

| Fase | Entrega | Status |
| --- | --- | --- |
| 0 | Ambiente, repositório e organização | 🟡 em andamento |
| 1 | Núcleo: domínio com testes, API REST, PostgreSQL, CI | ⚪ |
| 2 | Servidor MCP — `v0.1.0` | ⚪ |
| 3 | App PWA, autenticação e deploy — `v0.2.0` | ⚪ |
| 4 | Lembretes, gráfico de peso, RAG sobre a bula | ⚪ |

Plano detalhado em [`docs/PLANO.md`](docs/PLANO.md) e andamento no [quadro do projeto](https://github.com/users/LucasFreitass/projects/1).

## Como rodar

Em breve, junto com a Fase 1 (`docker compose up -d` para o PostgreSQL, `dotnet run` para a API).

## Como o projeto é desenvolvido

Cada tarefa é uma issue com critérios de aceite. O trabalho é feito em branches curtas e entra na `main` por pull request, com CI e *squash merge* (GitHub Flow). Os commits seguem o padrão [Conventional Commits](https://www.conventionalcommits.org/pt-br/).

## Licença

[MIT](LICENSE)

---

Feito por [Lucas Freitas](https://www.linkedin.com/in/lucas-rfreitas).
