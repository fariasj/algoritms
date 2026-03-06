using System.ComponentModel;
using System.Xml.Schema;

public class MajorityChecker
{
    private Dictionary<int, List<int>> indices;
    private int[] arr;
    private Random rand;

    public MajorityChecker(int[] arr)
    {
        this.arr = arr;
        this.indices = new Dictionary<int, List<int>>();
        this.rand = new Random();

        for (int i = 0; i < this.arr.Length; i++)
        {
            if (!indices.ContainsKey(this.arr[i]))
            {
                indices[arr[i]] = new List<int>();
            }

            indices[arr[i]].Add(i);
        }
    }

    public int Query(int l, int r, int t)
    {
        for (int tryCount = 0; tryCount < 40; tryCount++)
        {
            int candidate = arr[rand.Next(l, r + 1)];

            List<int> posList = indices[candidate];

            if (posList.Count > t)
            {
                continue;
            }

            int count = CountInRange(posList, l, r);

            if (count >= t)
            {
                return candidate;
            }
        }

        return -1;
    }

    private int CountInRange(List<int> list, int l, int r)
    {
        int leftIdX = list.BinarySearch(l);
        if (leftIdX < 0)
        {
            leftIdX = ~leftIdX;
        }

        int rightIdX = list.BinarySearch(r);
        if (rightIdX < 0)
        {
            rightIdX = ~rightIdX;
        }
        else
        {
            rightIdX++;
        }

        return rightIdX - leftIdX;
    }
}

public static class ERecursion
{
    public static int[] sortArray(int[] array)
    {
        int totalLengh = array.Length;
        int[] sortedArray = array;

        int x = array[0];

        for (int i = 0; i < totalLengh - 1; i++)
        {
            for (int j = 0; j < totalLengh - i - 1; j++)
            {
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

    public static bool searchInRotatedSortArray(int[] initArray, int target)
    {
        int left = 0;
        int right = initArray.Length - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (initArray[mid] == target)
            {
                return true;
            }

            if (initArray[left] == initArray[mid] && initArray[mid] == initArray[right])
            {
                left++;
                right--;
            }
            else if (initArray[left] <= initArray[mid])
            {
                if (target >= initArray[left] && target < initArray[mid])
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            else
            {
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

    public static int binarySearch(int[] nums, int target)
    {
        int punteroIzquierdo = 0;
        int punteroDerecho = nums.Length - 1;

        while (punteroIzquierdo <= punteroDerecho)
        {
            int medio = punteroIzquierdo + (punteroDerecho - punteroIzquierdo) / 2;

            if (nums[medio] == target)
            {
                return medio;
            }
            else if (nums[medio] < target)
            {
                punteroIzquierdo = medio + 1;
            }
            else
            {
                punteroDerecho = medio - 1;
            }
        }

        return -1;
    }
}