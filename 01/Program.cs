using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> notas = new Dictionary<int, string>();
            int Opcion;
            int Id;
            string Nombre;
            do
            {
                Console.WriteLine("== BIENVENIDO ==");
                Console.WriteLine("1. Registro de 3 Estudiantes");
                Console.WriteLine("2. Busqueda por Id");
                Console.WriteLine("3. Salir");
                Console.WriteLine("Selecciona una Opcion");
                Opcion = int.Parse(Console.ReadLine()); 
                

                switch(Opcion)
                {
                    case 1:
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine();
                            Console.WriteLine($"Ingrese el Id del estudiante {i + 1}");
                            Id = int.Parse(Console.ReadLine());
                            Console.WriteLine($"Ingrese el Nombre del Estudiante {i+1}");
                            Nombre = Console.ReadLine();
                            notas.Add( Id, Nombre );
                            Console.WriteLine();
                            Console.WriteLine("Ingreso Ecxitoso");

                        }
                        break; 
                        case 2:
                        if (notas.Count == 0)
                        {
                            Console.WriteLine("No tienes nada Registrado");
                        }
                        else
                        {
                            Console.WriteLine(" == Buscar Usuario por Id == ");
                            Console.WriteLine("Ingresa el Id a Buscar");
                            Id = int.Parse(Console.ReadLine());

                            if (notas.ContainsKey (Id ))
                            {
                                Console.WriteLine("Esudiante Encontrado...");
                                Console.WriteLine($"Nombre de Esrudiante {notas[Id]}, ");
                            }
                            else
                            {
                                Console.WriteLine("El id No Existe");
                            }
                        }
                        break;
                        case 3:
                        Console.WriteLine("Gracias por usar este sistemaaa.....");
                        break;
                }
            }
            while (Opcion != 3);   


        }
    }
}
