using System;
using System.Collections.Generic;
using System.Text;

namespace R15E01_ElenaPJ
{
    internal class SalidaResultados
    {
        public static void MostrarResultados(string nombre, string apellidos, string pais, float media)
        {
            Console.WriteLine("\n--- RESULTADOS DEL PATINADOR ---");
            Console.WriteLine($"Patinador/a: {nombre} {apellidos}");
            Console.WriteLine($"País: {pais}");
            Console.WriteLine($"Puntuación media: {media:F2}");
        }

        public static void MostrarMensajeError(string mensaje)
        {
            Console.WriteLine(mensaje);

            Console.Write("Pulse Enter / Intro para continuar...");
            Console.ReadLine();
            Console.Clear();        // Limpia la pantalla
        }

    }
}
