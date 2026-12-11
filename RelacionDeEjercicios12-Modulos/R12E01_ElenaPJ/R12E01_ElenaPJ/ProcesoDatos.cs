using System;
using System.Collections.Generic;
using System.Text;

namespace R12E01_ElenaPJ
{
    public static class ProcesoDatos
    {
        public static float CalcularNota(float trimestre1, float trimestre2, float trimestre3)
        {
            // CONSTANTES

            // VARIABLES
            float notaFinal = 0;

            // ENTRADA

            // PROCESO
            notaFinal = (trimestre1 + trimestre2 + trimestre3) / 3.0f;

            // SALIDA
            return notaFinal;
        }

        public static float RedondearNota(float notaFinal)
        {
            // CONSTANTES

            // VARIABLES
            short notaRedondeada = 0;

            // ENTRADA

            // PROCESO
            notaRedondeada = (short)Math.Round(notaFinal);

            // SALIDA
            return notaRedondeada;
        }
    }
}
