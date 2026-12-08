namespace R15E02_ElenaPJ
{
    /// <summary>
    /// Diseñar un programa para calcular la velocidad (en m/s) de los corredores de una carrera de
    /// 1500 metros.La entrada consistirá en parejas de números(minutos, segundos) que dan el
    /// tiempo del corredor.
    /// 
    /// Ejemplo de entrada de datos: (3, 53) (3, 40) (3, 40) (3, 52) (4, 0) (0,0)
    /// El último par de datos se utilizará como fin de entrada de datos.
    /// 
    /// El programa solicitará además para cada corredor: el nombre, apellidos, dorsal y país del corredor.
    /// 
    /// Por cada corredor, el programa debe imprimir los datos del correcor, el tiempo en minutos y segundos
    /// y la velocidad media presentados en un formato adecuado.
    /// 
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES
            const float DISTANCIA_METROS = 1500F;
            const int MINUTOS_FIN = 0;
            const int SEGUNDOS_FIN = 0;

            // VARIABLES
            string[] nombres;
            string[] apellidos;
            int[] dorsales;
            string[] paises;
            int[] minutos;
            int[] segundos;
            float[] velocidades;
            int totalCorredores;

            // Construccion de arrays
            nombres = new string[0];
            apellidos = new string[0];
            dorsales = new int[0];
            paises = new string[0];
            minutos = new int[0];
            segundos = new int[0];
            velocidades = new float[0];

            // ENTRADA
            totalCorredores = EntradaDatos.LeerDatosCorredores(nombres, apellidos, dorsales, paises, minutos, segundos, out nombres, out apellidos, out dorsales, out paises, out minutos, out segundos);

            // PROCESO
            velocidades = ProcesoDatos.CalcularVelocidades(minutos, segundos, totalCorredores);

            // SALIDA
            SalidaResultados.MostrarResultados(nombres, apellidos, dorsales, paises, minutos, segundos, velocidades, totalCorredores);

        }

    }
}
