namespace R15E01_ElenaPJ
{
    internal class Program
    {
        /// <summary>
        /// Una prueba de patinaje artístico consta de 15 jueces que puntúan a cada patinador (de 1 a 10)
        /// después de la ejecución del ejercicio.Escribir un programa que calcule la puntuación media de
        /// cada patinador.
        /// 
        /// El programa solicitará el nombre, apellidos y país del patinador
        /// 
        /// Solicitará las puntuaciones válidas de los 15 jueces
        /// 
        /// Mostrará la puntuación media
        /// 
        /// Preguntará si se va a puntuar a otro patinador: Si es así el programa volverá a ejecutarse, en caso 
        /// contrario finalizará su ejecución
        /// 
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            // CONSTANTES
            const int NUM_JUECES = 15;
            const int PUNTUACION_MIN = 1;
            const int PUNTUACION_MAX = 10;

            // VARIABLES
            string nombre = "";
            string apellidos = "";
            string pais = "";

            int[] puntuaciones;
            float media = 0;
            bool repetir = true;

            // Construcción del array
            puntuaciones = new int[NUM_JUECES];

            do
            {
                // ENTRADA
                // Capturar el nombre del patinador
                nombre = EntradaDatos.LeerCadena("el nombre del patinador");

                // Capturar los apellidos del patinador
                apellidos = EntradaDatos.LeerCadena("los apellidos del patinador");

                // Capturar el país del patinador
                pais = EntradaDatos.LeerCadena("el país del patinador");

                // Capturar las puntuaciones de los 15 jueces
                puntuaciones = EntradaDatos.LeerPuntuaciones(NUM_JUECES, PUNTUACION_MIN, PUNTUACION_MAX);

                // PROCESO
                // Calcular la puntuación media del patinador
                media = ProcesoDatos.CalcularMedia(puntuaciones);

                // SALIDA
                // Mostrar los resultados
                SalidaResultados.MostrarResultados(nombre, apellidos, pais, media);
                
                // REPETIR
                // Preguntar si se va a puntuar a otro patinador: Si es así el programa volverá a ejecutarse, en caso contrario finalizará su ejecución
                repetir = EntradaDatos.PreguntarRepetir("\n¿Deseas puntuar a otro patinador? (SI/NO): ");

            } while (!repetir);

        }
    }
}
