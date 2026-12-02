using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //OperacionesListasYArreglos();
            //AlgoritmosOrdenamiento();
            MatrizTabular();
        }

        static void OperacionesListasYArreglos()
        {
            int[] puntajesFijos = { 85, 70, 92, 60 };
            List<string> cursos = new List<string> { "Algoritmos", "Base de Datos", "Redes" };

            Console.WriteLine("Lista inicial de cursos: " + string.Join(", ", cursos));

            cursos.Add("Arquitectura"); // Al final
            cursos.Insert(1, "Matemática Discreta"); // En índice 1
            Console.WriteLine("Después de insertar: " + string.Join(", ", cursos));

           
            string objetivo = "Redes";
            int indiceEncontrado = cursos.IndexOf(objetivo);
            Console.WriteLine(indiceEncontrado >= 0
                ? $"Búsqueda: '{objetivo}' encontrado en índice {indiceEncontrado}."
                : $"Búsqueda: '{objetivo}' no existe.");

            
            if (indiceEncontrado >= 0)
            {
                cursos[indiceEncontrado] = "Redes y Seguridad";
            }
            puntajesFijos[1] = 78; // Modifica elemento en arreglo fijo
            Console.WriteLine("Después de modificar: " + string.Join(", ", cursos));
            Console.WriteLine("Arreglo modificado: " + string.Join(", ", puntajesFijos));

            cursos.Remove("Arquitectura"); // Por valor
            if (cursos.Count > 0)
            {
                cursos.RemoveAt(0); // Por posición
            }
            Console.WriteLine("Después de eliminar: " + string.Join(", ", cursos));
        }

        static void AlgoritmosOrdenamiento() 
        {
            int[] originalBurbuja = { 29, 10, 14, 37, 13 };
            int[] originalSeleccion = { 45, 23, 89, 12, 54 };

            Console.WriteLine("Burbuja antes   : " + string.Join(", ", originalBurbuja));
            OrdenarBurbuja(originalBurbuja);
            Console.WriteLine("Burbuja después : " + string.Join(", ", originalBurbuja));

            Console.WriteLine("\nSelección antes : " + string.Join(", ", originalSeleccion));
            OrdenarSeleccion(originalSeleccion);
            Console.WriteLine("Selección después: " + string.Join(", ", originalSeleccion));
        }

        static void OrdenarBurbuja(int[] datos)
        {
            int n = datos.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool huboIntercambio = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (datos[j] > datos[j + 1])
                    {
                        int temp = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = temp;
                        huboIntercambio = true;
                    }
                }
                if (!huboIntercambio) break; 
            }
        }

        static void OrdenarSeleccion(int[] datos)
        {
            int n = datos.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int indiceMenor = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (datos[j] < datos[indiceMenor])
                    {
                        indiceMenor = j;
                    }
                }

                if (indiceMenor != i)
                {
                    int temp = datos[i];
                    datos[i] = datos[indiceMenor];
                }
            }
        }

        static void MatrizTabular()
        {
            string[] estudiantes = { "Ana", "Bruno", "Carla" };
            int[,] notas =
            {
            { 16, 15, 18 },
            { 12, 14, 13 },
            { 19, 17, 18 }
        };

            Console.WriteLine($"{"Estudiante",-12} {"Eval 1",8} {"Eval 2",8} {"Eval 3",8} {"Promedio",10}");
            Console.WriteLine(new string('-', 50));

            int filas = notas.GetLength(0);
            int columnas = notas.GetLength(1);

            for (int i = 0; i < filas; i++)
            {
                int suma = 0;
                Console.Write($"{estudiantes[i],-12}");

                for (int j = 0; j < columnas; j++)
                {
                    int valor = notas[i, j];
                    suma += valor;
                    Console.Write($"{valor,8}");
                }

                double promedio = (double)suma / columnas;
                Console.WriteLine($"{promedio,10:F2}");
            }
        }
    }
}


