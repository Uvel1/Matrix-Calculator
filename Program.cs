public class Program
{
    // Matrix de leitura
    // Marcelo Carreta
    public static double[,] Matrix_Read()
    {
        double[,] r;

        //Pedir dim do vetor
        Console.WriteLine("Indique o número de linhas: ");
        int line = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Indique o número de colunas: ");
        int column = Convert.ToInt32(Console.ReadLine());

        r = new double[line, column];

        for (int i = 0; i < line; i++)
        {
            for (int j = 0; j < column; j++)
            {
                Console.WriteLine($"Insira o valor do elemento da linha {i + 1} coluna {j + 1} : ");
                r[i, j] = Convert.ToDouble(Console.ReadLine());
            }
        }

        return r;
    }

    //Multiplicação por um escalar
    // Marcelo Carreta
    public static double[,] Matrix_Scalar_Mult(int a, double[,] m)
    {
        double[,] r;
        r = new double[m.GetLength(0), m.GetLength(1)];
        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++)
            {
                r[i, j] = a * m[i, j];
            }
        }
        return r;
    }

    //Soma de matrizes
    // Jaime Domingos
    public static void Matrix_Add() { }

    //Multiplicação de matrizes
    // Eltino Domingos
    public static double[,] Matrix_Mult(double[,] matrixA, double[,] matrixB)
    {
		// TODO: Procurar uma solução para fazer a multiplicação de Matriz. Código sem funcionamento atual.
        /*
		double[,] matrix_mult = new double[matrixA.GetLength(0), matrixA.GetLength(1)];
        double mult = 0;

        for (int line = 0; line < matrixA.GetLength(0); line++)
        {
            for (int column = 0; column < matrixA.GetLength(1); column++)
                mult += matrixA[line, column] * matrixB[column, line];
            matrix_mult[line, column] = mult;
            mult = 0;
        }
		*/
    }

    //Inversa de uma matriz 2×2
    //  Uveli Afonso
    public static void Matrix_Inverse_2x2() { }

    //Determinante de uma matriz 3×3 por Laplace
    // Uveli Afonso
    public static void Matrix_Determinant_3x3() { }

    //Transposta de uma matriz
    // Jaime Domingos
    public static void Matrix_Transpose() { }

    //Verificar se uma matriz é diagonal
    // Marcelo Carreta
    public static void Matrix_IsDiagonal() { }

    //Verificar se uma matriz é triangular superior
    // Jaime Domingos
    public static void Matrix_IsUpperTriangular() { }

    //Imprime uma matriz de forma legível; usada para testar todas as outras funções.
    // Eltino Domingos
    public static void Matrix_Print(double[,] matrix)
    {
        // Console.WriteLine(text);
        for (int line = 0; line < matrix.GetLength(0); line++)
        {
            Console.Write("[");
            for (int column = 0; column < matrix.GetLength(1); column++)
            {
                Console.Write($" {matrix[line, column]}");
            }
            Console.Write(" ]");
        }
    }

    //Determinante de uma matriz 2x2; é a base do Matrix_Inverse_2x2 e do Matrix_Determinant_3x3.
    //Uveli Afonso
    public static void Matrix_Determinant_2x2() { }

    private static void operations_menu()
    {
        int menu_option;
        double[,] operatedMatrix;
        double[,] operatedMatrixB;

        Console.WriteLine("Digite a sua opção de operação -> ");
        if (int.tryParse(Console.ReadLine(), out int result))
            menu_option = result;
        else
        {
            Console.WriteLine("Insira números!");
            return;
        }

        switch (menu_option)
        {
            case 0:
                Console.Write("Digite o escalar pelo qual pretende multiplicar a matriz -> ");
                int c = int.Parse(Console.ReadLine());
                operatedMatrix = Matrix_Scalar_Mult(c, Matrix_Read());

                break;
            case 1:

                operatedMatrix = Matrix_Read();
                operatedMatrixB = Matrix_Read();

                if (!(operatedMatrix.GetLenght(1) == operatedMatrixB.GetLength(1)))
                {
                    Console.WriteLine(
                        "A multiplicão é impossível, Coluna de A é diferente da Linha de B!"
                    );
                    return;
                }
              
				operatedMatrix = Matrix_Mult(operatedMatrix, operatedMatrixB);
                break;
            case 2:
                break;
            case 3:
                break;
            case 4:
                break;
            case 5:
                break;
            default:
                Console.WriteLine("O valor \"" + menu_option + "\" não é válido!");
                break;
        }
        Matrix_Print(operatedMatrix);
    }

    static void Main(string[] args)
    {
        operations_menu();
    }
}
