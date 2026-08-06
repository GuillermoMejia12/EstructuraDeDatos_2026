using System;

namespace DataCore
{
    /// <summary>
    /// Clase nodo para la estructura de Lista Enlazada Simple.
    /// </summary>
    public class Nodo
    {
        public RegistroDatos Dato { get; set; }
        public Nodo? Siguiente { get; set; }

        public Nodo(RegistroDatos dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }

    /// <summary>
    /// Gestiona la estructura de datos primaria en memoria (Lista Enlazada Simple).
    /// </summary>
    public class TablaDinamica
    {
        private Nodo? cabeza;
        private int contadorRegistros;

        public int ContadorRegistros => contadorRegistros;

        public TablaDinamica()
        {
            cabeza = null;
            contadorRegistros = 0;
        }

        /// <summary>
        /// Inserta un nuevo registro al final de la lista enlazada.
        /// </summary>
        public void Insertar(RegistroDatos nuevoRegistro)
        {
            Nodo nuevoNodo = new Nodo(nuevoRegistro);
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevoNodo;
            }
            contadorRegistros++;
        }

        /// <summary>
        /// Elimina un registro por su ID reconectando punteros.
        /// </summary>
        public bool Eliminar(int id)
        {
            if (cabeza == null) return false;

            if (cabeza.Dato.Id == id)
            {
                cabeza = cabeza.Siguiente;
                contadorRegistros--;
                return true;
            }

            Nodo actual = cabeza;
            while (actual.Siguiente != null && actual.Siguiente.Dato.Id != id)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente != null)
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
                contadorRegistros--;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Imprime todos los nodos en consola.
        /// </summary>
        public void Mostrar()
        {
            if (cabeza == null)
            {
                Console.WriteLine("La tabla de datos se encuentra vacía.");
                return;
            }

            Nodo? actual = cabeza;
            while (actual != null)
            {
                Console.WriteLine($"  -> {actual.Dato}");
                actual = actual.Siguiente;
            }
        }

        /// <summary>
        /// Extrae los nodos válidos a un arreglo estático auxiliar de tamaño exacto.
        /// </summary>
        public RegistroDatos[] ExtraerAArreglo()
        {
            RegistroDatos[] arreglo = new RegistroDatos[contadorRegistros];
            Nodo? actual = cabeza;
            int indice = 0;

            while (actual != null && indice < contadorRegistros)
            {
                arreglo[indice] = actual.Dato;
                actual = actual.Siguiente;
                indice++;
            }

            return arreglo;
        }

        /// <summary>
        /// Ordena un arreglo auxiliar mediante el algoritmo QuickSort por el campo ID.
        /// </summary>
        public static void QuickSort(RegistroDatos[] arreglo, int izquierda, int derecha)
        {
            if (izquierda < derecha)
            {
                int pivoteIndice = Particionar(arreglo, izquierda, derecha);
                QuickSort(arreglo, izquierda, pivoteIndice - 1);
                QuickSort(arreglo, pivoteIndice + 1, derecha);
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
                    RegistroDatos temp = arreglo[i];
                    arreglo[i] = arreglo[j];
                    arreglo[j] = temp;
                }
            }

            RegistroDatos tempPivote = arreglo[i + 1];
            arreglo[i + 1] = arreglo[derecha];
            arreglo[derecha] = tempPivote;

            return i + 1;
        }
    }
}
