using System;
using System.Collections.Generic;
using System.Text;

namespace R15E01_ElenaPJ
{
    public static class EntradaDatos
    {
        public static string LeerCadena(string nombreDato)
        {
            // CONSTANTES

            // VARIABLES
            string cadena = "";

            // Detección o identificación de errores
            bool esCorrecto = true;

            do
            {
                esCorrecto = true;

                // ENTRADA
                Console.Write($"Introduzca {nombreDato}: ");
                cadena = Console.ReadLine();

                // PROCESO
                //if (cadena == "")
                //if (string.IsNullOrWhiteSpace(cadena))
                if (string.IsNullOrEmpty(cadena))
                {
                    // SALIDA
                    esCorrecto = false;
                    SalidaResultados.MostrarMensajeError("ERROR: Has introducido una cadena vacía, introduce un dato válido.");
                }

            } while (!esCorrecto);

            // PROCESO

            // SALIDA
            return cadena;
        }

        public static int[] LeerPuntuaciones(int cantidadJueces, int minimo, int maximo)
        {
            // CONSTANTES

            // VARIABLES
            int[] notas;
            int puntuacionLeida = 0;
            bool esValida = true;
            string entrada = "";

            // Construcción del array
            notas = new int[cantidadJueces];

            for (int i = 0; i < cantidadJueces; i++)
            {
                // ENTRADA
                do
                {
                    Console.Write($"Puntuación del juez {i + 1} ({minimo}-{maximo}): ");
                    entrada = Console.ReadLine();

                    // PROCESO
                    esValida = Int32.TryParse(entrada, out puntuacionLeida);

                    if (!esValida)
                    {
                        Console.WriteLine("ERROR: Debes introducir un número entero válido");
                    }
                    else if (puntuacionLeida < minimo || puntuacionLeida > maximo)
                    {
                        Console.WriteLine($"ERROR: La puntuación debe estar entre{minimo} y {maximo}");
                    }
                } while (!esValida);

                // SALIDA
                notas[i] = puntuacionLeida;
            }

            // SALIDA
            return notas;
        }

        public static bool PreguntarRepetir (string mensaje)
        {
            // CONSTANTES
            const string NO_REPETIR = "NO";
            const string SI_REPETIR = "SI";

            // VARIABLES
            string respuesta = "";

            do
            {

            } while (respuesta != SI_REPETIR && respuesta != NO_REPETIR);
            // ENTRADA

            // PROCESO

            // SALIDA
            return respuesta == SI_REPETIR;
        }
    }
}
