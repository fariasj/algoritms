using System.Runtime;

/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS DE DOS PUNTEROS
/// Contiene implementaciones de algoritmos que usan la técnica de dos punteros
/// </summary>
public static class EPointers
{
    /// <summary>
    /// TRAPWATER - Calcula cuánta agua de lluvia se puede atrapar
    ///
    /// PROBLEMA: Dado un array que representa la altura de barras,
    /// calcular cuánta agua se puede atrapar después de llover.
    ///
    /// EJEMPLO: [0,1,0,2,1,0,1,3,2,1,2,1]
    /// Visualización:
    ///        ██
    ///    ██≈≈██≈≈██
    ///  ██≈≈████≈≈██≈≈██
    ///  ≈≈≈≈≈≈≈≈≈≈≈≈≈≈≈≈≈≈
    ///  0 1 0 2 1 0 1 3 2 1 2 1
    ///  Total: 6 unidades de agua (≈)
    ///
    /// ESTRATEGIA - DOS PUNTEROS:
    /// 1. Colocar un puntero en cada extremo
    /// 2. Mantener rastreo de las paredes máximas izquierda y derecha
    /// 3. Mover el puntero con la pared más pequeña
    /// 4. El agua atrapada en una posición = min(paredIzq, paredDer) - altura[posición]
    ///
    /// INTUICIÓN:
    /// - El nivel de agua está limitado por la pared MÁS BAJA
    /// - Si la pared izquierda es más baja, procesamos el lado izquierdo
    /// - Si la pared derecha es más baja, procesamos el lado derecho
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    /// </summary>
    public static int trapWater(int[] alturas)
    {
        int cantidadDeBarras = alturas.Length;

        // Caso base: menos de 3 barras no pueden atrapar agua
        if (cantidadDeBarras == 0)
        {
            return 0;
        }

        // PASO 1: Inicializar punteros en extremos
        int punteroIzquierdo = 0;
        int punteroDerecho = cantidadDeBarras - 1;

        // Paredes máximas encontradas hasta ahora
        int paredMaximaIzquierda = 0;
        int paredMaximaDerecha = 0;

        int aguaTotalAtrapada = 0;

        // PASO 2: Mover punteros hacia el centro
        while (punteroIzquierdo < punteroDerecho)
        {
            // Decisión: ¿qué lado procesar?
            if (alturas[punteroIzquierdo] < alturas[punteroDerecho])
            {
                // El lado izquierdo es más bajo, procesarlo
                if (alturas[punteroIzquierdo] >= paredMaximaIzquierda)
                {
                    // Nueva pared máxima izquierda
                    paredMaximaIzquierda = alturas[punteroIzquierdo];
                }
                else
                {
                    // Agua atrapada = pared máxima - altura actual
                    aguaTotalAtrapada += (paredMaximaIzquierda - alturas[punteroIzquierdo]);
                }

                // Mover puntero izquierdo hacia el centro
                punteroIzquierdo++;
            }
            else
            {
                // El lado derecho es más bajo o igual, procesarlo
                if (alturas[punteroDerecho] >= paredMaximaDerecha)
                {
                    // Nueva pared máxima derecha
                    paredMaximaDerecha = alturas[punteroDerecho];
                }
                else
                {
                    // Agua atrapada = pared máxima - altura actual
                    aguaTotalAtrapada += (paredMaximaDerecha - alturas[punteroDerecho]);
                }

                // Mover puntero derecho hacia el centro
                punteroDerecho--;
            }
        }

        return aguaTotalAtrapada;
    }

    /// <summary>
    /// MOVEZEROS - Mueve todos los ceros al final del array
    ///
    /// PROBLEMA: Mover todos los ceros al final del array manteniendo
    /// el orden relativo de los elementos no cero.
    ///
    /// EJEMPLO: [0, 1, 0, 3, 12]
    /// Resultado: [1, 3, 12, 0, 0]
    ///
    /// ESTRATEGIA - DOS PUNTEROS:
    /// - Puntero de exploración: recorre todo el array
    /// - Puntero de escritura: marca dónde escribir el siguiente no-cero
    ///
    /// ALGORITMO:
    /// 1. Copiar todos los elementos no-cero al principio
    /// 2. Llenar el resto con ceros
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    /// </summary>
    public static void moveZeros(int[] numbers)
    {
        int cantidadtotal = numbers.Length;

        // Puntero de escritura: dónde escribir el siguiente no-cero
        int posicionEscritura = 0;

        // PASO 1: Copiar elementos no-cero al principio
        for (int punteroExplorador = 0; punteroExplorador < cantidadtotal; punteroExplorador++)
        {
            if (numbers[punteroExplorador] != 0)
            {
                // Escribir elemento no-cero en la posición de escritura
                numbers[posicionEscritura] = numbers[punteroExplorador];

                // Avanzar puntero de escritura
                posicionEscritura++;
            }
        }

        // PASO 2: Llenar el resto con ceros
        while (posicionEscritura < cantidadtotal)
        {
            numbers[posicionEscritura] = 0;
            posicionEscritura++;
        }
    }

