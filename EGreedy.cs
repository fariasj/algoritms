using Microsoft.VisualBasic;

public static class EGreedy
{
    public static int eraseOverlapIntervals(int[][] intervalos)
    {
        int n = intervalos.Length;
        if (n <= 1)
        {
            return 0;
        }

        Array.Sort(intervalos, (a, b) => a[1].CompareTo(b[1]));

        int eliminados = 0;
        int finUltimoIntervalo = intervalos[0][1];

        for(int i = 1; i < n; i++)
        {
            int inicioActual = intervalos[i][0];
            int finActual = intervalos[i][1];

            if(inicioActual < finUltimoIntervalo)
            {
                eliminados++;
            }
            else
            {
                finUltimoIntervalo = finActual;
            }
        }

        return eliminados;
    }

    public static int[][] insert(int[][] intervalos, int[] nuevoIntervalo)
    {
        List<int[]> resultado = new List<int[]>();
        int i = 0;
        int n = intervalos.Length;

        //Agregamos todos los que estan antes del nuevo intervalo.
        while (i < n && intervalos[i][1] < nuevoIntervalo[0])
        {
            resultado.Add(intervalos[i]);
            i++;
        }

        //Agregamos y arreglamos los que se traslapan
        while (i < n && intervalos[i][0] <= nuevoIntervalo[1])
        {
            nuevoIntervalo[0] = Math.Min(nuevoIntervalo[0], intervalos[i][0]);
            nuevoIntervalo[1] = Math.Max(nuevoIntervalo[1], intervalos[i][1]);
            i++;
        }

        resultado.Add(nuevoIntervalo);

        while (i < n)
        {
            resultado.Add(intervalos[i]);
            i++;
        }

        return resultado.ToArray();
    }


    public static int canCompleteCircuit(int[] gas, int[] costo)
    {
        int gasTotal = 0;
        int costoTotal = 0;
        int tanqueActual = 0;
        int estacionInicio = 0;

        for (int i = 0; i < gas.Length; i++)
        {
            gasTotal += gas[i];
            costoTotal += costo[i];

            tanqueActual += gas[i] - costo[i];

            if (tanqueActual < 0)
            {
                estacionInicio = i + 1;
                tanqueActual = 0;
            }
        }

        return (gasTotal < costoTotal) ? -1 : estacionInicio;
    }

    public static int jumpGame2(int[] nums)
    {
        if (nums.Length <= 1)
        {
            return 0;
        }

        int saltos = 0;
        int alcanceMaximo = 0;
        int finDelSaltoActual = 0;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            alcanceMaximo = Math.Max(alcanceMaximo, i + nums[i]);

            if (i == finDelSaltoActual)
            {
                saltos++;

                finDelSaltoActual = alcanceMaximo;

                if (finDelSaltoActual > nums.Length - 1)
                {
                    break;
                }
            }
        }


        return saltos;
    }

}