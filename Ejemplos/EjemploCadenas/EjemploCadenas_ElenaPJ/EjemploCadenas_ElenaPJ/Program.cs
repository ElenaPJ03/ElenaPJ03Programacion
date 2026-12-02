namespace EjemploCadenas_ElenaPJ
{
    /// <summary>
    /// Proceso de login - Introducir el usuario y una contraseña
    /// Usuario --> Longitud de la cadena de 5 caracteres, sin dígitos.
    /// Contraseña --> Longitud mínima será de 8 caracteres, con minúsculas, mayúsculas y dígitos.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // CONSTANTES

            // VARIABLES
            string usuario = "";
            string contrasena = "";

            // ENTRADA
            // 1.- Solicitar el nombre del usuario
            usuario = IterfazUsuarioEntrada.SolicitarUsuario();

            // 2.- Solicitar la contraseña del usuario
            contrasena = IterfazUsuarioEntrada.SolicitarContrasena();

            // PROCESO

            // SALIDA

        }
    }
}
