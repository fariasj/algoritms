public static class EArray
{
    public static string reverseString(int k, string input)
    {
        var chars = input.ToCharArray();
        int totalLengh = chars.Length;

        for (int x = 0; x < totalLengh; x += 2 * k)
        {
            var y = x;
            var j = Math.Min(x + k - 1, totalLengh - 1);
            Console.WriteLine("y: " + y + "; x:" + x + "; k:" + k);

            while (y < j)
            {
                var temp = chars[y];
                chars[y] = chars[j];
                chars[j] = temp;

                y++;
                j--;
            }
        }

        return new string(chars);
    }

     public static int[] rotateArray(int[] initArray, int steps)
    {
        //initArray = [1, 2, 3, 4, 5, 6, 7];
        //result = [7, 2, 3, 4, 5, 6, 1];

        int n = initArray.Length;
        int[] result = new int[n];

        steps = steps % n;

        for (int i = 0; i < n; i++)
        {
            var newPosition = (i + steps) % n;
            result[newPosition] = initArray[i];
        }

        return result;
    }

    public static int[] runningSumArray(int[] initArray)
    {
        int totalLengh = initArray.Length;
        int[] sumArray = new int[totalLengh];

        for (int i = 0; i < totalLengh; i++)
        {
            if (i == 0)
            {
                sumArray[i] = initArray[i];
            }
            else
            {
                sumArray[i] = initArray[i] + sumArray[i - 1];
            }
        }

        return sumArray;

    }

    public static int[] mergeSortedArray(int[] arrayA, int m, int[] arrayB, int n)
    {
        int p1 = m - 1;
        int p2 = n - 1;
        int p = m + n - 1;

        while (p1 >= 0 && p2 >= 0)
        {
            if (arrayA[p1] > arrayB[p2])
            {
                arrayA[p] = arrayA[p1];
                p1--;
            }
            else
            {
                arrayA[p] = arrayB[p2];
                p2--;
            }

            p--;
        }

        while (p2 >= 0)
        {
            arrayA[p] = arrayB[p2];
            p2--;
            p--;
        }

        return arrayA;
    }
}

