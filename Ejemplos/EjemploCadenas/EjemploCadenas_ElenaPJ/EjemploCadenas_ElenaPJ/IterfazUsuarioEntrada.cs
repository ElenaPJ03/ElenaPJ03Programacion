using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploCadenas_ElenaPJ
{
    public static class IterfazUsuarioEntrada
    {
        public static string SolicitarUsuario()
        {
            // CONSTANTES
            const int TAM_CADENA = 5;

            // VARIABLES
            string user = "";
            bool esValida = true;
            byte idError = 0;       // 0 -> No hay error
                                    // 1 -> Cadena vacía
                                    // 2 -> 

            // ENTRADA
            do
            {
                // 1.- Solicitar el nombre del usuario
                Console.Write("Introduce el nombre de usuario: ");
                user = Console.ReadLine();

                // 2.- Validar la longitud de la cadena
                // 2.1- Comprobar si cadena es nula o vacía
                if (String.IsNullOrEmpty(user))
                {
                    esValida = false;
                    idError = 1;
                }

                // 2.2.- Verificar el tamaño de la cadena
                //if (esValida)
                //{
                //    if (user.Length != TAM_CADENA)
                //    {
                //        esValida = false;
                //        idError = 2;
                //    }
                //}

                if (esValida && user.Length != TAM_CADENA)
                {
                    esValida = false;
                    idError = 2;
                }

                // 2.3.- Comprobar si la cadena contiene dígitos
                if (esValida)
                {
                    for (int indice = 0; esValida && indice < user.Length; indice++)
                    {
                        if (Char.IsDigit(user[indice]))
                        {
                            esValida = false;
                            idError = 3;
                        }
                    }
                }
                // 3.- Retroalimentación de Errores
                switch (idError)
                {
                    case 1:
                        Console.WriteLine("Error: La cadena está vacía.");
                        break;
                }

            } while (!esValida);

            // PROCESO

            // SALIDA
            return user;
        }
    }
}
