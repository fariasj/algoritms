/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS CON ARREGLOS (ARRAYS)
/// Contiene implementaciones de algoritmos fundamentales para manipulación de arrays
/// </summary>
public static class EArray
{
    /// <summary>
    /// REVERSESTRING - Invierte segmentos de longitud k en un string
    ///
    /// PROBLEMA: Dado un string y un entero k, invertir los primeros k caracteres
    /// de cada segmento de 2k caracteres, dejando el resto tal como está.
    ///
    /// EJEMPLO: s = "abcdefg", k = 2
    /// - Segmentos de 4: "abcd" y "efg"
    /// - Invertir primeros 2 de "abcd": "bacd"
    /// - Invertir primeros 2 de "efg": "fe g" (solo 2 chars disponibles)
    /// - Resultado: "bacdfe g"
    ///
    /// ESTRATEGIA:
    /// 1. Convertir string a array de caracteres
    /// 2. Procesar cada bloque de 2k caracteres
    /// 3. En cada bloque, invertir los primeros k caracteres
    ///
    /// COMPLEJIDAD: O(n) donde n es la longitud del string
    /// </summary>
    public static string reverseString(int k, string input)
    {
        // Convertir el string a un array de caracteres para modificarlo
        var chars = input.ToCharArray();
        int totalLengh = chars.Length;

        // PASO 1: Procesar cada bloque de 2k caracteres
        for (int x = 0; x < totalLengh; x += 2 * k)
        {
            // Puntero izquierdo del segmento a invertir
            var y = x;

            // Puntero derecho: mínimo entre x + k - 1 y el último índice
            // Esto maneja el caso cuando hay menos de k caracteres restantes
            var j = Math.Min(x + k - 1, totalLengh - 1);
            Console.WriteLine("y: " + y + "; x:" + x + "; k:" + k);

            // PASO 2: Invertir el segmento [y, j] usando dos punteros
            while (y < j)
            {
                // Intercambiar caracteres en las posiciones y y j
                var temp = chars[y];
                chars[y] = chars[j];
                chars[j] = temp;

                // Mover punteros hacia el centro
                y++;
                j--;
            }
        }

        // Convertir el array de caracteres de vuelta a string
        return new string(chars);
    }

    /// <summary>
    /// ROTATEARRAY - Rota un array hacia la derecha
    ///
    /// PROBLEMA: Mover cada elemento del array k posiciones a la derecha
    /// Los elementos que "salen" del array aparecen al principio.
    ///
    /// EJEMPLO: [1, 2, 3, 4, 5, 6, 7], k = 2
    /// - 1 se mueve a la posición 3
    /// - 2 se mueve a la posición 4
    /// - 6 se mueve a la posición 0
    /// - 7 se mueve a la posición 1
    /// - Resultado: [6, 7, 1, 2, 3, 4, 5]
    ///
    /// ESTRATEGIA:
    /// 1. Calcular la nueva posición para cada elemento: (i + k) % n
    /// 2. Colocar cada elemento en su nueva posición
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(n) espacio
    /// </summary>
    public static int[] rotateArray(int[] initArray, int steps)
    {
        // Obtener longitud del array
        int n = initArray.Length;

        // Crear nuevo array para el resultado
        int[] result = new int[n];

        // PASO 1: Normalizar el número de pasos
        // Si k >= n, usamos k % n para evitar rotaciones innecesarias
        // Ejemplo: n=7, k=9 → 9 % 7 = 2 (solo necesitamos 2 rotaciones)
        steps = steps % n;

        // PASO 2: Calcular nueva posición para cada elemento
        for (int i = 0; i < n; i++)
        {
            // Fórmula: nueva posición = (posición actual + pasos) % longitud
            // El % asegura que los elementos se "envuelvan" al principio
            var newPosition = (i + steps) % n;
            result[newPosition] = initArray[i];
        }

        return result;
    }

    /// <summary>
    /// RUNNINGSUMARRAY - Calcula la suma acumulativa (running sum)
    ///
    /// PROBLEMA: Para cada posición i, calcular la suma de elementos desde 0 hasta i
    ///
    /// EJEMPLO: [1, 2, 3, 4]
    /// - sumArray[0] = 1
    /// - sumArray[1] = 1 + 2 = 3
    /// - sumArray[2] = 1 + 2 + 3 = 6
    /// - sumArray[3] = 1 + 2 + 3 + 4 = 10
    /// - Resultado: [1, 3, 6, 10]
    ///
    /// ESTRATEGIA:
    /// - Aprovechar el resultado anterior: sumArray[i] = array[i] + sumArray[i-1]
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(n) espacio
    /// </summary>
    public static int[] runningSumArray(int[] initArray)
    {
        int totalLengh = initArray.Length;
        int[] sumArray = new int[totalLengh];

        // PASO 1: Calcular running sum
        for (int i = 0; i < totalLengh; i++)
        {
            if (i == 0)
            {
                // Caso especial: primer elemento es igual a sí mismo
                sumArray[i] = initArray[i];
            }
            else
            {
                // Fórmula recursiva: suma actual = valor actual + suma anterior
                sumArray[i] = initArray[i] + sumArray[i - 1];
            }
        }

        return sumArray;
    }

    /// <summary>
    /// MERGESORTEDARRAY - Fusiona dos arrays ordenados in-place
    ///
    /// PROBLEMA: Dados dos arrays ordenados, fusionarlos en uno solo ordenado
    /// arrayA tiene espacio suficiente para contener todos los elementos
    ///
    /// EJEMPLO:
    /// - arrayA = [1, 3, 5, _, _, _] (m=3 elementos válidos)
    /// - arrayB = [2, 4, 6] (n=3 elementos)
    /// - Resultado: [1, 2, 3, 4, 5, 6]
    ///
    /// ESTRATEGIA:
    /// 1. Usar tres punteros:
    ///    - p1: último elemento válido de arrayA (m-1)
    ///    - p2: último elemento de arrayB (n-1)
    ///    - p: última posición del array fusionado (m+n-1)
    /// 2. Comparar y colocar el mayor al final
    /// 3. Mover punteros hacia atrás
    ///
    /// VENTAJA: Trabajar de atrás hacia adelante evita sobrescribir elementos
    ///
    /// COMPLEJIDAD: O(m + n) tiempo, O(1) espacio extra
    /// </summary>
    public static int[] mergeSortedArray(int[] arrayA, int m, int[] arrayB, int n)
    {
        // PASO 1: Inicializar punteros
        // p1 apunta al último elemento válido en arrayA
        int p1 = m - 1;

        // p2 apunta al último elemento en arrayB
        int p2 = n - 1;

        // p apunta a la última posición del array fusionado
        int p = m + n - 1;

        // PASO 2: Fusionar comparando de atrás hacia adelante
        while (p1 >= 0 && p2 >= 0)
        {
            if (arrayA[p1] > arrayB[p2])
            {
                // El elemento de arrayA es mayor, va al final
                arrayA[p] = arrayA[p1];
                p1--;
            }
            else
            {
                // El elemento de arrayB es mayor o igual, va al final
                arrayA[p] = arrayB[p2];
                p2--;
            }

            // Mover el puntero de escritura hacia atrás
            p--;
        }

        // PASO 3: Copiar elementos restantes de arrayB (si los hay)
        // No necesitamos copiar elementos restantes de arrayA porque ya están en su lugar
        while (p2 >= 0)
        {
            arrayA[p] = arrayB[p2];
            p2--;
            p--;
        }

        return arrayA;
    }
}
