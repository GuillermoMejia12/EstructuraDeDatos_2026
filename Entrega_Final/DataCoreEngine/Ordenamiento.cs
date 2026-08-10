using System;
using System.Diagnostics;

namespace DataCoreEngine
{
    public static class Ordenamiento
    {
        // SelectionSort O(n^2) sobre arreglo de RegistroDatos por Id
        public static void SelectionSort(RegistroDatos[] datos)
        {
            int n = datos.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int idxMin = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (datos[j].Id < datos[idxMin].Id)
                    {
                        idxMin = j;
                    }
                }

                if (idxMin != i)
                {
                    RegistroDatos temp = datos[i];
                    datos[i] = datos[idxMin];
                    datos[idxMin] = temp;
                }
            }
        }

        // QuickSort O(n log n) con pivote central
        public static void QuickSort(RegistroDatos[] datos, int izq, int der)
        {
            if (izq >= der) return;

            int p = Particionar(datos, izq, der);
            QuickSort(datos, izq, p - 1);
            QuickSort(datos, p + 1, der);
        }

        private static int Particionar(RegistroDatos[] datos, int izq, int der)
        {
            int pivotId = datos[(izq + der) / 2].Id;
            int i = izq - 1;
            int j = der + 1;

            while (true)
            {
                do { i++; } while (datos[i].Id < pivotId);
                do { j--; } while (datos[j].Id > pivotId);

                if (i >= j) return j;

                // Swap
                RegistroDatos temp = datos[i];
                datos[i] = datos[j];
                datos[j] = temp;
            }
        }

        // Benchmark usando Stopwatch de alta resolución
        public static void EjecutarBenchmark(RegistroDatos[] dataset)
        {
            RegistroDatos[] copiaSelection = (RegistroDatos[])dataset.Clone();
            RegistroDatos[] copiaQuick = (RegistroDatos[])dataset.Clone();

            Stopwatch sw = Stopwatch.StartNew();
            SelectionSort(copiaSelection);
            sw.Stop();
            long msSelection = sw.ElapsedMilliseconds;

            sw.Restart();
            QuickSort(copiaQuick, 0, copiaQuick.Length - 1);
            sw.Stop();
            long msQuick = sw.ElapsedMilliseconds;

            Console.WriteLine($"--- BENCHMARK PARA {dataset.Length} REGISTROS ---");
            Console.WriteLine($"SelectionSort: {msSelection} ms");
            Console.WriteLine($"QuickSort:     {msQuick} ms");
            if (msQuick > 0)
            {
                Console.WriteLine($"Diferencia de velocidad: {msSelection / (double)msQuick:F1}x más rápido");
            }
        }
    }
}
