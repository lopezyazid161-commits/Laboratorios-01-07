using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laboratorio_06
{
    public class GestorLaboratorio
    {
        private readonly List<Equipo> _equipos = new List<Equipo>();

        public string RegistrarEquipo(string codigo, string nombre, string categoria)
        {
            
            if (!ValidadorPrestamo.EsTextoValido(codigo, "Código", out string errCod)) return errCod;
            if (!ValidadorPrestamo.EsTextoValido(nombre, "Nombre", out string errNom)) return errNom;
            if (!ValidadorPrestamo.EsTextoValido(categoria, "Categoría", out string errCat)) return errCat;

            string codigoLimpio = codigo.Trim().ToUpperInvariant();
            if (ValidadorPrestamo.ExisteEquipo(_equipos, codigoLimpio, out _, out _))
            {
                return $"Ya existe un equipo registrado con el código '{codigoLimpio}'.";
            }

            _equipos.Add(new Equipo(codigoLimpio, nombre.Trim(), categoria.Trim()));
            return $"Equipo '{codigoLimpio}' ({nombre.Trim()}) registrado como disponible.";
        }

        public string PrestarEquipo(string codigo, string estudiante, string fechaSimple)
        {
            if (!ValidadorPrestamo.EsTextoValido(codigo, "Código de equipo", out string errCod)) return errCod;
            if (!ValidadorPrestamo.EsTextoValido(estudiante, "Estudiante", out string errEst)) return errEst;
            if (!ValidadorPrestamo.EsTextoValido(fechaSimple, "Fecha", out string errFec)) return errFec;

            string codigoLimpio = codigo.Trim().ToUpperInvariant();
            if (!ValidadorPrestamo.ExisteEquipo(_equipos, codigoLimpio, out Equipo equipo, out string errExiste) || equipo == null)
            {
                return errExiste;
            }

            if (!ValidadorPrestamo.EstaDisponible(equipo, out string errDisp))
            {
                return errDisp;
            }

            equipo.Disponible = false;
            equipo.EstudiantePrestamo = estudiante.Trim();
            equipo.FechaPrestamo = fechaSimple.Trim();

            return $"Préstamo registrado: equipo '{equipo.Codigo}' asignado a {equipo.EstudiantePrestamo} el {equipo.FechaPrestamo}.";
        }

        public string DevolverEquipo(string codigo)
        {
            // Reutiliza validación de texto y existencia del equipo
            if (!ValidadorPrestamo.EsTextoValido(codigo, "Código de equipo", out string errCod)) return errCod;

            string codigoLimpio = codigo.Trim().ToUpperInvariant();
            if (!ValidadorPrestamo.ExisteEquipo(_equipos, codigoLimpio, out Equipo equipo, out string errExiste) || equipo == null)
            {
                return errExiste;
            }

            if (equipo.Disponible)
            {
                return $"El equipo '{equipo.Codigo}' ya se encuentra disponible.";
            }

            equipo.Disponible = true;
            equipo.EstudiantePrestamo = null;
            equipo.FechaPrestamo = null;

            return $"Devolución registrada: el equipo '{equipo.Codigo}' ahora está disponible.";
        }

        public void ListarDisponibilidad()
        {
            Console.WriteLine("\n=== ESTADO DE EQUIPOS (LABTECH) ===");
            if (_equipos.Count == 0)
            {
                Console.WriteLine("No hay equipos registrados.");
                return;
            }

            foreach (Equipo eq in _equipos)
            {
                string estado = eq.Disponible ? "Disponible" : $"No disponible (Prestado a: {eq.EstudiantePrestamo}, Fecha: {eq.FechaPrestamo})";
                Console.WriteLine($"[{eq.Codigo}] {eq.Nombre} | Categoría: {eq.Categoria} | Estado: {estado}");
            }
        }

        public void ConsultarDisponiblesPorCategoria(string categoria)
        {
            if (!ValidadorPrestamo.EsTextoValido(categoria, "Categoría", out string errCat))
            {
                Console.WriteLine(errCat);
                return;
            }

            int disponibles = 0;
            foreach (Equipo eq in _equipos)
            {
                if (eq.Categoria.Equals(categoria.Trim(), StringComparison.OrdinalIgnoreCase) && eq.Disponible)
                {
                    disponibles++;
                }
            }

            Console.WriteLine($"Equipos disponibles en la categoría '{categoria.Trim()}': {disponibles}");
        }
    }
}
