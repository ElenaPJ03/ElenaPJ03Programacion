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
                                    // 1 -> Cadena nula o vacía
                                    // 2 -> Longitud incorrecta
                                    // 3 -> Contiene dígitos

            // ENTRADA
            do
            {
                // 0.- Inicializar el Control de Errores
                esValida = true;
                idError = 0;

                // 1.- Solicitar el nombre del usuario
                Console.Write("Introduce el nombre de usuario: ");
                user = Console.ReadLine();

                // 1.1.- Transformar la cadena para evitar errores posteriores
                user = user.Trim();     // Eliminar espacios en blanco al inicio y al final de la cadena

                // 2.- Validar la longitud de la cadena
                // 2.1.- Comprobar si cadena es nula o vacía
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
                    case 2:
                        Console.WriteLine("Error: La longitud de la cadena no es de 5 caracteres.");
                        break;
                    case 3:
                        Console.WriteLine("Error: La cadena contiene dígitos.");
                        break;
                }

            } while (!esValida);

            // PROCESO

            // SALIDA
            return user;
        }

        public static string SolicitarContrasena()
        {
            // CONSTANTES
            const int TAM_CADENA = 8;

            // VARIABLES
            string password = "";
            bool esValida = true;
            bool esDigito = true;
            bool esMinuscula = true;
            bool esMayuscula = true;
            byte idError = 0;       // 0 -> No hay error
                                    // 1 -> Cadena nula o vacía
                                    // 2 -> Longitud incorrecta
                                    // 3 -> No contiene digitos
                                    // 4 -> No contiene minúsculas
                                    // 5 -> No contiene mayúsculas

            // ENTRADA
            do
            {
                // 0.- Inicializar el Control de Errores y Variables de Control
                esValida = true;
                esDigito = true;
                esMinuscula = true;
                esMayuscula = true;
                idError = 0;

                // 1.- Solicitar la contraseña del usuario
                Console.Write("Introduce la contraseña: ");
                password = Console.ReadLine();

                // 1.1.- Transformar la cadena para evitar errores posteriores
                password = password.Trim();     // Eliminar espacios en blanco al inicio y al final de la cadena

                // 2.- Validar la longitud de la cadena
                // 2.1.- Comprobar si cadena es nula o vacía
                if (String.IsNullOrEmpty(password))
                {
                    esValida = false;
                    idError = 1;
                }

                // 2.2.- Verificar el tamaño de la cadena
                //if (esValida)
                //{
                //    if (password.Length != TAM_CADENA)
                //    {
                //        esValida = false;
                //        idError = 2;
                //    }
                //}

                if (esValida && password.Length != TAM_CADENA)
                {
                    esValida = false;
                    idError = 2;
                }

                // 2.3.- Comprobar si la cadena contiene minúsculas, mayúsculas y dígitos
                if (esValida)
                {
                    for (int indice = 0; esValida && indice < password.Length; indice++)
                    {
                        char caracter = password[indice];       // Obtener el caracter de la cadena en la posición indicada por el índice

                        if (Char.IsDigit(caracter))     // Comprobar si el caracter es un dígito
                        {
                            esDigito = true;
                        }
                        if (Char.IsLower(caracter))     // Comprobar si el caracter es una minúscula
                        {
                            esMinuscula = true;
                        }
                        if (Char.IsUpper(caracter))     // Comprobar si el caracter es una mayúscula
                        {
                            esMayuscula = true;
                        }

                        if (esValida)
                        {
                            if (!esDigito)      // Comprobar si la cadena contiene dígitos
                            {
                                esMinuscula = false;
                                idError = 3;
                            }
                            if (!esMinuscula)       // Comprobar si la cadena contiene minúsculas
                            {
                                esMinuscula = false;
                                idError = 4;
                            }
                            if (!esMayuscula)       // Comprobar si la cadena contiene mayúsculas
                            {
                                esMayuscula = false;
                                idError = 5;
                            }
                        }
                       
                    }
                }
                // 3.- Retroalimentación de Errores
                switch (idError)
                {
                    case 1:
                        Console.WriteLine("Error: La cadena está vacía. Intente de nuevo.");
                        break;
                    case 2:
                        Console.WriteLine("Error: La longitud de la cadena no es de 8 caracteres. Intente de nuevo.");
                        break;
                    case 3:
                        Console.WriteLine("Error: La cadena debe contener dígitos. Intente de nuevo.");
                        break;
                    case 4:
                        Console.WriteLine("Error: La cadena debe contener minúsculas. Intente de nuevo.");
                        break;
                    case 5:
                        Console.WriteLine("Error. La cadena debe contener mayúsculas. Intente de nuevo.");
                        break;
                }

            } while (!esValida);

            // PROCESO

            // SALIDA
            return password;
        }
    }
}
