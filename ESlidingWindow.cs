/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS DE VENTANA DESLIZANTE (SLIDING WINDOW)
/// Contiene implementaciones de algoritmos que usan la técnica de ventana deslizante
/// </summary>
public static class ESlidingWindow
{
    /// <summary>
    /// MAXPROFIT - Máxima ganancia en trading de acciones con k transacciones
    ///
    /// PROBLEMA: Dado un array de precios diarios y un máximo de transacciones permitidas,
    /// encontrar la máxima ganancia posible.
    ///
    /// DEFINICIÓN: Una transacción = comprar + vender
    /// No puedes tener múltiples transacciones simultáneas (debes vender antes de comprar otra vez)
    ///
    /// EJEMPLO: precios = [3, 2, 6, 5, 0, 3], k = 2
    /// - Comprar en 2, vender en 6 → ganancia 4
    /// - Comprar en 0, vender en 3 → ganancia 3
    /// - Total: 7
    ///
    /// ESTRATEGIA - PROGRAMACIÓN DINÁMICA:
    /// Para cada precio, mantenemos dos arrays:
    /// - costoTrasComprar[t] = máximo beneficio después de t compras
    /// - gananciaTrasVender[t] = máximo beneficio después de t ventas
    ///
    /// OPTIMIZACIÓN: Si k >= n/2, podemos hacer transacciones ilimitadas
    /// (comprar y vender cada vez que el precio suba)
    ///
    /// COMPLEJIDAD: O(k * n) tiempo, O(k) espacio
    /// </summary>
    public static int maxProfit(int maxTransacciones, int[] preciosDiarios)
    {
        int numeroDias = preciosDiarios.Length;

        // Caso base: sin días o sin transacciones
        if (numeroDias == 0 || maxTransacciones == 0)
        {
            return 0;
        }

        // OPTIMIZACIÓN: Si podemos hacer transacciones ilimitadas
        // (k >= n/2 significa que podemos hacer una transacción cada 2 días)
        if (maxTransacciones >= numeroDias / 2)
        {
            int gananciaTotal = 0;

            // Comprar y vender cada vez que el precio suba
            for (int i = 1; i < preciosDiarios.Length; i++)
            {
                if (preciosDiarios[i] > preciosDiarios[i - 1])
                {
                    gananciaTotal += preciosDiarios[i] - preciosDiarios[i - 1];
                }
            }

            return gananciaTotal;
        }

        // PASO 1: Inicializar arrays de DP
        int[] costoTrasComprar = new int[maxTransacciones + 1];
        int[] gananciaTrasVender = new int[maxTransacciones + 1];

        for (int t = 0; t <= maxTransacciones; t++)
        {
            costoTrasComprar[t] = int.MinValue; // Inicialmente no podemos comprar
            gananciaTrasVender[t] = 0; // Inicialmente sin ganancia
        }

        // PASO 2: Procesar cada día
        foreach (int precioHoy in preciosDiarios)
        {
            // Para cada número posible de transacciones
            for (int t = 1; t <= maxTransacciones; t++)
            {
                // Actualizar costo tras comprar: max(comprar antes, comprar hoy)
                // Comprar hoy = gananciaTrasVender[t-1] - precioHoy
                costoTrasComprar[t] = Math.Max(costoTrasComprar[t], gananciaTrasVender[t - 1] - precioHoy);

                // Actualizar ganancia tras vender: max(vender antes, vender hoy)
                // Vender hoy = costoTrasComprar[t] + precioHoy
                gananciaTrasVender[t] = Math.Max(gananciaTrasVender[t], costoTrasComprar[t] + precioHoy);
            }
        }

        return gananciaTrasVender[maxTransacciones];
    }

