using System;
using System.Collections.Generic;
using System.Text;

namespace R14E04_ElenaPJ
{
    internal class EntradaDatos
    {
        public static int IntroducirNumero()
        {
            // CONSTANTES

            // VARIABLES
            int numero;
            string aux = "";
            bool esCorrecto = true;
            byte codError = 0;      // 0 -> No hay error
                                    // 1 -> Error de formato
                                    // 2 -> Es negativo

            // ENTRADA
            do
            {
                codError = 0;       // Inicializar el código de error

                // Introducir el número
                Console.Write("Introduzca un número entero positivo: ");
                aux = Console.ReadLine();

                // Comprobar que es un número entero
                esCorrecto = int.TryParse(aux, out numero);
                if (!esCorrecto)
                {
                    codError = 1;
                }
                else
                {
                    // Comprobar que es positivo
                    if (numero < 0)
                    {
                        codError = 2;
                    }
                }
            } while (!esCorrecto);

            if (!esCorrecto)
            {
                switch (codError)
                {
                    case 1:
                        Console.WriteLine("Error. Debe introducir un número entero.");
                        break;
                    case 2:
                        Console.WriteLine("Error. Debe introducir un número entero positivo.");
                        break;
                }
            }

            // PROCESO

            // SALIDA
            return numero;
        }
    }
}
