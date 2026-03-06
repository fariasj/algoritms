using System.Globalization;

/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS CON CADENAS (STRINGS)
/// Contiene implementaciones de algoritmos complejos para manipulación de strings
/// </summary>
public static class EStrings
{
    #region findMedianFromDataStream

    /// <summary>
    /// CLASE MEDIANFINDER - Buscador de Mediana en Flujo de Datos
    ///
    /// CONCEPTO CLAVE: Dos Heaps (Montículos) para encontrar la mediana eficientemente
    ///
    /// ESTRATEGIA:
    /// - Mitad Pequeña (Max-Heap): Almacena la mitad inferior de números, podemos acceder al MÁXIMO
    /// - Mitad Grande (Min-Heap): Almacena la mitad superior de números, podemos acceder al MÍNIMO
    /// - Los heaps siempre tienen una diferencia de tamaño máximo de 1
    ///
    /// VENTAJA: O(log n) para insertar, O(1) para encontrar la mediana
    ///
    /// EJEMPLO: [1, 2, 3]
    /// - Mitad Pequeña: [2, 1] → máximo es 2
    /// - Mitad Grande: [3] → mínimo es 3
    /// - Mediana = (2 + 3) / 2 = 2.5
    /// </summary>
    public class MedianFinder
    {
        // Max-Heap para la mitad inferior (usamos priority negativo para simular max-heap)
        private PriorityQueue<int, int> mitadPequenaMaxHeap;
        // Min-Heap para la mitad superior
        private PriorityQueue<int, int> mitadGrandeMinHeap;

        /// <summary>
        /// CONSTRUCTOR: Inicializa ambos heaps vacíos
        /// </summary>
        public MedianFinder()
        {
            mitadGrandeMinHeap = new PriorityQueue<int, int>();
            mitadPequenaMaxHeap = new PriorityQueue<int, int>();
        }

        /// <summary>
        /// ADDNUM - Agrega un número manteniendo el balance
        ///
        /// PASO A PASO:
        /// 1. Primero agregamos el número a la mitad pequeña (con priority negativo para max-heap)
        /// 2. Sacamos el máximo de la mitad pequeña y lo movemos a la mitad grande
        /// 3. Si la mitad grande quedó más grande, movemos uno de vuelta a la pequeña
        ///
        /// Esta técnica de "tres movimientos" asegura que:
        /// - Todos los números en mitadPequena son ≤ todos en mitadGrande
        /// - Los tamaños difieren por máximo 1
        /// </summary>
        public void AddNum(int nuevoNumero)
        {
            // PASO 1: Agregar a la mitad pequeña (priority negativo = max-heap)
            mitadPequenaMaxHeap.Enqueue(nuevoNumero, -nuevoNumero);

            // PASO 2: Mover el máximo de la pequeña a la grande
            // Esto ayuda a mantener el orden y balance
            int maximoDePequenos = mitadPequenaMaxHeap.Dequeue();
            mitadGrandeMinHeap.Enqueue(maximoDePequenos, maximoDePequenos);

            // PASO 3: Si la grande quedó más grande, mover uno de vuelta
            if (mitadPequenaMaxHeap.Count < mitadGrandeMinHeap.Count)
            {
                int minimoDeGrandes = mitadGrandeMinHeap.Dequeue();
                mitadPequenaMaxHeap.Enqueue(minimoDeGrandes, -minimoDeGrandes);
            }
        }

        /// <summary>
        /// FINDMEDIAN - Retorna la mediana actual
        ///
        /// LÓGICA:
        /// - Si los heaps tienen diferente tamaño → el elemento extra es la mediana
        /// - Si tienen el mismo tamaño → promedio de los dos elementos del medio
        ///
        /// COMPLEJIDAD: O(1) - solo accedemos a la cima de los heaps
        /// </summary>
        public double FindMedian()
        {
            // Si la mitad pequeña tiene más elementos, su máximo es la mediana
            if (mitadPequenaMaxHeap.Count > mitadGrandeMinHeap.Count)
            {
                return (double)mitadPequenaMaxHeap.Peek();
            }

            // Si tienen igual cantidad, promediamos los dos del medio
            return (mitadPequenaMaxHeap.Peek() + mitadGrandeMinHeap.Peek()) / 2.0;
        }

    }




