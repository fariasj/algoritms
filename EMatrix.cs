/// <summary>
/// CLASE DE EJEMPLOS DE ALGORITMOS CON MATRICES
/// Contiene implementaciones de algoritmos para manipulación de matrices 2D
/// </summary>
public static class EMatrix
{
    /// <summary>
    /// ROTATEMATRIX - Rota una matriz cuadrada 90 grados en sentido horario
    ///
    /// PROBLEMA: Rotar una matriz n x n 90 grados en sentido horario in-place
    ///
    /// EJEMPLO:
    /// Antes:        Después:
    /// [1,2,3]      [7,4,1]
    /// [4,5,6]  →   [8,5,2]
    /// [7,8,9]      [9,6,3]
    ///
    /// ESTRATEGIA:
    /// 1. TRANSPOSICIÓN: Convertir filas en columnas (intercambiar matrix[i][j] con matrix[j][i])
    /// 2. REFLEXIÓN: Invertir cada fila horizontalmente
    ///
    /// INTUICIÓN:
    /// - Transposición: matrix[i][j] → matrix[j][i]
    /// - Reflexión: invertir cada fila
    /// - Juntas equivalen a rotación de 90°
    ///
    /// COMPLEJIDAD: O(n²) tiempo, O(1) espacio extra
    /// </summary>
    public static void rotateMatrix(int[][] matrix)
    {
        int n = matrix.Length;

        // PASO 1: TRANSPOSICIÓN
        // Intercambiar elementos a través de la diagonal principal
        // Solo iteramos la mitad superior derecha para no intercambiar dos veces
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                // Intercambiar matrix[i][j] con matrix[j][i]
                int temp = matrix[i][j];
                matrix[i][j] = matrix[j][i];
                matrix[j][i] = temp;
            }
        }

        // PASO 2: REFLEXIÓN HORIZONTAL
        // Invertir cada fila (reverse)
        for (int i = 0; i < n; i++)
        {
            // Usar dos punteros para invertir la fila
            int left = 0;
            int right = n - 1;

            while (left < right)
            {
                // Intercambiar elementos
                int temp = matrix[i][left];
                matrix[i][left] = matrix[i][right];
                matrix[i][right] = temp;

                // Mover punteros hacia el centro
                left++;
                right--;
            }
        }
    }

    /// <summary>
    /// SPIRAL MATRIX - Recorre matriz en orden espiral
    ///
    /// PROBLEMA: Recorrer todos los elementos de una matriz en orden espiral
    /// comenzando desde una posición de inicio dada.
    ///
    /// EJEMPLO: Matriz 5x6, inicio en (1, 4)
    /// El recorrido avanza en espiral: derecha → abajo → izquierda → arriba → repetir
    ///
    /// ESTRATEGIA:
    /// 1. Mantener dirección actual y contador de pasos
    /// 2. Dar pasos en dirección actual, luego cambiar dirección
    /// 3. Aumentar cantidad de pasos después de cada 2 cambios de dirección
    ///
    /// DIRECCIONES (en orden):
    /// 0: derecha (0, 1)
    /// 1: abajo (1, 0)
    /// 2: izquierda (0, -1)
    /// 3: arriba (-1, 0)
    ///
    /// COMPLEJIDAD: O(rows * cols) tiempo, O(1) espacio extra
    /// </summary>
    public static int[][] matrixArray(int rows = 5, int cols = 6, int rStart = 1, int cStart = 4)
    {
        int[][] matrix = new int[rows * cols][];

        // Arrays de dirección para cambiar dirección en espiral
        // dRows: cambios en fila, dCols: cambios en columna
        int[] dRows = { 0, 1, 0, -1 }; // Derecha, Abajo, Izquierda, Arriba
        int[] dCols = { 1, 0, -1, 0 };

        int r = rStart; // Fila actual
        int c = cStart; // Columna actual
        int steps = 1; // Cantidad de pasos en dirección actual
        int count = 0; // Contador de elementos visitados
        int dir = 0; // Dirección actual (0-3)

        while (count < rows * cols)
        {
            // Dos iteraciones por cada nivel de la espiral
            for (int i = 0; i < 2; i++)
            {
                // Dar 'steps' pasos en la dirección actual
                for (int j = 0; j < steps; j++)
                {
                    // Verificar que estamos dentro de los límites
                    if (r >= 0 && r < rows && c >= 0 && c < cols)
                    {
                        matrix[count++] = new int[] { r, c };
                        Console.WriteLine("[" + r + ", " + c + "]");
                    }

                    // Si visitamos todos los elementos, terminar
                    if (count == rows * cols)
                    {
                        return matrix;
                    }

                    // Moverse en la dirección actual
                    r += dRows[dir];
                    c += dCols[dir];
                }

                // Cambiar dirección (girar en sentido horario)
                dir = (dir + 1) % 4;
            }

            // Aumentar pasos después de completar un "ciclo" de la espiral
            steps++;
        }

        return matrix;
    }

    /// <summary>
    /// NUMENCLAVES - Cuenta células de tierra que no pueden tocar el borde
    ///
    /// PROBLEMA: Dada una matriz binaria donde 1 = tierra y 0 = agua,
    /// contar cuántas células de tierra (1) están completamente rodeadas por agua (0).
    ///
    /// EJEMPLO:
    /// [0,0,0,0]        [0,0,0,0]
    /// [1,0,1,0]   →    [0,0,1,0]    → Resultado: 3
    /// [0,1,1,0]        [0,1,1,0]       (los 1s que quedan)
    /// [0,0,0,0]        [0,0,0,0]
    ///
    /// ESTRATEGIA - BFS DESDE BORDES:
    /// 1. Identificar todas las células de tierra en los bordes
    /// 2. Usar BFS para marcar todas las células conectadas a los bordes como agua
    /// 3. Contar las células de tierra restantes (estas son los enclaves)
    ///
    /// ANALOGÍA: Imagina que las células del borde pueden "escapar" al agua.
    /// Cada célula que escapa ayuda a sus vecinas a escapar también.
    /// Los que quedaron "atrapados" son los enclaves.
    ///
    /// COMPLEJIDAD: O(rows * cols) tiempo, O(rows * cols) espacio en peor caso
    /// </summary>
    public static int numEnclaves(int[][] matrix)
    {
        /*
            PASO 1: Identificar células de tierra en el borde
            Estas células pueden "escapar" y no son enclaves

            PASO 2: Propagar escape con BFS
            Cada célula que escapa ayuda a sus vecinas a escapar también

            PASO 3: Contar células que quedaron atrapadas
            Estas son los enclaves verdaderos
        */

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        // Queue para BFS de células que pueden escapar
        Queue<(int, int)> queue = new Queue<(int, int)>();

        // PASO 1: Encontrar todas las células de tierra en los bordes
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                // Verificar si está en el borde
                bool isEdge = (i == 0 || i == rows - 1 || j == 0 || j == cols - 1);

                // Si es tierra y está en el borde, puede escapar
                if (isEdge && matrix[i][j] == 1)
                {
                    queue.Enqueue((i, j));
                    matrix[i][j] = 0; // Marcar como visitado/cambiado a agua
                }
            }
        }

        // Arrays de dirección para los 4 vecinos
        int[] dr = { -1, 1, 0, 0 }; // Arriba, Abajo, (fila)
        int[] dc = { 0, 0, 1, -1 }; // Derecha, Izquierda (columna)

        // PASO 2: BFS para propagar el "escape"
        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();

            // Revisar los 4 vecinos
            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i]; // Nueva fila
                int nc = c + dc[i]; // Nueva columna

                // Si el vecino es tierra, también puede escapar
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && matrix[nr][nc] == 1)
                {
                    matrix[nr][nc] = 0; // Marcar como agua/visitado
                    queue.Enqueue((nr, nc)); // Agregar a la cola para revisar sus vecinos
                }
            }
        }

        // PASO 3: Contar enclaves (células de tierra restantes)
        int count = 0;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i][j] == 1)
                {
                    count++;
                }
            }
        }

        return count;
    }

    /// <summary>
    /// NUMISLANDS - Cuenta el número de islas en una matriz
    ///
    /// PROBLEMA: Dada una matriz de '1's (tierra) y '0's (agua),
    /// contar cuántas islas existen. Una isla es tierra rodeada de agua
    /// y conectada horizontalmente o verticalmente.
    ///
    /// EJEMPLO:
    /// [1,1,0,0,0]
    /// [1,1,0,0,0]      3 islas
    /// [0,0,1,0,0]
    /// [0,0,0,1,1]
    ///
    /// ESTRATEGIA - BFS/DFS:
    /// 1. Recorrer cada célula de la matriz
    /// 2. Cuando encontramos tierra no visitada, es una nueva isla
    /// 3. Usar BFS/DFS para marcar toda la isla como visitada
    /// 4. Continuar buscando
    ///
    /// TÉCNICA: "Pintar" o "hundir" la isla marcando las células como '0' (agua)
    /// Esto evita usar una matriz de visitados separada
    ///
    /// COMPLEJIDAD: O(rows * cols) tiempo, O(min(rows, cols)) espacio para BFS
    /// </summary>
    public static int numIslands(char[][] matrix)
    {
        // Caso base: matriz vacía
        if (matrix == null || matrix.Length == 0)
        {
            return 0;
        }

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        int numIslands = 0; // Contador de islas

        // Arrays de dirección para los 4 vecinos
        int[] dr = { -1, 1, 0, 0 }; // Arriba, Abajo, (fila)
        int[] dc = { 0, 0, 1, -1 }; // Derecha, Izquierda (columna)

        // PASO 1: Recorrer toda la matriz
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                // PASO 2: Si encontramos tierra no visitada
                if (matrix[i][j] == '1')
                {
                    numIslands++; // Encontramos una nueva isla

                    // PASO 3: BFS para "hundir" toda la isla
                    Queue<(int, int)> fila = new Queue<(int, int)>();
                    fila.Enqueue((i, j));
                    matrix[i][j] = '0'; // Marcar como visitado/agua

                    // Procesar todos los nodos de esta isla
                    while (fila.Count > 0)
                    {
                        var (r, c) = fila.Dequeue();

                        // Revisar los 4 vecinos
                        for (int k = 0; k < 4; k++)
                        {
                            int nr = r + dr[k];
                            int nc = c + dc[k];

                            // Si el vecino es tierra, agregarlo a la isla
                            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && matrix[nr][nc] == '1')
                            {
                                matrix[nr][nc] = '0'; // Marcar como visitado
                                fila.Enqueue((nr, nc)); // Agregar a la cola
                            }
                        }
                    }
                }
            }
        }

        return numIslands;
    }
}
