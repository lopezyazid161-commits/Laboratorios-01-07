using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int CapacidadMaxima = 10;
            const int LongitudMinimaCodigo = 6;

            string[] codigos = new string[CapacidadMaxima];
            string[] nombres = new string[CapacidadMaxima];
            string[] tipos = new string[CapacidadMaxima];
            string[] prioridades = new string[CapacidadMaxima];
            string[] descripciones = new string[CapacidadMaxima];
            int totalSolicitudes = 0;

            string opcion;
            do
            {
                MostrarMenuPrincipal();
                Console.Write("Seleccione una opción: ");
                opcion = (Console.ReadLine() ?? string.Empty).Trim();

                switch (opcion)
                {
                    case "1":
                        if (totalSolicitudes < CapacidadMaxima)
                        {
                            bool registrada = RegistrarSolicitud(
                                codigos,
                                nombres,
                                tipos,
                                prioridades,
                                descripciones,
                                ref totalSolicitudes,
                                LongitudMinimaCodigo
                            );

                            if (registrada)
                            {
                                Console.WriteLine("\n[OK] Solicitud registrada correctamente.");
                                int indice = totalSolicitudes - 1;
                                MostrarResumenSolicitud(
                                    codigos[indice],
                                    nombres[indice],
                                    tipos[indice],
                                    prioridades[indice],
                                    descripciones[indice]
                                );
                            }
                        }
                        else
                        {
                            Console.WriteLine("\n[AVISO] Se alcanzó el límite máximo de solicitudes en esta sesión.");
                        }
                        break;

                    case "2":
                        ListarSolicitudes(codigos, nombres, tipos, prioridades, descripciones, totalSolicitudes);
                        break;

                    case "3":
                        Console.WriteLine("\nCerrando módulo de Soporte Académico...");
                        break;

                    default:
                        Console.WriteLine("\n[ERROR] Opción no válida. Elija 1, 2 o 3.");
                        break;
                }
            } while (opcion != "3");
        }
        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("   SOPORTE ACADÉMICO - REGISTRO DE CASOS");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Registrar nueva solicitud");
            Console.WriteLine("2. Ver solicitudes registradas");
            Console.WriteLine("3. Salir");
            Console.WriteLine("==========================================");
        }


        static bool ValidarTextoObligatorio(string texto)
        {
            string limpio = (texto ?? string.Empty).Trim();
            return limpio.Length > 0;
        }

        
        static bool ValidarCodigoEstudiante(string codigo, int longitudMinima)
        {
            if (!ValidarTextoObligatorio(codigo))
            {
                return false;
            }

            string codigoLimpio = codigo.Trim();
            return codigoLimpio.Length >= longitudMinima;
        }

        
        static bool ValidarTipoConsulta(string tipo)
        {
            string normalizado = (tipo ?? string.Empty).Trim().ToLowerInvariant();
            return normalizado == "matricula"
                || normalizado == "pagos"
                || normalizado == "constancia"
                || normalizado == "plataforma"
                || normalizado == "otro";
        }

        static string AsignarPrioridad(string tipo)
        {
            string normalizado = (tipo ?? string.Empty).Trim().ToLowerInvariant();

            if (normalizado == "plataforma" || normalizado == "pagos")
            {
                return "Alta";
            }

            if (normalizado == "matricula" || normalizado == "constancia")
            {
                return "Media";
            }

            return "Baja";
        }

        static void MostrarResumenSolicitud(
            string codigo,
            string nombre,
            string tipo,
            string prioridad,
            string descripcion)
        {
            string etiqueta = "Resumen de Atención";
            Console.WriteLine($"\n--- {etiqueta} ---");
            Console.WriteLine($"Código      : {codigo}");
            Console.WriteLine($"Estudiante  : {nombre}");
            Console.WriteLine($"Tipo        : {tipo}");
            Console.WriteLine($"Prioridad   : {prioridad}");
            Console.WriteLine($"Descripción : {descripcion}");
            Console.WriteLine("---------------------------");
        }

        
        static bool RegistrarSolicitud(
            string[] codigos,
            string[] nombres,
            string[] tipos,
            string[] prioridades,
            string[] descripciones,
            ref int totalSolicitudes,
            int longitudMinimaCodigo)
        {
            Console.Write($"Ingrese código de estudiante (mín. {longitudMinimaCodigo} caracteres): ");
            string codigo = (Console.ReadLine() ?? string.Empty).Trim();
            if (!ValidarCodigoEstudiante(codigo, longitudMinimaCodigo))
            {
                Console.WriteLine("[ERROR] Código inválido: no puede estar vacío y debe cumplir la longitud mínima.");
                return false;
            }

            Console.Write("Ingrese nombre del estudiante: ");
            string nombre = (Console.ReadLine() ?? string.Empty).Trim();
            if (!ValidarTextoObligatorio(nombre))
            {
                Console.WriteLine("[ERROR] El nombre es obligatorio.");
                return false;
            }

            Console.Write("Tipo de consulta (matricula, pagos, constancia, plataforma, otro): ");
            string tipo = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
            if (!ValidarTipoConsulta(tipo))
            {
                Console.WriteLine("[ERROR] Tipo de consulta no permitido.");
                return false;
            }

            Console.Write("Descripción breve: ");
            string descripcion = (Console.ReadLine() ?? string.Empty).Trim();
            if (!ValidarTextoObligatorio(descripcion))
            {
                Console.WriteLine("[ERROR] La descripción es obligatoria.");
                return false;
            }

            string prioridad = AsignarPrioridad(tipo);

            codigos[totalSolicitudes] = codigo;
            nombres[totalSolicitudes] = nombre;
            tipos[totalSolicitudes] = tipo;
            prioridades[totalSolicitudes] = prioridad;
            descripciones[totalSolicitudes] = descripcion;
            totalSolicitudes++;

            return true;
        }

     
        static void ListarSolicitudes(
            string[] codigos,
            string[] nombres,
            string[] tipos,
            string[] prioridades,
            string[] descripciones,
            int totalSolicitudes)
        {
            if (totalSolicitudes == 0)
            {
                Console.WriteLine("\nNo hay solicitudes registradas aún.");
                return;
            }

            Console.WriteLine($"\nTotal de solicitudes registradas: {totalSolicitudes}");
            for (int i = 0; i < totalSolicitudes; i++)
            {
                Console.WriteLine($"\nRegistro #{i + 1}");
                MostrarResumenSolicitud(codigos[i], nombres[i], tipos[i], prioridades[i], descripciones[i]);
            }
        }

    }
    
}
