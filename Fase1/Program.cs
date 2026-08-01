using System;
using System.Diagnostics;

namespace DataCore
{
    /// <summary>
    /// Representa una entidad inmutable de datos en el motor DataCore.
    /// Al ser un tipo de valor (struct), garantiza contigüidad en memoria (Stack/Cache Locality).
    /// </summary>
    public readonly struct RegistroDatos
    {
        public int Id { get; }
        public long HashValidacion { get; }
        public int PesoBytes { get; }

        /// <summary>
        /// Constructor parametrizado con contrato de integridad.
        /// </summary>
        /// <param name="id">Identificador único (llave de ordenamiento).</param>
        /// <param name="hash">Checksum de verificación.</param>
        /// <param name="pesoBytes">Tamaño en bytes (debe ser mayor a 0).</param>
        public RegistroDatos(int id, long hash, int pesoBytes)
        {
            if (pesoBytes <= 0)
            {
                throw new ArgumentException(
                    "PesoBytes debe ser mayor a 0. Un registro no puede tener tamaño nulo o negativo.", 
                    nameof(pesoBytes));
            }

            Id = id;
            HashValidacion = hash;
            PesoBytes = pesoBytes;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Random rng = new Random();
            RegistroDatos[] arreglo = new RegistroDatos[40];

            // 1. Generación de 40 registros aleatorios con validación
            try
            {
                for (int i = 0; i < arreglo.Length; i++)
                {
                    arreglo[i] = new RegistroDatos(
                        id: rng.Next(1, 1001),
                        hash: (long)(rng.NextDouble() * long.MaxValue),
                        pesoBytes: rng.Next(10, 5001) // [10, 5000]
                    );
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"[ERROR CONTRATO]: {ex.Message}");
                return;
            }

            // 2. Impresión del Estado Inicial
            Console.WriteLine("================ ESTADO INICIAL ================");
            foreach (var r in arreglo)
            {
                Console.WriteLine($"Id: {r.Id,4} | Hash: {r.HashValidacion,20} | Peso: {r.PesoBytes,4} bytes");
            }

            // 3. Ejecución del Algoritmo Instrumentado
            OrdenarPorSeleccion(arreglo);

            // 4. Impresión del Estado Final Ordenado
            Console.WriteLine("\n================ ESTADO FINAL ORDENADO ================");
            foreach (var r in arreglo)
            {
                Console.WriteLine($"Id: {r.Id,4} | Hash: {r.HashValidacion,20} | Peso: {r.PesoBytes,4} bytes");
            }
        }

        /// <summary>
        /// Ordena un arreglo de RegistroDatos usando Selection Sort con métricas instrumentadas.
        /// </summary>
        /// <param name="arr">Arreglo a ordenar (modificado in-place).</param>
        static void OrdenarPorSeleccion(RegistroDatos[] arr)
        {
            int comparaciones = 0;
            int intercambios = 0;

            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < arr.Length - 1; i++)
            {
                int indiceMinimo = i;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    comparaciones++;
                    if (arr[j].Id < arr[indiceMinimo].Id)
                    {
                        indiceMinimo = j;
                    }
                }

                if (indiceMinimo != i)
                {
                    // Intercambio atómico in-place con tuplas de C# moderno
                    (arr[i], arr[indiceMinimo]) = (arr[indiceMinimo], arr[i]);
                    intercambios++;
                }
            }

            sw.Stop();

            // Despliegue de métricas profesionales de observabilidad
            Console.WriteLine("\n================ MÉTRICAS DE EJECUCIÓN ================");
            Console.WriteLine($"Total Comparaciones : {comparaciones}");
            Console.WriteLine($"Total Intercambios  : {intercambios}");
            Console.WriteLine($"Tiempo Transcurrido : {sw.Elapsed.TotalMilliseconds:F4} ms");
            Console.WriteLine("=======================================================");
        }
    }
}