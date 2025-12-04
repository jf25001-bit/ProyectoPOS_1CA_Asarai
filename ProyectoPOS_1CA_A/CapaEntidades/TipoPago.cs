using ProyectoPOS_1CA_A.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    public class TipoPago
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

    }
}