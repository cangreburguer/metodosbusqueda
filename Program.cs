using System;
using System.Collections.Generic;

namespace BusquedasApp
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   MENÚ PRINCIPAL - TIPOS DE BÚSQUEDA");
                Console.WriteLine("========================================");
                Console.WriteLine("1) Búsqueda Secuencial");
                Console.WriteLine("2) Búsqueda Binaria");
                Console.WriteLine("3) Búsqueda Externa (Simulada)");
                Console.WriteLine("0) Salir");
                Console.WriteLine("========================================");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = -1;
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        MenuBusquedaSecuencial();
                        break;
                    case 2:
                        MenuBusquedaBinaria();
                        break;
                    case 3:
                        EjercicioBusquedaExterna();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para volver al menú...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        // ==============================
        // PARTE I – BÚSQUEDA SECUENCIAL
        // ==============================
        static void MenuBusquedaSecuencial()
        {
            Console.Clear();
            Console.WriteLine("==== BÚSQUEDA SECUENCIAL ====");
            Console.WriteLine("1) Verificar asistencia en lista");
            Console.WriteLine("2) Revisar si un producto está agotado");
            Console.Write("Seleccione un ejercicio: ");
            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }
            Console.Clear();

            switch (opcion)
            {
                case 1:
                    EjercicioAsistencia();
                    break;
                case 2:
                    EjercicioProductoAgotado();
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

        // Ejercicio 1 - Verificar asistencia
        static void EjercicioAsistencia()
        {
            string[] nombres = { "Fherdy", "Elian", "Deivi", "Oliver", "José", "Elías", "Carlos", "Pedro" };

            Console.WriteLine("LISTA DE ESTUDIANTES INSCRITOS:");
            foreach (var nombre in nombres)
                Console.WriteLine($"- {nombre}");

            Console.WriteLine("\n--------------------------------");
            Console.Write("Ingrese el nombre del estudiante a verificar: ");
            string nombreBuscado = Console.ReadLine();

            bool encontrado = false;
            foreach (var nombre in nombres)
            {
                if (nombre.Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    encontrado = true;
                    break;
                }
            }

            Console.WriteLine("\n--------------------------------");
            if (encontrado)
                Console.WriteLine($"{nombreBuscado} está presente en la lista de asistencia.");
            else
                Console.WriteLine($"{nombreBuscado} no está en la lista.");
        }

        // Ejercicio 2 - Revisar si un producto está agotado
        static void EjercicioProductoAgotado()
        {
            string[] productos = { "Leche", "Pan", "Queso", "Huevos", "Cereal", "Café", "Azúcar", "Aceite" };
            string[] agotados = { "Pan", "Queso", "Aceite" };

            Console.WriteLine("LISTA DE PRODUCTOS DISPONIBLES EN TIENDA:");
            foreach (var p in productos)
                Console.WriteLine($"- {p}");

            Console.WriteLine("\n--------------------------------");
            Console.Write("Ingrese el producto a consultar: ");
            string producto = Console.ReadLine();

            bool agotado = false;
            int posicion = -1;
            for (int i = 0; i < agotados.Length; i++)
            {
                if (agotados[i].Equals(producto, StringComparison.OrdinalIgnoreCase))
                {
                    agotado = true;
                    posicion = i;
                    break;
                }
            }

            Console.WriteLine("\n--------------------------------");
            if (agotado)
                Console.WriteLine($"El producto '{producto}' está actualmente AGOTADO (posición {posicion}).");
            else
                Console.WriteLine($"El producto '{producto}' está disponible en tienda.");
        }

        // ==============================
        // PARTE II – BÚSQUEDA BINARIA
        // ==============================
        static void MenuBusquedaBinaria()
        {
            Console.Clear();
            Console.WriteLine("==== BÚSQUEDA BINARIA ====");
            Console.WriteLine("1) Buscar calificación específica");
            Console.WriteLine("2) Validar código de descuento");
            Console.Write("Seleccione un ejercicio: ");
            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }
            Console.Clear();

            switch (opcion)
            {
                case 1:
                    EjercicioBuscarNota();
                    break;
                case 2:
                    EjercicioCodigoDescuento();
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }

        // Ejercicio 1 - Buscar calificación específica
        static void EjercicioBuscarNota()
        {
            string[] estudiantes = { "Fherdy", "Elian", "Deivi", "Oliver", "José", "Elías", "Carlos", "Pedro" };
            int[] notas = { 65, 70, 72, 75, 80, 85, 90, 95 };

            Console.WriteLine("LISTADO DE ESTUDIANTES Y SUS CALIFICACIONES:");
            for (int i = 0; i < estudiantes.Length; i++)
                Console.WriteLine($"{estudiantes[i],-10} -> {notas[i]} puntos");

            Console.WriteLine("\n--------------------------------");
            Console.Write("Ingrese la nota a buscar: ");
            if (!int.TryParse(Console.ReadLine(), out int notaBuscada))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }

            int inicio = 0;
            int fin = notas.Length - 1;
            bool encontrada = false;

            while (inicio <= fin)
            {
                int medio = (inicio + fin) / 2;
                if (notas[medio] == notaBuscada)
                {
                    Console.WriteLine($"\nLa nota {notaBuscada} fue obtenida por {estudiantes[medio]}.");
                    encontrada = true;
                    break;
                }
                else if (notas[medio] < notaBuscada)
                    inicio = medio + 1;
                else
                    fin = medio - 1;
            }

            if (!encontrada)
                Console.WriteLine($"\nNingún estudiante obtuvo exactamente {notaBuscada} puntos.");
        }

        // Ejercicio 2 - Validación de código de descuento
        static void EjercicioCodigoDescuento()
        {
            int[] codigosDescuento = { 101, 205, 309, 412, 518, 624, 730, 845, 960 };

            Console.WriteLine("CÓDIGOS DE DESCUENTO DISPONIBLES:");
            foreach (var c in codigosDescuento)
                Console.WriteLine($"- {c}");

            Console.WriteLine("\n--------------------------------");
            Console.Write("Ingrese el código de descuento a validar: ");
            if (!int.TryParse(Console.ReadLine(), out int codigo))
            {
                Console.WriteLine("Entrada inválida.");
                return;
            }

            int inicio = 0;
            int fin = codigosDescuento.Length - 1;
            bool valido = false;

            while (inicio <= fin)
            {
                int medio = (inicio + fin) / 2;
                if (codigosDescuento[medio] == codigo)
                {
                    valido = true;
                    break;
                }
                else if (codigosDescuento[medio] < codigo)
                    inicio = medio + 1;
                else
                    fin = medio - 1;
            }

            Console.WriteLine("\n--------------------------------");
            if (valido)
                Console.WriteLine($"El código {codigo} es válido y se puede aplicar.");
            else
                Console.WriteLine($"El código {codigo} no existe o no es válido.");
        }

        // ==============================
        // PARTE III – BÚSQUEDA EXTERNA (Simulada)
        // ==============================
        static void EjercicioBusquedaExterna()
        {
            Console.WriteLine("==== BÚSQUEDA EXTERNA SIMULADA ====");

            List<string> cedulas = new List<string>();
            for (int i = 0; i < 1000; i++)
            {
                // Prefijo 3 dígitos + 8 dígitos consecutivos = 11 dígitos en total
                cedulas.Add("001" + (10000000 + i).ToString("D8"));
            }

            Console.WriteLine("Ejemplo de cédulas registradas (total: 1000):");
            for (int i = 0; i < 10; i++)
                Console.WriteLine($"- {cedulas[i]}");
            Console.WriteLine("...");

            Console.WriteLine("\n--------------------------------");
            Console.Write("Ingrese el número de cédula a buscar (11 dígitos): ");
            string cedulaBuscada = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(cedulaBuscada) || cedulaBuscada.Length != 11)
            {
                Console.WriteLine("\nLa cédula debe tener exactamente 11 dígitos numéricos.");
                return;
            }

            bool encontrado = false;
            foreach (var cedula in cedulas)
            {
                if (cedula.Equals(cedulaBuscada))
                {
                    encontrado = true;
                    break;
                }
            }

            Console.WriteLine("\n--------------------------------");
            if (encontrado)
                Console.WriteLine($"La cédula {cedulaBuscada} fue encontrada en el registro masivo.");
            else
                Console.WriteLine($"La cédula {cedulaBuscada} no se encuentra en el registro.");
        }
    }
}
