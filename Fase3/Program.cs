using System;

namespace DataCore
{
    // ==========================================
    // 1. ESTRUCTURA DE DATOS BASE
    // ==========================================
    public struct RegistroDatos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Monto { get; set; }

        public RegistroDatos(int id, string nombre, decimal monto)
        {
            Id = id;
            Nombre = nombre;
            Monto = monto;
        }
    }

    // ==========================================
    // 2. CLASE NODOREGISTRO (ESLABÓN DE LA CADENA)
    // ==========================================
    public class NodoRegistro
    {
        public RegistroDatos Dato { get; set; }
        public NodoRegistro? Siguiente { get; set; }

        public NodoRegistro(RegistroDatos dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    // ==========================================
    // 3. CLASE TABLADINAMICA (GESTOR DE LA CADENA)
    // ==========================================
    public class TablaDinamica
    {
        private NodoRegistro? cabeza;
        private int contadorRegistros;

        public TablaDinamica()
        {
            cabeza = null;
            contadorRegistros = 0;
        }

        // Inserción al inicio O(1)
        public void InsertarInicio(RegistroDatos nuevoRegistro)
        {
            NodoRegistro nuevoNodo = new NodoRegistro(nuevoRegistro);
            nuevoNodo.Siguiente = cabeza;
            cabeza = nuevoNodo;
            contadorRegistros++;
        }

        // Inserción al final O(n)
        public void InsertarFinal(RegistroDatos nuevoRegistro)
        {
            NodoRegistro nuevoNodo = new NodoRegistro(nuevoRegistro);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                NodoRegistro actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevoNodo;
            }
            contadorRegistros++;
        }

        // Eliminación por ID O(n)
        public void EliminarPorId(int idTarget)
        {
            if (cabeza == null) return;

            // Caso especial: eliminar la cabeza
            if (cabeza.Dato.Id == idTarget)
            {
                cabeza = cabeza.Siguiente;
                contadorRegistros--;
                return;
            }

            NodoRegistro anterior = cabeza;
            NodoRegistro? actual = cabeza.Siguiente;

            while (actual != null)
            {
                if (actual.Dato.Id == idTarget)
                {
                    // Reconecta saltando el nodo
                    anterior.Siguiente = actual.Siguiente;
                    contadorRegistros--;
                    return;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
        }

        // Conversión a Arreglo O(n)
        public RegistroDatos[] ObtenerComoArreglo()
        {
            RegistroDatos[] resultado = new RegistroDatos[contadorRegistros];
            NodoRegistro? actual = cabeza;
            int i = 0;

            while (actual != null)
            {
                resultado[i] = actual.Dato;
                actual = actual.Siguiente;
                i++;
            }

            return resultado;
        }
    }

    // ==========================================
    // 4. ORQUESTADOR PRINCIPAL (MAIN)
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            // Instanciar la estructura dinámica
            TablaDinamica dataCore = new TablaDinamica();

            // Paso 1: Insertar 15 registros dinámicos
            for (int i = 1; i <= 15; i++)
            {
                RegistroDatos reg = new RegistroDatos(i, $"Transacción-{i}", i * 100.0m);
                dataCore.InsertarFinal(reg);
                Console.WriteLine($"[INSERT] Registro {i} añadido a la cadena.");
            }

            // Paso 2: Eliminar 2 registros específicos
            Console.WriteLine("\n--- Eliminando registros con Id 5 y Id 11 ---");
            dataCore.EliminarPorId(5);
            dataCore.EliminarPorId(11);
            Console.WriteLine("Cadena reestructurada exitosamente. Sin NullReferenceException.");

            // Paso 3: Convertir a arreglo y ordenar con QuickSort (Motor de Fase 2)
            RegistroDatos[] arreglo = dataCore.ObtenerComoArreglo();
            Console.WriteLine($"\nRegistros en arreglo: {arreglo.Length} (esperado: 13)");

            QuickSort(arreglo, 0, arreglo.Length - 1);

            Console.WriteLine("\n--- Arreglo ordenado por Id (QuickSort) ---");
            foreach (var r in arreglo)
            {
                Console.WriteLine($"Id: {r.Id} | Nombre: {r.Nombre} | Monto: {r.Monto:C}");
            }
        }

        // Método de Ordenamiento QuickSort heredado de Fase 2
        public static void QuickSort(RegistroDatos[] arreglo, int izquierda, int derecha)
        {
            if (izquierda < derecha)
            {
                int pivote = Particionar(arreglo, izquierda, derecha);
                QuickSort(arreglo, izquierda, pivote - 1);
                QuickSort(arreglo, pivote + 1, derecha);
            }
        }

        private static int Particionar(RegistroDatos[] arreglo, int izquierda, int derecha)
        {
            int pivote = arreglo[derecha].Id;
            int i = izquierda - 1;

            for (int j = izquierda; j < derecha; j++)
            {
                if (arreglo[j].Id <= pivote)
                {
                    i++;
                    var temp = arreglo[i];
                    arreglo[i] = arreglo[j];
                    arreglo[j] = temp;
                }
            }

            var temp1 = arreglo[i + 1];
            arreglo[i + 1] = arreglo[derecha];
            arreglo[derecha] = temp1;

            return i + 1;
        }
    }
}