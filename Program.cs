using System;

class Matrix
{
    // Tolerância usada nas comparações com números reais
    const double EPSILON = 1e-9;

    static void Main()
    {
        // Garante que os acentos aparecem bem na consola
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        double[,] M = new double[2, 3];
        M[1, 2] = 5;

        double[,] A = new double[,] { { 1, 2 }, { 3, 4 } };
        double[,] B = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        Console.WriteLine("A matriz B tem " + B.GetLength(0) +
            " linhas e " + B.GetLength(1) + " colunas.\n");

        Matrix_Print("A =", A);
        Matrix_Print("B =", B);

        // ---------- Matrix_Determinant_2x2 ----------
        Console.WriteLine("--- Matrix_Determinant_2x2 ---");

        double result = Matrix_Determinant_2x2(A);
        Console.WriteLine($"O determinante de A é {result}.");

        // M é 2x3, por isso deve dar erro
        result = Matrix_Determinant_2x2(M);
        Console.WriteLine($"O determinante de M é {result}.\n");

        // ---------- Matrix_Read ----------
        Console.WriteLine("--- Matrix_Read ---");

        double[,] C = Matrix_Read();
        Matrix_Print("C =", C);

        // ---------- Matrix_Scalar_Mult ----------
        Console.WriteLine("--- Matrix_Scalar_Mult ---");

        Console.Write("Introduza o valor do escalar: ");
        double scalar = double.Parse(Console.ReadLine()!);

        double[,] D = Matrix_Scalar_Mult(C, scalar);
        Matrix_Print("Resultado da multiplicação por escalar:", D);

        // ---------- Matrix_Add e Matrix_Subtract ----------
        Console.WriteLine("--- Matrix_Add e Matrix_Subtract ---");

        Console.WriteLine("Introduza a segunda matriz:");
        double[,] E = Matrix_Read();

        double[,]? F = Matrix_Add(C, E);

        if (F != null)
        {
            Matrix_Print("Resultado da soma das matrizes:", F);
        }

        double[,]? G = Matrix_Subtract(C, E);

        if (G != null)
        {
            Matrix_Print("Resultado da subtração das matrizes:", G);
        }

        // ---------- Matrix_Trace ----------
        Console.WriteLine("--- Matrix_Trace ---");

        double trace = Matrix_Trace(C);
        Console.WriteLine($"O traço da matriz C é {trace}.\n");

        // ---------- Matrix_Identity ----------
        Console.WriteLine("--- Matrix_Identity ---");

        Console.Write("Introduza a dimensão da matriz identidade: ");
        int n = int.Parse(Console.ReadLine()!);

        double[,]? H = Matrix_Identity(n);

        if (H != null)
        {
            Matrix_Print("Matriz identidade:", H);
        }

        // ---------- Matrix_Mult ----------
        Console.WriteLine("--- Matrix_Mult ---");

        double[,] M1 = new double[,] { { 1, 2 }, { 3, 4 } };
        double[,] M2 = new double[,] { { 5, 6 }, { 7, 8 } };
        Matrix_Print("M1 x M2 (esperado [19 22][43 50]):", Matrix_Mult(M1, M2)!);

        // Matrizes retangulares: (2x3) x (3x2) = (2x2)
        double[,] M3 = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
        double[,] M4 = new double[,] { { 7, 8 }, { 9, 10 }, { 11, 12 } };
        Matrix_Print("M3 x M4 (esperado [58 64][139 154]):", Matrix_Mult(M3, M4)!);

        Console.WriteLine("Teste de erro (2x3 x 2x3):");
        double[,]? P3 = Matrix_Mult(M3, M3);
        Console.WriteLine(P3 == null ? "Devolveu null, como esperado.\n" : "ERRO: devia devolver null.\n");

        // ---------- Matrix_Inverse_2x2 ----------
        Console.WriteLine("--- Matrix_Inverse_2x2 ---");

        double[,] I2 = new double[,] { { 2, 1 }, { 5, 3 } };
        double[,]? I2inv = Matrix_Inverse_2x2(I2);
        Matrix_Print("Inversa de [2 1][5 3] (esperado [3 -1][-5 2]):", I2inv!);
        Matrix_Print("Verificação A x A^-1 (esperado identidade):", Matrix_Mult(I2, I2inv!)!);

        Console.WriteLine("Teste de matriz singular [1 2][2 4]:");
        double[,]? I2sing = Matrix_Inverse_2x2(new double[,] { { 1, 2 }, { 2, 4 } });
        Console.WriteLine(I2sing == null ? "Devolveu null, como esperado.\n" : "ERRO: devia devolver null.\n");

        // ---------- Matrix_Determinant_3x3 ----------
        Console.WriteLine("--- Matrix_Determinant_3x3 ---");

        double[,] D3 = new double[,] { { 6, 1, 1 }, { 4, -2, 5 }, { 2, 8, 7 } };
        Console.WriteLine($"det([6 1 1][4 -2 5][2 8 7]) = {Matrix_Determinant_3x3(D3)} (esperado -306)");

        double[,] D3b = new double[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        Console.WriteLine($"det([1 2 3][4 5 6][7 8 9]) = {Matrix_Determinant_3x3(D3b)} (esperado 0)");

        Console.WriteLine("Teste de erro (matriz 2x3):");
        Matrix_Determinant_3x3(M3);
        Console.WriteLine();

        // ---------- Matrix_Determinant_4x4 ----------
        Console.WriteLine("--- Matrix_Determinant_4x4 ---");

        double[,] D4 = new double[,]
        {
            { 1, 0, 2, -1 },
            { 3, 0, 0, 5 },
            { 2, 1, 4, -3 },
            { 1, 0, 5, 0 }
        };
        Console.WriteLine($"det(D4) = {Matrix_Determinant_4x4(D4)} (esperado 30)");

        double[,] D4b = new double[,]
        {
            { 2, 0, 0, 0 },
            { 0, 3, 0, 0 },
            { 0, 0, 4, 0 },
            { 0, 0, 0, 5 }
        };
        Console.WriteLine($"det(diag(2,3,4,5)) = {Matrix_Determinant_4x4(D4b)} (esperado 120)");

        Console.WriteLine("Teste de erro (matriz 3x3):");
        Matrix_Determinant_4x4(D3);
        Console.WriteLine();

        // ---------- Matrix_Inverse_3x3 ----------
        Console.WriteLine("--- Matrix_Inverse_3x3 ---");

        double[,] I3 = new double[,] { { 2, -1, 0 }, { -1, 2, -1 }, { 0, -1, 2 } };
        double[,]? I3inv = Matrix_Inverse_3x3(I3);
        Matrix_Print("Inversa de [2 -1 0][-1 2 -1][0 -1 2] (esperado 1/4 x [3 2 1][2 4 2][1 2 3]):", I3inv!);
        Matrix_Print("Verificação A x A^-1 (esperado identidade):", Matrix_Mult(I3, I3inv!)!);

        Console.WriteLine("Teste de matriz singular [1 2 3][4 5 6][7 8 9]:");
        double[,]? I3sing = Matrix_Inverse_3x3(D3b);
        Console.WriteLine(I3sing == null ? "Devolveu null, como esperado.\n" : "ERRO: devia devolver null.\n");

        // ---------- Matrix_Power ----------
        Console.WriteLine("--- Matrix_Power ---");

        // Matriz de Fibonacci
        double[,] F0 = new double[,] { { 1, 1 }, { 1, 0 } };
        Matrix_Print("[1 1][1 0]^10 (esperado [89 55][55 34]):", Matrix_Power(F0, 10)!);
        Matrix_Print("[1 1][1 0]^0 (esperado identidade):", Matrix_Power(F0, 0)!);
        Matrix_Print("[1 1][1 0]^1 (esperado a própria matriz):", Matrix_Power(F0, 1)!);

        double[,] U0 = new double[,] { { 1, 1 }, { 0, 1 } };
        Matrix_Print("[1 1][0 1]^-3 (esperado [1 -3][0 1]):", Matrix_Power(U0, -3)!);

        double[,] R3 = new double[,] { { 1, 1, 0 }, { 0, 1, 1 }, { 0, 0, 1 } };
        Matrix_Print("[1 1 0][0 1 1][0 0 1]^3 (esperado [1 3 3][0 1 3][0 0 1]):", Matrix_Power(R3, 3)!);

        Console.WriteLine("Teste de erro (matriz 2x3 não é quadrada):");
        double[,]? PW = Matrix_Power(M3, 2);
        Console.WriteLine(PW == null ? "Devolveu null, como esperado.\n" : "ERRO: devia devolver null.\n");

        // ---------- Matrix_Transpose ----------
        Console.WriteLine("--- Matrix_Transpose ---");

        double[,] T1 = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };
        Matrix_Print("Transposta de [1 2 3][4 5 6] (esperado [1 4][2 5][3 6]):", Matrix_Transpose(T1));

        double[,] T2 = new double[,] { { 1, 2 }, { 3, 4 } };
        Matrix_Print("Transposta de [1 2][3 4] (esperado [1 3][2 4]):", Matrix_Transpose(T2));

        // ---------- Matrix_IsDiagonal ----------
        Console.WriteLine("--- Matrix_IsDiagonal ---");

        double[,] G1 = new double[,] { { 2, 0, 0 }, { 0, 5, 0 }, { 0, 0, -1 } };
        double[,] G2 = new double[,] { { 2, 0, 0 }, { 0, 5, 1 }, { 0, 0, -1 } };
        Console.WriteLine($"[2 0 0][0 5 0][0 0 -1] é diagonal? {Matrix_IsDiagonal(G1)} (esperado True)");
        Console.WriteLine($"[2 0 0][0 5 1][0 0 -1] é diagonal? {Matrix_IsDiagonal(G2)} (esperado False)");
        Console.WriteLine("Teste de erro (matriz 2x3):");
        Console.WriteLine($"Resultado: {Matrix_IsDiagonal(T1)} (esperado False)\n");

        // ---------- Matrix_IsUpperTriangular ----------
        Console.WriteLine("--- Matrix_IsUpperTriangular ---");

        double[,] U1 = new double[,] { { 1, 2, 3 }, { 0, 4, 5 }, { 0, 0, 6 } };
        double[,] U2 = new double[,] { { 1, 2, 3 }, { 0, 4, 5 }, { 7, 0, 6 } };
        Console.WriteLine($"[1 2 3][0 4 5][0 0 6] é triangular superior? {Matrix_IsUpperTriangular(U1)} (esperado True)");
        Console.WriteLine($"[1 2 3][0 4 5][7 0 6] é triangular superior? {Matrix_IsUpperTriangular(U2)} (esperado False)");
        Console.WriteLine($"Uma matriz diagonal é triangular superior? {Matrix_IsUpperTriangular(G1)} (esperado True)\n");

        // ---------- Matrix_IsSymmetric ----------
        Console.WriteLine("--- Matrix_IsSymmetric ---");

        double[,] S1 = new double[,] { { 1, 7, 3 }, { 7, 4, -5 }, { 3, -5, 6 } };
        double[,] S2 = new double[,] { { 1, 7, 3 }, { 7, 4, -5 }, { 2, -5, 6 } };
        Console.WriteLine($"[1 7 3][7 4 -5][3 -5 6] é simétrica? {Matrix_IsSymmetric(S1)} (esperado True)");
        Console.WriteLine($"[1 7 3][7 4 -5][2 -5 6] é simétrica? {Matrix_IsSymmetric(S2)} (esperado False)");
        Console.WriteLine("Teste de erro (matriz 2x3):");
        Console.WriteLine($"Resultado: {Matrix_IsSymmetric(T1)} (esperado False)\n");

        // ---------- Matrix_IsOrthogonal ----------
        Console.WriteLine("--- Matrix_IsOrthogonal ---");

        double[,] O1 = new double[,] { { 0, 1 }, { -1, 0 } };
        double[,] O2 = new double[,] { { 1, 1 }, { 0, 1 } };
        double[,] O3 = new double[,] { { 1, 0, 0 }, { 0, 0, -1 }, { 0, 1, 0 } };
        Console.WriteLine($"[0 1][-1 0] é ortogonal? {Matrix_IsOrthogonal(O1)} (esperado True)");
        Console.WriteLine($"[1 1][0 1] é ortogonal? {Matrix_IsOrthogonal(O2)} (esperado False)");
        Console.WriteLine($"[1 0 0][0 0 -1][0 1 0] é ortogonal? {Matrix_IsOrthogonal(O3)} (esperado True)");
        Console.WriteLine("Teste de erro (matriz 2x3):");
        Console.WriteLine($"Resultado: {Matrix_IsOrthogonal(T1)} (esperado False)\n");

        // ---------- Matrix_Rotation_2D ----------
        Console.WriteLine("--- Matrix_Rotation_2D ---");

        double[,] R90 = Matrix_Rotation_2D(90);
        Matrix_Print("Rotação de 90 graus (esperado [0 -1][1 0]):", R90);

        double[,] R45 = Matrix_Rotation_2D(45);
        Matrix_Print("Rotação de 45 graus (esperado [0.7071 -0.7071][0.7071 0.7071]):", R45);

        Console.WriteLine($"A matriz de rotação de 45 graus é ortogonal? {Matrix_IsOrthogonal(R45)} (esperado True)");
        Console.WriteLine($"Determinante da rotação de 45 graus = {Math.Round(Matrix_Determinant_2x2(R45), 6)} (esperado 1)");

        // Roda o ponto (1, 0) 90 graus: esperado (0, 1)
        double x = 1, y = 0;
        double xRot = R90[0, 0] * x + R90[0, 1] * y;
        double yRot = R90[1, 0] * x + R90[1, 1] * y;
        Console.WriteLine($"O ponto (1, 0) rodado 90 graus fica ({xRot}, {yRot}) (esperado (0, 1))");
    }

