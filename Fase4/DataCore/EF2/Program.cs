using System;

class Program
{
    // ==========================================
    // MÓDULO 3: BANCO DE PRUEBAS / FLUJO PRINCIPAL
    // ==========================================
    static void Main(string[] args)
    {
        try
        {
            // MÓDULO 1: Creación del arreglo y generación de datos
            int[] calificaciones = new int[100];
            Random rng = new Random();

            for (int i = 0; i < calificaciones.Length; i++)
            {
                calificaciones[i] = rng.Next(0, 101); // 0 a 100 inclusive
            }

            Console.WriteLine("=== Estado inicial: calificaciones desordenadas ===");
            ImprimirArreglo(calificaciones);

            // MÓDULO 2: Llamada al algoritmo de ordenamiento
            OrdenarPorBurbuja(calificaciones);

            Console.WriteLine("\n=== Estado final: calificaciones ordenadas (menor a mayor) ===");
            ImprimirArreglo(calificaciones);
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"[ERROR] Índice fuera de rango detectado: {ex.Message}");
            Console.WriteLine("Revisa los límites de tus ciclos for anidados.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR inesperado]: {ex.Message}");
        }
    }

    // ==========================================
    // MÓDULO 1: MÉTODO AUXILIAR DE IMPRESIÓN
    // ==========================================
    static void ImprimirArreglo(int[] arr)
    {
        Console.WriteLine(string.Join(", ", arr));
    }

    // ==========================================
    // MÓDULO 2: BUBBLE SORT TRADICIONAL CON CONTADOR
    // ==========================================
    static void OrdenarPorBurbuja(int[] arr)
    {
        int n = arr.Length;
        int contadorIntercambios = 0;

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    // Intercambio con sintaxis de tuplas moderna de C#
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    contadorIntercambios++;
                }
            }
        }

        Console.WriteLine($"\nTotal de intercambios realizados: {contadorIntercambios}");
    }
}