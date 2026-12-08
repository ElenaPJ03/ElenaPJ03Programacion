namespace R13E02_ElenaPJ
{
    internal class Program
    {
        //  Realizar un programa que lea 10 números y calcule la suma de los 10 elementos (utilice arrays para almacenar los valores a sumar).
        static void Main(string[] args)
        {
            // CONSTANTES
            const int TAMANO_MAX = 10;      // tamaño máximo del array

            // VARIABLES
            int[] lista;
            int posicion;       // acumulador
            int suma = 0;
            int num = 0;

            string entrada = "";
            bool esCorrecto = true;

            // INICIALIZACIÓN
            lista = new int[TAMANO_MAX];        // array de tamaño máximo

            // ENTRADA
            // Captar los numeros y almacenarlos en el array
            for (posicion = 0; posicion < TAMANO_MAX; posicion++)
            {
                do
                {
                    Console.WriteLine($"Introduzca el número {posicion + 1} de {TAMANO_MAX}: ");
                    entrada = Console.ReadLine();
                    esCorrecto = int.TryParse(entrada, out num);

                    if (!esCorrecto)
                    {
                        Console.WriteLine("Error: vuelve a introducir un número");
                    }

                    lista[posicion] = num;

                } while (!esCorrecto);

                // PROCESO
                suma = suma + lista[posicion];
                
            }

            Console.Clear();

            // SALIDA
            Console.WriteLine($"Suma numeros: {suma}");
            for (posicion = 0; posicion < TAMANO_MAX; posicion++)
            {
                Console.Write($"{lista[posicion]} ");
            }
        }
    }
}
