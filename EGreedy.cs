using Microsoft.VisualBasic;

/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS GREEDY (VORACES)
/// Contiene implementaciones de algoritmos que usan la estrategia greedy
/// </summary>
public static class EGreedy
{
    /// <summary>
    /// ERASEOVERLAPINTERVALS - Remover mínimo de intervalos para no superpuestos
    ///
    /// PROBLEMA: Dado un conjunto de intervalos, encontrar el mínimo número
    /// de intervalos a remover para que los restantes no se superpongan.
    ///
    /// EJEMPLO: [[1,2], [2,3], [3,4], [1,3]]
    /// - Si removemos [1,3], los otros 3 no se superponen
    /// - Resultado: 1 intervalo a remover
    ///
    /// ESTRATEGIA GREEDY:
    /// - Ordenar intervalos por su tiempo de finalización
    /// - Siempre mantener el intervalo que termina más temprano
    /// - Esto deja máximo espacio para intervalos siguientes
    ///
    /// INTUICIÓN:
    /// - Al mantener el intervalo que termina más temprano, maximizamos
    ///   el espacio disponible para intervalos futuros
    /// - Si un nuevo intervalo empieza antes de que el anterior termine,
    ///   debemos remover uno
    ///
    /// COMPLEJIDAD: O(n log n) tiempo por el ordenamiento, O(1) espacio extra
    /// </summary>
    public static int eraseOverlapIntervals(int[][] intervalos)
    {
        int n = intervalos.Length;

        // Caso base: 0 o 1 intervalo, no hay superposición
        if (n <= 1)
        {
            return 0;
        }

        // PASO 1: Ordenar intervalos por tiempo de finalización
        // La clave greedy: terminar temprano deja más espacio
        Array.Sort(intervalos, (a, b) => a[1].CompareTo(b[1]));

        int eliminados = 0;
        int finUltimoIntervalo = intervalos[0][1];

        // PASO 2: Recorrer intervalos y contar superposiciones
        for (int i = 1; i < n; i++)
        {
            int inicioActual = intervalos[i][0];
            int finActual = intervalos[i][1];

            // Si el intervalo actual empieza antes de que termine el último
            if (inicioActual < finUltimoIntervalo)
            {
                // ¡Superposición! Debemos remover uno
                eliminados++;

                // NOTA: No actualizamos finUltimoIntervalo porque
                // mantenemos el que termina antes (ya está guardado)
            }
            else
            {
                // No hay superposición, actualizar fin último
                finUltimoIntervalo = finActual;
            }
        }

        return eliminados;
    }

    /// <summary>
    /// INSERT - Inserta un nuevo intervalo y fusiona si es necesario
    ///
    /// PROBLEMA: Dado un conjunto de intervalos NO superpuestos y ordenados,
    /// insertar un nuevo intervalo y fusionar cualquier superposición resultante.
    ///
    /// EJEMPLO: intervalos = [[1,3], [6,9]], nuevoIntervalo = [2,5]
    /// - [2,5] se superpone con [1,3] → fusionar → [1,5]
    /// - [1,5] se superpone con [6,9] → fusionar → [1,9]
    /// - Resultado: [[1,3], [1,5], [6,9]] → [[1,9]] (después de fusionar)
    ///
    /// ESTRATEGIA:
    /// 1. Agregar todos los intervalos que terminan antes del nuevo intervalo
    /// 2. Fusionar todos los intervalos que se superponen con el nuevo
    /// 3. Agregar el nuevo intervalo fusionado
    /// 4. Agregar todos los intervalos que empiezan después del nuevo
    ///
    /// COMPLEJIDAD: O(n) tiempo (ya están ordenados), O(n) espacio para resultado
    /// </summary>
    public static int[][] insert(int[][] intervalos, int[] nuevoIntervalo)
    {
        List<int[]> resultado = new List<int[]>();
        int i = 0;
        int n = intervalos.Length;

        // PASO 1: Agregar intervalos que terminan antes del nuevo
        while (i < n && intervalos[i][1] < nuevoIntervalo[0])
        {
            resultado.Add(intervalos[i]);
            i++;
        }

        // PASO 2: Fusionar intervalos que se superponen con el nuevo
        while (i < n && intervalos[i][0] <= nuevoIntervalo[1])
        {
            // Fusionar: expandir el nuevo intervalo
            // - Inicio: mínimo de ambos inicios
            // - Fin: máximo de ambos fines
            nuevoIntervalo[0] = Math.Min(nuevoIntervalo[0], intervalos[i][0]);
            nuevoIntervalo[1] = Math.Max(nuevoIntervalo[1], intervalos[i][1]);
            i++;
        }

        // Agregar el intervalo fusionado
        resultado.Add(nuevoIntervalo);

        // PASO 3: Agregar intervalos que empiezan después del nuevo
        while (i < n)
        {
            resultado.Add(intervalos[i]);
            i++;
        }

        return resultado.ToArray();
    }


