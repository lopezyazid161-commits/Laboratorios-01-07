using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_06
{
    public class ValidadorPrestamo
    {
        public static bool EsTextoValido(string valor, string campo, out string mensajeError)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                mensajeError = $"El campo '{campo}' no puede estar vacío.";
                return false;
            }

            mensajeError = string.Empty;
            return true;
        }

      
        public static bool ExisteEquipo(List<Equipo> equipos, string codigo, out Equipo equipoEncontrado, out string mensajeError)
        {
            foreach (Equipo item in equipos)
            {
                if (item.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase))
                {
                    equipoEncontrado = item;
                    mensajeError = string.Empty;
                    return true;
                }
            }

            equipoEncontrado = null;
            mensajeError = $"No existe ningún equipo con el código '{codigo}'.";
            return false;
        }

        
        public static bool EstaDisponible(Equipo equipo, out string mensajeError)
        {
            if (!equipo.Disponible)
            {
                mensajeError = $"El equipo '{equipo.Codigo}' ({equipo.Nombre}) no está disponible (prestado a {equipo.EstudiantePrestamo}).";
                return false;
            }

            mensajeError = string.Empty;
            return true;
        }
    }
}
