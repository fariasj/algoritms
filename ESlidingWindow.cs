public static class ESlidingWindow
{
    public static int maxProfit(int maxTransacciones, int[] preciosDiarios)
    {
        int numeroDias = preciosDiarios.Length;

        if (numeroDias == 0 || maxTransacciones == 0)
        {
            return 0;
        }

        if (maxTransacciones >= numeroDias / 2)
        {
            int gananciaTotal = 0;

            for (int i = 1; i < preciosDiarios.Length; i++)
            {
                if (preciosDiarios[i] > preciosDiarios[i - 1])
                {
                    gananciaTotal += preciosDiarios[i] - preciosDiarios[i - 1];
                }
            }

            return gananciaTotal; //Falta complementar
        }

        int[] costoTrasComprar = new int[maxTransacciones + 1];
        int[] gananciaTrasVender = new int[maxTransacciones + 1];

        for (int t = 0; t <= maxTransacciones; t++)
        {
            costoTrasComprar[t] = int.MinValue;
            gananciaTrasVender[t] = 0;
        }

        foreach (int precioHoy in preciosDiarios)
        {
            for (int t = 1; t <= maxTransacciones; t++)
            {
                costoTrasComprar[t] = Math.Max(costoTrasComprar[t], gananciaTrasVender[t - 1] - precioHoy);
                gananciaTrasVender[t] = Math.Max(gananciaTrasVender[t], costoTrasComprar[t] + precioHoy);
            }
        }

        return gananciaTrasVender[maxTransacciones];

    }

    public static int maxSubArray(int[] nums)
    {
        int currentSum = nums[0];
        int maxSum = nums[0];

        for (int i = 0; i < nums.Length; i++)
        {
            currentSum = Math.Max(nums[i], currentSum + nums[i]);

            maxSum = Math.Max(maxSum, currentSum);
        }

        return maxSum;
    }


    public static string minWindowSubstring(string s = "ADOBECODEBANC", string t = "ABC")
    {
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t))
        {
            return "";
        }

        Dictionary<char, int> targetCounts = new Dictionary<char, int>();
        foreach (char c in t)
        {
            targetCounts[c] = targetCounts.GetValueOrDefault(c, 0) + 1;
        }

        Dictionary<char, int> windowCounts = new Dictionary<char, int>();
        int left = 0;
        int right = 0;
        int required = targetCounts.Count;
        int formed = 0;

        int[] ans = { -1, 0, 0 }; //Largo, Inicio, Fin

        while (right < s.Length)
        {
            char c = s[right];
            windowCounts[c] = windowCounts.GetValueOrDefault(c, 0) + 1;

            if (targetCounts.ContainsKey(c) && windowCounts[c] == targetCounts[c])
            {
                formed++;
            }

            while (left <= right && formed == required)
            {
                c = s[left];

                if (ans[0] == -1 || (right - left + 1) < ans[0])
                {
                    ans[0] = right - left + 1;
                    ans[1] = left;
                    ans[2] = right;
                }

                windowCounts[c]--;

                if (targetCounts.ContainsKey(c) && windowCounts[c] < targetCounts[c])
                {
                    formed--;
                }

                left++;
            }

            right++;
        }


        return ans[0] == -1 ? "" : s.Substring(ans[1], ans[0]);
    }

    public static IList<int> findSubstring(string s, string[] words)
    {
        List<int> result = new List<int>();

        if (s.Length == 0 || words.Length == 0)
        {
            return result;
        }

        int wordLen = words[0].Length;
        int wordCount = words.Length;

        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (string w in words)
        {
            counts[w] = counts.GetValueOrDefault(w, 0) + 1;
        }

        for (int i = 0; i < wordLen; i++)
        {
            int left = i;
            int right = i;
            int currentCount = 0;

            Dictionary<string, int> window = new Dictionary<string, int>();

            while (right + wordLen <= s.Length)
            {
                string word = s.Substring(right, wordLen);

                right += wordLen;

                if (counts.ContainsKey(word))
                {
                    window[word] = window.GetValueOrDefault(word, 0) + 1;
                    currentCount++;

                    while (window[word] > counts[word])
                    {
                        string leftWord = s.Substring(left, wordLen);
                        window[leftWord]--;
                        currentCount--;

                        left += wordLen;
                    }

                    if (currentCount == wordCount)
                    {
                        result.Add(left);
                    }
                }
                else
                {
                    window.Clear();
                    currentCount = 0;
                    left = right;
                }
            }

        }
        return result;
    }

}