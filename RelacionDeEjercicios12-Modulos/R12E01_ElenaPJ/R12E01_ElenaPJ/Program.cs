namespace R12E01_ElenaPJ
{
    /// <summary>
    /// Implementar un programa que solicite el nombre y apellidos de un/a alumn@, el módulo /
    /// asignatura y las notas del primer, segundo y tercer trimestre(notas enteras). El programa debe
    /// mostrar la nota media del curso como se utiliza en el boletín de calificaciones(solo la parte
    /// entera, Redondea) y como se usa en el expediente académico(con decimales – Redondea a 2
    /// cifras decimales).
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES
            const float NOTA_MIN = 0;
            const float NOTA_MAX = 10f;
            // VARIABLES
            string nombre = "";
            string apellidos = "";
            string nombreModulo = "";

            float nota1 = 0;
            float nota2 = 0;
            float nota3 = 0;
            float notaMedia = 0;
            float notaExpediente = 0;

            // ENTRADA
            // Lectura del nombre del alumno/a
            nombre = EntradaDatos.LeerCadena("el nombre del/la alumno/a");

            // Lectura de los apellidos del alumno/a
            apellidos = EntradaDatos.LeerCadena("los apellidos del/la alumno/a");

            // Lectura del nombre del módulo
            nombreModulo = EntradaDatos.LeerCadena("el nombre del módulo");

            // Lectura de las notas
            nota1 = EntradaDatos.LeerNota("Trimestre 1", NOTA_MIN, NOTA_MAX);
            nota2 = EntradaDatos.LeerNota("Trimestre 2", NOTA_MIN, NOTA_MAX);
            nota3 = EntradaDatos.LeerNota("Trimestre 3", NOTA_MIN, NOTA_MAX);

            // PROCESO
            // Calcular la nota expediente académico
            notaExpediente = ProcesoDatos.CalcularNota(nota1, nota2, nota3);
            // Calcular la nota media del curso
            notaMedia = ProcesoDatos.RedondearNota(notaExpediente);
            // SALIDA
            SalidaResultados.MostrarDatosEntrada(nombre, apellidos, nombreModulo, nota1, nota2, nota3);
            SalidaResultados.MostrarResultados(notaMedia, notaExpediente);
        }
    }
}
