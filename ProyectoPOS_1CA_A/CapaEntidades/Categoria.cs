using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoPOS_1CA_A.CapaDatos;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    public class Categoria
    {
        public int Id { get; set; }     // PK autoincremental
        public string Nombre { get; set; }        // Nombre de la categoría
        public string Descripcion { get; set; }   // Descripción
    }
}
