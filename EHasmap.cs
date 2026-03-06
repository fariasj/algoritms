/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS CON HASHMAPS
/// Contiene implementaciones de algoritmos que utilizan tablas hash para optimización
/// </summary>
public static class EHashmap
{
    /// <summary>
    /// LONGESTCONSECUTIVE - Encuentra la secuencia de números consecutivos más larga
    ///
    /// PROBLEMA: Dado un array desordenado, encontrar la longitud de la secuencia
    /// de números consecutivos más larga.
    ///
    /// EJEMPLO: [100, 4, 200, 1, 3, 2]
    /// - La secuencia más larga es [1, 2, 3, 4] con longitud 4
    ///
    /// ESTRATEGIA:
    /// 1. Colocar todos los números en un HashSet para búsqueda O(1)
    /// 2. Para cada número, solo iniciar secuencia si es el inicio (num-1 no existe)
    /// 3. Expandir la secuencia buscando num+1, num+2, etc.
    ///
    /// OPTIMIZACIÓN: Solo iniciar secuencias desde números que son inicios
    /// Esto reduce la complejidad de O(n²) a O(n)
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(n) espacio
    /// </summary>
    public static int longestConsecutive(int[] nums)
    {
        int cantidadDeNumeros = nums.Length;

        // Caso base: array vacío
        if (cantidadDeNumeros == 0)
        {
            return cantidadDeNumeros;
        }

        // PASO 1: Crear HashSet para búsqueda O(1)
        HashSet<int> conjuntoDeNumeros = new HashSet<int>(nums);
        int rachaMaxima = 0;

        // PASO 2: Buscar secuencias consecutivas
        foreach (int numero in conjuntoDeNumeros)
        {
            // Solo iniciar si este número es el INICIO de una secuencia
            // Si numero-1 existe, entonces esta secuencia ya fue o será contada
            if (!conjuntoDeNumeros.Contains(numero - 1))
            {
                int numeroActual = numero;
                int rachaActual = 1;

                // Expandir la secuencia hacia adelante
                while (conjuntoDeNumeros.Contains(numeroActual + 1))
                {
                    numeroActual++;
                    rachaActual++;
                }

                // Actualizar racha máxima
                rachaMaxima = Math.Max(rachaMaxima, rachaActual);
            }
        }

        return rachaMaxima;
    }

    /// <summary>
    /// FOURSUM - Encuentra todos los cuartetos únicos que suman al objetivo
    ///
    /// PROBLEMA: Dado un array y un objetivo, encontrar todos los cuartetos únicos
    /// [a, b, c, d] tal que a + b + c + d = objetivo
    ///
    /// EJEMPLO: nums = [1, 0, -1, 0, -2, 2], objetivo = 0
    /// Resultado: [[-2, -1, 1, 2], [-2, 0, 0, 2], [-1, 0, 0, 1]]
    ///
    /// ESTRATEGIA:
    /// 1. Ordenar el array para usar dos punteros y evitar duplicados
    /// 2. Usar dos bucles anidados para los primeros dos números
    /// 3. Usar dos punteros para los últimos dos números
    /// 4. Aplicar técnicas de poda para optimizar
    ///
    /// TÉCNICAS DE PODA:
    /// - Salto de duplicados: evitar procesar el mismo número repetido
    /// - Poda por exceso: si los 4 más pequeños > objetivo, detener
    /// - Poda por defecto: si actual + 3 más grandes < objetivo, continuar
    ///
    /// COMPLEJIDAD: O(n³) tiempo, O(1) espacio extra (sin contar salida)
    /// </summary>
    public static IList<IList<int>> fourSum(int[] numeros, int objetivo)
    {
        IList<IList<int>> resultados = new List<IList<int>>();
        int n = numeros.Length;

        // Caso base: se necesitan al menos 4 números
        if (n < 4) return resultados;

        // PASO 1: Ordenar para dos punteros y poda
        Array.Sort(numeros);

        // PASO 2: Primer número del cuarteto
        for (int i = 0; i < n - 3; i++)
        {
            // 1. SALTO DE DUPLICADOS (Primer Nivel)
            // Si este número es igual al anterior, ya fue procesado
            if (i > 0 && numeros[i] == numeros[i - 1]) continue;

            // 2. PODA POR EXCESO: Si los 4 más pequeños ya superan el objetivo,
            // no hay forma de encontrar más soluciones adelante
            if ((long)numeros[i] + numeros[i + 1] + numeros[i + 2] + numeros[i + 3] > objetivo) break;

            // 3. PODA POR DEFECTO: Si el actual + los 3 más grandes NO alcanzan el objetivo,
            // este 'i' es muy pequeño, saltamos al siguiente
            if ((long)numeros[i] + numeros[n - 3] + numeros[n - 2] + numeros[n - 1] < objetivo) continue;

            // PASO 3: Segundo número del cuarteto
            for (int j = i + 1; j < n - 2; j++)
            {
                // 4. SALTO DE DUPLICADOS (Segundo Nivel)
                if (j > i + 1 && numeros[j] == numeros[j - 1]) continue;

                // 5. PODA LOCAL: Aplicamos la misma lógica para el segundo número
                if ((long)numeros[i] + numeros[j] + numeros[j + 1] + numeros[j + 2] > objetivo) break;
                if ((long)numeros[i] + numeros[j] + numeros[n - 2] + numeros[n - 1] < objetivo) continue;

                // PASO 4: Dos punteros para los últimos dos números
                int k = j + 1; // Puntero Izquierdo
                int l = n - 1; // Puntero Derecho

                while (k < l)
                {
                    // Usamos 'long' para evitar desbordamiento en la suma
                    long sumaActual = (long)numeros[i] + numeros[j] + numeros[k] + numeros[l];

                    if (sumaActual == objetivo)
                    {
                        // ¡Encontramos un cuarteto válido!
                        resultados.Add(new List<int> { numeros[i], numeros[j], numeros[k], numeros[l] });

                        // Movemos ambos punteros tras encontrar éxito
                        k++;
                        l--;

                        // 6. SALTO DE DUPLICADOS INTERNO: Limpiamos repetidos que quedaron atrás
                        while (k < l && numeros[k] == numeros[k - 1]) k++;
                        while (k < l && numeros[l] == numeros[l + 1]) l--;
                    }
                    else if (sumaActual < objetivo)
                    {
                        k++; // Necesitamos aumentar la suma
                    }
                    else
                    {
                        l--; // Necesitamos reducir la suma
                    }
                }
            }
        }
        return resultados;
    }

