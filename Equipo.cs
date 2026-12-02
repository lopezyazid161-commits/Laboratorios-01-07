using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_06
{
    public class Equipo
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public bool Disponible { get; set; }
        public string EstudiantePrestamo { get; set; }
        public string FechaPrestamo { get; set; }

        public Equipo(string codigo, string nombre, string categoria)
        {
            Codigo = codigo;
            Nombre = nombre;
            Categoria = categoria;
            Disponible = true;
            EstudiantePrestamo = null;
            FechaPrestamo = null;
        }
    }
}
