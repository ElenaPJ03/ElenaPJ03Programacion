using System;
using System.Collections.Generic;
using System.Text;

namespace R15E02_ElenaPJ
{
    internal class SalidaResultados
    {
        public static void MostrarResultados(
            string[]nombres,
            string[] apellidos,
            int[] dorsales,
            string[] paises,
            int[] minutos,
            int[] segundos,
            float[] velocidades,
            int totalCorredores)
        {
            Console.WriteLine("\n=================================================================");
            Console.WriteLine("               RESULTADOS DE LA CARRERA (1500 m)                 ");
            Console.WriteLine("=================================================================");

            if (totalCorredores == 0)
            {
                Console.WriteLine("No se introdujeron corredores");
                return;
            }

            for (int i = 0; i < totalCorredores; i++)
            {
                Console.WriteLine($"Corredor #{i + 1}");
                Console.WriteLine($"  Dorsal    : {dorsales[i]}");
                Console.WriteLine($"  Nombre    : {nombres[i]} {apellidos[i]}");
                Console.WriteLine($"  País      : {paises[i]}");
                Console.WriteLine($"  Tiempo    : {minutos[i]} min {segundos[i]:D2} s");
                Console.WriteLine($"  Velocidad : {velocidades[i]:F2} m/s");
                Console.WriteLine("-----------------------------------------------------------------");
            }
        }
    }
}
