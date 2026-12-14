using System;
using System.Collections.Generic;
using System.Text;

namespace EXPR_02_ElenaPJ
{
    internal class SalidaDatos
    {
        /// <summary>
        /// CON ESTE METODO DE PROCEDIMIENTO SE MUESTRAN LOS MENSAJES DE ERROR Y SE BORRARÁN LOS ANTERIORES
        /// </summary>
        /// <param name="mensaje"></param>
        public static void MensajeError(string mensaje)
        {
            Console.WriteLine($"\n{mensaje}");
            Console.WriteLine("\n\nPulse Intro para continuar...");
            Console.ReadLine();

            Console.Clear();        // Limpiar la pantalla
        }

        public static void MostrarResultados(
            string nombreProfesor,
            string apellidosProfesor,
            string nombreGrupo,
            string[] nombresAlumnos,
            string[] apellidosAlumnos,
            float[] calificaciones,
            float media
            )
        {
            // Mostramos los resultados de todos los datos
            Console.WriteLine("PROFESOR");
            Console.WriteLine($"Nombre:\t{nombreProfesor}\tApellidos:\t{apellidosProfesor}");
            Console.WriteLine($"Nombre:\t{nombreGrupo}");
            Console.WriteLine("**********************************************************************************");
            Console.WriteLine("NUMERO\tALUMNOS\t\t\t\tCALIFICACIONES");
            Console.WriteLine($" 1 \t{nombresAlumnos[1]}\t\t\t\t   {calificaciones[1]}");
            Console.WriteLine($" 2 \t{nombresAlumnos[2]}\t\t\t\t   {calificaciones[2]}");
            Console.WriteLine($" 3 \t{nombresAlumnos[3]}\t\t\t\t   {calificaciones[3]}");
            Console.WriteLine($" 4 \t{nombresAlumnos[4]}\t\t\t\t   {calificaciones[4]}");
            Console.WriteLine($" 5 \t{nombresAlumnos[5]}\t\t\t\t   {calificaciones[5]}");
            Console.WriteLine($" 6 \t{nombresAlumnos[6]}\t\t\t\t   {calificaciones[6]}");
            Console.WriteLine($" 7 \t{nombresAlumnos[7]}\t\t\t\t   {calificaciones[7]}");
            Console.WriteLine($" 8 \t{nombresAlumnos[8]}\t\t\t\t   {calificaciones[8]}");
            Console.WriteLine($" 9 \t{nombresAlumnos[9]}\t\t\t\t   {calificaciones[9]}");
            Console.WriteLine($" 10 \t{nombresAlumnos[10]}\t\t\t\t   {calificaciones[10]}");
            Console.WriteLine("**********************************************************************************");
            Console.WriteLine($"\t\t\t\t\t\t CALIFICACIÓN MEDIA:\t\t{media}");
        }
    }
}
