using System;
using System;

namespace GestionDesempenoProgramadores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] desempenoProgramadores = new int[10, 4];

            int opcion = 0;
            bool hayRegistro = false;
            // Proyecto para GitHub
            while (opcion != 6)
            {
                opcion = MostrarMenu();

                switch (opcion)
                {
                    case 1:
                        RegistrarHoras(desempenoProgramadores);
                        hayRegistro = true;
                        break;

                    case 2:
                        if (!hayRegistro)
                        {
                            Console.WriteLine("\nNo se encuentran registros cargados.");
                        }
                        else
                        {
                            MostrarRegistro(desempenoProgramadores);
                        }

                        break;

                    case 3:
                        if (!hayRegistro)
                        {
                            Console.WriteLine("\nNo se pueden calcular promedios porque no hay registros.");
                        }
                        else
                        {
                            MostrarPromedioModulo(desempenoProgramadores);
                        }

                        break;

                    case 4:
                        MostrarTareasSinTiempo(desempenoProgramadores);
                        break;

                    case 5:
                        if (!hayRegistro)
                        {
                            Console.WriteLine(
                                "\nNo se puede calcular el porcentaje porque no hay registros.");
                        }
                        else
                        {
                            MostrarPorcentajeTesting(desempenoProgramadores);
                        }

                        break;

                    case 6:
                        Console.WriteLine("\nSaliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("\nLa opción ingresada es incorrecta.");
                        break;
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static int MostrarMenu()
        {
            int opcion;

            Console.WriteLine("==========================================");
            Console.WriteLine(" SISTEMA DE DESEMPEÑO DE PROGRAMADORES");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Registrar horas de trabajo");
            Console.WriteLine("2. Mostrar planilla de auditoría");
            Console.WriteLine("3. Mostrar promedio de un módulo");
            Console.WriteLine("4. Mostrar tareas sin asignación de tiempo");
            Console.WriteLine("5. Mostrar porcentaje de esfuerzo en Testing");
            Console.WriteLine("6. Salir");
            Console.WriteLine("==========================================");
            Console.Write("Seleccione una opción: ");

            while (!int.TryParse(Console.ReadLine(), out opcion)
                   || opcion < 1
                   || opcion > 6)
            {
                Console.Write(
                    "Opción inválida. Ingrese un número entre 1 y 6: ");
            }

            return opcion;
        }

        static void RegistrarHoras(int[,] desempenoProgramadores)
        {
            int programador = ValidarProgramador();
            int modulo = ValidarModulo();
            int horas = ValidarHoras();

            // Se acumulan las horas ingresadas anteriormente.
            desempenoProgramadores[programador, modulo] += horas;

            Console.WriteLine("\nLas horas fueron registradas correctamente.");
        }

        static int ValidarProgramador()
        {
            int programador;

            Console.Write("\nIngrese el código del programador (0 al 9): ");

            while (!int.TryParse(Console.ReadLine(), out programador)
                   || programador < 0
                   || programador > 9)
            {
                Console.Write(
                    "Código inválido. Ingrese un número entre 0 y 9: ");
            }

            return programador;
        }

        static int ValidarModulo()
        {
            int modulo;

            Console.WriteLine("\nMÓDULOS");
            Console.WriteLine("0. Análisis");
            Console.WriteLine("1. Desarrollo");
            Console.WriteLine("2. Testing");
            Console.WriteLine("3. Documentación");
            Console.Write("Ingrese el código del módulo (0 al 3): ");

            while (!int.TryParse(Console.ReadLine(), out modulo)
                   || modulo < 0
                   || modulo > 3)
            {
                Console.Write(
                    "Código inválido. Ingrese un número entre 0 y 3: ");
            }

            return modulo;
        }

        static int ValidarHoras()
        {
            int horas;

            Console.Write("Ingrese la cantidad de horas: ");

            while (!int.TryParse(Console.ReadLine(), out horas)
                   || horas <= 0)
            {
                Console.Write(
                    "Valor inválido. Ingrese una cantidad mayor que cero: ");
            }

            return horas;
        }

        static void MostrarRegistro(int[,] desempenoProgramadores)
        {
            string[] modulos =
            {
                "Análisis",
                "Desarrollo",
                "Testing",
                "Documentación"
            };

            Console.WriteLine("\nPLANILLA DE AUDITORÍA");
            Console.WriteLine(
                "-------------------------------------------------------------");
            Console.WriteLine(
                "{0,-15}{1,-20}{2,-15}",
                "Programador",
                "Módulo",
                "Horas");
            Console.WriteLine(
                "-------------------------------------------------------------");

            for (int fila = 0;
                 fila < desempenoProgramadores.GetLength(0);
                 fila++)
            {
                for (int columna = 0;
                     columna < desempenoProgramadores.GetLength(1);
                     columna++)
                {
                    Console.WriteLine(
                        "{0,-15}{1,-20}{2,-15}",
                        "Programador " + fila,
                        modulos[columna],
                        desempenoProgramadores[fila, columna]);
                }
            }
        }

        static void MostrarPromedioModulo(int[,] desempenoProgramadores)
        {
            string[] nombresModulos =
            {
                "Análisis",
                "Desarrollo",
                "Testing",
                "Documentación"
            };

            int modulo = ValidarModulo();
            int suma = 0;

            for (int fila = 0;
                 fila < desempenoProgramadores.GetLength(0);
                 fila++)
            {
                suma += desempenoProgramadores[fila, modulo];
            }

            double promedio =
                (double)suma / desempenoProgramadores.GetLength(0);

            Console.WriteLine(
                "\nEl promedio de horas del módulo {0} es: {1:F2}",
                nombresModulos[modulo],
                promedio);
        }

        static void MostrarTareasSinTiempo(int[,] desempenoProgramadores)
        {
            int contador = 0;

            for (int fila = 0;
                 fila < desempenoProgramadores.GetLength(0);
                 fila++)
            {
                for (int columna = 0;
                     columna < desempenoProgramadores.GetLength(1);
                     columna++)
                {
                    if (desempenoProgramadores[fila, columna] == 0)
                    {
                        contador++;
                    }
                }
            }

            Console.WriteLine(
                "\nSe registraron {0} tareas sin asignación de tiempo.",
                contador);
        }

        static void MostrarPorcentajeTesting(
            int[,] desempenoProgramadores)
        {
            int sumaTesting = 0;
            int sumaGeneral = 0;

            for (int fila = 0;
                 fila < desempenoProgramadores.GetLength(0);
                 fila++)
            {
                for (int columna = 0;
                     columna < desempenoProgramadores.GetLength(1);
                     columna++)
                {
                    sumaGeneral += desempenoProgramadores[fila, columna];
                }

                // La columna 2 corresponde al módulo Testing.
                sumaTesting += desempenoProgramadores[fila, 2];
            }

            if (sumaGeneral == 0)
            {
                Console.WriteLine(
                    "\nNo existen horas registradas para calcular el porcentaje.");

                return;
            }

            double porcentaje =
                (double)sumaTesting * 100 / sumaGeneral;

            Console.WriteLine(
                "\nPorcentaje de esfuerzo dedicado a Testing: {0:F2}%",
                porcentaje);
        }
    }
}
