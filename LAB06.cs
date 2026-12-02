using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            GestorLaboratorio gestor = new GestorLaboratorio();

            gestor.RegistrarEquipo("LAP-01", "Laptop Lenovo ThinkPad", "Laptops");
            gestor.RegistrarEquipo("ADP-01", "Adaptador USB-C a HDMI", "Adaptadores");
            gestor.RegistrarEquipo("MOU-01", "Mouse inalámbrico Logitech", "Mouse");
            gestor.RegistrarEquipo("KIT-01", "Kit básico sensores", "Kits básicos");

            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal();
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine()?.Trim();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Código: ");
                        string codReg = Console.ReadLine();
                        Console.Write("Nombre: ");
                        string nomReg = Console.ReadLine();
                        Console.Write("Categoría: ");
                        string catReg = Console.ReadLine();
                        Console.WriteLine(gestor.RegistrarEquipo(codReg, nomReg, catReg));
                        break;

                    case "2":
                        Console.Write("Código de equipo: ");
                        string codPre = Console.ReadLine();
                        Console.Write("Nombre del estudiante: ");
                        string estPre = Console.ReadLine();
                        Console.Write("Fecha simple (ej. 28/11/2026): ");
                        string fecPre = Console.ReadLine();
                        Console.WriteLine(gestor.PrestarEquipo(codPre, estPre, fecPre));
                        break;

                    case "3":
                        Console.Write("Código de equipo a devolver: ");
                        string codDev = Console.ReadLine();
                        Console.WriteLine(gestor.DevolverEquipo(codDev));
                        break;

                    case "4":
                        gestor.ListarDisponibilidad();
                        break;

                    case "5":
                        Console.Write("Categoría a consultar (ej. Laptops, Mouse): ");
                        string catBus = Console.ReadLine();
                        gestor.ConsultarDisponiblesPorCategoria(catBus ?? string.Empty);
                        break;

                    case "6":
                        salir = true;
                        Console.WriteLine("Saliendo del sistema LabTech...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }

      
        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("\n--- SISTEMA DE PRÉSTAMOS LABTECH ---");
            Console.WriteLine("1. Registrar equipo");
            Console.WriteLine("2. Prestar equipo");
            Console.WriteLine("3. Devolver equipo");
            Console.WriteLine("4. Listar disponibilidad de equipos");
            Console.WriteLine("5. Consultar cantidad disponible por categoría");
            Console.WriteLine("6. Salir");
        }
    }
}