    // ========================================
    // Funções das aulas
    // ========================================

    static void Matrix_Print(string nome, double[,] M)
    {
        if (M == null)
        {
            return;
        }

        Console.WriteLine(nome);

        for (int l = 0; l < M.GetLength(0); l++)
        {
            Console.Write("[ ");

            for (int c = 0; c < M.GetLength(1); c++)
            {
                Console.Write(M[l, c] + " ");
            }

            Console.WriteLine("]");
        }

        Console.WriteLine();
    }

    static double Matrix_Determinant_2x2(double[,] M)
    {
        if (M.GetLength(0) != 2 || M.GetLength(1) != 2)
        {
            Console.WriteLine("ERRO: A matriz tem de ser dimensão 2x2.");
            return 0;
        }

        return M[0, 0] * M[1, 1] - M[0, 1] * M[1, 0];
    }

    // ========================================
    // Funções obrigatórias
    // ========================================

    static double[,] Matrix_Read()
    {
        Console.Write("Introduza o número de linhas: ");
        int linhas = int.Parse(Console.ReadLine()!);

        Console.Write("Introduza o número de colunas: ");
        int colunas = int.Parse(Console.ReadLine()!);

        double[,] M = new double[linhas, colunas];

        for (int l = 0; l < linhas; l++)
        {
            for (int c = 0; c < colunas; c++)
            {
                Console.Write($"Introduza o elemento [{l + 1},{c + 1}]: ");
                M[l, c] = double.Parse(Console.ReadLine()!);
            }
        }

        return M;
    }

