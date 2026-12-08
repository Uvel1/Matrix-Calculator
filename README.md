# Matrix Calculator

![Personagem em pixel art a mostrar uma matriz 2x2 e o seu determinante](matrix-calculator.svg)

Calculadora de matrizes para a linha de comandos, escrita em C#. Foi desenvolvida como trabalho de curso e como exercício de aprendizagem. O menu e as mensagens do programa estão em português.

## Operações

| Opção | Operação |
|:-----:|----------|
| 1 | Multiplicação por escalar |
| 2 | Multiplicação de matrizes |
| 3 | Inversa 2x2 |
| 4 | Determinante 2x2 |
| 5 | Determinante 3x3 |
| 6 | Adição de matrizes |
| 7 | Transposta de matriz |
| 8 | Verificar diagonalidade |
| 0 | Sair |

## Requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) (o projeto tem como alvo `net10.0`)

Não tem dependências externas.

## Como executar

```bash
git clone https://github.com/Uvel1/Matrix-Calculator.git
cd Matrix-Calculator
dotnet run
```

## Utilização

Ao executar, o programa mostra o menu. Escolha uma opção e introduza os dados pedidos: o número de linhas, o número de colunas e depois cada elemento da matriz. O resultado é mostrado no ecrã e o programa volta ao menu.

Exemplo (determinante 2x2 da matriz com os elementos 1, 2, 3 e 4):

```
===== MENU DE MATRIZES =====
0 - Sair
1 - Multiplicação por escalar
...
8 - Verificar Diagonalidade
============================
Digite a sua opção -> 4
Indique o número de linhas:
2
Indique o número de colunas:
2
Insira o valor do elemento da linha 1 coluna 1 :
1
...
Det 2x2 = -2
```

## Estrutura

```
Program.cs                 Código-fonte: operações sobre matrizes e menu
Matrix-Calculator.csproj   Configuração do projeto
```

## Estado do projeto

Correções e funcionalidades previstas:

- **Transposta:** funciona apenas com matrizes quadradas; falha com matrizes retangulares. A corrigir.
- **Verificar diagonalidade:** só deve ser possível para matrizes quadradas. A corrigir.
- **Matriz triangular superior:** função ainda não implementada.

## Autores

- Marcelo Carreta
- Jaime Domingos
- Eltino Domingos
- Uveli Afonso

## Licença

Projeto livre e de código aberto: qualquer pessoa pode usá-lo, copiá-lo e modificá-lo livremente.