    #endregion

    #region longCommonPrefix

    /// <summary>
    /// CLASE NODOTRIE - Nodo del Trie (Árbol de Prefijos)
    ///
    /// CONCEPTO: Un Trie es un árbol donde cada ruta desde la raíz representa un prefijo
    ///
    /// ESTRUCTURA:
    /// - Hijos: Diccionario que mapea cada carácter a su nodo hijo
    /// - ConteoDePalabras: Cuántas palabras pasan por este nodo
    ///
    /// EJEMPLO: Para "cat" y "car":
    ///     raiz
    ///      |
    ///      c
    ///      |
    ///      a
    ///    /   \
    ///   t     r
    ///  (1)   (1)
    /// </summary>
    public class NodoTrie
    {
        // Cada carácter lleva a otro nodo
        public Dictionary<char, NodoTrie> Hijos = new Dictionary<char, NodoTrie>();
        // Contador de cuántas palabras tienen este prefijo
        public int ConteoDePalabras = 0;
    }

    /// <summary>
    /// LONGESTCOMMONPREFIX - Encuentra el prefijo común más largo para cada palabra excluyéndose a sí misma
    ///
    /// PROBLEMA: Para cada palabra, encontrar el prefijo común más largo con otras k-1 palabras
    ///
    /// ESTRATEGIA:
    /// 1. Construir un Trie con todas las palabras
    /// 2. Para cada palabra:
    ///    a. Temporalmente eliminarla del Trie (-1)
    ///    b. Buscar la profundidad máxima con conteo >= k
    ///    c. Restaurarla en el Trie (+1)
    ///
    /// COMPLEJIDAD: O(n * m) donde n = cantidad de palabras, m = longitud promedio
    /// </summary>
    public static int[] longesCommonPrefix(string[] palabras, int k)
    {
        int cantidadDePalabras = palabras.Length;
        int[] resultados = new int[cantidadDePalabras];

        // Caso base: no hay suficientes palabras
        if (cantidadDePalabras - 1 < k)
        {
            return resultados;
        }

        // PASO 1: Construir el Trie con todas las palabras
        NodoTrie raiz = new NodoTrie();

        foreach (string palabra in palabras)
        {
            ActualizarTrie(raiz, palabra, 1);
        }

        // PASO 2: Para cada palabra, excluirla y buscar el prefijo común más largo
        for (int i = 0; i < cantidadDePalabras; i++)
        {
            // Excluir la palabra actual (-1)
            ActualizarTrie(raiz, palabras[i], -1);

            // Buscar la profundidad máxima donde al menos k palabras comparten el prefijo
            resultados[i] = BuscarProfundidadMaxima(raiz, k, 0);

            // Restaurar la palabra (+1)
            ActualizarTrie(raiz, palabras[i], 1);
        }

        return resultados;
    }

    /// <summary>
    /// BUSCARPROFUNDIDADMAXIMA - DFS para encontrar el prefijo común más largo
    ///
    /// LÓGICA:
    /// - Recorrer el Trie en profundidad (DFS)
    /// - Solo seguir por hijos que tengan al menos k palabras
    /// - Retornar la profundidad máxima alcanzada
    ///
    /// COMPLEJIDAD: O(m * 26) en el peor caso, donde m es la longitud de la palabra
    /// </summary>
    private static int BuscarProfundidadMaxima(NodoTrie nodo, int k, int profundidadActual)
    {
        int maximoEncontrado = profundidadActual;

        // Recorrer todos los hijos del nodo actual
        foreach (var hijo in nodo.Hijos.Values)
        {
            // Solo continuamos si al menos k palabras comparten este prefijo
            if (hijo.ConteoDePalabras >= k)
            {
                // Llamada recursiva: explorar más profundo
                maximoEncontrado = Math.Max(maximoEncontrado, BuscarProfundidadMaxima(hijo, k, profundidadActual + 1));
            }
        }

        return maximoEncontrado;
    }

