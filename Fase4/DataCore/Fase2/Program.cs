using System;
using System.Diagnostics;

namespace ProyectoFase2
{
    // =========================================================================
    // PARTE 1: MODELO DE DATOS (struct RegistroDatos)
    // Conserva la invariante de la Fase 1 sin modificaciones en campos o tipos.
    // =========================================================================
    public struct RegistroDatos
    {
        public int Id { get; }
        public string HashValidacion { get; }
        public double PesoBytes { get; }

        public RegistroDatos(int id, string hashValidacion, double pesoBytes)
        {
            if (id <= 0)
                throw new ArgumentException("El Id debe ser un entero positivo mayor que cero.", nameof(id));

            if (string.IsNullOrEmpty(hashValidacion))
                throw new ArgumentNullException(nameof(hashValidacion), "HashValidacion no puede ser null ni una cadena vacía.");

            if (pesoBytes <= 0)
                throw new ArgumentOutOfRangeException(nameof(pesoBytes), "PesoBytes debe ser un valor numérico positivo mayor que cero.");

            Id = id;
            HashValidacion = hashValidacion;
            PesoBytes = pesoBytes;
        }

        public override string ToString()
        {
            return $"[Id: {Id} | Hash: {HashValidacion} | Peso: {PesoBytes:F2} B]";
        }
    }

    // =========================================================================
    // PARTE 2: MÓDULO QUICKSORT E INSTRUMENTACIÓN DE ALGORITMOS
    // Implementa el control recursivo, esquema de Lomuto y método auxiliar.
    // =========================================================================
    public static class MotorQuickSort
    {
        // Contador para medir llamadas recursivas acumuladas
        public static long ContadorLlamadas = 0;

        /// <summary>
        /// Método de control recursivo de QuickSort.
        /// </summary>
        public static void QuickSort(RegistroDatos[] arr, int bajo, int alto)
        {
            ContadorLlamadas++; // Instrumentación del Call Stack

            if (bajo < alto) // Caso base: detener si la sublista tiene 0 o 1 elemento
            {
                int indicePivote = Particionar(arr, bajo, alto);

                // Llamada recursiva para la sublista IZQUIERDA
                QuickSort(arr, bajo, indicePivote - 1);

                // Llamada recursiva para la sublista DERECHA
                QuickSort(arr, indicePivote + 1, alto);
            }
        }

        /// <summary>
        /// Método de particionado usando el esquema de Lomuto (pivote al final).
        /// </summary>
        private static int Particionar(RegistroDatos[] arr, int bajo, int alto)
        {
            int i = bajo - 1; // Puntero del elemento menor
            RegistroDatos pivote = arr[alto]; // Pivote en el último elemento

            for (int j = bajo; j < alto; j++)
            {
                // Comparación de claves por Id
                if (arr[j].Id <= pivote.Id)
                {
                    i++;
                    // Intercambio
                    RegistroDatos temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }

            // Coloca el pivote en su posición definitiva de equilibrio
            RegistroDatos temp2 = arr[i + 1];
            arr[i + 1] = arr[alto];
            arr[alto] = temp2;

            return i + 1; // Devuelve el índice final del pivote
        }

        /// <summary>
        /// Método de Selección Directa (Fase 1) para el benchmark comparativo.
        /// </summary>
        public static void OrdenarPorSeleccion(RegistroDatos[] arr, out long comparaciones, out long intercambios)
        {
            comparaciones = 0;
            intercambios = 0;
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    comparaciones++;
                    if (arr[j].Id < arr[minIdx].Id)
                    {
                        minIdx = j;
                    }
                }

                if (minIdx != i)
                {
                    intercambios++;
                    RegistroDatos temp = arr[i];
                    arr[i] = arr[minIdx];
                    arr[minIdx] = temp;
                }
            }
        }