    static double[,] Matrix_Scalar_Mult(double[,] M, double scalar)
    {
        double[,] result = new double[M.GetLength(0), M.GetLength(1)];

        for (int l = 0; l < M.GetLength(0); l++)
        {
            for (int c = 0; c < M.GetLength(1); c++)
            {
                result[l, c] = M[l, c] * scalar;
            }
        }

        return result;
    }

    static double[,]? Matrix_Add(double[,] A, double[,] B)
    {
        if (A.GetLength(0) != B.GetLength(0) ||
            A.GetLength(1) != B.GetLength(1))
        {
            Console.WriteLine("ERRO: As matrizes têm de ter as mesmas dimensões.");
            return null;
        }

        double[,] result = new double[A.GetLength(0), A.GetLength(1)];

        for (int l = 0; l < A.GetLength(0); l++)
        {
            for (int c = 0; c < A.GetLength(1); c++)
            {
                result[l, c] = A[l, c] + B[l, c];
            }
        }

        return result;
    }

    // (m x n) * (n x p) = (m x p)
    static double[,]? Matrix_Mult(double[,] A, double[,] B)
    {
        if (A.GetLength(1) != B.GetLength(0))
        {
            Console.WriteLine("ERRO: O número de colunas de A tem de ser igual ao número de linhas de B.");
            return null;
        }

        int linhas = A.GetLength(0);
        int colunas = B.GetLength(1);
        int comum = A.GetLength(1);

        double[,] result = new double[linhas, colunas];

        for (int l = 0; l < linhas; l++)
        {
            for (int c = 0; c < colunas; c++)
            {
                double sum = 0;

                for (int k = 0; k < comum; k++)
                {
                    sum += A[l, k] * B[k, c];
                }

                result[l, c] = sum;
            }
        }

        return result;
    }

