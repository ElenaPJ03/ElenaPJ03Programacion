using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace R12E01_ElenaPJ
{
    public static class SalidaResultados
    {
        public static void MostrarMensajeError(string mensaje)
        {
            Console.WriteLine(mensaje);

            Console.Write("Pulse Enter / Intro para continuar...");
            Console.ReadLine();
            Console.Clear();        // Limpia la pantalla
        }

        public static void MostrarDatosEntrada(string nombre, string apellidos, string modulo, short trimestre1, short trimestre2, short trimestre3)
        {
            Console.Clear();        // Limpia la pantalla
            Console.WriteLine($"Asignatura:\t{modulo}\n" +
                              $"Nombre:\t\t{nombre}\tApellidos:\t{apellidos}\n" +
                              "*********************************************************************************\n" +
                              "Notas\t\tTrimestre 1\tTrimestre 2\tTrimestre 3\n" +
                              $"\t\t    {trimestre1}\t\t    {trimestre2}\t\t    {trimestre3}\n" +
                              "*********************************************************************************");
        }

        public static void MostrarResultados(short media, float notaExpediente)
        {
            Console.WriteLine("Nota Media\n" +
                             $"\t\tBoletín:\t{media}\n" +
                             //$"\t\tExpediente:\t{notaExpediente:F}");       // Usamos :F (Fixed Point) que nos muestra solo 2 decimales, :F3 nos muestra 3 decimales, :F4 nos muestra 4, etc.
                             $"\t\tExpediente:\t{Math.Round(notaExpediente, 2)}");
        }
    }
}
