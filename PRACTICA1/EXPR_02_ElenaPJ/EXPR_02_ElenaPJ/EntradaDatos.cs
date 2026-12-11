using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EXPR_02_ElenaPJ
{
    internal class EntradaDatos
    {
        /// <summary>
        /// CON ESTA FUNCIÓN PODEMOS GUARDAR EL NOMBRE Y LOS APELLIDOS DEL PROFESOR
        /// </summary>
        /// <param name="mensaje"></param>
        /// <returns>Devuelve los datos tipo string datosProfesor</returns>
        public static string SolicitarDatos(string mensaje) 
        {
            // CONSTANTES

            // VARIABLES
            string datosProfesor = "";

            // ENTRADA
            // Solicitar el dato
            Console.Write($"Introduzca {mensaje} del profesor: ");

            // Leer el dato
            datosProfesor = Console.ReadLine();

            // PROCESO

            // SALIDA
            return datosProfesor;
        }

        /// <summary>
        /// CON ESTA FUNCION PODEMOS GUARDAR LOS DATOS DE LOS ALUMNOS
        /// </summary>
        /// <param name="mensaje"></param>
        /// <returns>Devuelve el array string datosAlumnos</returns>
        public static string[] SolicitarDatosAlumnos (string mensaje)
        {
            // CONSTANTES
            const int CANTIDAD_GRUPOS = 10;

            // VARIABLES
            string[] datosAlumnos;
            byte indice = 0;
            string aux = "";
            bool esCorrecto = true;
            byte codError = 0;      // 0 -> No hay error
                                    // 2 -> Se ha introducido un numero dentro del dato 

            // Construcción del array
            datosAlumnos = new string[CANTIDAD_GRUPOS];

            for (indice = 0; indice < CANTIDAD_GRUPOS; indice++)
            {
                do
                {
                    esCorrecto = true;
                    codError = 0;

                    // Solicitamos el nombre del alumno
                    Console.Write($"Introduce {mensaje} del alumno (hasta {CANTIDAD_GRUPOS}): ");
                    aux = Console.ReadLine();

                    // PROCESO
                    //esCorrecto = String.TryParse(aux, out datosAlumnos[CANTIDAD_GRUPOS]);
                    //if (!esCorrecto)
                    //{
                    //    codError = 1;
                    //}
                    //if (String.IsNullOrWhiteSpace(aux))
                    //{
                    //    esCorrecto = false;
                    //    codError = 1;
                    //}

                    if (esCorrecto)
                    {
                        for (indice = 0; esCorrecto && indice < aux.Length; indice++)
                        {
                            if (Char.IsDigit(aux[indice]))
                            {
                                esCorrecto = false;
                                codError = 2;
                            }
                        }
                    }
                    
                    //if (datosAlumnos[indice] < CANTIDAD_GRUPOS)
                    //{
                    //    esCorrecto = false;
                    //    codError = 3;
                    //}
                    // Retroalimentación
                    switch (codError)
                    {
                        //case 1:
                        //    SalidaDatos.MensajeError("ERROR: Se ha introducido una cadena vacía.");
                        //    break;
                        case 2:
                            SalidaDatos.MensajeError("ERROR: Se ha introducido un número dentro del dato.");
                            break;
                        //case 3:
                        //    SalidaDatos.MensajeError($"ERROR: El dato introducido está fuera de nuestro rango. Introduzca un dato entre {CANTIDAD_GRUPOS}");
                        //    break;
                    }
                } while (!esCorrecto);
            }

            // PROCESO

            // SALIDA
            return datosAlumnos;
        }

        /// <summary>
        /// CON ESTA FUNCIÓN PODEMOS SOLICITAR LAS CALIFICACIONES DE CADA ALUMNO
        /// </summary>
        /// <returns>Devuelve el array float nota</returns>
        public static float[] SolicitarCalificaciones()
        {
            // CONSTANTES
            const int CANTIDAD_GRUPOS = 10;
            const int CALIFICACIONES_MAX = 100;
            const int CALIFICACIONES_MIN = 0;

            // VARIABLES
            float[] nota;
            byte indice = 0;
            string aux = "";
            bool esCorrecto = true;
            byte codError = 0;      // 0 -> No hay error
                                    // 1 -> No se ha introducido una cifra
                                    // 2 -> La cifra introducida está fuera de rango

            // Construcción del array
            nota = new float[CANTIDAD_GRUPOS];

            for (indice = 0; indice < CANTIDAD_GRUPOS; indice++)
            {
                do
                {
                    // ENTRADA
                    esCorrecto = true;
                    codError = 0;

                    // Preguntamos por las calificaciones
                    Console.Write($"Introduce la nota que pondrá el juez {indice + 1}: ");
                    aux = Console.ReadLine();

                    // PROCESO
                    esCorrecto = Single.TryParse(aux, out nota[indice]);

                    if (!esCorrecto)
                    {
                        codError = 1;
                    }
                    if (nota[indice] < CALIFICACIONES_MIN || nota[indice] > CALIFICACIONES_MAX)
                    {
                        esCorrecto = false;
                        codError = 2;
                    }

                    // Retroalimentacion
                    switch (codError)
                    {
                        case 1:
                            SalidaDatos.MensajeError("ERROR: No se ha introducido una cifra.");
                            break;
                        case 2:
                            SalidaDatos.MensajeError($"ERROR: La cifra introducida está fuera de nuestro rango. Introduzca una cifra entre {CALIFICACIONES_MIN} y {CALIFICACIONES_MAX}");
                            break;
                    }

                } while (!esCorrecto);
            }
            // PROCESO

            // SALIDA
            return nota;
        }
    }
}