    /// <summary>
    /// MAXSUBARRAY - Encuentra el subarray con la suma máxima (Algoritmo de Kadane)
    ///
    /// PROBLEMA: Dado un array de números (positivos y negativos), encontrar
    /// el subarray contiguo con la mayor suma posible.
    ///
    /// EJEMPLO: [-2, 1, -3, 4, -1, 2, 1, -5, 4]
    /// - El subarray [4, -1, 2, 1] tiene la suma máxima: 6
    ///
    /// ESTRATEGIA - ALGORITMO DE KADANE:
    /// - currentSum: suma del subarray actual
    /// - maxSum: suma máxima encontrada hasta ahora
    /// - Para cada elemento: max(extender subarray actual, empezar nuevo subarray)
    ///
    /// INTUICIÓN:
    /// - Si currentSum + nums[i] < nums[i], mejor empezar un nuevo subarray desde i
    /// - Si currentSum es negativo, es mejor descartarlo y empezar de cero
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    /// </summary>
    public static int maxSubArray(int[] nums)
    {
        // Inicializar con el primer elemento
        int currentSum = nums[0];
        int maxSum = nums[0];

        // NOTA: El bucle debería empezar desde i = 1, no desde 0
        for (int i = 0; i < nums.Length; i++)
        {
            // Decisión: ¿extender el subarray actual o empezar uno nuevo?
            // max(nums[i], currentSum + nums[i])
            // - nums[i]: empezar nuevo subarray desde este elemento
            // - currentSum + nums[i]: extender el subarray actual
            currentSum = Math.Max(nums[i], currentSum + nums[i]);

            // Actualizar la suma máxima global
            maxSum = Math.Max(maxSum, currentSum);
        }

        return maxSum;
    }


