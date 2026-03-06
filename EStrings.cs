using System.Globalization;

public static class EStrings
{
    #region findMedianFromDataStream

    public class MedianFinder
    {
        private PriorityQueue<int, int> mitadPequenaMaxHeap;
        private PriorityQueue<int, int> mitadGrandeMinHeap;

        public MedianFinder()
        {
            mitadGrandeMinHeap = new PriorityQueue<int, int>();
            mitadPequenaMaxHeap = new PriorityQueue<int, int>();
        }

        public void AddNum(int nuevoNumero)
        {
            mitadPequenaMaxHeap.Enqueue(nuevoNumero, -nuevoNumero);

            int maximoDePequenos = mitadPequenaMaxHeap.Dequeue();
            mitadGrandeMinHeap.Enqueue(maximoDePequenos, maximoDePequenos);

            if (mitadPequenaMaxHeap.Count < mitadGrandeMinHeap.Count)
            {
                int minimoDeGrandes = mitadGrandeMinHeap.Dequeue();
                mitadPequenaMaxHeap.Enqueue(minimoDeGrandes, -minimoDeGrandes);
            }
        }

        public double FindMedian()
        {
            if (mitadPequenaMaxHeap.Count > mitadGrandeMinHeap.Count)
            {
                return (double)mitadPequenaMaxHeap.Peek();
            }

            return (mitadPequenaMaxHeap.Peek() + mitadGrandeMinHeap.Peek()) / 2.0;
        }

    }




    #endregion

    #region longCommonPrefix
    public class NodoTrie
    {
        public Dictionary<char, NodoTrie> Hijos = new Dictionary<char, NodoTrie>();
        public int ConteoDePalabras = 0;
    }

    public static int[] longesCommonPrefix(string[] palabras, int k)
    {
        int cantidadDePalabras = palabras.Length;
        int[] resultados = new int[cantidadDePalabras];

        if (cantidadDePalabras - 1 < k)
        {
            return resultados;
        }

        NodoTrie raiz = new NodoTrie();

        foreach (string palabra in palabras)
        {
            ActualizarTrie(raiz, palabra, 1);
        }

        for (int i = 0; i < cantidadDePalabras; i++)
        {
            ActualizarTrie(raiz, palabras[i], -1);

            resultados[i] = BuscarProfundidadMaxima(raiz, k, 0);

            ActualizarTrie(raiz, palabras[i], 1);
        }

        return resultados;
    }

    private static int BuscarProfundidadMaxima(NodoTrie nodo, int k, int profundidadActual)
    {
        int maximoEncontrado = profundidadActual;

        foreach (var hijo in nodo.Hijos.Values)
        {
            if (hijo.ConteoDePalabras >= k)
            {
                maximoEncontrado = Math.Max(maximoEncontrado, BuscarProfundidadMaxima(hijo, k, profundidadActual + 1));
            }
        }

        return maximoEncontrado;
    }

    private static void ActualizarTrie(NodoTrie nodo, string palabra, int cambio)
    {
        NodoTrie actual = nodo;

        foreach (char lentra in palabra)
        {
            if (!actual.Hijos.ContainsKey(lentra))
            {
                actual.Hijos[lentra] = new NodoTrie();
            }

            actual = actual.Hijos[lentra];
            actual.ConteoDePalabras += cambio;
        }
    }

    #endregion

    #region countAnagrams

    private const long MODULO = 1_000_000_007;
    public static int countAnagrams(string fraseOriginal)
    {
        string[] palabras = fraseOriginal.Split(' ');
        long resultadoTotal = 1;

        long[] factoriales = calcularFactoriales(100000);

        foreach (string palabra in palabras)
        {
            long anagramasDeEstaPalabra = calcularPermutacionesUnicas(palabra, factoriales);

            resultadoTotal = (resultadoTotal * anagramasDeEstaPalabra) % MODULO;
        }

        return (int)resultadoTotal;
    }

    private static long[] calcularFactoriales(int limite)
    {
        long[] fact = new long[limite + 1];
        fact[0] = 1;

        for (int i = 1; i <= limite; i++)
        {
            fact[i] = (fact[i - 1] * i) % MODULO;
        }

        return fact;
    }

    private static long calcularPermutacionesUnicas(string palabra, long[] factoriales)
    {
        int longitud = palabra.Length;

        int[] frecuenciaDeLetras = new int[26];
        foreach (char letra in palabra)
        {
            frecuenciaDeLetras[letra - 'a']++;
        }

        long numerador = factoriales[longitud];

        long denominador = 1;
        foreach (int cuenta in frecuenciaDeLetras)
        {
            if (cuenta > 1)
            {
                denominador = (denominador * factoriales[cuenta]) % MODULO;
            }
        }

        return (numerador * calcularInversoModular(denominador)) % MODULO;
    }

    private static long calcularInversoModular(long numero)
    {
        return exponenciacionRapida(numero, MODULO - 2);
    }

    private static long exponenciacionRapida(long baseNum, long exponente)
    {
        long resultado = 1;
        baseNum %= MODULO;

        while (exponente > 0)
        {
            if (exponente % 2 == 1)
            {
                resultado = (resultado * baseNum) % MODULO;
            }

            baseNum = (baseNum * baseNum) % MODULO;
            exponente /= 2;
        }

        return resultado;
    }


    #endregion

    #region semiPalindromes
    public static int minimumChangesSemiPalindromes(string s, int k)
    {
        int n = s.Length;

        // 1. Precalcular el costo de hacer cada substring un semi-palindromo
        int[,] cost = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                //string subString = s.Substring(i, j - i + 1);
                cost[i, j] = getMinChanges(s, i, j);
            }
        }

        // 2. Programacion Dinamica
        int[,] dp = new int[n + 1, k + 1];

        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= k; j++)
            {
                dp[i, j] = 1000000;
            }
        }

        // 3. Caso base, 0 caracteres en 0 grupos cuestan 0 cambios;
        dp[0, 0] = 0;

        for (int j = 1; j <= k; j++)
        {
            for (int i = j; i <= n; i++)
            {
                for (int prev = j - 1; prev < i; prev++)
                {
                    dp[i, j] = Math.Min(dp[i, j], dp[prev, j - 1] + cost[prev, i - 1]);
                }
            }
        }

        return dp[n, k];

    }

    private static int getMinChanges(string s, int start, int end)
    {
        int len = end - start + 1;
        int minRes = len;

        for (int d = 1; d * d <= len; d++)
        {
            if (len % d == 0)
            {
                if (d < len)
                {
                    minRes = Math.Min(minRes, calculate(s, start, end, d));
                }

                int d2 = len / d;
                if (d2 < len && d2 != d)
                {
                    minRes = Math.Min(minRes, calculate(s, start, end, d2));
                }
            }
        }

        return minRes;
    }

    private static int calculate(string s, int start, int end, int d)
    {
        int changes = 0;
        int len = end - start + 1;

        for (int offset = 0; offset < d; offset++)
        {
            int left = start + offset;
            int right = start + (len / d - 1) * d + offset;

            while (left < right)
            {
                if (s[left] != s[right])
                {
                    changes++;
                }
                left += d;
                right -= d;

            }
        }

        return changes;
    }
    #endregion
}