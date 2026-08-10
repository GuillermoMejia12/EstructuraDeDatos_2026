using System;

namespace DataCoreEngine
{
    class Program
    {
        private static TablaDinamica<RegistroDatos> _tabla = new TablaDinamica<RegistroDatos>();
        private static RegistroDatos[]? _arregloCached = null;
        private static bool _arregloOrdenado = false;

        static void Main(string[] args)
        {
            EjecutarMenu();
        }

        static void MostrarMenu()
        {
            Console.WriteLine("=============================================");
            Console.WriteLine("      DataCore Engine v4.0 - Menú CLI       ");
            Console.WriteLine("=============================================");
            Console.WriteLine("[1] Insertar nuevo registro");
            Console.WriteLine("[2] Mostrar todos los registros");
            Console.WriteLine("[3] Ordenar con SelectionSort");
            Console.WriteLine("[4] Ordenar con QuickSort");
            Console.WriteLine("[5] Búsqueda Binaria por ID");
            Console.WriteLine("[6] Eliminar registro por ID");
            Console.WriteLine("[0] Salir del sistema");
            Console.WriteLine("=============================================");
            Console.Write("Ingrese una opción: ");
        }

        static void EjecutarMenu()
        {
            int opcion = -1;
            do
            {
                MostrarMenu();
                string? entrada = Console.ReadLine();

                try
                {
                    if (string.IsNullOrWhiteSpace(entrada))
                    {
                        throw new ArgumentNullException(nameof(entrada), "La opción no puede ser vacía.");
                    }

                    if (!int.TryParse(entrada, out opcion))
                    {
                        throw new FormatException("Entrada no numérica. Ingrese un número entero.");
                    }

                    if (opcion < 0 || opcion > 6)
                    {
                        throw new ArgumentOutOfRangeException(nameof(opcion), "Opción fuera de rango (0-6).");
                    }

                    switch (opcion)
                    {
                        case 1: InsertarRegistro(); break;
                        case 2: MostrarRegistros(); break;
                        case 3: OrdenarSelection(); break;
                        case 4: OrdenarQuick(); break;
                        case 5: BuscarPorId(); break;
                        case 6: EliminarPorId(); break;
                        case 0: Console.WriteLine("Saliendo del sistema..."); break;
                    }
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"\n[ERROR]: {ex.Message}\n");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"\n[ERROR]: {ex.Message}\n");
                }
                catch (ArgumentNullException ex)
                {
                    Console.WriteLine($"\n[ERROR]: {ex.ParamName} - {ex.Message}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERROR INESPERADO]: {ex.Message}\n");
                }
                finally
                {
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 0);
        }

        static void InsertarRegistro()
        {
            Console.Write("Ingrese ID (entero > 0): ");
            int id = int.Parse(Console.ReadLine()!);

            Console.Write("Ingrese Nombre: ");
            string nombre = Console.ReadLine()!;

            Console.Write("Ingrese Valor (decimal): ");
            double valor = double.Parse(Console.ReadLine()!);

            RegistroDatos reg = new RegistroDatos(id, nombre, valor);
            _tabla.Agregar(reg);

            // Invalidar caché debido a nueva inserción (Lazy Materialization)
            _arregloCached = null;
            _arregloOrdenado = false;

            Console.WriteLine("\n[OK] Registro insertado exitosamente.");
        }

        static void MostrarRegistros()
        {
            Console.WriteLine($"\nTotal de registros en TablaDinamica: {_tabla.Count}");
            foreach (var r in _tabla)
            {
                Console.WriteLine($"ID: {r.Id} | Nombre: {r.Nombre} | Valor: {r.Valor:F2}");
            }
        }

        static void OrdenarSelection()
        {
            _arregloCached = _tabla.ToArray();
            Ordenamiento.SelectionSort(_arregloCached);
            _arregloOrdenado = true;
            Console.WriteLine("\n[OK] Arreglo ordenado mediante SelectionSort O(n^2).");
        }

        static void OrdenarQuick()
        {
            _arregloCached = _tabla.ToArray();
            Ordenamiento.QuickSort(_arregloCached, 0, _arregloCached.Length - 1);
            _arregloOrdenado = true;
            Console.WriteLine("\n[OK] Arreglo ordenado mediante QuickSort O(n log n).");
        }

        static void BuscarPorId()
        {
            if (_tabla.Count == 0)
            {
                Console.WriteLine("\n[WARN] La tabla está vacía.");
                return;
            }

            if (_arregloCached == null || !_arregloOrdenado)
            {
                Console.WriteLine("\n[INFO] El arreglo no está ordenado. Ejecutando QuickSort automático...");
                _arregloCached = _tabla.ToArray();
                Ordenamiento.QuickSort(_arregloCached, 0, _arregloCached.Length - 1);
                _arregloOrdenado = true;
            }

            Console.Write("Ingrese el ID a buscar: ");
            int idBuscado = int.Parse(Console.ReadLine()!);

            int idx = Busqueda.BusquedaBinaria(_arregloCached, idBuscado, out int comps);

            if (idx != -1)
            {
                var reg = _arregloCached[idx];
                Console.WriteLine($"\n[OK] Registro encontrado en el índice {idx}:");
                Console.WriteLine($"ID: {reg.Id} | Nombre: {reg.Nombre} | Valor: {reg.Valor:F2}");
                Console.WriteLine($"[INFO] Búsqueda completada en {comps} comparaciones.");
            }
            else
            {
                Console.WriteLine($"\n[INFO] Registro con ID {idBuscado} no encontrado ({comps} comparaciones).");
            }
        }

        static void EliminarPorId()
        {
            Console.Write("Ingrese el ID a eliminar: ");
            int idEliminar = int.Parse(Console.ReadLine()!);

            bool eliminado = _tabla.Eliminar(r => r.Id == idEliminar);

            if (eliminado)
            {
                _arregloCached = null;
                _arregloOrdenado = false;
                Console.WriteLine("\n[OK] Registro eliminado. Caché invalidado.");
            }
            else
            {
                Console.WriteLine("\n[WARN] Registro no encontrado.");
            }
        }
    }
}
