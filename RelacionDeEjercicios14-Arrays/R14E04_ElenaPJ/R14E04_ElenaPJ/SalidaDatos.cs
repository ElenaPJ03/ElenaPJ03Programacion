using System;
using System.Collections.Generic;
using System.Text;

namespace R14E04_ElenaPJ
{
    internal class SalidaDatos
    {
        public static void MostrarSalida(int cifra, int numDivisores, int[] listaDivisores)
        {
            // CONSTANTES

            // VARIABLES
            int contador = 0;

            // ENTRADA

            // PROCESO

            // SALIDA
            Console.WriteLine($"El número {cifra} tiene {numDivisores} divisores.");
            Console.Write("\t\tLos divisores son: ");
            for (contador = 0; contador < listaDivisores.Length; contador++)
            {
                Console.Write($"\t\t{listaDivisores[contador]}\n");
            }
            Console.WriteLine();
        }
    }
}
