using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Login3Capas.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public string UsuarioName { get; set; }
        public string ClaveHash { get; set; }
    }

    public class RankingEntry
    {
        public string UsuarioName { get; set; }
        public int Puntaje { get; set; }
        public int VelocidadMaxima { get; set; }
        public DateTime Fecha { get; set; }
    }
}
