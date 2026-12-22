# 0007 — Value objects de unidade

- **Data:** 22/12/2026
- **Status:** aceita

## Contexto

Nas anotações manuais, mg e mL se misturavam e a conta da sobra deixou de bater sem ninguém perceber. O domínio precisa tornar essa mistura impossível (#30). As quantidades do Tomei são três: massa do princípio ativo (mg), volume de líquido (mL) e marcações na escala da seringa (unidades).

## Decisão

- **Um tipo por unidade:** `Milligrams`, `Milliliters` e `SyringeUnits`, em `Tomei.Domain.Quantities`. Somar ou comparar unidades diferentes não compila; a conversão entre elas fica nas regras de dose (#9), que conhecem a concentração da ampola e a seringa.
- **`readonly record struct`:** igualdade por valor gerada pelo compilador, imutável, sem `null`. O `default` vale zero, que é uma quantidade válida.
- **`decimal`**, não `double`: valores decimais exatos, como em dinheiro.
- **Construtor comum que valida** (nunca negativo, lança `DomainException`) e propriedade `Value { get; }` sem `init`. O construtor primário de record foi descartado: ele gera uma propriedade pública `init` por parâmetro, e um `with` furaria a validação (o analisador apontou com CA1708).
- **Só as operações que as regras usam:** comparação e `ToString()` (cultura invariante, com a unidade) nos três tipos; `+` e `-` só em `Milligrams` e `Milliliters`, com a subtração lançando `DomainException` se o resultado ficasse negativo.
- **`SyringeUnits` sem soma nem subtração:** a unidade de seringa é relativa à escala (10 unidades são 0,10 mL numa U-100 e 0,25 mL numa U-40). Somar unidades de seringas diferentes não tem significado físico, e nenhuma regra precisa disso: o estoque é controlado em mg e mL.
- **`DomainException`** como base das exceções de domínio, com mensagem para o usuário, em português; a Api traduz para 422 (#18).

## Alternativas consideradas

- **`decimal` solto (sem tipos):** é o que causou o erro nas anotações (*primitive obsession*).
- **Um tipo genérico `Quantity<TUnit>` com tipos marcadores:** sem repetição e com a mesma segurança, mas daria `+` a todas as unidades, inclusive às de seringa, e lê pior no domínio (`Quantity<Mg>` em vez de `Milligrams`). Pode ser revisto se os tipos continuarem idênticos.
- **`record class` ou `class`:** permite `null` e aloca no heap, sem ganho aqui.
- **`double`:** erro de representação binária (0,1 + 0,2 ≠ 0,3).
- **`SyringeUnits` que conhece a escala da seringa:** fica para a #9, quando existir a entidade `Syringe`.

## Consequências

- `Milligrams` e `Milliliters` repetem cerca de 45 linhas cada; uma correção nessas operações precisa ser feita nos dois.
- O EF Core (#15) vai mapear cada tipo para uma coluna `decimal` (value converter ou complex property).
- Novas operações (multiplicar por número, arredondar para a marcação da seringa) entram quando uma regra pedir, com teste.
