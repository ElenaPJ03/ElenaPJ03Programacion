using System.Diagnostics;

namespace EjemploPasoXReferencia_ElenaPJ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero1, numero2, suma;

            numero1 = 2;
            numero2 = 3;

            suma = SumaTradicional(numero1, numero2);

            Debug.WriteLine($"La suma de {numero1} y {numero2} es {suma}");

            numero1 = 7;
            numero2 = 6;

            SumaReferencia(numero1, numero2, out suma);

            Debug.WriteLine($"La suma de {numero1} y {numero2} es {suma}");
        }
        
        public static int SumaTradicional(int num1, int num2)
        {
            int resultado;

            resultado = num1 + num2;

            return resultado;
        }

        public static void SumaReferencia(int num1, int num2, out int resultado)
        {
            resultado = num1 + num2;
        }
    }
}
