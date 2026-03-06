using System.ComponentModel;
using System.Xml.Schema;

/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS DE RECURSIÓN Y BÚSQUEDA
/// Contiene implementaciones de algoritmos recursivos y de búsqueda
/// </summary>

/// <summary>
/// CLASE MAJORITYCHECKER - Verifica si un elemento es mayoría en un rango
///
/// PROBLEMA: Dado un array, responder queries de la forma:
/// "¿Existe un elemento que aparece más de t veces en el rango [l, r]?"
///
/// DEFINICIÓN: Un elemento es mayoría si aparece más de (r-l+1)/2 veces
///
/// ESTRATEGIA - RANDOMIZADO CON BÚSQUEDA BINARIA:
/// 1. Pre-procesar: guardar índices de cada valor en listas ordenadas
/// 2. Para cada query: seleccionar candidatos aleatorios y verificar
/// 3. Verificar usando búsqueda binaria en la lista de índices
///
/// INTUICIÓN:
/// - Si un elemento es mayoría, tiene alta probabilidad (>50%) de ser seleccionado
/// - Con 40 intentos, probabilidad de fallar es (0.5)^40 ≈ 0
///
/// COMPLEJIDAD:
/// - Pre-procesamiento: O(n) tiempo, O(n) espacio
/// - Query promedio: O(40 * log n) tiempo
/// </summary>
public class MajorityChecker
{
    // Diccionario: valor → lista de índices donde aparece
    private Dictionary<int, List<int>> indices;
    private int[] arr;
    private Random rand;

    public MajorityChecker(int[] arr)
    {
        this.arr = arr;
        this.indices = new Dictionary<int, List<int>>();
        this.rand = new Random();

        // PASO 1: Pre-procesamiento - construir índices
        for (int i = 0; i < this.arr.Length; i++)
        {
            // Si el valor no existe en el diccionario, crear lista
            if (!indices.ContainsKey(this.arr[i]))
            {
                indices[arr[i]] = new List<int>();
            }

            // Agregar índice actual a la lista del valor
            indices[arr[i]].Add(i);
        }
    }

    /// <summary>
    /// QUERY - Verifica si existe un elemento mayoría en el rango [l, r]
    ///
    /// ESTRATEGIA RANDOMIZADA:
    /// - Seleccionar elementos aleatorios del rango
    /// - Verificar si alguno es mayoría
    /// - Con 40 intentos, probabilidad de éxito > 99.9999999%
    ///
    /// COMPLEJIDAD: O(40 * log n) tiempo por query
    /// </summary>
    public int Query(int l, int r, int t)
    {
        // Intentar 40 veces (probabilidad muy alta de encontrar mayoría si existe)
        for (int tryCount = 0; tryCount < 40; tryCount++)
        {
            // Seleccionar un candidato aleatorio del rango
            int candidate = arr[rand.Next(l, r + 1)];

            List<int> posList = indices[candidate];

            // OPTIMIZACIÓN: Si no hay suficientes ocurrencias totales, continuar
            if (posList.Count > t)
            {
                continue;
            }

            // Contar ocurrencias en el rango [l, r]
            int count = CountInRange(posList, l, r);

            // Si encontramos mayoría, retornar el candidato
            if (count >= t)
            {
                return candidate;
            }
        }

        // No encontramos mayoría
        return -1;
    }

    /// <summary>
    /// COUNTINRANGE - Cuenta ocurrencias en rango usando búsqueda binaria
    ///
    /// ESTRATEGIA:
    /// - Usar BinarySearch para encontrar el primer índice >= l
    /// - Usar BinarySearch para encontrar el último índice <= r
    /// - La diferencia es la cantidad de ocurrencias
    ///
    /// COMPLEJIDAD: O(log n) tiempo
    /// </summary>
    private int CountInRange(List<int> list, int l, int r)
    {
        // Buscar primer índice >= l
        int leftIdX = list.BinarySearch(l);
        if (leftIdX < 0)
        {
            // BinarySearch retorna complemento bit a bit si no encuentra
            leftIdX = ~leftIdX;
        }

        // Buscar último índice <= r
        int rightIdX = list.BinarySearch(r);
        if (rightIdX < 0)
        {
            rightIdX = ~rightIdX;
        }
        else
        {
            // Si encontró exactamente r, necesitamos el siguiente índice
            rightIdX++;
        }

        // Cantidad de elementos en rango = right - left
        return rightIdX - leftIdX;
    }
}

