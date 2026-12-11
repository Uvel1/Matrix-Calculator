public class Program
{
    // Matrix de leitura
    // Marcelo Carreta
    public static double[,] Matrix_Read()
    {
        double[,] r;

        // Pedir dimensão do vetor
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

    // Multiplicação por um escalar
    // Marcelo Carreta
    public static double[,] Matrix_Scalar_Mult(double a, double[,] m)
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

    // Soma de matrizes
    // Jaime Domingos
    public static double[,] Matrix_Add(double[,] a, double[,] b)
    {
        double[,] r = new double[a.GetLength(0), a.GetLength(1)];

        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                r[i, j] = a[i, j] + b[i, j];
            }
        }

        return r;
    }

    // Multiplicação de matrizes
    // Eltino Domingos
    public static double[,] Matrix_Mult(double[,] a, double[,] b)
    {
        int rowsA = a.GetLength(0);
        int colsA = a.GetLength(1);
        int rowsB = b.GetLength(0);
        int colsB = b.GetLength(1);

        if (colsA != rowsB)
            throw new ArgumentException("Matrix dimensions are incompatible.");

        double[,] result = new double[rowsA, colsB];

        for (int i = 0; i < rowsA; i++)
        {
            for (int j = 0; j < colsB; j++)
            {
                for (int k = 0; k < colsA; k++)
                {
                    result[i, j] += a[i, k] * b[k, j];
                }
            }
        }

        return result;
    }

    // Inversa de uma matriz 2×2
    //  Uveli Afonso
    public static double[,]? Matrix_Inverse_2x2(double[,] m)
    {
        double[,] r = new double[2, 2];
        double det = Matrix_Determinant_2x2(m);

        if (det == 0)
        {
            return null;
        }
        else
        {
            r[0, 0] = m[1, 1] / det;
            r[0, 1] = -m[0, 1] / det;
            r[1, 0] = -m[1, 0] / det;
            r[1, 1] = m[0, 0] / det;

            return r;
        }
    }

    // Determinante de uma matriz 3×3 por Laplace
    // Uveli Afonso
    public static double Matrix_Determinant_3x3(double[,] m)
    {
        double a11 = Math.Pow(-1, 1 + 1) * m[0, 0] * (m[1, 1] * m[2, 2] - m[1, 2] * m[2, 1]);
        double a12 = Math.Pow(-1, 1 + 2) * m[0, 1] * (m[1, 0] * m[2, 2] - m[1, 2] * m[2, 0]);
        double a13 = Math.Pow(-1, 1 + 3) * m[0, 2] * (m[1, 0] * m[2, 1] - m[1, 1] * m[2, 0]);

        return a11 + a12 + a13;
    }

    // Transposta de uma matriz
    // Jaime Domingos
    public static double[,] Matrix_Transpose(double[,] a)
    {
        double[,] r = new double[a.GetLength(1), a.GetLength(0)];

        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                r[j, i] = a[i, j];
            }
        }
        return r;
    }

    // Verificar se uma matriz é diagonal
    // Marcelo Carreta
    public static void Matrix_IsDiagonal(double[,] m)
    {
        if (!(m.GetLength(0) == m.GetLength(1)))
        {
            Console.WriteLine("A matriz não é quadrada, então não pode ser Diagonal!");
            return;
        }

        bool isDiagonal = true;

        for (int i = 0; i < m.GetLength(0); i++)
        {
            for (int j = 0; j < m.GetLength(1); j++)
            {
                if (i != j && m[i, j] != 0)
                {
                    isDiagonal = false;
                    break;
                }
            }
            if (!isDiagonal)
                break;
        }

        if (isDiagonal)
            Console.WriteLine("A matriz é diagonal.");
        else
            Console.WriteLine("A matriz não é diagonal.");
    }

    // Verificar se uma matriz é triangular superior
    // Jaime Domingos
    public static bool Matrix_IsUpperTriangular(double[,] m)
    {
        int linhas = m.GetLength(0);
        int colunas = m.GetLength(1);

        // Pra ser triangular superior, tem que ser quadrada
        if (linhas != colunas)
            return false;

        for (int i = 0; i < linhas; i++)
        {
            for (int j = 0; j < i; j++)
            {
                // Tudo abaixo da diagonal principal tem que ser 0
                if (m[i, j] != 0)
                    return false;
            }
        }
        return true;
    }

    // Imprime uma matriz de forma legível; usada para testar todas as outras funções.
    // Eltino Domingos
    public static void Matrix_Print(double[,] m)
    {
        for (int i = 0; i < m.GetLength(0); i++)
        {
            Console.Write("\n[");
            for (int j = 0; j < m.GetLength(1); j++)
            {
                Console.Write($" {m[i, j]}");
            }
            Console.Write(" ]");
        }
    }

    // Determinante de uma matriz 2x2; é a base do Matrix_Inverse_2x2 e do Matrix_Determinant_3x3.
    // Uveli Afonso
    public static double Matrix_Determinant_2x2(double[,] m)
    {
        return m[0, 0] * m[1, 1] - m[0, 1] * m[1, 0];
    }

    // Menu para interação com as operações
    // Eltino Domingos
    private static int operations_menu()
    {
        double[,] operatedMatrix = null;
        double[,] operatedMatrixB;

        Console.WriteLine("\n===== MENU DE MATRIZES =====");
        Console.WriteLine("0 - Sair");
        Console.WriteLine("1 - Multiplicação por escalar");
        Console.WriteLine("2 - Multiplicação de matrizes");
        Console.WriteLine("3 - Inversa 2x2");
        Console.WriteLine("4 - Determinante 2x2");
        Console.WriteLine("5 - Determinante 3x3");
        Console.WriteLine("6 - Adição de matrizes");
        Console.WriteLine("7 - Transposta de matriz");
        Console.WriteLine("8 - Verificar Diagonalidade");
        Console.WriteLine("9 - Verificar Matriz Triangular Superior");
        Console.WriteLine("============================");
        Console.Write("Digite a sua opção -> ");

        if (!int.TryParse(Console.ReadLine(), out int menu_option))
        {
            Console.WriteLine("Insira números!");
            return 1; // volta para o menu
        }

        switch (menu_option)
        {
            case 0:
                return 0; // SAI

            case 1:
                Console.Write("Digite o escalar -> ");
                double c = double.Parse(Console.ReadLine());
                operatedMatrix = Matrix_Scalar_Mult(c, Matrix_Read());
                break;
            case 2:
                operatedMatrix = Matrix_Read();
                operatedMatrixB = Matrix_Read();

                if (operatedMatrix.GetLength(1) != operatedMatrixB.GetLength(0))
                {
                    Console.WriteLine("Multiplicação impossível!");
                    return 1; // volta para o menu
                }
                operatedMatrix = Matrix_Mult(operatedMatrix, operatedMatrixB);
                break;
            case 3:
                operatedMatrix = Matrix_Inverse_2x2(Matrix_Read());
                if (operatedMatrix == null)
                {
                    Console.WriteLine("Matriz Singular, sem inversa e det(...) = 0");
                    return 1;
                }
                break;
            case 4:
                Console.WriteLine($"Det 2x2 = {Matrix_Determinant_2x2(Matrix_Read())}");
                return 1;
            case 5:
                Console.WriteLine($"Det 3x3 = {Matrix_Determinant_3x3(Matrix_Read())}");
                return 1;
            case 6:
                operatedMatrix = Matrix_Read();
                operatedMatrixB = Matrix_Read();
                operatedMatrix = Matrix_Add(operatedMatrix, operatedMatrixB);
                break;
            case 7:
                operatedMatrix = Matrix_Transpose(Matrix_Read());
                break;
            case 8:
                Matrix_IsDiagonal(Matrix_Read());
                break;
            case 9:
                if (Matrix_IsUpperTriangular(Matrix_Read()))
                    Console.WriteLine("A Matriz é Triangular Superior!");
                else
                    Console.WriteLine("A Matriz não é Triangular Superior!");
                return 1;
            default:
                Console.WriteLine("Opção inválida!");
                return 1;
        }

        if (operatedMatrix != null)
        {
            Console.WriteLine("\nResultado:");
            Matrix_Print(operatedMatrix);
            Console.WriteLine();
        }

        return 1; // continua no menu
    }

    static void Main(string[] args)
    {
        int continuar = 1;

        while (continuar == 1)
        {
            continuar = operations_menu();

            if (continuar == 1)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
                Console.Clear();
            }
        }

        Console.WriteLine("Programa terminado!");
    }
}
