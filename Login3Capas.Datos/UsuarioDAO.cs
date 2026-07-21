using Dapper;
using Login3Capas.Entidades;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Login3Capas.Datos
{
    public class DAOException : Exception
    {
        public DAOException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
    public class UsuarioDAO
    {
        private readonly string _conn;
        public UsuarioDAO()
        {
            _conn = ConfigurationManager.ConnectionStrings["LoginDB"].ConnectionString;
        }
        public Usuario ObtenerPorNombre(string usuarioName)
        {
            try
            {
                using (var con = new MySqlConnection(_conn))
                {
                    return con.QueryFirstOrDefault<Usuario>("sp_ObtenerUsuarioPorNombre", new { pUsuarioName = usuarioName },
                    commandType: CommandType.StoredProcedure);
                }
            }
            catch (MySqlException ex) // Captura errores específicos de MySQL		
            {
                throw new DAOException("Error al obtener el usuario de la base de datos.", ex);
            }
        }
        public void RegistrarUsuario(string usuarioName, string claveHash)
        {
            using (var con = new MySqlConnection(_conn)) 
            {
                try
                {
                    con.Execute("sp_RegistrarUsuario", new { pUsuarioName = usuarioName, pClaveHash = claveHash },
                        commandType: CommandType.StoredProcedure);
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al registrar el usuario en base de datos.", ex);
                }
            }
        }
        public void RegistrarIntento(string usuarioName, bool exitoso, string ip)
        {
            using (var con = new MySqlConnection(_conn))
            {
                try
                {
                    con.Execute("sp_RegistrarIntento", new { pUsuarioName = usuarioName, pExitoso = exitoso, pIpAddress = ip },
                    commandType: CommandType.StoredProcedure);
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al registrar intento en la base de datos.", ex);
                }
            }
        }

        public void RegistrarPartida(string usuarioName, int puntaje, int velocidadMaxima)
        {
            using (var con = new MySqlConnection(_conn))
            {
                try
                {
                    con.Execute("sp_RegistrarPartida", 
                        new { pUsuarioName = usuarioName, pPuntaje = puntaje, pVelocidadMaxima = velocidadMaxima },
                        commandType: CommandType.StoredProcedure);
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al registrar partida.", ex);
                }
            }
        }
        public List<RankingEntry> ObtenerTop5()
        {
            using (var con = new MySqlConnection(_conn))
            {
                try
                {
                    var resultado = con.Query<RankingEntry>(
                        "sp_ObtenerTop5",
                        commandType: CommandType.StoredProcedure
                    );
                    return resultado.ToList();
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al obtener ranking.", ex);
                }
            }
        }
        public int ObtenerMejorPuntaje(string usuarioName)
        {
            using (var con =new MySqlConnection(_conn))
            {
                try
                {
                    return con.QueryFirstOrDefault<int>("sp_ObtenerMejorPuntaje", 
                        new { pUsuarioName = usuarioName }, commandType: CommandType.StoredProcedure);
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al obtener el mejor puntaje.", ex);
                }
            }
        }

        public void ActualizarMejorPuntaje(string usuarioName, int Puntaje)
        {
            using (var con = new MySqlConnection(_conn))
            {
                try
                {
                    con.Execute("sp_ActualizarMejorPuntaje", 
                        new { pUsuarioName = usuarioName, pPuntaje = Puntaje },
                        commandType: CommandType.StoredProcedure);
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al actualizar el mejor puntaje.", ex);
                }
            }
        }
        public void EliminarUsuario(string usuarioName)
        {
            using (var con = new MySqlConnection(_conn))
            {
                try
                {
                    con.Execute("sp_EliminarUsuario", new { pUsuarioName = usuarioName }, commandType: 
                        CommandType.StoredProcedure);
                }
                catch (MySqlException ex)
                {
                    throw new DAOException("Error al eliminar el usuario de la base de datos.", ex);
                }
            }
        }       
    }
}
