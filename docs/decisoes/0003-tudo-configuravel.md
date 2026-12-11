# 0003 — Tudo configurável: nada de medicamento, ampola ou seringa fixos no código

- **Data:** 10/12/2026
- **Status:** aceita

## Contexto

O primeiro caso de uso é uma medicação aplicada com ampola e seringa U-100. Seria fácil escrever o app em volta desse caso: concentração, tamanho da ampola e "100 unidades por mL" como constantes. Mas a mesma necessidade aparece com outras marcas, outras apresentações de ampola, outras seringas (U-40, de 0,3 mL, de 1 mL) e, mais adiante, com remédios de uso contínuo. E um valor fixo errado no cálculo de dose é um risco de segurança, não só um defeito.

## Decisão

Todo valor que entra em uma conta vem do cadastro do usuário, nunca de uma constante no código:

- **Medicamento:** nome comercial, marca/fabricante, princípio ativo.
- **Ampola:** quantidade do princípio ativo (mg), volume (mL) e concentração (mg/mL), digitados a partir do rótulo.
- **Seringa:** capacidade (mL), unidades por mL e menor marcação.
- **Esquema:** dose, intervalo e duração, como o médico passou.

A Fase 1 já funciona assim, mesmo com um medicamento só. O que fica para depois é a comodidade: catálogo de apresentações e seringas salvas, seringa padrão, vários medicamentos.

## Alternativas consideradas

- **Valores fixos para o primeiro caso e generalizar depois:** mais rápido no começo, mas espalha suposições pelo código e pelos testes, e a generalização vira reescrita.
- **Catálogo pronto de medicamentos e apresentações:** mais cômodo, mas exige manter dados de terceiros atualizados e pode sugerir valores que não batem com o rótulo que o usuário tem em mãos.

## Consequências

- As regras de cálculo recebem concentração e seringa como parâmetros e são testadas com mais de uma configuração (ex.: U-100 e U-40).
- O cadastro tem mais campos na primeira vez; o catálogo salvo (Fase 3) reduz isso depois.
- O app continua sem sugerir valores: se o usuário não cadastrou, não há conta.
