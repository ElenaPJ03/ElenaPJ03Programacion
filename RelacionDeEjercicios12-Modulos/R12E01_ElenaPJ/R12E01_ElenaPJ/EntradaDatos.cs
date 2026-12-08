using System;
using System.Collections.Generic;
using System.Text;

namespace R12E01_ElenaPJ
{
    public static class EntradaDatos
    {
        public static string LeerCadena (string nombreDato)
        {
            // CONSTANTES

            // VARIABLES
            string cadena = "";

            //Detección e identificación de errores
            bool esCorrecto = true;

            do
            {
                esCorrecto = true;

                // ENTRADA
                Console.Write($"Introduzca {nombreDato}: ");
                cadena = Console.ReadLine();

                // PROCESO
                //if (cadena == "")
                if (string.IsNullOrEmpty(cadena))
                {
                    // SALIDA
                    esCorrecto = false;
                    SalidaResultados.MostrarMensajeError("ERROR: No ha introducido una cadena vacía, introduzca un dato válido.");
                }

                
            } while (!esCorrecto);

            // SALIDA
            return cadena;
        }

        public static short LeerNota(string trimestre, short menorNota, short mayorNota)
        {
            // CONSTANTES

            // VARIABLES
            short nota = 0;
            string aux = "";

            // Detección e identificación de errores
            bool esCorrecto = true;
            byte codError = 0;      // 0 -> No hay error
                                    // 1 -> No se ha introducido un numero entero
                                    // 2 -> La cifra introducida es menor de 0
                                    // 3 -> La cifra introducida es mayor de 10

            do 
            {
                codError = 0;

                // ENTRADA
                Console.Write($"Introduzca la nota del {trimestre}: ");
                aux = Console.ReadLine();

                // PROCESO
                esCorrecto = Int16.TryParse(aux, out nota);

                if (esCorrecto)
                {
                    if (nota < menorNota)
                    {
                        esCorrecto = false;
                        codError = 2;
                    }
                    if (nota > mayorNota)
                    {
                        esCorrecto = false;
                        codError = 3;
                    }
                }
                else
                {
                    codError = 1;
                }

                // SALIDA
                switch (codError)
                {
                    case 1:
                        SalidaResultados.MostrarMensajeError("ERROR: No ha introducido un número entero, introduzca un dato válido.");
                        break;
                    case 2:
                        SalidaResultados.MostrarMensajeError($"ERROR: La nota introducida es menor de {menorNota}, introduzca un dato válido.");
                        break;
                    case 3:
                        SalidaResultados.MostrarMensajeError($"ERROR: La nota introducida es mayor de {mayorNota}, introduzca un dato válido.");
                        break;
                }
               
            } while (!esCorrecto);

            // SALIDA
            return nota;
        }
    }
}
