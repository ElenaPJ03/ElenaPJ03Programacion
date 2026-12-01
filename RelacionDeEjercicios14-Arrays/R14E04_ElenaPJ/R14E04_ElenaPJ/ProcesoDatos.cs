using System;
using System.Collections.Generic;
using System.Text;

namespace R14E04_ElenaPJ
{
    internal class ProcesoDatos
    {
        public const int VALOR_CERO = 0;
        public static int CalcularNumeroDivisores(int cifra)
        {
            // CONSTANTES

            // VARIABLES
            int numDivisores = 0;
            int divisor = 0;

            // ENTRADA

            // PROCESO
            for (divisor = 1; divisor <= cifra; divisor++)
            {
                if (cifra % divisor == VALOR_CERO)
                {
                    numDivisores++;
                }
            }

            // SALIDA
            return numDivisores;
        }

        public static int[] CalcularDivisores(int cifra, int numDivisores)
        {
            // CONSTANTES

            // VARIABLES
            int[] listaDivisores;
            int divisor = 0;
            int posicion = 0;

            // Construcción del array
            listaDivisores = new int[numDivisores];

            // ENTRADA

            // PROCESO
            for (divisor = 1; divisor <= cifra; divisor++)
            {
                if (cifra % divisor == VALOR_CERO)
                {
                    listaDivisores[posicion] = divisor;
                    posicion++;
                }
            }

            // SALIDA
            return listaDivisores;

        }
    }
}
