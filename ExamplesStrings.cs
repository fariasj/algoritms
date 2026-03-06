using System.Data;
using System.Globalization;
using System.Runtime.ExceptionServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Principal;
using System.Threading.Channels;

public class ExamplesStrings
{
    public static int minChanges(string s, int k)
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

    // Función para calcular cuántos cambios necesita un pedazo para ser semi-palíndromo
    private static int getMinChanges(string subString)
    {
        int m = subString.Length;
        int minRes = m;

        //Probar todos los divisores de d (desde 1 hasta m-1);
        for (int d = 1; d < m; d++)
        {
            if (m % d == 0)
            {
                int currentChanges = 0;

                for (int start = 0; start < d; start++)
                {
                    int left = start;
                    int right = m - d + start;


                    while (left < right)
                    {
                        if (subString[left] != subString[right])
                        {
                            currentChanges++;
                        }

                        left += d;
                        right -= d;
                    }
                }

                minRes = Math.Min(minRes, currentChanges);
            }
        }

        return minRes;
    }

}