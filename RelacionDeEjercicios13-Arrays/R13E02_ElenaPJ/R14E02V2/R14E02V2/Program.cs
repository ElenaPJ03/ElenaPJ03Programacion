namespace R14E02V2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES
            const int VALOR_FINAL = 0;
            const int MAX_ELEMENTOS = 100;

            // VARIABLES
            int[] numeros;
            int numeroIntroducido = 0;
            int cantidadLeidos = 0;
            string lista = "";

            // Construcción de array
            numeros = new int[MAX_ELEMENTOS];

            // ENTRADA
            Console.WriteLine("Intrudzca números distintos de cero (0 para terminar):");
            numeroIntroducido = int.Parse(Console.ReadLine());

            while (numeroIntroducido != VALOR_FINAL && cantidadLeidos < MAX_ELEMENTOS)
            {
                numeros[cantidadLeidos] = numeroIntroducido;
                cantidadLeidos++;

                numeroIntroducido = int.Parse(Console.ReadLine());
            }

            // PROCESO
            for (int i = 0; i < cantidadLeidos; i++)
            {
                lista += $"{numeros[i]}\t";
            }

            // SALIDA
            Console.WriteLine("\n--- RESULTADOS ---");
            Console.WriteLine("Números leídos (distintos de cero): ");
            Console.WriteLine(lista);
            Console.WriteLine($"Números de valores leídos: {cantidadLeidos}");

        }
    }
}
