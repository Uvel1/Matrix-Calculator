# Matrix Calculator

![Personagem em pixel art a mostrar uma matriz 2x2 e o seu determinante](matrix-calculator.svg)

Calculadora de matrizes para a linha de comandos, escrita em C#. Foi desenvolvida como trabalho de curso (Projeto de Programação — Álgebra Linear) e como exercício de aprendizagem. O menu e as mensagens do programa estão em português.

## 1. Identificação do grupo

- **Turma:** D03
- **Grupo:** 01
- **Ficheiro de entrega:** `D03-01.zip`

| Nome | Nº de aluno |
|------|-------------|
| Marcelo Carreta | 20260128 |
| Jaime Domingos | 20261538 |
| Eltino Domingos | 20261715 |
| Uveli Afonso |20261544 |

## 2. Funções obrigatórias implementadas

| Opção | Operação | Função | Estado |
|:-----:|----------|--------|:------:|
| — | Leitura de uma matriz do teclado | `Matrix_Read` | Implementada |
| — | Escrever uma matriz no ecrã | `Matrix_Print` | Implementada |
| 1 | Multiplicação por escalar | `Matrix_Scalar_Mult` | Implementada |
| 2 | Multiplicação de matrizes | `Matrix_Mult` | Implementada |
| 3 | Inversa 2x2 | `Matrix_Inverse_2x2` | Implementada |
| 4 | Determinante 2x2 | `Matrix_Determinant_2x2` | Implementada |
| 5 | Determinante 3x3 (Laplace) | `Matrix_Determinant_3x3` | Implementada |
| 6 | Adição de matrizes | `Matrix_Add` | Implementada |
| 7 | Transposta de matriz | `Matrix_Transpose` | Implementada |
| 8 | Verificar diagonalidade | `Matrix_IsDiagonal` | Implementada |
| 9 | Verificar Matriz Triangular Superior | `Matrix_IsUpperTriangular` | Implementada |
| 0 | Sair | — | — |

## 3. Funções adicionais

*Não foram desenvolvidas funções adicionais.*

## 4. Observações

### Requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) (o projeto tem como alvo `net10.0`)

Não tem dependências externas.

### Como executar

```bash
git clone https://github.com/Uvel1/Matrix-Calculator.git
cd Matrix-Calculator
dotnet run
```

### Utilização

Ao executar, o programa mostra o menu. Escolha uma opção e introduza os dados pedidos: o número de linhas, o número de colunas e depois cada elemento da matriz. O resultado é mostrado no ecrã e o programa volta ao menu.

Exemplo (determinante 2x2 da matriz com os elementos 1, 2, 3 e 4):

```
===== MENU DE MATRIZES =====
0 - Sair
1 - Multiplicação por escalar
...
9 - Verificar Matriz Triangular Superior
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

### Estrutura

```
Program.cs     Código-fonte: operações sobre matrizes e menu
README.md      Este ficheiro
```

### Estado do projeto

- Concluídas todas as funções obrigatórias.