    /// <summary>
    /// CANCOMPLETECIRCUIT - Encuentra estación de inicio para recorrer circuito
    ///
    /// PROBLEMA: Hay n estaciones de gas en una ruta circular.
    /// - gas[i] = cantidad de gas disponible en la estación i
    /// - costo[i] = gas necesario para ir de la estación i a la i+1
    /// Encontrar la estación de inicio para completar el circuito.
    ///
    /// EJEMPLO: gas = [1,2,3,4,5], costo = [3,4,5,1,2]
    /// - Iniciar en estación 3 (índice 3):
    ///   - Gas: 4 → tanque = 4
    ///   - Viaje 3→4: cuesta 1 → tanque = 3
    ///   - Gas: 5 → tanque = 8
    ///   - Viaje 4→0: cuesta 2 → tanque = 6
    ///   - Gas: 1 → tanque = 7
    ///   - Viaje 0→1: cuesta 3 → tanque = 4
    ///   - Gas: 2 → tanque = 6
    ///   - Viaje 1→2: cuesta 4 → tanque = 2
    ///   - Gas: 3 → tanque = 5
    ///   - Viaje 2→3: cuesta 5 → tanque = 0 ✓
    /// - Resultado: 3
    ///
    /// ESTRATEGIA GREEDY:
    /// 1. Si el gas total < costo total, imposible → retornar -1
    /// 2. Si el tanque se vacía en estación i, ninguna estación 0...i funciona
    /// 3. Intentar desde la siguiente estación (i+1)
    ///
    /// INTUICIÓN:
    /// - Si no podemos llegar de la estación A a la B, entonces ninguna
    ///   estación entre A y B funcionará como punto de inicio
    /// - Debemos empezar después de B
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    /// </summary>
    public static int canCompleteCircuit(int[] gas, int[] costo)
    {
        int gasTotal = 0;
        int costoTotal = 0;
        int tanqueActual = 0;
        int estacionInicio = 0;

        // PASO 1: Recorrer todas las estaciones
        for (int i = 0; i < gas.Length; i++)
        {
            // Acumular gas y costo totales
            gasTotal += gas[i];
            costoTotal += costo[i];

            // Actualizar tanque actual
            tanqueActual += gas[i] - costo[i];

            // PASO 2: Si el tanque se vacía
            if (tanqueActual < 0)
            {
                // No podemos llegar aquí desde la estación de inicio actual
                // Intentar desde la siguiente estación
                estacionInicio = i + 1;
                tanqueActual = 0;
            }
        }

        // PASO 3: Verificar si es posible completar el circuito
        // Si el gas total es menor que el costo total, es imposible
        return (gasTotal < costoTotal) ? -1 : estacionInicio;
    }

    /// <summary>
    /// JUMPGAMEII - Salto mínimo para llegar al final
    ///
    /// PROBLEMA: Dado un array donde nums[i] representa el máximo salto
    /// desde esa posición, encontrar el mínimo número de saltos para llegar al final.
    ///
    /// EJEMPLO: nums = [2,3,1,1,4]
    /// - Índice 0: podemos saltar hasta 2 posiciones
    /// - Saltamos al índice 1 (podemos llegar al 1 o 2, elegimos el 1)
    /// - Desde el índice 1 podemos llegar hasta el índice 4 (final)
    /// - Total: 2 saltos
    ///
    /// ESTRATEGIA GREEDY:
    /// - Mantener rastreo del alcance máximo actual
    /// - Mantener rastreo del final del salto actual
    /// - Cuando llegamos al final del salto actual, debemos hacer otro salto
    /// - Elegir el salto que nos lleva más lejos
    ///
    /// VARIABLES:
    /// - saltos: cantidad de saltos realizados
    /// - alcanceMaximo: posición más lejana que podemos alcanzar
    /// - finDelSaltoActual: fin del rango del salto actual
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    /// </summary>
    public static int jumpGame2(int[] nums)
    {
        // Caso base: ya estamos en el final
        if (nums.Length <= 1)
        {
            return 0;
        }

        int saltos = 0;
        int alcanceMaximo = 0;
        int finDelSaltoActual = 0;

        // PASO 1: Recorrer array (excepto último elemento)
        for (int i = 0; i < nums.Length - 1; i++)
        {
            // Actualizar el alcance máximo desde la posición actual
            alcanceMaximo = Math.Max(alcanceMaximo, i + nums[i]);

            // PASO 2: Si llegamos al fin del salto actual
            if (i == finDelSaltoActual)
            {
                // Debemos hacer otro salto
                saltos++;

                // El nuevo fin del salto es el alcance máximo
                finDelSaltoActual = alcanceMaximo;

                // Optimización: si ya podemos llegar al final
                if (finDelSaltoActual > nums.Length - 1)
                {
                    break;
                }
            }
        }

        return saltos;
    }

}
