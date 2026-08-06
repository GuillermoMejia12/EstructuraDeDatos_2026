using System;

namespace DataCore
{
    public class Program
    {
        private static TablaDinamica tabla = new TablaDinamica();
        private static RegistroDatos[]? indiceOrdenado = null;

        public static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("           DATACORE v4.0 - MENÚ MAESTRO          ");
                Console.WriteLine("==================================================");
                Console.WriteLine($" Estado: {tabla.ContadorRegistros} registros en memoria");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine(" 1. Insertar Registro");
                Console.WriteLine(" 2. Eliminar por ID");
                Console.WriteLine(" 3. Mostrar Todos los Registros");
                Console.WriteLine(" 4. Indexar y Ordenar Datos (QuickSort)");
                Console.WriteLine(" 5. Búsqueda Binaria Indexada O(log n)");
                Console.WriteLine(" 6. Salir del Sistema");
                Console.WriteLine("==================================================");
                Console.Write(" Selecciona una opción (1-6): ");

                string entrada = Console.ReadLine() ?? string.Empty;

                if (!int.TryParse(entrada, out opcion))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n[ERROR] Debes ingresar un número entero válido.");
                    Console.ResetColor();
                    Pausar();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        EjecutarInsertar();
                        break;
                    case 2:
                        EjecutarEliminar();
                        break;
                    case 3:
                        EjecutarMostrar();
                        break;
                    case 4:
                        EjecutarIndexado();
                        break;
                    case 5:
                        EjecutarBusquedaBinaria();
                        break;
                    case 6:
                        Console.WriteLine("Cerrando el sistema DataCore v4.0. ¡Hasta luego!");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("[AVISO] Opción fuera de rango (1-6).");
                        Console.ResetColor();
                        break;
                }

                if (opcion != 6)
                {
                    Pausar();
                }

            } while (opcion != 6);
        }

        private static void EjecutarInsertar()
        {
            try
            {
                Console.WriteLine("--- OPCIÓN 1: INSERTAR REGISTRO ---");
                Console.Write("Ingresa ID (entero positivo): ");
                if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
                {
                    throw new FormatException("El ID debe ser un número entero mayor a 0.");
                }

                Console.Write("Ingresa Nombre: ");
                string nombre = Console.ReadLine() ?? "Sin Nombre";
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    nombre = "Sin Nombre";
                }

                Console.Write("Ingresa Valor (numérico): ");
                if (!double.TryParse(Console.ReadLine(), out double valor))
                {
                    throw new FormatException("El Valor debe ser una cifra numérica válida.");
                }

                tabla.Insertar(new RegistroDatos(id, nombre, valor));
                indiceOrdenado = null; // Invalida índice previo ante mutaciones
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[ÉXITO] Registro ID {id} insertado correctamente.");
                Console.ResetColor();
            }
            catch (FormatException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR DE FORMATO] {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR INESPERADO] {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void EjecutarEliminar()
        {
            try
            {
                Console.WriteLine("--- OPCIÓN 2: ELIMINAR REGISTRO ---");
                if (tabla.ContadorRegistros == 0)
                {
                    throw new InvalidOperationException("No hay registros en la tabla para eliminar.");
                }

                Console.Write("Ingresa el ID a eliminar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new FormatException("El ID ingresado no es válido.");
                }

                bool eliminado = tabla.Eliminar(id);
                if (eliminado)
                {
                    indiceOrdenado = null; // Invalida el índice desactualizado
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n[ÉXITO] Registro ID {id} eliminado de la lista.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\n[INFO] No se encontró ningún registro con ID {id}.");
                    Console.ResetColor();
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[AVISO] {ex.Message}");
                Console.ResetColor();
            }
            catch (FormatException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR DE FORMATO] {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void EjecutarMostrar()
        {
            try
            {
                Console.WriteLine("--- OPCIÓN 3: MOSTRAR REGISTROS ---");
                tabla.Mostrar();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR] Fallo al mostrar los registros: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void EjecutarIndexado()
        {
            try
            {
                Console.WriteLine("--- OPCIÓN 4: INDEXAR Y ORDENAR ---");
                if (tabla.ContadorRegistros == 0)
                {
                    throw new InvalidOperationException("La tabla está vacía. Inserta datos antes de indexar.");
                }

                indiceOrdenado = tabla.ExtraerAArreglo();
                TablaDinamica.QuickSort(indiceOrdenado, 0, indiceOrdenado.Length - 1);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[ÉXITO] Se han extraído e indexado {indiceOrdenado.Length} registros mediante QuickSort.");
                Console.ResetColor();
            }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[AVISO] {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR INESPERADO] {ex.Message}");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Implementación del algoritmo de Búsqueda Binaria Indexada O(log n).
        /// </summary>
        public static (RegistroDatos? registro, int comparaciones) BuscarRegistroIndexado(RegistroDatos[] arreglo, int idBuscado)
        {
            int comparaciones = 0;

            if (arreglo == null || arreglo.Length == 0)
            {
                return (null, comparaciones);
            }

            int izquierda = 0;
            int derecha = arreglo.Length - 1;

            while (izquierda <= derecha)
            {
                int medio = izquierda + (derecha - izquierda) / 2;
                comparaciones++;

                if (arreglo[medio].Id == idBuscado)
                {
                    return (arreglo[medio], comparaciones);
                }

                if (arreglo[medio].Id < idBuscado)
                {
                    izquierda = medio + 1;
                }
                else
                {
                    derecha = medio - 1;
                }
            }

            return (null, comparaciones);
        }

        private static void EjecutarBusquedaBinaria()
        {
            try
            {
                Console.WriteLine("--- OPCIÓN 5: BÚSQUEDA BINARIA INDEXADA ---");

                if (indiceOrdenado == null || indiceOrdenado.Length == 0)
                {
                    throw new InvalidOperationException("El índice no está construido. Ejecuta primero la opción 4 (Indexar y Ordenar).");
                }

                Console.Write("Ingresa el ID que deseas buscar: ");
                if (!int.TryParse(Console.ReadLine(), out int idBuscado))
                {
                    throw new FormatException("El ID de búsqueda debe ser un número entero.");
                }

                var (registro, comparaciones) = BuscarRegistroIndexado(indiceOrdenado, idBuscado);

                Console.WriteLine($"\n[MÉTRICA] Comparaciones realizadas en el espacio logarítmico: {comparaciones}");

                if (registro != null)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[RESULTADO ENCONTRADO] {registro}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"[RESULTADO] No existe ningún registro con ID {idBuscado}.");
                    Console.ResetColor();
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n[AVISO] {ex.Message}");
                Console.ResetColor();
            }
            catch (FormatException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR DE FORMATO] {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void Pausar()
        {
            Console.WriteLine("\nPresiona ENTER para continuar...");
            Console.ReadLine();
        }
    }
}
