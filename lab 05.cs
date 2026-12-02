using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_5
{
    internal class Program
    {
        struct Contacto
        {
            public int Id;
            public string Nombre;
            public string Telefono;

            public override string ToString() => $"{Id},{Nombre},{Telefono}";
        }


        private const string ArchivoTexto = "contactos.txt";
        private const string ArchivoBinario = "contactos.bin";
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var iniciales = new List<Contacto>
            {
                new Contacto { Id = 1, Nombre = "Ana", Telefono = "999123456" },
                new Contacto { Id = 2, Nombre = "Luis", Telefono = "998456789" }
            };
            GuardarEnTexto(iniciales, sobrescribir: true);

           
            LeerLineaPorLinea(ArchivoTexto);

            
            Console.Write("\n¿Deseas agregar un nuevo contacto al archivo de texto? (s/n): ");
            string resp = Console.ReadLine()?.Trim().ToLower();
            if (resp == "s")
            {
                Contacto nuevo = LeerContactoDesdeTeclado();
                GuardarEnTexto(new List<Contacto> { nuevo }, sobrescribir: false);
            }

            
            ProcesarContactosTexto(ArchivoTexto, "Ana");

            
            List<Contacto> todos = CargarDesdeTexto(ArchivoTexto);
            GuardarEnBinario(todos, ArchivoBinario);
            LeerDesdeBinario(ArchivoBinario);

            
            Console.WriteLine("\nProceso finalizado. Archivos cerrados y recursos liberados.");
        }

        static Contacto LeerContactoDesdeTeclado()
        {
            int id;
            while (true)
            {
                Console.Write("Ingrese ID (entero): ");
                if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                    break;
                Console.WriteLine("ID inválido. Intente nuevamente.");
            }

            string nombre;
            do
            {
                Console.Write("Ingrese Nombre: ");
                nombre = (Console.ReadLine() ?? string.Empty).Trim();
            } while (string.IsNullOrEmpty(nombre));

            string telefono;
            do
            {
                Console.Write("Ingrese Teléfono: ");
                telefono = (Console.ReadLine() ?? string.Empty).Trim();
            } while (string.IsNullOrEmpty(telefono));

            return new Contacto { Id = id, Nombre = nombre, Telefono = telefono };
        }

        static void GuardarEnTexto(List<Contacto> contactos, bool sobrescribir)
        {
            using (StreamWriter writer = new StreamWriter(ArchivoTexto, append: !sobrescribir))
            {
                foreach (var c in contactos)
                {
                    writer.WriteLine(c.ToString());
                }
            }
            Console.WriteLine(sobrescribir
                ? $"Archivo '{ArchivoTexto}' creado/sobrescrito correctamente."
                : $"Registro añadido a '{ArchivoTexto}' sin sobrescribir.");
        }

        static void LeerLineaPorLinea(string ruta)
        {
            Console.WriteLine($"\n--- Contenido de '{ruta}' (línea por línea) ---");
            if (!File.Exists(ruta))
            {
                Console.WriteLine("El archivo no existe.");
                return;
            }

            using (StreamReader reader = new StreamReader(ruta))
            {
                string linea;
                int numLinea = 1;
                while ((linea = reader.ReadLine()) != null)
                {
                    Console.WriteLine($"Línea {numLinea++}: {linea}");
                }
            }
        }

        static List<Contacto> CargarDesdeTexto(string ruta)
        {
            var lista = new List<Contacto>();
            if (!File.Exists(ruta)) return lista;

            using (StreamReader reader = new StreamReader(ruta))
            {
                string linea;
                while ((linea = reader.ReadLine()) != null)
                {
                    string[] partes = linea.Split(',');
                    if (partes.Length == 3 && int.TryParse(partes[0], out int id))
                    {
                        lista.Add(new Contacto
                        {
                            Id = id,
                            Nombre = partes[1].Trim(),
                            Telefono = partes[2].Trim()
                        });
                    }
                }
            }
            return lista;
        }

        static void ProcesarContactosTexto(string ruta, string nombreBuscado)
        {
            List<Contacto> contactos = CargarDesdeTexto(ruta);
            Console.WriteLine($"\n--- Procesamiento de datos ---");
            Console.WriteLine($"Total de contactos registrados: {contactos.Count}");

            foreach (var c in contactos)
            {
                if (c.Nombre.Equals(nombreBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Búsqueda ('{nombreBuscado}') -> ID: {c.Id}, Nombre: {c.Nombre}, Teléfono: {c.Telefono}");
                }
            }
        }

        static void GuardarEnBinario(List<Contacto> contactos, string ruta)
        {
            using (FileStream fs = new FileStream(ruta, FileMode.Create, FileAccess.Write))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write(contactos.Count);
                foreach (var c in contactos)
                {
                    bw.Write(c.Id);
                    bw.Write(c.Nombre);
                    bw.Write(c.Telefono);
                }
            }
            Console.WriteLine($"\nDatos guardados en archivo binario '{ruta}'.");
        }

        static void LeerDesdeBinario(string ruta)
        {
            Console.WriteLine($"\n--- Lectura desde archivo binario '{ruta}' ---");
            if (!File.Exists(ruta))
            {
                Console.WriteLine("El archivo binario no existe.");
                return;
            }

            using (FileStream fs = new FileStream(ruta, FileMode.Open, FileAccess.Read))
            using (BinaryReader br = new BinaryReader(fs))
            {
                int cantidad = br.ReadInt32();
                for (int i = 0; i < cantidad; i++)
                {
                    int id = br.ReadInt32();
                    string nombre = br.ReadString();
                    string telefono = br.ReadString();
                    Console.WriteLine($"ID: {id} | Nombre: {nombre} | Teléfono: {telefono}");
                }
            }
        }
 
    }
}



