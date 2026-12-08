namespace R13E05_ElenaPJ
{
    /// <summary>
    /// Realizar un programa que realice la suma de dos vectores de longitud 5.
    /// V1 (3, 2, 4, 5, 6)
    /// V2 (9, 5, 2, 5, 4)
    /// El resultado de sumar V1 + V2 será Suma (12, 7, 6, 10, 10)
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES
            const byte NUM_MAX = 5;     // Tamaño fijo que tendrán todos los vectores

            // VARIABLES
            int[] v1;
            int[] v2;
            int[] suma;     // Vector que almacenará el resultado de la suma de los vectores v1 y v2

            string cadena = "";
            int posicion;
            bool esCorrecto = true;

            // ENTRADA
            // Reservamos espacio en memoria para 5 enteros en cada vector
            v1 = new int[NUM_MAX];
            v2 = new int[NUM_MAX];
            suma = new int[NUM_MAX];

            // ENTRADA
            // Captamos los numeros del V1
            Console.WriteLine("--- Introduce los 5 números de V1 ---");
            for (posicion = 0; posicion < NUM_MAX; posicion++)
            {
                do
                {
                    Console.Write($"V1 - Posición {posicion + 1}: ");
                    cadena = Console.ReadLine();

                    // Convertimos la cadena a número entero
                    esCorrecto = Int32.TryParse(cadena, out v1[posicion]);

                    if (!esCorrecto)
                    {
                        Console.WriteLine("Error. Introduce un número entero.");
                    }
                        
                } while (!esCorrecto);      // Vuelve a hacerlo hasta que sea correcto
            }

            // Captamos los numeros del V2
            Console.WriteLine("\n--- Introduce los 5 números de V2 ---");
            for (posicion = 0; posicion < NUM_MAX; posicion++)
            {
                do
                {
                    Console.Write($"V2 - Posición {posicion + 1}: ");
                    cadena = Console.ReadLine();

                    // Convertimos la cadena a número entero
                    esCorrecto = Int32.TryParse(cadena, out v2[posicion]);

                    if (!esCorrecto)
                    {
                        Console.WriteLine("Error. Introduce un número entero.");
                    }

                } while (!esCorrecto);      // Vuelve a hacerlo hasta que sea correcto
            }

            // PROCESO
            // Recorremos los vectores y vamos sumando los valores de cada posición
            for (posicion = 0; posicion < NUM_MAX; posicion++)
            {
                suma[posicion] = v1[posicion] + v2[posicion];
            }

            // SALIDA
            // Mostramos V1
            Console.Write("\nV1\t(");
            for (posicion = 0; posicion < NUM_MAX; posicion++)
            {
                Console.Write($"{v1[posicion]}, ");
            }

            // Mostramos V2
            Console.Write("\b\b)\nV2\t(");
            for (posicion = 0; posicion < NUM_MAX; posicion++)
            {
                Console.Write($"{v2[posicion]}, ");
            }
            Console.Write("\b\b)\nSuma\t(");

            // Mostramos Suma
            for (posicion = 0; posicion < NUM_MAX; posicion++)
            {
                Console.Write($"{suma[posicion]}, ");
            }
            Console.Write("\b\b)");     // \b\b elimina la última coma y espacio
        }
    }
}
