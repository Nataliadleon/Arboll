using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arboll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion, valor;

            do
            {
                Console.WriteLine("\n--- ÁRBOL BINARIO DE BÚSQUEDA ---");
                Console.WriteLine("1. Insertar valor");
                Console.WriteLine("2. Buscar valor");
                Console.WriteLine("3. Eliminar valor");
                Console.WriteLine("4. Mostrar árbol");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el valor a insertar: ");
                        valor = int.Parse(Console.ReadLine());
                        arbol.Insertar(valor);
                        break;

                    case 2:
                        Console.Write("Ingrese el valor a buscar: ");
                        valor = int.Parse(Console.ReadLine());
                        Console.WriteLine(arbol.Buscar(valor)
                            ? "El valor existe en el árbol."
                            : "El valor no se encontró.");
                        break;

                    case 3:
                        Console.Write("Ingrese el valor a eliminar: ");
                        valor = int.Parse(Console.ReadLine());
                        arbol.Eliminar(valor);
                        break;

                    case 4:
                        arbol.Mostrar();
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}
