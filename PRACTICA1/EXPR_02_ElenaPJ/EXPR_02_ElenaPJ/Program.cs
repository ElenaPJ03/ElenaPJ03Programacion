namespace EXPR_02_ElenaPJ
{
    /// <summary>
    /// ACADEMIA DE IDIOMAS: Aplicación para permitir la introducción de las calificaciones obtenidas por 
    /// el alumnado en una prueba de evaluación realizada y obtener un listado con un formato apropiado
    /// y la media de la calificación obtenida.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES
            const int CANTIDAD_GRUPOS = 10;
            const int CALIFICACIONES_MAX = 100;
            const int CALIFICACIONES_MIN = 0;

            // VARIABLES
            string nombreProfesor;
            string apellidosProfesor;
            string nombreGrupo;

            string[] nombresAlumnos;
            string[] apellidosAlumnos;
            float[] calificaciones;

            float media;

            // ENTRADA
            // Bienvenida al programa

            // Solicitud del nombre del profesor
            nombreProfesor = EntradaDatos.SolicitarDatos("el nombre");

            // Solicitud de los apellidos del profesor
            apellidosProfesor = EntradaDatos.SolicitarDatos("los apellidos");

            // Solicitud del nombre del grupo que ha realizado la prueba
            nombreGrupo = EntradaDatos.SolicitarDatos("el grupo");

            // Solicitud del nombre de los alumnos
            nombresAlumnos = EntradaDatos.SolicitarDatosAlumnos("el nombre");

            // Solicitud de los apellidos del alumno
            apellidosAlumnos = EntradaDatos.SolicitarDatosAlumnos("los apellidos");

            // Solicitud de las calificaciones obtenidas
            calificaciones = EntradaDatos.SolicitarCalificaciones();
            // PROCESO
            // Calcular la media de los resultados obtenidos por el alumnado en la prueba
            media = ProcesoDatos.CalcularMedia(calificaciones);

            // SALIDA
            // Mostrar los resultados
            SalidaDatos.MostrarResultados(nombreProfesor, apellidosProfesor, nombreGrupo, nombresAlumnos, apellidosAlumnos, calificaciones, media);
        }
    }
}