        /// <summary>
        /// Método auxiliar para verificar que el arreglo final esté ordenado correctamente.
        /// </summary>
        public static bool EstaOrdenado(RegistroDatos[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i].Id > arr[i + 1].Id)
                    return false;
            }
            return true;
        }
    }

    // =========================================================================
    // PARTE 3: ORQUESTADOR Y REPORTE COMPARATIVO (Main)
    // Generación de datos, clonación, mediciones de tiempo y formateo de salida.
    // =========================================================================
    class Program
    {
        static void Main(string[] args)
        {
            int tamaño = 10000;
            Console.WriteLine($"Generando {tamaño:N0} registros aleatorios con semilla fija (rnd = 42)...");

            RegistroDatos[] arregloOriginal = GenerarArregloAleatorio(tamaño);

            // Clonar los arreglos para asegurar condiciones iniciales idénticas
            RegistroDatos[] copiaSeleccion = (RegistroDatos[])arregloOriginal.Clone();
            RegistroDatos[] copiaQuickSort = (RegistroDatos[])arregloOriginal.Clone();

            // --- BENCHMARK 1: Selección Directa (Fase 1) ---
            Stopwatch swSeleccion = Stopwatch.StartNew();
            MotorQuickSort.OrdenarPorSeleccion(copiaSeleccion, out long compSeleccion, out long interSeleccion);
            swSeleccion.Stop();
            long opSeleccion = compSeleccion + interSeleccion;
            long msSeleccion = swSeleccion.ElapsedMilliseconds;

            // --- BENCHMARK 2: QuickSort (Fase 2) ---
            MotorQuickSort.ContadorLlamadas = 0;
            Stopwatch swQuickSort = Stopwatch.StartNew();
            MotorQuickSort.QuickSort(copiaQuickSort, 0, copiaQuickSort.Length - 1);
            swQuickSort.Stop();
            long msQuickSort = swQuickSort.ElapsedMilliseconds;

            // Validación de resultados
            bool seleccionOk = MotorQuickSort.EstaOrdenado(copiaSeleccion);
            bool quickSortOk = MotorQuickSort.EstaOrdenado(copiaQuickSort);

            // --- IMPRESIÓN DEL REPORTE COMPARATIVO ---
            Console.WriteLine("\n=======================================================");
            Console.WriteLine($" REPORTE COMPARATIVO DE ORDENAMIENTO (n={tamaño:N0})");
            Console.WriteLine("=======================================================");
            Console.WriteLine("Algoritmo: Selección Directa");
            Console.WriteLine($"  Registros procesados : {tamaño:N0}");
            Console.WriteLine($"  Comparaciones        : {compSeleccion:N0}");
            Console.WriteLine($"  Intercambios         : {interSeleccion:N0}");
            Console.WriteLine($"  Total Operaciones    : {opSeleccion:N0}");
            Console.WriteLine($"  Tiempo de ejecución  : {msSeleccion} ms");
            Console.WriteLine($"  Estado               : {(seleccionOk ? "OK" : "ERROR")}");
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine("Algoritmo: QuickSort");
            Console.WriteLine($"  Registros procesados : {tamaño:N0}");
            Console.WriteLine($"  Llamadas recursivas  : {MotorQuickSort.ContadorLlamadas:N0}");
            Console.WriteLine($"  Tiempo de ejecución  : {msQuickSort} ms");
            Console.WriteLine($"  Estado               : {(quickSortOk ? "OK" : "ERROR")}");
            Console.WriteLine("-------------------------------------------------------");

            if (msQuickSort > 0)
            {
                double ratio = (double)msSeleccion / msQuickSort;
                Console.WriteLine($"Ratio de velocidad: QuickSort fue {ratio:F1}x más rápido");
            }
            else
            {
                Console.WriteLine("Ratio de velocidad: QuickSort fue infinitamente más rápido (<1 ms)");
            }
            Console.WriteLine("=======================================================\n");
        }

        static RegistroDatos[] GenerarArregloAleatorio(int cantidad)
        {
            Random rnd = new Random(42); // Semilla fija para reproducibilidad científica
            RegistroDatos[] arreglo = new RegistroDatos[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                arreglo[i] = new RegistroDatos(
                    id: rnd.Next(1, 100001),
                    hashValidacion: Guid.NewGuid().ToString(),
                    pesoBytes: 1.0 + (rnd.NextDouble() * 9999.0)
                );
            }

            return arreglo;
        }
    }
}