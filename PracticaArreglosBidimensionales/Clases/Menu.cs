using System;
using static PracticaArreglosBidimensionales.Ejercicios.GestorDeCalificaciones;

namespace ArreglosBidimensionales
{
    public class Menu
    {
        private bool continuar;

        public Menu()
        {
            this.continuar = true;
        }

        public void Ejecutar()
        {
            while (continuar)
            {
                MostrarMenu();
                int opcion = LeerOpcion();

                Console.Clear();

                ProcesarOpcion(opcion);

                if (continuar && opcion != 3)
                {
                    MostrarMensajeContinuar();
                }
            }
        }

        private void MostrarMenu()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║     PRÁCTICAS SOBRE ARREGLOS BIDIMENSIONALES     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.WriteLine();
            Console.WriteLine("  1. Promedio de Estudiantes (Calificaciones)");
            Console.WriteLine("  2. Almacenar y Procesar Información (Matriz)");
            Console.WriteLine("  3. Salir");
            Console.WriteLine();
            Console.Write("  Seleccione una opción: ");
        }

        private int LeerOpcion()
        {
            if (int.TryParse(Console.ReadLine(), out int opcion))
            {
                return opcion;
            }
            return -1;
        }

        private void ProcesarOpcion(int opcion)
        {
            switch (opcion)
            {
                case 1:
                    EjecutarEjercicio1();
                    break;
                case 2:
                    EjecutarEjercicio2();
                    break;
                case 3:
                    Salir();
                    break;
                default:
                    MostrarOpcionInvalida();
                    break;
            }
        }

        private void EjecutarEjercicio1()
        {
            try
            {
                MostrarEncabezadoEjercicio1();

                var gestor = new GestorCalificaciones(4, 3);
                gestor.IngresarCalificaciones();
                gestor.MostrarMatrizCalificaciones();
                gestor.CalcularYMostrarPromedios();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al ejecutar el ejercicio: {ex.Message}");
            }
        }

        private void EjecutarEjercicio2()
        {
            try
            {
                MostrarEncabezadoEjercicio2();

                Console.Write("Ingrese el número de filas: ");
                int filas = ValidarEnteroPositivo();

                Console.Write("Ingrese el número de columnas: ");
                int columnas = ValidarEnteroPositivo();

                var procesador = new ProcesadorMatriz(filas, columnas);
                procesador.IngresarValores();
                procesador.MostrarMatriz();
                procesador.EncontrarYMostrarExtremos();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al ejecutar el ejercicio: {ex.Message}");
            }
        }

        private int ValidarEnteroPositivo()
        {
            int valor;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                {
                    return valor;
                }
                Console.Write("Valor invalido. Ingrese un numero entero positivo: ");
            }
        }

        private void Salir()
        {
            continuar = false;
            MostrarMensajeDespedida();
        }

        private void MostrarEncabezadoEjercicio1()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║        EJERCICIO 1: PROMEDIO DE ESTUDIANTES      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
        }

        private void MostrarEncabezadoEjercicio2()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║    EJERCICIO 2: ALMACENAR Y PROCESAR MATRIZ      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
        }

        private void MostrarOpcionInvalida()
        {
            Console.WriteLine("\nOpción inválida. Por favor, seleccione una opción del 1 al 3.");
        }

        private void MostrarError(string mensaje)
        {
            Console.WriteLine($"\n{mensaje}");
        }

        private void MostrarMensajeDespedida()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║              ¡Hasta pronto!                      ║");
            Console.WriteLine("║    Gracias por usar el programa                  ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
        }

        private void MostrarMensajeContinuar()
        {
            Console.WriteLine("\n\n═══════════════════════════════════════════════════");
            Console.Write("Presione cualquier tecla para volver al menú principal...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}