    /// <summary>
    /// ACTUALIZARTRIE - Inserta o elimina una palabra del Trie
    ///
    /// PARÁMETRO cambio:
    /// - +1: Insertar la palabra (incrementar contadores)
    /// - -1: Eliminar la palabra (decrementar contadores)
    ///
    /// PROCESO:
    /// 1. Crear nodos si no existen
    /// 2. Incrementar/decrementar el contador en cada nivel
    ///
    /// COMPLEJIDAD: O(m) donde m es la longitud de la palabra
    /// </summary>
    private static void ActualizarTrie(NodoTrie nodo, string palabra, int cambio)
    {
        NodoTrie actual = nodo;

        // Recorrer cada carácter de la palabra
        foreach (char lentra in palabra)
        {
            // Crear el nodo si no existe
            if (!actual.Hijos.ContainsKey(lentra))
            {
                actual.Hijos[lentra] = new NodoTrie();
            }

            // Moverse al siguiente nodo
            actual = actual.Hijos[lentra];

            // Actualizar el contador de palabras en este nodo
            actual.ConteoDePalabras += cambio;
        }
    }

    #endregion

    #region countAnagrams

    /// <summary>
    /// COUNTANAGRAMS - Cuenta todos los anagramas posibles en una frase
    ///
    /// PROBLEMA: Dada una frase, contar cuántas formas diferentes de reordenar cada palabra existen
    ///
    /// EJEMPLO: "too hot"
    /// - "too" tiene 3 anagramas: "too", "oto", "oot"
    /// - "hot" tiene 6 anagramas: "hot", "hto", "oht", "oth", "tho", "toh"
    /// - Total: 3 * 6 = 18
    ///
    /// FÓRMULA: n! / (a! * b! * c! * ...)
    /// donde n = longitud, a,b,c = frecuencias de letras repetidas
    /// </summary>
    private const long MODULO = 1_000_000_007;

    public static int countAnagrams(string fraseOriginal)
    {
        // Dividir la frase en palabras individuales
        string[] palabras = fraseOriginal.Split(' ');
        long resultadoTotal = 1;

        // Pre-calcular factoriales hasta 100,000
        long[] factoriales = calcularFactoriales(100000);

        // Para cada palabra, calcular sus anagramas únicos
        foreach (string palabra in palabras)
        {
            long anagramasDeEstaPalabra = calcularPermutacionesUnicas(palabra, factoriales);

            // Multiplicar por el resultado total (usemos multiplicación modular)
            resultadoTotal = (resultadoTotal * anagramasDeEstaPalabra) % MODULO;
        }

        return (int)resultadoTotal;
    }

    /// <summary>
    /// CALCULARFACTORIALES - Pre-calcula factoriales con módulo
    ///
    /// PRE-CÁLCULO: factoriales[i] = i! % MODULO
    ///
    /// VENTAJA: Evita recalcular factoriales múltiples veces
    ///
    /// COMPLEJIDAD: O(n) para calcular todos los factoriales hasta n
    /// </summary>
    private static long[] calcularFactoriales(int limite)
    {
        long[] fact = new long[limite + 1];
        fact[0] = 1; // 0! = 1

        // Calcular factorial iterativamente: i! = (i-1)! * i
        for (int i = 1; i <= limite; i++)
        {
            fact[i] = (fact[i - 1] * i) % MODULO;
        }

        return fact;
    }