    /// <summary>
    /// REMOVEDUPLICATES - Permite máximo 2 duplicados consecutivos
    ///
    /// PROBLEMA: Dado un array ordenado, remover duplicados en lugar
    /// tal que cada elemento aparezca máximo 2 veces.
    ///
    /// EJEMPLO: [1, 1, 1, 2, 2, 3]
    /// Resultado: [1, 1, 2, 2, 3] (longitud 5)
    ///
    /// ESTRATEGIA - DOS PUNTEROS:
    /// - Puntero de escritura: dónde escribir el siguiente válido
    /// - Puntero de lectura: explorar el array
    ///
    /// REGLA: Un elemento es válido si es diferente al elemento
    /// en posición (punteroEscritura - 2)
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    /// </summary>
    public static int removeDuplicates(int[] numerosOrdenados)
    {
        int cantidadtotal = numerosOrdenados.Length;

        // Caso base: array muy pequeño
        if (cantidadtotal <= 2)
        {
            return cantidadtotal;
        }

        // Puntero de escritura: empezamos desde el índice 2
        // Los primeros 2 elementos siempre son válidos
        int punteroEscritura = 2;

        // Puntero de lectura: explora desde el índice 2
        for (int punteroLectura = 2; punteroLectura < cantidadtotal; punteroLectura++)
        {
            // Si es diferente al elemento en (punteroEscritura - 2)
            // significa que no tenemos más de 2 duplicados
            if (numerosOrdenados[punteroLectura] != numerosOrdenados[punteroEscritura - 2])
            {
                // Escribir elemento válido
                numerosOrdenados[punteroEscritura] = numerosOrdenados[punteroLectura];

                // Avanzar puntero de escritura
                punteroEscritura++;
            }
        }

        // Retornar nueva longitud
        return punteroEscritura;
    }

    /// <summary>
    /// TWOSUMII - Encuentra dos números que suman al objetivo (array ordenado)
    ///
    /// PROBLEMA: Dado un array ordenado ascendentemente y un objetivo,
    /// encontrar dos números que sumen al objetivo.
    ///
    /// EJEMPLO: numbers = [2, 7, 11, 15], target = 9
    /// - 2 + 7 = 9
    /// - Resultado: [1, 2] (índices 1-based)
    ///
    /// ESTRATEGIA - DOS PUNTEROS DESDE EXTREMOS:
    /// 1. Colocar puntero izquierdo al inicio, derecho al final
    /// 2. Calcular suma de los dos elementos
    /// 3. Si suma == objetivo → encontrado
    /// 4. Si suma < objetivo → necesitamos suma mayor, mover izquierdo++
    /// 5. Si suma > objetivo → necesitamos suma menor, mover derecho--
    ///
    /// INTUICIÓN:
    /// - Como el array está ordenado, mover punteros afecta la suma previsiblemente
    /// - Izquierdo++ aumenta la suma
    /// - Derecho-- disminuye la suma
    ///
    /// COMPLEJIDAD: O(n) tiempo, O(1) espacio
    ///
    /// NOTA: Retorna índices 1-based (comenzando desde 1, no 0)
    /// </summary>
    public static int[] twoSumII(int[] numbers, int target)
    {
        // PASO 1: Inicializar punteros en extremos
        int leftExplorer = 0;
        int rightExplorer = numbers.Length - 1;

        // PASO 2: Mover punteros hacia el centro
        while (leftExplorer < rightExplorer)
        {
            // Calcular suma de los dos elementos
            int sumaActual = numbers[leftExplorer] + numbers[rightExplorer];

            if (sumaActual == target)
            {
                // ¡Encontramos la pareja!
                // Retornar índices 1-based
                return new int[] { leftExplorer + 1, rightExplorer + 1 };
            }
            else if (sumaActual < target)
            {
                // Suma muy pequeña, necesitamos aumentar
                leftExplorer++;
            }
            else
            {
                // Suma muy grande, necesitamos disminuir
                rightExplorer--;
            }
        }

        // No se encontró solución
        return new int[] { -1, -1 };
    }

}