    /// <summary>
    /// GROUPANAGRAMS - Agrupa palabras que son anagramas entre sí
    ///
    /// PROBLEMA: Dado un array de palabras, agrupar los anagramas juntos.
    ///
    /// EJEMPLO: ["eat", "tea", "tan", "ate", "nat", "bat"]
    /// Resultado: [["eat", "tea", "ate"], ["tan", "nat"], ["bat"]]
    ///
    /// DEFINICIÓN: Dos palabras son anagramas si tienen las mismas letras
    /// en diferente orden. Todas los anagramas tienen la misma forma ordenada.
    ///
    /// ESTRATEGIA:
    /// 1. Para cada palabra, ordenar sus letras → crear una "firma"
    /// 2. Usar la firma como clave en un diccionario
    /// 3. Agrupar palabras con la misma firma
    ///
    /// COMPLEJIDAD: O(n * k log k) donde n = cantidad de palabras, k = longitud promedio
    /// - k log k por ordenar cada palabra
    /// </summary>
    public static IList<IList<string>> groupAnagrams(string[] listaDePalabras)
    {
        // Diccionario: firma ordenada → lista de palabras con esa firma
        Dictionary<string, List<string>> gruposDeAnagramas = new Dictionary<string, List<string>>();

        foreach (string palabraOriginal in listaDePalabras)
        {
            // PASO 1: Crear la "firma" de la palabra
            // Ordenamos las letras: "tea" → "aet", "eat" → "aet"
            char[] caracteres = palabraOriginal.ToCharArray();
            Array.Sort(caracteres);

            // Convertir el array ordenado de vuelta a string
            string palabraFirmada = new string(caracteres);

            // PASO 2: Agrupar por firma
            if (!gruposDeAnagramas.ContainsKey(palabraFirmada))
            {
                // Crear nueva lista para esta firma
                gruposDeAnagramas[palabraFirmada] = new List<string>();
            }

            // Agregar la palabra original a su grupo
            gruposDeAnagramas[palabraFirmada].Add(palabraOriginal);
        }

        // Retornar solo los grupos (valores del diccionario)
        return gruposDeAnagramas.Values.Cast<IList<string>>().ToList();
    }

    /// <summary>
    /// NUMBERHAPPY - Determina si un número es "feliz"
    ///
    /// DEFINICIÓN: Un número es feliz si, al repetidamente reemplazarlo por la suma
    /// de los cuadrados de sus dígitos, eventualmente llegamos a 1.
    ///
    /// EJEMPLO: 19 es feliz
    /// - 1² + 9² = 1 + 81 = 82
    /// - 8² + 2² = 64 + 4 = 68
    /// - 6² + 8² = 36 + 64 = 100
    /// - 1² + 0² + 0² = 1 ← ¡Llegamos a 1!
    ///
    /// EJEMPLO: 2 NO es feliz (entra en ciclo infinito)
    /// - 2 → 4 → 16 → 37 → 58 → 89 → 145 → 42 → 20 → 4 (ciclo)
    ///
    /// ESTRATEGIA:
    /// 1. Usar un HashSet para detectar ciclos
    /// 2. Calcular suma de cuadrados de dígitos
    /// 3. Si llegamos a 1 → feliz
    /// 4. Si detectamos un ciclo → no feliz
    ///
    /// COMPLEJIDAD: O(log n) por iteración, número limitado de iteraciones
    /// </summary>
    public static bool numberHappy(int numeroInicial = 19)
    {
        // HashSet para detectar ciclos (números que ya hemos visto)
        HashSet<int> numerosVisitados = new HashSet<int>();

        // Continuar hasta llegar a 1 o detectar un ciclo
        while (numeroInicial != 1 && !numerosVisitados.Contains(numeroInicial))
        {
            // Marcar este número como visitado
            numerosVisitados.Add(numeroInicial);

            // Calcular siguiente número en la secuencia
            numeroInicial = getNextSum(numeroInicial);
        }

        // Si llegamos a 1, el número es feliz
        return numeroInicial == 1;
    }

    /// <summary>
    /// GETNEXTSUM - Calcula la suma de los cuadrados de los dígitos
    ///
    /// EJEMPLO: 19
    /// - 19 % 10 = 9 → 9² = 81
    /// - 19 / 10 = 1
    /// - 1 % 10 = 1 → 1² = 1
    /// - Total: 81 + 1 = 82
    ///
    /// COMPLEJIDAD: O(log n) donde n es el número (cantidad de dígitos)
    /// </summary>
    private static int getNextSum(int number)
    {
        int sumaTotal = 0;

        // Procesar cada dígito
        while (number > 0)
        {
            // Obtener el último dígito usando módulo
            int ultimoDigito = number % 10;

            // Agregar el cuadrado del dígito a la suma
            sumaTotal += ultimoDigito * ultimoDigito;

            // Eliminar el último dígito usando división entera
            number = number / 10;
        }

        return sumaTotal;
    }
}
