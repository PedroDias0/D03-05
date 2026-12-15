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

        Console.WriteLine("Matrix B has " + B.GetLength(0) +
            " lines and " + B.GetLength(1) + " columns.");

        Matrix_Print("A =", A);
        Matrix_Print("B =", B);

        double result = Matrix_Determinant_2x2(A);
        Console.WriteLine($"The determinant of A is {result}.");

        result = Matrix_Determinant_2x2(M);
        Console.WriteLine($"The determinant of M is {result}.");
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
            Console.WriteLine("ERRO: The argument must be a 2x2 matrix");
            return 0;
        }

        return M[0, 0] * M[1, 1] - M[0, 1] * M[1, 0];
    }



}