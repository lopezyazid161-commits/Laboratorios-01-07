using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. MANIPULACIÓN DE CADENAS DE TEXTO ===");
            string textoOriginal = "Soporte academico en Lima para estudiantes de ingenieria";
            Console.WriteLine($"Texto original : \"{textoOriginal}\"");

              string subcadena = textoOriginal.Substring(0, 17);
            Console.WriteLine($"Substring(0, 17): \"{subcadena}\"");

                   string palabraBuscar = "Lima";
            int indice = textoOriginal.IndexOf(palabraBuscar, StringComparison.OrdinalIgnoreCase);
            Console.WriteLine($"IndexOf(\"{palabraBuscar}\"): {(indice >= 0 ? $"encontrado en índice {indice}" : "no encontrado")}");

                string textoReemplazado = textoOriginal.Replace("Lima", "Arequipa");
            Console.WriteLine($"Replace(\"Lima\", \"Arequipa\"): \"{textoReemplazado}\"");

                        string[] partes = textoOriginal.Split(' ');
            Console.WriteLine($"Split(' ') -> {partes.Length} partes: [{string.Join(", ", partes)}]");

            Console.WriteLine("\n=== 2. LISTAS PARALELAS (NOMBRES Y EDADES) ===");
            List<string> nombres = new List<string> { "Camila", "Diego", "Elena", "Mateo" };
            List<int> edades = new List<int> { 20, 22, 19, 21 };

            string nombreBuscado = "Elena";
            int edadEncontrada = BuscarEdadPorNombre(nombres, edades, nombreBuscado);
            Console.WriteLine(edadEncontrada >= 0
                ? $"Persona buscada: {nombreBuscado} -> Edad: {edadEncontrada}"
                : $"Persona buscada: {nombreBuscado} -> No encontrada.");

            Console.WriteLine("\n=== 3. ESTRUCTURA COMBINADA (LISTA DE OBJETOS) ===");
            List<Usuario> usuarios = new List<Usuario>
        {
            new Usuario("Valeria Soto", "vsoto@uni.edu.pe", "Lima"),
            new Usuario("Carlos Quispe", "cquispe@uni.edu.pe", "Cusco"),
            new Usuario("Andres Luna", "aluna@uni.edu.pe", "Lima"),
            new Usuario("Sofia Diaz", "sdiaz@uni.edu.pe", "Trujillo")
        };

            foreach (Usuario u in usuarios)
            {
                Console.WriteLine(" - " + u);
            }

            Console.WriteLine("\n=== 4. BÚSQUEDA TEXTUAL POR CIUDAD ===");
            string ciudadFiltro = "Lima";
            List<Usuario> coincidenciasCiudad = usuarios
                .Where(u => u.Ciudad.IndexOf(ciudadFiltro, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            Console.WriteLine($"Coincidencias para ciudad \"{ciudadFiltro}\" ({coincidenciasCiudad.Count}):");
            foreach (Usuario u in coincidenciasCiudad)
            {
                Console.WriteLine($" * {u.Nombre} ({u.Email}) - {u.Ciudad}");
            }

            Console.WriteLine("\n=== 5. ORDENAMIENTO ALFABÉTICO DE NOMBRES ===");
            List<string> nombresOrdenados = usuarios
                .Select(u => u.Nombre)
                .OrderBy(n => n, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

            Console.WriteLine("Nombres ordenados alfabéticamente:");
            for (int i = 0; i < nombresOrdenados.Count; i++)
            {
                Console.WriteLine($" {i + 1}. {nombresOrdenados[i]}");
            }
        }

        static int BuscarEdadPorNombre(List<string> nombres, List<int> edades, string objetivo)
        {
            for (int i = 0; i < nombres.Count; i++)
            {
                if (string.Equals(nombres[i], objetivo, StringComparison.OrdinalIgnoreCase))
                {
                    return edades[i];
                }
            }
            return -1;
        }
    }
}
