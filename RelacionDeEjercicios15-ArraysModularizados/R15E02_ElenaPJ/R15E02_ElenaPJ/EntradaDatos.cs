using System;
using System.Collections.Generic;
using System.Text;

namespace R15E02_ElenaPJ
{
    internal class EntradaDatos
    {
        public static int LeerDatosCorredores(
            string[] nombresEntrada,
            string[] apellidosEntrada,
            int[] dorsalesEntrada,
            string[] paisesEntrada,
            int[] minutosEntrada,
            int[] segundosEntrada,
            out string[] nombresSalida,
            out string[] apellidosSalida,
            out int[] dorsalesSalida,
            out string[] paisesSalida,
            out int[] minutosSalida,
            out int[] segundosSalida)
        {
            // CONSTANTES
            const float DISTANCIA_METROS = 1500F;
            const int MINUTOS_FIN = 0;
            const int SEGUNDOS_FIN = 0;

            // VARIABLES
            nombresSalida = nombresEntrada;
            apellidosSalida = apellidosEntrada;
            dorsalesSalida = dorsalesEntrada;
            paisesSalida = paisesEntrada;
            minutosSalida = minutosEntrada;
            segundosSalida = segundosEntrada;

            int total = 0;

            // ENTRADA
            Console.WriteLine("=== REGISTRO DE CORREDORES (1500 METROS) ===");
            Console.WriteLine("Introduce (0, 0) en minutos y segundos para finalizar.\n");

            while (true)
            {
                Console.WriteLine($"--- Corredor {total + 1} ---");
                int minActual = LeerEnteroNoNegativo("Minutos (0 para salir): ");
                int segActual = LeerRangoEntero("Segundos (0 para salir): ", 0, 59);

                if (minActual == MINUTOS_FIN && segActual == SEGUNDOS_FIN)
                {
                    break;
                }

                if (minActual == 0 && segActual == 0)
                {
                    Console.WriteLine("ERROR: El tiempo total debe ser mayor que 0 segundos.");
                    continue;
                }

                // PROCESO
                string nombre = LeerTextoNoVacio("Nombre: ");
                string apellido = LeerTextoNoVacio("Apellidos: ");
                int dorsal = LeerEnteroPositivo("Dorsal: ");
                string pais = LeerTextoNoVacio("País: ");

                nombresSalida = AgregarString(nombresSalida, total, nombre);
                apellidosSalida = AgregarString(apellidosSalida, total, apellido);
                dorsalesSalida = AgregarInt(dorsalesSalida, total, dorsal);
                paisesSalida = AgregarString(paisesSalida, total, pais);
                minutosSalida = AgregarInt(minutosSalida, total, minActual);
                segundosSalida = AgregarInt(segundosSalida, total, segActual);

                total++;
                Console.WriteLine();
            }

            // SALIDA
            return total;
        }

        public static string[] AgregarString(string[]origen, int cantidadActual, string nuevoValor)
        {
            // CONSTANTES

            // VARIABLES
            string[] destino;

            // Construcción del array
            destino = new string[cantidadActual + 1];

            // ENTRADA

            // PROCESO
            for(int i= 0; i < cantidadActual + 1; i++)
            {
                destino[i] = origen[i];
            }

            destino[cantidadActual] = nuevoValor;

            // SALIDA
            return destino;
        }

        public static int[] AgregarInt(int[] origen, int cantidadActual, int nuevoValor)
        {
            // CONSTANTES

            // VARIABLES
            int[] destino;

            // Construcción del array
            destino = new int[cantidadActual + 1];

            // ENTRADA

            // PROCESO
            for (int i = 0; i < cantidadActual; i++)
            {
                destino[i] = origen[i];
            }

            destino[cantidadActual + 1] = nuevoValor;

            // SALIDA
            return destino;
        }

        public static string LeerTextoNoVacio(string mensaje)
        {
            // CONSTANTES

            // VARIABLES
            string texto;

            do
            {
                // ENTRADA
                Console.Write(mensaje);
                texto = (Console.ReadLine() ?? "").Trim();

                // PROCESO
                if (string.IsNullOrWhiteSpace(texto))
                {
                    Console.WriteLine("ERROR: El campo no puede estar vacío.");
                }
            } while (string.IsNullOrWhiteSpace(texto));

            // SALIDA
            return texto;
        }

        public static int LeerEnteroNoNegativo(string mensaje)
        {
            // CONSTANTES

            // VARIABLES
            int valor;
            bool valido;

            do
            {
                // ENTRADA
                Console.Write(mensaje);
                valido = int.TryParse(Console.ReadLine(), out valor) && valor >= 0;

                // PROCESO
                if (!valido)
                {
                    Console.WriteLine("ERROR: Introduce un número entero mayor o igual que 0.");
                }
            } while (!valido);

            // SALIDA
            return valor;
        }

        public static int LeerEnteroPositivo(string mensaje)
        {
            // CONSTANTES

            // VARIABLES
            int valor;
            bool valido;

            do
            {
                // ENTRADA
                Console.Write(mensaje);
                valido = int.TryParse(Console.ReadLine(), out valor) && valor > 0;

                // PROCESO
                if (!valido)
                {
                    Console.WriteLine("ERROR: Introduce un número entero mayor que 0.");
                }
            } while (!valido);

            // SALIDA
            return valor;
        }

        public static int LeerRangoEntero(string mensaje, int min, int max)
        {
            // CONSTANTES

            // VARIABLES
            int valor;
            bool valido;

            do
            {
                // ENTRADA
                Console.Write(mensaje);
                valido = int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max;

                // PROCESO
                if (!valido)
                {
                    Console.WriteLine($"ERROR: Introduce un número entero entre {min} y {max}.");
                }
            } while (!valido);

            // SALIDA
            return valor;
        }
    }
}