    // Inversa 2x2: 1/det * [ d -b ; -c a ]
    static double[,]? Matrix_Inverse_2x2(double[,] M)
    {
        if (M.GetLength(0) != 2 || M.GetLength(1) != 2)
        {
            Console.WriteLine("ERRO: A matriz tem de ser dimensão 2x2.");
            return null;
        }

        double det = Matrix_Determinant_2x2(M);

        if (Math.Abs(det) < EPSILON)
        {
            Console.WriteLine("ERRO: A matriz é singular (determinante = 0), não tem inversa.");
            return null;
        }

        double[,] result = new double[2, 2];

        result[0, 0] = M[1, 1] / det;
        result[0, 1] = -M[0, 1] / det;
        result[1, 0] = -M[1, 0] / det;
        result[1, 1] = M[0, 0] / det;

        return result;
    }

    // Laplace ao longo da 1.ª linha
    static double Matrix_Determinant_3x3(double[,] M)
    {
        if (M.GetLength(0) != 3 || M.GetLength(1) != 3)
        {
            Console.WriteLine("ERRO: A matriz tem de ser dimensão 3x3.");
            return 0;
        }

        double det = 0;

        for (int c = 0; c < 3; c++)
        {
            double sinal = (c % 2 == 0) ? 1 : -1;
            det += sinal * M[0, c] * Matrix_Determinant_2x2(Matrix_Minor(M, 0, c));
        }

        return det;
    }

