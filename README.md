# D03-05 — Projeto de Programação de Álgebra Linear

Biblioteca de funções em C# para operações com matrizes. Todo o código está no ficheiro `Program.cs`.

## 1. Identificação do grupo

- **Turma:** D03
- **Grupo:** 05

| Nome | Nº de aluno |
|------|-------------|
| Pedro Dias | [preencher] |
| Vieira | [preencher] |
| Paulo | [preencher] |

## 2. Funções obrigatórias implementadas

| Função | Descrição |
|--------|-----------|
| `Matrix_Read` | Leitura de uma matriz do teclado |
| `Matrix_Scalar_Mult` | Multiplicação de uma matriz por um escalar |
| `Matrix_Add` | Soma de matrizes |
| `Matrix_Mult` | Multiplicação de matrizes |
| `Matrix_Inverse_2x2` | Inversa de uma matriz 2×2 |
| `Matrix_Determinant_3x3` | Determinante 3×3 por Laplace |
| `Matrix_Transpose` | Transposta de uma matriz |
| `Matrix_IsDiagonal` | Verifica se a matriz é diagonal |
| `Matrix_IsUpperTriangular` | Verifica se a matriz é triangular superior |

Funções auxiliares das aulas: `Matrix_Print` e `Matrix_Determinant_2x2`.

## 3. Funções adicionais

| Função | Descrição |
|--------|-----------|
| `Matrix_Subtract` | Subtração de matrizes |
| `Matrix_Trace` | Traço (soma da diagonal principal) |
| `Matrix_Identity` | Criação da matriz identidade |
| `Matrix_IsSymmetric` | Verifica se a matriz é simétrica |
| `Matrix_IsOrthogonal` | Verifica se a matriz é ortogonal (Mᵀ·M = I) |
| `Matrix_Power` | Potência de uma matriz (exponenciação rápida; suporta expoente negativo em 2×2 e 3×3) |
| `Matrix_Determinant_4x4` | Determinante 4×4 por Laplace |
| `Matrix_Inverse_3x3` | Inversa 3×3 pela matriz adjunta |
| `Matrix_Rotation_2D` | Matriz de rotação no plano (ângulo em graus) |

Função auxiliar: `Matrix_Minor` (submatriz usada nos desenvolvimentos de Laplace e na inversa 3×3).

## 4. Observações

- As funções que recebem matrizes com dimensões inválidas imprimem uma mensagem `ERRO: ...` e devolvem `null` (ou `0` / `false`, conforme o tipo de retorno).
- As inversas devolvem `null` quando a matriz é singular (determinante nulo).
- As comparações com números reais usam a tolerância `EPSILON = 1e-9`.
- A função `Main` testa todas as funções. A primeira parte pede dados ao teclado (`Matrix_Read`, escalar, segunda matriz e dimensão da identidade); as restantes usam matrizes fixas, com o resultado esperado indicado no texto impresso.
- Projeto desenvolvido em .NET 10.
