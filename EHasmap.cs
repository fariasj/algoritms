public static class EHashmap
{
    public static int longestConsecutive(int[] nums)
    {
       int cantidadDeNumeros = nums.Length;

       if(cantidadDeNumeros == 0)
        {
            return cantidadDeNumeros;
        }

        HashSet<int> conjuntoDeNumeros = new HashSet<int>(nums);
        int rachaMaxima = 0;

        foreach(int numero in conjuntoDeNumeros)
        {
            if(!conjuntoDeNumeros.Contains(numero - 1))
            {
                int numeroActual = numero;
                int rachaActual = 1;

                while(conjuntoDeNumeros.Contains(numeroActual + 1))
                {
                    numeroActual++;
                    rachaActual++;
                }

                rachaMaxima = Math.Max(rachaMaxima, rachaActual);
            }
        }

        return rachaMaxima;
    
    }

    public static IList<IList<int>> fourSum(int[] numeros, int objetivo)
    {
        IList<IList<int>> resultados = new List<IList<int>>();
        int n = numeros.Length;

        // Caso base: se necesitan al menos 4 números
        if (n < 4) return resultados;

        // Ordenamiento necesario para los Dos Punteros y la Poda
        Array.Sort(numeros);

        for (int i = 0; i < n - 3; i++)
        {
            // 1. SALTO DE DUPLICADOS (Primer Nivel)
            if (i > 0 && numeros[i] == numeros[i - 1]) continue;

            // 2. PODA POR EXCESO: Si los 4 más pequeños ya superan el objetivo, 
            // no hay forma de encontrar más soluciones adelante.
            if ((long)numeros[i] + numeros[i + 1] + numeros[i + 2] + numeros[i + 3] > objetivo) break;

            // 3. PODA POR DEFECTO: Si el actual + los 3 más grandes NO alcanzan el objetivo,
            // este 'i' es muy pequeño, saltamos al siguiente.
            if ((long)numeros[i] + numeros[n - 3] + numeros[n - 2] + numeros[n - 1] < objetivo) continue;

            for (int j = i + 1; j < n - 2; j++)
            {
                // 4. SALTO DE DUPLICADOS (Segundo Nivel)
                if (j > i + 1 && numeros[j] == numeros[j - 1]) continue;

                // 5. PODA LOCAL: Aplicamos la misma lógica para el segundo número
                if ((long)numeros[i] + numeros[j] + numeros[j + 1] + numeros[j + 2] > objetivo) break;
                if ((long)numeros[i] + numeros[j] + numeros[n - 2] + numeros[n - 1] < objetivo) continue;

                int k = j + 1; // Puntero Izquierdo
                int l = n - 1; // Puntero Derecho

                while (k < l)
                {
                    // Usamos 'long' para evitar desbordamiento en la suma
                    long sumaActual = (long)numeros[i] + numeros[j] + numeros[k] + numeros[l];

                    if (sumaActual == objetivo)
                    {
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

    public static IList<IList<string>> groupAnagrams(string[] listaDePalabras)
    {
        Dictionary<string, List<string>> gruposDeAnagramas = new Dictionary<string, List<string>>();

        foreach (string palabraOriginal in listaDePalabras)
        {
            char[] caracteres = palabraOriginal.ToCharArray();
            Array.Sort(caracteres);

            string palabraFirmada = new string(caracteres);

            if (!gruposDeAnagramas.ContainsKey(palabraFirmada))
            {
                gruposDeAnagramas[palabraFirmada] = new List<string>();
            }

            gruposDeAnagramas[palabraFirmada].Add(palabraOriginal);
        }

        return gruposDeAnagramas.Values.Cast<IList<string>>().ToList();

    }

    public static bool numberHappy(int numeroInicial = 19)
    {
        HashSet<int> numerosVisitados = new HashSet<int>();

        while (numeroInicial != 1 && !numerosVisitados.Contains(numeroInicial))
        {
            numerosVisitados.Add(numeroInicial);

            numeroInicial = getNextSum(numeroInicial);
        }

        return numeroInicial == 1;
    }

    private static int getNextSum(int number)
    {
        int sumaTotal = 0;

        while (number > 0)
        {
            int ultimoDigito = number % 10;
            sumaTotal += ultimoDigito * ultimoDigito;

            number = number / 10;
        }

        return sumaTotal;
    }

}