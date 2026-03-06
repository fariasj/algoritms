public static class EMatrix
{
    public static void rotateMatrix(int[][] matrix)
    {
        int n = matrix.Length;

        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int temp = matrix[i][j];
                matrix[i][j] = matrix[j][i];
                matrix[j][i] = temp;
            }
        }

        for (int i = 0; i < n; i++)
        {
            //Array.Reverse(matrix[i]);

            int left = 0;
            int right = n - 1;

            while (left < right)
            {
                int temp = matrix[i][left];
                matrix[i][left] = matrix[i][right];
                matrix[i][right] = temp;

                left++;
                right--;
            }
        }
    }

    public static int[][] matrixArray(int rows = 5, int cols = 6, int rStart = 1, int cStart = 4)
    {
        int[][] matrix = new int[rows * cols][];

        //directions
        int[] dRows = { 0, 1, 0, -1 };
        int[] dCols = { 1, 0, -1, 0 };
        int r = rStart;
        int c = cStart;
        int steps = 1;
        int count = 0;
        int dir = 0;

        while (count < rows * cols)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < steps; j++)
                {
                    if (r >= 0 && r < rows && c >= 0 && c < cols)
                    {
                        matrix[count++] = new int[] { r, c };
                        Console.WriteLine("[" + r + ", " + c + "]");
                    }

                    if (count == rows * cols)
                    {
                        return matrix;
                    }

                    r += dRows[dir];
                    c += dCols[dir];

                }

                dir = (dir + 1) % 4;
            }

            steps++;
        }

        return matrix;
    }

    public static int numEnclaves(int[][] matrix)
    {
        /*
            Paso 1: Meto a la "fila de escape" a todos los que ya están en la frontera.
            Paso 2: Cada persona que escapa ayuda a sus vecinos de tierra a escapar también (metiéndolos a la fila).
            Paso 3: Cuento a los que se quedaron esperando y nunca recibieron ayuda porque estaban rodeados de agua.
        */

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        Queue<(int, int)> queue = new Queue<(int, int)>();

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                bool isEdge = (i == 0 || i == rows - 1 || j == 0 || j == cols - 1);
                if (isEdge && matrix[i][j] == 1)
                {
                    queue.Enqueue((i, j));
                    matrix[i][j] = 0; // Se marca como visitado para ya no volverlo a tomar en cuenta.
                }
            }
        }

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, 1, -1 };

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();

            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i];
                int nc = c + dc[i];

                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && matrix[nr][nc] == 1)
                {
                    matrix[nr][nc] = 0; //Se hunde para que no sea contado como enclave;
                    queue.Enqueue((nr, nc)); //Lo añadimos para revisas sus vecinos
                }
            }
        }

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

    public static int numIslands(char[][] matrix)
    {
        if (matrix == null || matrix.Length == 0)
        {
            return 0;
        }

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        int numIslands = 0;

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, 1, -1 };

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i][j] == '1')
                {
                    numIslands++;

                    Queue<(int, int)> fila = new Queue<(int, int)>();
                    fila.Enqueue((i, j));
                    matrix[i][j] = '0';

                    while (fila.Count > 0)
                    {
                        var (r, c) = fila.Dequeue();

                        for (int k = 0; k < 4; k++)
                        {
                            int nr = r + dr[k];
                            int nc = c + dc[k];

                            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && matrix[nr][nc] == '1')
                            {
                                matrix[nr][nc] = '0';
                                fila.Enqueue((nr, nc));
                            }
                        }
                    }
                }
            }
        }

        return numIslands;
    }
}