    static double[,] Matrix_Transpose(double[,] M)
    {
        int linhas = M.GetLength(0);
        int colunas = M.GetLength(1);

        double[,] result = new double[colunas, linhas];

        for (int l = 0; l < linhas; l++)
        {
            for (int c = 0; c < colunas; c++)
            {
                result[c, l] = M[l, c];
            }
        }

        return result;
    }

    // Todos os elementos fora da diagonal principal são 0
    static bool Matrix_IsDiagonal(double[,] M)
    {
        if (M.GetLength(0) != M.GetLength(1))
        {
            Console.WriteLine("ERRO: A matriz tem de ser quadrada.");
            return false;
        }

        for (int l = 0; l < M.GetLength(0); l++)
        {
            for (int c = 0; c < M.GetLength(1); c++)
            {
                if (l != c && Math.Abs(M[l, c]) > EPSILON)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // Todos os elementos abaixo da diagonal principal são 0
    static bool Matrix_IsUpperTriangular(double[,] M)
    {
        if (M.GetLength(0) != M.GetLength(1))
        {
            Console.WriteLine("ERRO: A matriz tem de ser quadrada.");
            return false;
        }

        for (int l = 1; l < M.GetLength(0); l++)
        {
            for (int c = 0; c < l; c++)
            {
                if (Math.Abs(M[l, c]) > EPSILON)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // ========================================
    // Funções adicionais
    // ========================================

    static double[,]? Matrix_Subtract(double[,] A, double[,] B)
    {
        if (A.GetLength(0) != B.GetLength(0) ||
            A.GetLength(1) != B.GetLength(1))
        {
            Console.WriteLine("ERRO: As matrizes têm de ter as mesmas dimensões.");
            return null;
        }

        double[,] result = new double[A.GetLength(0), A.GetLength(1)];

        for (int l = 0; l < A.GetLength(0); l++)
        {
            for (int c = 0; c < A.GetLength(1); c++)
            {
                result[l, c] = A[l, c] - B[l, c];
            }
        }

        return result;
    }

    // Soma da diagonal principal
    static double Matrix_Trace(double[,] M)
    {
        if (M.GetLength(0) != M.GetLength(1))
        {
            Console.WriteLine("ERRO: A matriz tem de ser quadrada.");
            return 0;
        }

        double sum = 0;

        for (int l = 0; l < M.GetLength(0); l++)
        {
            sum += M[l, l];
        }

        return sum;
    }

    static double[,]? Matrix_Identity(int n)
    {
        if (n <= 0)
        {
            Console.WriteLine("ERRO: A dimensão tem de ser positiva.");
            return null;
        }

        double[,] result = new double[n, n];

        for (int l = 0; l < n; l++)
        {
            result[l, l] = 1;
        }

        return result;
    }

    // M = M^T
    static bool Matrix_IsSymmetric(double[,] M)
    {
        if (M.GetLength(0) != M.GetLength(1))
        {
            Console.WriteLine("ERRO: A matriz tem de ser quadrada.");
            return false;
        }

        for (int l = 0; l < M.GetLength(0); l++)
        {
            for (int c = l + 1; c < M.GetLength(1); c++)
            {
                if (Math.Abs(M[l, c] - M[c, l]) > EPSILON)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // M^T * M = I: as colunas são perpendiculares entre si e têm norma 1
    static bool Matrix_IsOrthogonal(double[,] M)
    {
        if (M.GetLength(0) != M.GetLength(1))
        {
            Console.WriteLine("ERRO: A matriz tem de ser quadrada.");
            return false;
        }

        int n = M.GetLength(0);

        for (int c1 = 0; c1 < n; c1++)
        {
            for (int c2 = 0; c2 < n; c2++)
            {
                // Produto escalar entre a coluna c1 e a coluna c2
                double dot = 0;

                for (int l = 0; l < n; l++)
                {
                    dot += M[l, c1] * M[l, c2];
                }

                double esperado = (c1 == c2) ? 1 : 0;

                if (Math.Abs(dot - esperado) > EPSILON)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // Exponenciação rápida. n = 0 devolve a identidade;
    // n < 0 usa a inversa (só para matrizes 2x2 e 3x3)
    static double[,]? Matrix_Power(double[,] M, int n)
    {
        if (M.GetLength(0) != M.GetLength(1))
        {
            Console.WriteLine("ERRO: A matriz tem de ser quadrada.");
            return null;
        }

        int dim = M.GetLength(0);
        long expoente = n;

        if (n < 0)
        {
            double[,]? inversa = null;

            if (dim == 2)
            {
                inversa = Matrix_Inverse_2x2(M);
            }
            else if (dim == 3)
            {
                inversa = Matrix_Inverse_3x3(M);
            }
            else
            {
                Console.WriteLine("ERRO: Expoentes negativos só são suportados para matrizes 2x2 e 3x3.");
            }

            if (inversa == null)
            {
                return null;
            }

            M = inversa;
            expoente = -expoente;
        }

        double[,] result = Matrix_Identity(dim)!;
        double[,] baseMatriz = M;

        while (expoente > 0)
        {
            if (expoente % 2 == 1)
            {
                result = Matrix_Mult(result, baseMatriz)!;
            }

            baseMatriz = Matrix_Mult(baseMatriz, baseMatriz)!;
            expoente /= 2;
        }

        return result;
    }

    // Laplace ao longo da 1.ª linha
    static double Matrix_Determinant_4x4(double[,] M)
    {
        if (M.GetLength(0) != 4 || M.GetLength(1) != 4)
        {
            Console.WriteLine("ERRO: A matriz tem de ser dimensão 4x4.");
            return 0;
        }

        double det = 0;

        for (int c = 0; c < 4; c++)
        {
            double sinal = (c % 2 == 0) ? 1 : -1;
            det += sinal * M[0, c] * Matrix_Determinant_3x3(Matrix_Minor(M, 0, c));
        }

        return det;
    }

    // Inversa pela adjunta: 1/det * (matriz dos cofatores)^T
    static double[,]? Matrix_Inverse_3x3(double[,] M)
    {
        if (M.GetLength(0) != 3 || M.GetLength(1) != 3)
        {
            Console.WriteLine("ERRO: A matriz tem de ser dimensão 3x3.");
            return null;
        }

        double det = Matrix_Determinant_3x3(M);

        if (Math.Abs(det) < EPSILON)
        {
            Console.WriteLine("ERRO: A matriz é singular (determinante = 0), não tem inversa.");
            return null;
        }

        double[,] result = new double[3, 3];

        for (int l = 0; l < 3; l++)
        {
            for (int c = 0; c < 3; c++)
            {
                double sinal = ((l + c) % 2 == 0) ? 1 : -1;
                double cofator = sinal * Matrix_Determinant_2x2(Matrix_Minor(M, l, c));

                // O cofator (l,c) é guardado em (c,l), o que já faz a transposição
                result[c, l] = cofator / det;
            }
        }

        return result;
    }

    // Matriz de rotação anti-horária (ângulo em graus):
    // [ cos -sin ]
    // [ sin  cos ]
    static double[,] Matrix_Rotation_2D(double graus)
    {
        double radianos = graus * Math.PI / 180.0;

        // O arredondamento evita valores como 6E-17 e -0
        double cos = Math.Round(Math.Cos(radianos), 15) + 0.0;
        double sin = Math.Round(Math.Sin(radianos), 15) + 0.0;

        double[,] result = new double[2, 2];

        result[0, 0] = cos;
        result[0, 1] = -sin + 0.0;
        result[1, 0] = sin;
        result[1, 1] = cos;

        return result;
    }

    // ========================================
    // Função auxiliar
    // ========================================

    // Submatriz que resulta de eliminar a linha e a coluna indicadas (usada em Laplace)
    static double[,] Matrix_Minor(double[,] M, int linha, int coluna)
    {
        int n = M.GetLength(0);
        double[,] result = new double[n - 1, n - 1];

        int rl = 0;
        for (int l = 0; l < n; l++)
        {
            if (l == linha)
            {
                continue;
            }

            int rc = 0;
            for (int c = 0; c < n; c++)
            {
                if (c == coluna)
                {
                    continue;
                }

                result[rl, rc] = M[l, c];
                rc++;
            }

            rl++;
        }

        return result;
    }
}
