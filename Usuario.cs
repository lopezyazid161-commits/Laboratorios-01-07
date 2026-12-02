using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_04
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Ciudad { get; set; }

        public Usuario(string nombre, string email, string ciudad)
        {
            Nombre = nombre;
            Email = email;
            Ciudad = ciudad;
        }

        public override string ToString()
        {
            return $"{Nombre} | {Email} | {Ciudad}";
        }
    }
}
