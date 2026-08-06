# Sustento Teórico - Fase 1: DataCore

## Pregunta 1: Gestión de Memoria (Stack vs. Heap)
Al declarar `RegistroDatos` como un `struct` (tipo de valor), el lote inicial de datos se almacenará directamente en el **Stack** cuando se procese localmente dentro del ámbito de una función.

### Profundización Conceptual
Los `structs` son de tamaño fijo y conocidos en tiempo de compilación. Al asignarse dentro de una función, sus datos residen en el *stack frame* correspondiente, permitiendo un acceso ultrarrápido y liberación automática al terminar la ejecución del marco (LIFO), sin intervención del Garbage Collector (GC). A diferencia del **Heap**, donde se instancian las `class` y la memoria requiere barridos no deterministas del GC, el Stack evita la latencia y la presión sobre la memoria en sistemas de alto rendimiento.

---

## Pregunta 2: Eficiencia de Intercambios en Selection Sort
Selection Sort realiza exactamente $O(n)$ intercambios en total (máximo $n-1$ swaps), independientemente de que la complejidad de comparaciones sea $O(n^2)$.

### Profundización Conceptual
En cada pasada del ciclo externo, Selection Sort recorre el arreglo buscando el índice del elemento mínimo y realiza **un solo intercambio (swap)** al final de la iteración. Por el contrario, algoritmos como Bubble Sort realizan un swap en cada comparación adyacente fuera de orden, generando hasta $O(n^2)$ escrituras. En arquitecturas con memorias Flash (SSDs), EEPROM o discos magnéticos donde las operaciones de escritura son costosas o tienen ciclos de vida limitados, minimizar los swaps a un orden lineal $O(n)$ es crítico para el rendimiento y la durabilidad del hardware.
