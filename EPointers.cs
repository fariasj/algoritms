using System.Runtime;

public static class EPointers
{

    public static int trapWater(int[] alturas)
    {
        int cantidadDeBarras = alturas.Length;

        if(cantidadDeBarras == 0)
        {
            return 0;
        }    

        int punteroIzquierdo = 0;
        int punteroDerecho = cantidadDeBarras - 1;

        int paredMaximaIzquierda = 0;
        int paredMaximaDerecha = 0;

        int aguaTotalAtrapada = 0;

        while(punteroIzquierdo < punteroDerecho)
        {
            if(alturas[punteroIzquierdo] < alturas[punteroDerecho])
            {
                if(alturas[punteroIzquierdo] >= paredMaximaIzquierda)
                {
                    paredMaximaIzquierda = alturas[punteroIzquierdo];
                }
                else
                {
                    aguaTotalAtrapada += (paredMaximaIzquierda - alturas[punteroIzquierdo]);
                }

                punteroIzquierdo++;
            }
            else
            {
                if(alturas[punteroDerecho] >= paredMaximaDerecha)
                {
                    paredMaximaDerecha = alturas[punteroDerecho];
                }
                else
                {
                    aguaTotalAtrapada += (paredMaximaDerecha - alturas[punteroDerecho]);
                }

                punteroDerecho--;
            }
        }

        return aguaTotalAtrapada;
    }

    public static void moveZeros(int[] numbers)
    {
        int cantidadtotal = numbers.Length;

        int posicionEscritura = 0;

        for(int punteroExplorador = 0; punteroExplorador < cantidadtotal; punteroExplorador++)
        {
            if(numbers[punteroExplorador] != 0)
            {
                numbers[posicionEscritura] = numbers[punteroExplorador];

                posicionEscritura++;
            }
        }

        while(posicionEscritura < cantidadtotal)
        {
            numbers[posicionEscritura] = 0;
            posicionEscritura++;
        }
    }

    public static int removeDuplicates(int[] numerosOrdenados)
    {
        int cantidadtotal = numerosOrdenados.Length;

        if(cantidadtotal <= 2)
        {
            return cantidadtotal;
        }

        int punteroEscritura = 2;

        for(int punteroLectura = 2; punteroLectura < cantidadtotal; punteroLectura++)
        {
            if(numerosOrdenados[punteroLectura] != numerosOrdenados[punteroEscritura - 2])
            {
                numerosOrdenados[punteroEscritura] = numerosOrdenados[punteroLectura];
                punteroEscritura++;
            }
        }

        return punteroEscritura;
        
    }

    public static int[] twoSumII(int[] numbers, int target)
    {
        int leftExplorer = 0;
        int rightExplorer = numbers.Length - 1;

        while (leftExplorer < rightExplorer)
        {
            int sumaActual = numbers[leftExplorer] + numbers[rightExplorer];

            if (sumaActual == target)
            {
                return new int[] { leftExplorer + 1, rightExplorer + 1 };
            }
            else if (sumaActual < target)
            {
                leftExplorer++;
            }
            else
            {
                rightExplorer--;
            }

        }

        return new int[] { -1, -1 };
    }

}