    /// <summary>
    /// CALCULARPERMUTACIONESUNICAS - Calcula anagramas únicos de una palabra
    ///
    /// FÓRMULA: n! / (f1! * f2! * ... * fk!)
    /// donde:
    /// - n = longitud de la palabra
    /// - f1, f2, ..., fk = frecuencias de letras repetidas
    ///
    /// EJEMPLO: "book"
    /// - 4! / 2! = 24 / 2 = 12 anagramas
    ///
    /// COMPLEJIDAD: O(n + 26) = O(n) donde n es la longitud de la palabra
    /// </summary>
    private static long calcularPermutacionesUnicas(string palabra, long[] factoriales)
    {
        int longitud = palabra.Length;

        // Contar frecuencia de cada letra (solo minúsculas a-z)
        int[] frecuenciaDeLetras = new int[26];
        foreach (char letra in palabra)
        {
            frecuenciaDeLetras[letra - 'a']++;
        }

        // Numerador: n! (total de permutaciones sin repetición)
        long numerador = factoriales[longitud];

        // Denominador: producto de factoriales de frecuencias
        long denominador = 1;
        foreach (int cuenta in frecuenciaDeLetras)
        {
            if (cuenta > 1)
            {
                denominador = (denominador * factoriales[cuenta]) % MODULO;
            }
        }

        // Retornar: numerador / denominador (usando inverso modular)
        return (numerador * calcularInversoModular(denominador)) % MODULO;
    }

    /// <summary>
    /// CALCULARINVERSOMODULAR - Calcula el inverso modular usando Fermat
    ///
    /// TEOREMA DE FERMAT: a^(p-1) ≡ 1 (mod p) para p primo
    /// Por lo tanto: a^(-1) ≡ a^(p-2) (mod p)
    ///
    /// USO: División en aritmética modular
    ///
    /// COMPLEJIDAD: O(log p) con exponenciación rápida
    /// </summary>
    private static long calcularInversoModular(long numero)
    {
        return exponenciacionRapida(numero, MODULO - 2);
    }

    /// <summary>
    /// EXPONENCIACIÓNRAPIDA - Calcula base^exponente eficientemente
    ///
    /// MÉTODO: Exponenciación binaria
    /// - Si exponente es par: (base^(n/2))^2
    /// - Si exponente es impar: base * base^(n-1)
    ///
    /// COMPLEJIDAD: O(log exponente) en lugar de O(exponente)
    ///
    /// EJEMPLO: 3^13
    /// = 3 * 3^12 = 3 * (3^6)^2 = 3 * ((3^3)^2)^2 = ...
    /// </summary>
    private static long exponenciacionRapida(long baseNum, long exponente)
    {
        long resultado = 1;
        baseNum %= MODULO; // Reducir base módulo MODULO

        // Mientras haya exponente
        while (exponente > 0)
        {
            // Si exponente es impar, multiplicar resultado por base
            if (exponente % 2 == 1)
            {
                resultado = (resultado * baseNum) % MODULO;
            }

            // Cuadrar la base
            baseNum = (baseNum * baseNum) % MODULO;

            // Dividir exponente por 2
            exponente /= 2;
        }

        return resultado;
    }


    #endregion

    #region semiPalindromes

