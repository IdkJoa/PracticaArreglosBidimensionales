public class ProcesadorMatriz
{
    private int[,] matriz;
    private int filas;
    private int columnas;

    public ProcesadorMatriz(int filas, int columnas)
    {
        if (filas <= 0 || columnas <= 0)
        {
            throw new ArgumentException("El número de filas y columnas debe ser mayor a 0.");
        }

        this.filas = filas;
        this.columnas = columnas;
        this.matriz = new int[filas, columnas];
    }

    /// <summary>
    /// Permite ingresar los valores de la matriz manualmente
    /// </summary>
    public void IngresarValores()
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║           INGRESO DE VALORES A LA MATRIZ         ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

        for (int i = 0; i < filas; i++)
        {
            Console.WriteLine($"── Fila {i + 1} ──────────────────────────");

            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"  Elemento [{i},{j}]: ");
                matriz[i, j] = ValidarEntero();
            }
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Valida que el valor ingresado sea un número entero
    /// </summary>
    private int ValidarEntero()
    {
        int valor;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out valor))
            {
                return valor;
            }
            Console.Write("❌ Valor inválido. Ingrese un número entero: ");
        }
    }

    /// <summary>
    /// Muestra la matriz en formato tabular
    /// </summary>
    public void MostrarMatriz()
    {
        Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║              MATRIZ COMPLETA                     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

        // Calcular el ancho necesario para cada columna
        int anchoColumna = CalcularAnchoColumna();

        // Encabezado de columnas
        Console.Write("       ");
        for (int j = 0; j < columnas; j++)
        {
            Console.Write($"Col {j}".PadLeft(anchoColumna + 2));
        }
        Console.WriteLine();

        // Línea separadora
        Console.Write("     ┌─");
        for (int j = 0; j < columnas; j++)
        {
            Console.Write(new string('─', anchoColumna + 2));
            if (j < columnas - 1) Console.Write("┬─");
        }
        Console.WriteLine("┐");

        // Datos de la matriz
        for (int i = 0; i < filas; i++)
        {
            Console.Write($"Fila {i} │ ");

            for (int j = 0; j < columnas; j++)
            {
                Console.Write(matriz[i, j].ToString().PadLeft(anchoColumna));
                Console.Write(" │ ");
            }
            Console.WriteLine();

            // Línea separadora entre filas (excepto la última)
            if (i < filas - 1)
            {
                Console.Write("     ├─");
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write(new string('─', anchoColumna + 2));
                    if (j < columnas - 1) Console.Write("┼─");
                }
                Console.WriteLine("┤");
            }
        }

        // Línea inferior
        Console.Write("     └─");
        for (int j = 0; j < columnas; j++)
        {
            Console.Write(new string('─', anchoColumna + 2));
            if (j < columnas - 1) Console.Write("┴─");
        }
        Console.WriteLine("┘");
    }

    /// <summary>
    /// Calcula el ancho necesario para mostrar los valores
    /// </summary>
    private int CalcularAnchoColumna()
    {
        int maxAncho = 5; // Ancho mínimo

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                int anchoActual = matriz[i, j].ToString().Length;
                if (anchoActual > maxAncho)
                {
                    maxAncho = anchoActual;
                }
            }
        }

        return maxAncho;
    }

    /// <summary>
    /// Encuentra y muestra el valor máximo y mínimo con sus posiciones
    /// </summary>
    public void EncontrarYMostrarExtremos()
    {
        var resultado = EncontrarExtremos();

        Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
        Console.WriteLine("║           VALORES EXTREMOS DE LA MATRIZ          ║");
        Console.WriteLine("╚══════════════════════════════════════════════════╝\n");

        // Valor máximo
        Console.WriteLine("┌─ VALOR MÁXIMO ─────────────────────────────────");
        Console.WriteLine($"│ Valor:     {resultado.ValorMaximo}");
        Console.WriteLine($"│ Posición:  Fila {resultado.FilaMaximo}, Columna {resultado.ColumnaMaximo}");
        Console.WriteLine($"│ Índice:    [{resultado.FilaMaximo},{resultado.ColumnaMaximo}]");
        Console.WriteLine("└────────────────────────────────────────────────\n");

        // Valor mínimo
        Console.WriteLine("┌─ VALOR MÍNIMO ─────────────────────────────────");
        Console.WriteLine($"│ Valor:     {resultado.ValorMinimo}");
        Console.WriteLine($"│ Posición:  Fila {resultado.FilaMinimo}, Columna {resultado.ColumnaMinimo}");
        Console.WriteLine($"│ Índice:    [{resultado.FilaMinimo},{resultado.ColumnaMinimo}]");
        Console.WriteLine("└────────────────────────────────────────────────\n");

        // Estadísticas adicionales
        Console.WriteLine("┌─ ESTADÍSTICAS ADICIONALES ─────────────────────");
        Console.WriteLine($"│ Rango:        {resultado.ValorMaximo - resultado.ValorMinimo}");
        Console.WriteLine($"│ Suma total:   {CalcularSumaTotal()}");
        Console.WriteLine($"│ Promedio:     {CalcularPromedio():F2}");
        Console.WriteLine("└────────────────────────────────────────────────");
    }

    private ResultadoExtremos EncontrarExtremos()
    {
        if (filas == 0 || columnas == 0)
        {
            throw new InvalidOperationException("La matriz está vacia.");
        }

        var resultado = new ResultadoExtremos
        {
            ValorMaximo = matriz[0, 0],
            ValorMinimo = matriz[0, 0],
            FilaMaximo = 0,
            ColumnaMaximo = 0,
            FilaMinimo = 0,
            ColumnaMinimo = 0
        };

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                int valorActual = matriz[i, j];

                if (valorActual > resultado.ValorMaximo)
                {
                    resultado.ValorMaximo = valorActual;
                    resultado.FilaMaximo = i;
                    resultado.ColumnaMaximo = j;
                }

                if (valorActual < resultado.ValorMinimo)
                {
                    resultado.ValorMinimo = valorActual;
                    resultado.FilaMinimo = i;
                    resultado.ColumnaMinimo = j;
                }
            }
        }

        return resultado;
    }

    private int CalcularSumaTotal()
    {
        int suma = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                suma += matriz[i, j];
            }
        }

        return suma;
    }

    private double CalcularPromedio()
    {
        int suma = CalcularSumaTotal();
        int totalElementos = filas * columnas;

        return totalElementos > 0 ? (double)suma / totalElementos : 0;
    }
}

internal class ResultadoExtremos
{
    public int ValorMaximo { get; set; }
    public int FilaMaximo { get; set; }
    public int ColumnaMaximo { get; set; }

    public int ValorMinimo { get; set; }
    public int FilaMinimo { get; set; }
    public int ColumnaMinimo { get; set; }
}