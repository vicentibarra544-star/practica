using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> Productos = new Dictionary<int, string>();
            int Opcion;
            int Codigo;
            string Nombre;
            do
            {
                Console.WriteLine("== BIENVENIDO ==");
                Console.WriteLine("1. Registro de 3 Productos");
                Console.WriteLine("2. Mostrar Listado de Productos");
                Console.WriteLine("3. Busqueda por Id");
                Console.WriteLine("4. Salir");
                Console.WriteLine("Selecciona una Opcion");
                Opcion = int.Parse(Console.ReadLine());


                switch (Opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine();
                            Console.WriteLine($"Ingrese el Id del Producto {i + 1}");
                            Codigo = int.Parse(Console.ReadLine());
                            Console.WriteLine($"Ingrese el Nombre del Producto {i + 1}");
                            Nombre = Console.ReadLine();
                            Productos.Add(Codigo, Nombre);
                            Console.WriteLine();
                            Console.WriteLine("Ingreso Ecxitoso");

                        }
                        break;
                        case 2:
                        foreach (var item in Productos)
                        {
                            Console.WriteLine("Codigo: " + item.Key + " Nombre de producto: " + item.Value);
                        }

                        break; 
                        case 3:
                        if (Productos.Count == 0)
                        {
                            Console.WriteLine("No tienes nada Registrado");
                        }
                        else
                        {
                            Console.WriteLine(" == Buscar Usuario por Id == ");
                            Console.WriteLine("Ingresa el Id a Buscar");
                            Codigo = int.Parse(Console.ReadLine());

                            if (Productos.ContainsKey(Codigo))
                            {
                                Console.WriteLine("Esudiante Encontrado...");
                                Console.WriteLine($"Nombre de Producto {Productos[Codigo]}, ");
                            }
                            else
                            {
                                Console.WriteLine("El id No Existe");
                            }
                        }
                        break;
                    case 4:
                        Console.WriteLine("Gracias por usar este sistemaaa.....");
                        break;
                }
            }
            while (Opcion != 3);

        }
    }
}
