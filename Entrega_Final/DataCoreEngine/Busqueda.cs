using System;

namespace DataCoreEngine
{
    public static class Busqueda
    {
        // Búsqueda binaria iterativa O(log n) sobre arreglo denso ordenado
        public static int BusquedaBinaria(RegistroDatos[] arr, int idBuscado, out int comparaciones)
        {
            int izq = 0;
            int der = arr.Length - 1;
            comparaciones = 0;

            while (izq <= der)
            {
                comparaciones++;
                int mid = izq + (der - izq) / 2;

                if (arr[mid].Id == idBuscado)
                {
                    return mid;
                }

                if (arr[mid].Id < idBuscado)
                {
                    izq = mid + 1;
                }
                else
                {
                    der = mid - 1;
                }
            }

            return -1;
        }
    }
}
