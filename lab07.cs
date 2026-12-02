using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_07
{
    internal class Program
    {
        class EntregaDigital
        {
            public string CodigoEstudiante { get; set; }
            public string NombreArchivo { get; set; }
            public int IntentosEnvio { get; set; }
            public double Puntaje { get; set; }
            public string Observaciones { get; set; }

            public EntregaDigital(string codigo, string archivo, int intentos, double puntaje, string observaciones)
            {
                CodigoEstudiante = codigo;
                NombreArchivo = archivo;
                IntentosEnvio = intentos;
                Puntaje = puntaje;
                Observaciones = observaciones;
            }
        }

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

           
            List<EntregaDigital> entregas = CrearEntregasSimuladas();

            Console.WriteLine("=== SISTEMA DE ANÁLISIS DE ENTREGAS DIGITALES (C#) ===");
            Console.WriteLine($"Total de entregas registradas: {entregas.Count}\n");

            double sumaRecursiva = SumarPuntajesRecursivo(entregas, 0);
            double sumaIterativa = SumarPuntajesIterativo(entregas);
            Console.WriteLine($"Sumatoria de puntajes (recursiva): {sumaRecursiva:F1}");
            Console.WriteLine($"Sumatoria de puntajes (iterativa): {sumaIterativa:F1}\n");

            Console.Write("Ingrese código de estudiante a buscar (ej. EST-03): ");
            string codigoBuscado = Console.ReadLine();
            BuscarYMostrarEntrega(entregas, codigoBuscado);

           
            Console.Write("\nIngrese palabra clave a buscar en nombres de archivo (ej. final): ");
            string palabraClave = Console.ReadLine();
            ContarYMostrarArchivos(entregas, palabraClave);

      
            Console.WriteLine("\n--- Función recursiva simple: Potencia ---");
            Console.Write("Ingrese base entera: ");
            bool baseOk = int.TryParse(Console.ReadLine(), out int baseNum);
            Console.Write("Ingrese exponente entero (>= 0): ");
            bool expOk = int.TryParse(Console.ReadLine(), out int exponente);

            if (!baseOk || !expOk || exponente < 0)
            {
                Console.WriteLine("Error de validación: ingrese números enteros válidos y un exponente mayor o igual a 0.");
            }
            else
            {
                long resultadoPotencia = PotenciaRecursiva(baseNum, exponente);
                Console.WriteLine($"{baseNum}^{exponente} = {resultadoPotencia}");
            }
        }

        static List<EntregaDigital> CrearEntregasSimuladas()
        {
            return new List<EntregaDigital>
            {
                new EntregaDigital("EST-01", "practica07_perez_v1.zip", 1, 16.0, "Entrega a tiempo"),
                new EntregaDigital("EST-02", "practica07_gomez_final.zip", 2, 18.5, "Incluye pruebas"),
                new EntregaDigital("EST-03", "practica07_torres_v2.zip", 2, 15.0, "Revisar comentarios"),
                new EntregaDigital("EST-04", "practica07_quispe_final.zip", 1, 19.0, "Código limpio"),
                new EntregaDigital("EST-05", "practica07_ramos_v1.zip", 3, 14.0, "Faltó caso límite"),
                new EntregaDigital("EST-06", "practica07_flores_v2_final.zip", 2, 17.5, "Buen orden"),
                new EntregaDigital("EST-07", "practica07_castro_borrador.zip", 1, 12.0, "Incompleto"),
                new EntregaDigital("EST-08", "practica07_mendoza_final.zip", 1, 18.0, "Cumple requisitos")
            };
        }

     
        static double SumarPuntajesRecursivo(List<EntregaDigital> lista, int indice)
        {
            if (indice >= lista.Count)
            {
                return 0.0;
            }

            return lista[indice].Puntaje + SumarPuntajesRecursivo(lista, indice + 1);
        }

       
        static double SumarPuntajesIterativo(List<EntregaDigital> lista)
        {
            double total = 0.0;
            foreach (EntregaDigital entrega in lista)
            {
                total += entrega.Puntaje;
            }
            return total;
        }

        static void BuscarYMostrarEntrega(List<EntregaDigital> lista, string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("Búsqueda rechazada: el código de estudiante no puede estar vacío.");
                return;
            }

            EntregaDigital encontrada = BuscarCodigoRecursivo(lista, codigo.Trim(), 0);
            if (encontrada != null)
            {
                Console.WriteLine($"Encontrada -> Código: {encontrada.CodigoEstudiante} | Archivo: {encontrada.NombreArchivo} | Intentos: {encontrada.IntentosEnvio} | Puntaje: {encontrada.Puntaje:F1} | Obs: {encontrada.Observaciones}");
            }
            else
            {
                Console.WriteLine($"No se encontró ninguna entrega con el código '{codigo.Trim()}'.");
            }
        }

        static EntregaDigital BuscarCodigoRecursivo(List<EntregaDigital> lista, string codigoBuscado, int indice)
        {
            if (indice >= lista.Count)
            {
                return null;
            }

            if (lista[indice].CodigoEstudiante.Equals(codigoBuscado, StringComparison.OrdinalIgnoreCase))
            {
                return lista[indice];
            }

            return BuscarCodigoRecursivo(lista, codigoBuscado, indice + 1);
        }

        static void ContarYMostrarArchivos(List<EntregaDigital> lista, string palabraClave)
        {
            if (string.IsNullOrWhiteSpace(palabraClave))
            {
                Console.WriteLine("Conteo rechazado: la palabra clave no puede estar vacía.");
                return;
            }

            int cantidad = ContarArchivosPalabraClaveRecursivo(lista, palabraClave.Trim(), 0);
            Console.WriteLine($"Archivos que contienen '{palabraClave.Trim()}': {cantidad}");
        }

      
        static int ContarArchivosPalabraClaveRecursivo(List<EntregaDigital> lista, string palabraClave, int indice)
        {
            if (indice >= lista.Count)
            {
                return 0;
            }

            int coincide = lista[indice].NombreArchivo.IndexOf(palabraClave, StringComparison.OrdinalIgnoreCase) >= 0 ? 1 : 0;
            return coincide + ContarArchivosPalabraClaveRecursivo(lista, palabraClave, indice + 1);
        }

       
        static long PotenciaRecursiva(int baseNum, int exponente)
        {
            if (exponente == 0)
            {
                return 1;
            }

            return baseNum * PotenciaRecursiva(baseNum, exponente - 1);
        }
    }
}