    /// <summary>
    /// MINIMUMCHANGESSEMIPALINDROMES - Convierte string en k semi-palíndromos con mínimo cambios
    ///
    /// PROBLEMA: Dividir el string en k partes, cada una debe ser un semi-palíndromo
    ///
    /// SEMI-PALÍNDROMO: String que es palíndromo cuando leemos caracteres con un salto fijo d
    /// EJEMPLO: "abcabc" con d=3 → leemos a[0], a[3], a[1], a[4], a[2], a[5] → "aabbcc"
    ///
    /// ESTRATEGIA:
    /// 1. PRE-CÁLCULO: Calcular costo de convertir cada substring en semi-palíndromo
    /// 2. PROGRAMACIÓN DINÁMICA: Encontrar partición óptima
    ///
    /// COMPLEJIDAD: O(n^3 * sqrt(n)) para pre-cálculo + O(n^2 * k) para DP
    /// </summary>
    public static int minimumChangesSemiPalindromes(string s, int k)
    {
        int n = s.Length;

        // PASO 1: PRE-CÁLCULO DE COSTOS
        // cost[i, j] = cambios mínimos para hacer s[i..j] un semi-palíndromo
        int[,] cost = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                // Calcular costo mínimo para este substring
                cost[i, j] = getMinChanges(s, i, j);
            }
        }

        // PASO 2: PROGRAMACIÓN DINÁMICA
        // dp[i, j] = costo mínimo de dividir primeros i caracteres en j grupos
        int[,] dp = new int[n + 1, k + 1];

        // Inicializar con infinito
        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                dp[i, j] = 1000000;
            }
        }

        // CASO BASE: 0 caracteres en 0 grupos = 0 cambios
        dp[0, 0] = 0;

        // LLENAR TABLA DP
        for (int j = 1; j <= k; j++)
        {
            for (int i = j; i <= n; i++)
            {
                // Probar todos los puntos posibles para el último corte
                for (int prev = j - 1; prev < i; prev++)
                {
                    // dp[prev, j-1] = costo de dividir primeros 'prev' caracteres en j-1 grupos
                    // cost[prev, i-1] = costo de hacer s[prev..i-1] semi-palíndromo
                    dp[i, j] = Math.Min(dp[i, j], dp[prev, j - 1] + cost[prev, i - 1]);
                }
            }
        }

        return dp[n, k];

    }

    /// <summary>
    /// GETMINCHANGES - Encuentra el divisor óptimo para el substring
    ///
    /// LÓGICA: Probar todos los divisores de la longitud del substring
    ///
    /// OPTIMIZACIÓN: Solo probamos hasta sqrt(len) y obtenemos pares de divisores
    /// EJEMPLO: len=12 → divisores: 1,2,3,4,6,12
    ///
    /// COMPLEJIDAD: O(sqrt(len) * len)
    /// </summary>
    private static int getMinChanges(string s, int start, int end)
    {
        int len = end - start + 1;
        int minRes = len; // Peor caso: cambiar todos los caracteres

        // Probar todos los posibles divisores hasta sqrt(len)
        for (int d = 1; d * d <= len; d++)
        {
            if (len % d == 0) // Si d es divisor
            {
                // Probar divisor d
                if (d < len)
                {
                    minRes = Math.Min(minRes, calculate(s, start, end, d));
                }

                // Probar divisor complementario len/d
                int d2 = len / d;
                if (d2 < len && d2 != d)
                {
                    minRes = Math.Min(minRes, calculate(s, start, end, d2));
                }
            }
        }

        return minRes;
    }

    /// <summary>
    /// CALCULATE - Cuenta cambios necesarios para semi-palíndromo con divisor d
    ///
    /// ESTRATEGIA DE DOS PUNTEROS:
    /// - Dividir string en grupos de tamaño d
    /// - Cada grupo debe ser palíndromo
    /// - Usar dos punteros para cada grupo
    ///
    /// EJEMPLO: s="abcabc", start=0, end=5, d=3
    /// - Grupo 0: indices 0,3 → comparar s[0] con s[3]
    /// - Grupo 1: indices 1,4 → comparar s[1] con s[4]
    /// - Grupo 2: indices 2,5 → comparar s[2] con s[5]
    ///
    /// COMPLEJIDAD: O(len/d * d) = O(len)
    /// </summary>
    private static int calculate(string s, int start, int end, int d)
    {
        int changes = 0;
        int len = end - start + 1;

        // Para cada grupo (hay d grupos)
        for (int offset = 0; offset < d; offset++)
        {
            // Puntero izquierdo: primer elemento del grupo
            int left = start + offset;

            // Puntero derecho: último elemento del grupo
            // fórmula: start + (cantidad_elementos - 1) * d + offset
            int right = start + (len / d - 1) * d + offset;

            // Mover punteros hacia el centro
            while (left < right)
            {
                // Si caracteres son diferentes, necesitamos un cambio
                if (s[left] != s[right])
                {
                    changes++;
                }

                // Mover punteros con salto d
                left += d;
                right -= d;

            }
        }

        return changes;
    }
    #endregion
}
