using System;

class Matrix
{
    static void Main()
    {
        double[,] M;
        M = new double[2, 3];
        M[1, 2] = 5;

        double[,] A = new double[,] { { 1, 2 }, { 3, 4 } };
        double[,] B = new double[,] { { 1, 2, 3 }, { 4, 5, 6 } };

        Console.WriteLine("A Matriz B tem " + B.GetLength(0) +
            " linhas e " + B.GetLength(1) + " colunas.");

        Matrix_Print("A =", A);
        Matrix_Print("B =", B);
         
        // matriz determiante 
        double result = Matrix_Determinant_2x2(A);
        Console.WriteLine($"O Determinante de A é {result}.");

        result = Matrix_Determinant_2x2(M);
        Console.WriteLine($"O Determinante de B é {result}.");

        // matriz read 
        double[,] C = Matrix_Read();
        Matrix_Print("C =", C);

        // Matriz scalar 
        Console.Write("Introduza o valor do escalar: ");
        double scalar = double.Parse(Console.ReadLine()!);

        double[,] D = Matrix_Scalar_Mult(C, scalar);
        Matrix_Print("Resultado da multiplicação por escalar:", D);

        // matrix read
        Console.WriteLine("Introduza a segunda matriz:");
        double[,] E = Matrix_Read();

        double[,]? F = Matrix_Add(C, E);

        if (F != null)
        {
            Matrix_Print("Resultado da soma das matrizes:", F);
        }

        // matrix subtract 
        double[,]? G = Matrix_Subtract(C, E);

        if (G != null)
        {
            Matrix_Print("Resultado da subtração das matrizes:", G);
        }

         // Matrix Trace
        double trace = Matrix_Trace(C);
        Console.WriteLine($"O traço da matriz C é {trace}.");

        Console.Write("Introduza a dimensão da matriz identidade: ");

        // Matrix Identity
        int n = int.Parse(Console.ReadLine()!);

        double[,]? H = Matrix_Identity(n);

        if (H != null)
        {
            Matrix_Print("Matriz identidade:", H);
        }

    }

    // ========================================
    // Função do Professor 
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
    static double[,] Matrix_Read()
    {
        Console.Write("Introduza o número de linhas: ");
        int rows = int.Parse(Console.ReadLine()!);

        Console.Write("Introduza o número de colunas: ");
        int columns = int.Parse(Console.ReadLine()!);

        double[,] M = new double[rows, columns];

        for (int l = 0; l < rows; l++)
        {
            for (int c = 0; c < columns; c++)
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

}