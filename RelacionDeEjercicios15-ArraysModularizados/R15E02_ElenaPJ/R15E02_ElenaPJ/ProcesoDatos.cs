using System;
using System.Collections.Generic;
using System.Text;

namespace R15E02_ElenaPJ
{
    internal class ProcesoDatos
    {
        public static float[] CalcularVelocidades(int[] minutos, int[] segundos, int totalCorredores)
        {
            // CONSTANTES
            const float DISTANCIA_METROS = 1500F;
            // VARIABLES
            float[] velocidades;
            int tiempoTotalSegundos = 0;

            // Construcción del array
            velocidades = new float[totalCorredores];

            // ENTRADA

            // PROCESO
            for (int i = 0; i < totalCorredores; i++)
            {
                tiempoTotalSegundos = (minutos[i] * 60) * segundos[i];
                velocidades[i] = DISTANCIA_METROS / tiempoTotalSegundos;
            }

            // SALIDA
            return velocidades;
        }
    }
}
