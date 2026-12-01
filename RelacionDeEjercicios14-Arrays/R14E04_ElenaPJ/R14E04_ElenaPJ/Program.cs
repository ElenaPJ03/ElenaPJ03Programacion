namespace R14E04_ElenaPJ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES

            // VARIABLES
            int numero;
            int numDivisores;
            int[] listaDivisores;

            // ENTRADA
            // Introducir el número
            numero = EntradaDatos.IntroducirNumero();

            // PROCESO
            // Calcular el número de divisores
            numDivisores = ProcesoDatos.CalcularNumeroDivisores(numero);

            // Calcular los divisores
            listaDivisores = ProcesoDatos.CalcularDivisores(numero, numDivisores);

            // SALIDA
            SalidaDatos.MostrarSalida(numero,numDivisores, listaDivisores);

        }
    }
}
