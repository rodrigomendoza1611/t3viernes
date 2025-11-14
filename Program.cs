using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using t3616;

namespace _6414t3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Registro de Mascotas ===");
            Console.Write("¿Cuántas mascotas desea registrar?: ");
            int n = int.Parse(Console.ReadLine());

            GestorMascotas gestor = new GestorMascotas(n);

            int opcion;

            do
            {
                Console.WriteLine("===== MENÚ =====");
                Console.WriteLine("[1] Insertar mascota");
                Console.WriteLine("[2] Mostrar mascotas");
                Console.WriteLine("[3] Ordenar (Burbuja)");
                Console.WriteLine("[4] Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el nombre de la mascota: ");
                        string nombre = Console.ReadLine();
                        gestor.Insertar(nombre);
                        break;

                    case 2:
                        gestor.Mostrar();
                        break;

                    case 3:
                        gestor.OrdenarBurbuja();
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 4);
        }
    }
}
