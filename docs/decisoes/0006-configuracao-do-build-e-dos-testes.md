# 0006 — Configuração do build e dos testes

- **Data:** 16/12/2026
- **Status:** aceita

## Contexto

Ao criar a solution (#7), os templates do .NET repetem a mesma configuração em cada `.csproj` (framework, nullable, versões de pacote) e ainda trazem o xUnit v2 com o runner antigo (VSTest). O projeto vai crescer para seis projetos (Domain, Api, Mcp e os testes), e o domínio não pode depender de nada.

## Decisão

- **`Directory.Build.props` na raiz** com o que vale para todos: `net10.0`, nullable, `TreatWarningsAsErrors` e os analisadores do .NET no nível `latest-recommended`, com o estilo de código conferido no build.
- **Central Package Management (`Directory.Packages.props`):** a versão de cada pacote NuGet fica num lugar só; o `.csproj` só diz o nome.
- **xUnit v3 rodando no Microsoft.Testing.Platform**, ligado pelo `global.json` (`"test": { "runner": "Microsoft.Testing.Platform" }`). Os projetos de teste são executáveis e dispensam `Microsoft.NET.Test.Sdk` e o adaptador do VSTest.
- **Teste de arquitetura** garante que `Tomei.Domain` só referencia a biblioteca base (`System.*`).
- **Health check** em `/health` desde o início, com um teste de fumaça via `WebApplicationFactory`.
- Nos testes, a regra CA1707 (sem `_` em nomes) fica desligada, para os nomes lerem como frases.

## Alternativas consideradas

- **Manter o que o template gera:** cada projeto com sua versão de pacote; com o tempo as versões divergem.
- **xUnit v2 + VSTest:** funciona, mas é o caminho antigo; no .NET 10 o `dotnet test` novo é o do Microsoft.Testing.Platform.
- **NUnit ou MSTest:** sem vantagem para o projeto; o xUnit é o mais comum em vagas .NET.
- **Biblioteca de testes de arquitetura (NetArchTest, ArchUnitNET):** útil quando há muitas regras; para uma regra só, reflection resolve sem dependência.

## Consequências

- Aviso vira erro: o build quebra cedo, e o CI (#22) vai cobrar o mesmo.
- Cobertura de código, quando vier, usa a extensão do Microsoft.Testing.Platform, não o `coverlet.collector`.
- O teste de arquitetura só enxerga dependências **usadas** no código: um pacote referenciado e não usado não aparece na lista. Revisão de PR cobre esse caso.
