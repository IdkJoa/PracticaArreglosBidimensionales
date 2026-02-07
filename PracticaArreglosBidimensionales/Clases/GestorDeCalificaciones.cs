namespace PracticaArreglosBidimensionales.Ejercicios
{
    public sealed class GestorDeCalificaciones
    {
        public class GestorCalificaciones
        {
            private double[,] calificaciones;
            private int numeroEstudiantes;
            private int numeroAsignaturas;
            private string[] nombresEstudiantes;
            private string[] nombresAsignaturas;

            public GestorCalificaciones(int estudiantes, int asignaturas)
            {
                if (estudiantes <= 0 || asignaturas <= 0)
                {
                    throw new ArgumentException("El número de estudiantes y asignaturas debe ser mayor a 0.");
                }

                this.numeroEstudiantes = estudiantes;
                this.numeroAsignaturas = asignaturas;
                this.calificaciones = new double[estudiantes, asignaturas];
                this.nombresEstudiantes = new string[estudiantes];
                this.nombresAsignaturas = new string[asignaturas];

                GetNombres();
            }

            private void GetNombres()
            {
                for (int i = 0; i < numeroEstudiantes; i++)
                {
                    nombresEstudiantes[i] = $"Estudiante {i + 1}";
                }

                string[] asignaturasDefault = { "Matemáticas", "Lengua", "Ciencias", "Historia", "Inglés" };
                for (int i = 0; i < numeroAsignaturas; i++)
                {
                    nombresAsignaturas[i] = i < asignaturasDefault.Length
                        ? asignaturasDefault[i]
                        : $"Asignatura {i + 1}";
                }
            }
            public void IngresarCalificaciones()
            {
                Console.WriteLine("Ingrese las calificaciones (0-100):\n");

                for (int i = 0; i < numeroEstudiantes; i++)
                {
                    Console.WriteLine($"{nombresEstudiantes[i]}");

                    for (int j = 0; j < numeroAsignaturas; j++)
                    {
                        Console.Write($"{nombresAsignaturas[j]}: ");
                        calificaciones[i, j] = ValidarCalificacion();
                    }
                }
            }

            private double ValidarCalificacion()
            {
                double calificacion;
                while (true)
                {
                    if (double.TryParse(Console.ReadLine(), out calificacion) &&
                        calificacion >= 0 && calificacion <= 100)
                    {
                        return calificacion;
                    }
                    Console.Write("Calificacion invalida (0-100).");
                }
            }

            public void MostrarMatrizCalificaciones()
            {
                Console.WriteLine("\n═══════════════════════════════════════════════════");
                Console.WriteLine("              MATRIZ DE CALIFICACIONES");
                Console.WriteLine("═══════════════════════════════════════════════════\n");

                Console.Write("Estudiante".PadRight(20));
                foreach (var asignatura in nombresAsignaturas)
                {
                    Console.Write(asignatura.PadRight(15));
                }
                Console.WriteLine();
                Console.WriteLine(new string('─', 20 + (15 * numeroAsignaturas)));

                for (int i = 0; i < numeroEstudiantes; i++)
                {
                    Console.Write(nombresEstudiantes[i].PadRight(20));
                    for (int j = 0; j < numeroAsignaturas; j++)
                    {
                        Console.Write($"{calificaciones[i, j]:F2}".PadRight(15));
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }

            private double CalcularPromedioEstudiante(int estudiante)
            {
                if (estudiante < 0 || estudiante >= numeroEstudiantes)
                {
                    throw new ArgumentOutOfRangeException(nameof(estudiante));
                }

                double suma = 0;
                for (int j = 0; j < numeroAsignaturas; j++)
                {
                    suma += calificaciones[estudiante, j];
                }
                return suma / numeroAsignaturas;
            }

            private double CalcularPromedioAsignatura(int asignatura)
            {
                if (asignatura < 0 || asignatura >= numeroAsignaturas)
                {
                    throw new ArgumentOutOfRangeException(nameof(asignatura));
                }

                double suma = 0;
                for (int i = 0; i < numeroEstudiantes; i++)
                {
                    suma += calificaciones[i, asignatura];
                }
                return suma / numeroEstudiantes;
            }

            public void CalcularYMostrarPromedios()
            {
                Console.WriteLine("═══════════════════════════════════════════════════");
                Console.WriteLine("          PROMEDIO POR ESTUDIANTE");
                Console.WriteLine("═══════════════════════════════════════════════════\n");

                for (int i = 0; i < numeroEstudiantes; i++)
                {
                    double promedio = CalcularPromedioEstudiante(i);
                    string estado = ObtenerEstado(promedio);
                    Console.WriteLine($"  {nombresEstudiantes[i],-18}: {promedio:F2}  {estado}");
                }

                Console.WriteLine("\n═══════════════════════════════════════════════════");
                Console.WriteLine("          PROMEDIO POR ASIGNATURA");
                Console.WriteLine("═══════════════════════════════════════════════════\n");

                for (int j = 0; j < numeroAsignaturas; j++)
                {
                    double promedio = CalcularPromedioAsignatura(j);
                    Console.WriteLine($"  {nombresAsignaturas[j],-18}: {promedio:F2}");
                }
            }

            private string ObtenerEstado(double promedio)
            {
                if (promedio >= 90) return "Excelente";
                if (promedio >= 80) return "Muy Bueno";
                if (promedio >= 70) return "Bueno";
                if (promedio >= 60) return "Aprobado";
                return "Reprobado";
            }
        }
    }
}