public static class ERecursion
{
    /// <summary>
    /// SORTARRAY - Ordenamiento Burbuja (Bubble Sort)
    ///
    /// PROBLEMA: Ordenar un array de enteros en orden ascendente
    ///
    /// EJEMPLO: [5, 2, 8, 1, 9]
    /// - Pasada 1: [2, 5, 1, 8, 9] (9 ya está en su lugar)
    /// - Pasada 2: [2, 1, 5, 8, 9] (8 ya está en su lugar)
    /// - Pasada 3: [1, 2, 5, 8, 9] (ordenado)
    ///
    /// ESTRATEGIA:
    /// - Comparar elementos adyacentes
    /// - Si están en orden incorrecto, intercambiarlos
    /// - Repetir hasta que no haya intercambios
    ///
    /// CARACTERÍSTICAS:
    /// - Simple de implementar
    /// - Ineficiente para arrays grandes
    /// - Estable (mantiene orden de elementos iguales)
    ///
    /// COMPLEJIDAD: O(n²) tiempo, O(1) espacio
    /// </summary>
    public static int[] sortArray(int[] array)
    {
        int totalLengh = array.Length;
        int[] sortedArray = array;

        // PASO 1: Bucle externo - número de pasadas
        // En cada pasada, el elemento más grande "burbujea" al final
        for (int i = 0; i < totalLengh - 1; i++)
        {
            // PASO 2: Bucle interno - comparar elementos adyacentes
            // El rango disminuye porque los últimos i elementos ya están ordenados
            for (int j = 0; j < totalLengh - i - 1; j++)
            {
                // Si el elemento actual es mayor que el siguiente, intercambiar
                if (sortedArray[j] > sortedArray[j + 1])
                {
                    int temp = sortedArray[j];
                    sortedArray[j] = sortedArray[j + 1];
                    sortedArray[j + 1] = temp;
                }
            }
        }

        return sortedArray;
    }

    /// <summary>
    /// SEARCHINROTATEDSORTARRAY - Búsqueda en array rotado con duplicados
    ///
    /// PROBLEMA: Dado un array rotado (ordenado luego rotado) y un objetivo,
    /// determinar si el objetivo existe en el array.
    ///
    /// DEFINICIÓN: Array rotado = [4,5,6,7,0,1,2] (originalmente [0,1,2,4,5,6,7])
    ///
    /// EJEMPLO: nums = [2,5,6,0,0,1,2], target = 0
    /// - El 0 existe en el array → retornar true
    ///
    /// ESTRATEGIA - BÚSQUEDA BINARIA MODIFICADA:
    /// 1. Identificar qué mitad está ordenada
    /// 2. Determinar si el objetivo está en la mitad ordenada
    /// 3. Si no, buscar en la otra mitad
    ///
    /// DESAFÍO CON DUPLICADOS:
    /// - Cuando nums[left] == nums[mid] == nums[right]
    /// - No podemos determinar qué mitad está ordenada
    /// - Solución: reducir el rango moviendo ambos punteros
    ///
    /// COMPLEJIDAD: O(n) peor caso (muchos duplicados), O(log n) promedio
    /// </summary>
    public static bool searchInRotatedSortArray(int[] initArray, int target)
    {
        int left = 0;
        int right = initArray.Length - 1;

        // Búsqueda binaria modificada
        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            // ¡Encontramos el objetivo!
            if (initArray[mid] == target)
            {
                return true;
            }

            // CASO ESPECIAL: No podemos determinar qué mitad está ordenada
            if (initArray[left] == initArray[mid] && initArray[mid] == initArray[right])
            {
                // Reducir el rango moviendo ambos punteros
                left++;
                right--;
            }
            // La mitad izquierda está ordenada
            else if (initArray[left] <= initArray[mid])
            {
                // Verificar si el objetivo está en la mitad izquierda ordenada
                if (target >= initArray[left] && target < initArray[mid])
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            // La mitad derecha está ordenada
            else
            {
                // Verificar si el objetivo está en la mitad derecha ordenada
                if (target > initArray[mid] && target <= initArray[right])
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// BINARYSEARCH - Búsqueda binaria estándar
    ///
    /// PROBLEMA: Encontrar un objetivo en un array ordenado
    ///
    /// EJEMPLO: nums = [-1, 0, 3, 5, 9, 12], target = 9
    /// - left=0, right=5
    /// - mid=2 → nums[2]=3 < 9 → left=3
    /// - mid=4 → nums[4]=9 == 9 → retornar 4
    ///
    /// ESTRATEGIA:
    /// 1. Comparar objetivo con elemento del medio
    /// 2. Si es igual, retornar índice
    /// 3. Si es menor, buscar en mitad izquierda
    /// 4. Si es mayor, buscar en mitad derecha
    /// 5. Repetir hasta encontrar o que el rango se vacíe
    ///
    /// CARACTERÍSTICAS:
    /// - Array debe estar ordenado
    /// - Mucho más eficiente que búsqueda lineal
    /// - Fórmula mid = left + (right - left) / 2 evita overflow
    ///
    /// COMPLEJIDAD: O(log n) tiempo, O(1) espacio
    /// </summary>
    public static int binarySearch(int[] nums, int target)
    {
        // Punteros que delimitan el rango de búsqueda
        int punteroIzquierdo = 0;
        int punteroDerecho = nums.Length - 1;

        // Mientras el rango no esté vacío
        while (punteroIzquierdo <= punteroDerecho)
        {
            // Calcular punto medio
            // Fórmula: left + (right - left) / 2 evita overflow
            int medio = punteroIzquierdo + (punteroDerecho - punteroIzquierdo) / 2;

            // Verificar si encontramos el objetivo
            if (nums[medio] == target)
            {
                return medio;
            }
            else if (nums[medio] < target)
            {
                // Objetivo está en la mitad derecha
                punteroIzquierdo = medio + 1;
            }
            else
            {
                // Objetivo está en la mitad izquierda
                punteroDerecho = medio - 1;
            }
        }

        // Objetivo no encontrado
        return -1;
    }
}