    /// <summary>
    /// MINWINDOWSUBSTRING - Encuentra la ventana mínima que contiene todos los caracteres
    ///
    /// PROBLEMA: Dadas dos strings s y t, encontrar la ventana más pequeña en s
    /// que contiene todos los caracteres de t.
    ///
    /// EJEMPLO: s = "ADOBECODEBANC", t = "ABC"
    /// - La ventana mínima es "BANC" (longitud 4)
    ///
    /// ESTRATEGIA - VENTANA DESLIZANTE:
    /// 1. Expandir la ventana moviendo 'right' hasta tener todos los caracteres
    /// 2. Contraer la ventana moviendo 'left' para minimizar
    /// 3. Repetir hasta recorrer toda la string
    ///
    /// VARIABLES CLAVE:
    /// - required: cantidad de caracteres únicos que necesitamos
    /// - formed: cantidad de caracteres únicos que tenemos con la frecuencia correcta
    /// - formed == required significa que tenemos una ventana válida
    ///
    /// COMPLEJIDAD: O(|s| + |t|) tiempo, O(|s| + |t|) espacio
    /// </summary>
    public static string minWindowSubstring(string s = "ADOBECODEBANC", string t = "ABC")
    {
        // Caso base
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t))
        {
            return "";
        }

        // PASO 1: Construir diccionario de frecuencias objetivo
        Dictionary<char, int> targetCounts = new Dictionary<char, int>();
        foreach (char c in t)
        {
            targetCounts[c] = targetCounts.GetValueOrDefault(c, 0) + 1;
        }

        // PASO 2: Inicializar variables de la ventana deslizante
        Dictionary<char, int> windowCounts = new Dictionary<char, int>();
        int left = 0; // Puntero izquierdo de la ventana
        int right = 0; // Puntero derecho de la ventana
        int required = targetCounts.Count; // Caracteres únicos requeridos
        int formed = 0; // Caracteres únicos con frecuencia correcta

        // ans[0] = longitud mínima, ans[1] = inicio, ans[2] = fin
        int[] ans = { -1, 0, 0 };

        // PASO 3: Expandir ventana con el puntero derecho
        while (right < s.Length)
        {
            // Agregar carácter actual a la ventana
            char c = s[right];
            windowCounts[c] = windowCounts.GetValueOrDefault(c, 0) + 1;

            // Verificar si este carácter cumple con la frecuencia requerida
            if (targetCounts.ContainsKey(c) && windowCounts[c] == targetCounts[c])
            {
                formed++;
            }

            // PASO 4: Contraer ventana con el puntero izquierdo
            // Cuando tenemos una ventana válida, intentamos minimizarla
            while (left <= right && formed == required)
            {
                c = s[left];

                // Actualizar respuesta si esta ventana es más pequeña
                if (ans[0] == -1 || (right - left + 1) < ans[0])
                {
                    ans[0] = right - left + 1;
                    ans[1] = left;
                    ans[2] = right;
                }

                // Remover carácter de la ventana
                windowCounts[c]--;

                // Si ya no cumple con la frecuencia requerida
                if (targetCounts.ContainsKey(c) && windowCounts[c] < targetCounts[c])
                {
                    formed--;
                }

                // Mover puntero izquierdo para contraer ventana
                left++;
            }

            // Expandir ventana moviendo puntero derecho
            right++;
        }

        // Retornar la ventana mínima encontrada
        return ans[0] == -1 ? "" : s.Substring(ans[1], ans[0]);
    }

    /// <summary>
    /// FINDSUBSTRING - Encuentra todos los índices de inicio donde una concatenación
    /// de todas las palabras aparece en s
    ///
    /// PROBLEMA: Dado un string s y un array de palabras (todas del mismo largo),
    /// encontrar todos los índices de inicio en s donde una concatenación de cada
    /// palabra exactamente una vez forma un substring de s.
    ///
    /// EJEMPLO: s = "barfoothefoobarman", words = ["foo", "bar"]
    /// - En índice 0: "barfoo" contiene "foo" y "bar"
    /// - En índice 9: "foobar" contiene "foo" y "bar"
    /// - Resultado: [0, 9]
    ///
    /// ESTRATEGIA - VENTANA DESLIZANTE MÚLTIPLE:
    /// Como las palabras tienen el mismo largo, probamos wordLen ventanas diferentes:
    /// - Ventana 1: empieza en índice 0
    /// - Ventana 2: empieza en índice 1
    /// - ...
    /// - Ventana wordLen: empieza en índice wordLen-1
    ///
    /// COMPLEJIDAD: O(wordLen * n) tiempo, O(n) espacio
    /// </summary>
    public static IList<int> findSubstring(string s, string[] words)
    {
        List<int> result = new List<int>();

        // Caso base
        if (s.Length == 0 || words.Length == 0)
        {
            return result;
        }

        int wordLen = words[0].Length; // Todas las palabras tienen el mismo largo
        int wordCount = words.Length; // Cantidad de palabras

        // PASO 1: Construir diccionario de frecuencias de palabras
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (string w in words)
        {
            counts[w] = counts.GetValueOrDefault(w, 0) + 1;
        }

        // PASO 2: Probar wordLen ventanas deslizantes diferentes
        for (int i = 0; i < wordLen; i++)
        {
            int left = i; // Puntero izquierdo de la ventana
            int right = i; // Puntero derecho de la ventana
            int currentCount = 0; // Contador de palabras válidas en ventana actual

            // Diccionario para rastrear palabras en la ventana actual
            Dictionary<string, int> window = new Dictionary<string, int>();

            // Expandir ventana
            while (right + wordLen <= s.Length)
            {
                // Extraer siguiente palabra del string
                string word = s.Substring(right, wordLen);
                right += wordLen;

                // Verificar si es una palabra válida
                if (counts.ContainsKey(word))
                {
                    window[word] = window.GetValueOrDefault(word, 0) + 1;
                    currentCount++;

                    // Si tenemos demasiadas ocurrencias de esta palabra,
                    // contraer ventana desde la izquierda
                    while (window[word] > counts[word])
                    {
                        string leftWord = s.Substring(left, wordLen);
                        window[leftWord]--;
                        currentCount--;
                        left += wordLen;
                    }

                    // Si tenemos todas las palabras necesarias
                    if (currentCount == wordCount)
                    {
                        result.Add(left);
                    }
                }
                else
                {
                    // Palabra inválida, resetear ventana
                    window.Clear();
                    currentCount = 0;
                    left = right;
                }
            }
        }
        return result;
    }

}
