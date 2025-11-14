using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace t3616
{
    public class GestorMascotas
    {
        public string[] mascotas;
        public int contador;

        public GestorMascotas(int capacidad)
        {
            mascotas = new string[capacidad];
            contador = 0;
        }

        // Insertar mascota
        public void Insertar(string nombre)
        {
            if (contador < mascotas.Length)
            {
                mascotas[contador] = nombre;
                contador++;
            }
            else
            {
                Console.WriteLine("No hay más espacio en el arreglo.");
            }
        }

        // Mostrar mascotas
        public void Mostrar()
        {
            if (contador == 0)
            {
                Console.WriteLine("No hay mascotas registradas.");
                return;
            }

            Console.WriteLine("\nMascotas registradas:");
            for (int i = 0; i < contador; i++)
            {
                Console.WriteLine($"{i + 1}. {mascotas[i]}");
            }
        }

        // Ordenar usando Burbuja
        public void OrdenarBurbuja()
        {
            for (int i = 0; i < contador - 1; i++)
            {
                for (int j = 0; j < contador - i - 1; j++)
                {
                    if (String.Compare(mascotas[j], mascotas[j + 1], StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        string aux = mascotas[j];
                        mascotas[j] = mascotas[j + 1];
                        mascotas[j + 1] = aux;
                    }
                }
            }

            Console.WriteLine("Mascotas ordenadas correctamente.");
        }
    }
}

