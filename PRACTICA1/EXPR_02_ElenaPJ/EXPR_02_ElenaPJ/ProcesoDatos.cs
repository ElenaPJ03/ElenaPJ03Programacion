using System;
using System.Collections.Generic;
using System.Text;

namespace EXPR_02_ElenaPJ
{
    internal class ProcesoDatos
    {
        /// <summary>
        /// CON ESTA FUNCION CALCULAMOS LA MEDIA DE LAS CALIFICACIONES INTRODUCIDAS
        /// </summary>
        /// <param name="calificaciones"></param>
        /// <returns>Devuelve la media de las calificaciones en tipo float</returns>
        public static float CalcularMedia(float[] calificaciones)
        {
            // CONSTANTES

            // VARIABLES
            float suma = 0;
            float media = 0;

            // ENTRADA

            // PROCESO
            // Sumamos las calificaciones del array
            for (int indice = 0; indice < calificaciones.Length; indice++)
            {
                suma += calificaciones[indice];
            }

            media = suma / (float)calificaciones.Length;

            // Con la función Average podemos calcular directamente la media desde nuestro array
            //media = notas.Average();

            // SALIDA
            return media;
        }
    }
}
