using System;
using System.Collections.Generic;
using System.Text;

namespace R15E01_ElenaPJ
{
    public static class ProcesoDatos
    {
        public static float CalcularMedia(int[] notas)
        {
            // CONSTANES

            // VARIABLES
            int suma = 0;

            // ENTRADA

            // PROCESO
            for (int i = 0; i < notas.Length; i++)
            {
                suma += notas[i];
            }
            // SALIDA
            return (float)suma / notas.Length;
        }
    }
}
