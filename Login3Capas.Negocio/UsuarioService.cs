using System;
using Login3Capas.Datos;
using Login3Capas.Entidades;
using BCrypt.Net;
using System.Net;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using Dapper;



namespace Login3Capas.Negocio
{
    public class UsuarioService
    {
        private readonly UsuarioDAO _dao = new UsuarioDAO();
        public (bool ok, string mensaje) RegistrarUsuario(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                return (false, "El usuario no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(clave) || clave.Length < 6)
                return (false, "La clave debe tener al menos 6 caracteres.");

            try
            {
                var existe = _dao.ObtenerPorNombre(usuario);
                if (existe != null)
                    return (false, "El usuario ya está registrado.");

                string hash = BCrypt.Net.BCrypt.HashPassword(clave);
                _dao.RegistrarUsuario(usuario, hash);
                return (true, "Usuario registrado con éxito.");
            }
            catch (Exception)
            {                
                return (false, "Error del sistema al registrar. Por favor, intente más tarde.");
            }
        }
        public (bool ok, string mensaje) IniciarSesion(string usuario, string clave)
        {
            try
            {
                var usr = _dao.ObtenerPorNombre(usuario);
                bool ok = usr != null && BCrypt.Net.BCrypt.Verify(clave, usr.ClaveHash);

                _dao.RegistrarIntento(usuario, ok, ObtenerIp());

                return ok ? (true, "Bienvenido") : (false, "Usuario o clave incorrectos.");
            }
            catch (DAOException)
            {                
                return (false, "No se pudo conectar al servidor. Intente mas tarde.");
            }
        }
        private string ObtenerIp()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return ip.ToString();
            return "0.0.0.0";
        }

        public int ObtenerMejorPuntaje(string usuario) => _dao.ObtenerMejorPuntaje(usuario);

        public bool GuardarPuntajeSiEsMejor(string usuario, int puntaje)
        {
            int anterior = _dao.ObtenerMejorPuntaje(usuario);
            if(puntaje > anterior)
            {
                _dao.ActualizarMejorPuntaje(usuario, puntaje);
                return true;
            }
            return false;

        }

        public void RegistrarPartida(string usuario, int puntaje, int velocidadMaxima)
        {
            try
            {
                _dao.RegistrarPartida(usuario, puntaje, velocidadMaxima);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar partida: " + ex.Message, ex);
            }
        }
        public List<RankingEntry> ObtenerTop5()
        {
            try
            {
                return _dao.ObtenerTop5();
            }
            catch (DAOException ex)
            {
                // Retorna lista vacía o lanza la excepción según tu lógica
                throw new Exception("Error al obtener el ranking: " + ex.Message, ex);
            }
        }
        public (bool ok, string mensaje) EliminarUsuario(string usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                return (false, "El nombre de usuario es inválido.");

            try
            {
                _dao.EliminarUsuario(usuario);
                return (true, "La cuenta ha sido eliminada con éxito.");
            }
            catch (Exception) 
            {
                return (false, "Error al eliminar la cuenta. Por favor, intente de nuevo.");
            }
        }
    }
}
