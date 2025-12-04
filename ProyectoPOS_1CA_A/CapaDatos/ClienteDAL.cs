using ProyectoPOS_1CA_A.CapaEntidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS_1CA_A.CapaDatos
{
    public class ClienteDAL
    {
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena)) //sql conextion representa la conexion a una base de datos usando la cadena de conexion 
            {
                string sql = "SELECT Id, NombreCompleto,Dui,CorreoC, Telefono, Estado from cliente";
                //Consulta SQL que devuelve todols los registros de la tabla clientes
                using (SqlCommand cmd = new SqlCommand(sql, cn)) //sqlCommand prepara el comando sql q se enviara a servidor
                {

                    cn.Open(); //abre la conexion
                    new SqlDataAdapter(cmd).Fill(dt); 

                }



            }
            return dt;


        }    //retorna la tabla con los datos



        public int Insertar(Cliente2 c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {
                string sql = @"INSERT INTO cliente(NombreCompleto, Dui, Telefono, CorreoC, Estado) VALUES (@NombreCompleto, @Dui, @Telefono, @CorreoC, @Estado); SELECT SCOPE_IDENTITY()";
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@NombreCompleto", c.Nombre);
                    cmd.Parameters.AddWithValue("@Dui", c.Dui);
                    cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                    cmd.Parameters.AddWithValue("@CorreoC", c.Correo);
                    cmd.Parameters.AddWithValue("@Estado", c.Estado);
                    cn.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar());



                }


            }

        }

        public bool Actualizar(Cliente2 c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {

                string sql = @"UPDATE cliente SET NombreCompleto=@NombreCompleto, Dui=@Dui, Telefono=@Telefono, CorreoC=@CorreoC, Estado=@Estado WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@NombreCompleto", c.Nombre);
                    cmd.Parameters.AddWithValue("@Dui", c.Dui);
                    cmd.Parameters.AddWithValue("@Telefono", c.Telefono);
                    cmd.Parameters.AddWithValue("@CorreoC", c.Correo);
                    cmd.Parameters.AddWithValue("@Estado", c.Estado);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                    //Elimina y devuelve true si se elimino al menos una fila

                }


            }
        }

        public bool Eliminar(int Id)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            {

                string sql = @"DELETE FROM cliente WHERE Id=@Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    cmd.Parameters.AddWithValue("@Id",Id);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                    //Elimina y devuelve true si se elimino al menos una fila

                }

            }
        }

        public DataTable Buscar(string filtro)
        {
            DataTable dt = new DataTable();
            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = @"SELECT Id, NombreCompleto, Telefono, Dui, CorreoC, Estado FROM cliente WHERE NombreCompleto LIKE @filtro OR Telefono LIKE @filtro";
                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                        cn.Open();
                        new SqlDataAdapter(cmd).Fill(dt);
                        //llena el DataTable con los resultados de la busqueda


                    }


                }
                return dt;


            }

        }
            // Este método sirve para llenar el ComboBox de clientes.
public static List<Cliente> ListarActivos()
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string sql = "SELECT * FROM Cliente WHERE Estado = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cliente
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Nombre = dr["NombreCompleto"].ToString(),
                                Dui = dr["Dui"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["CorreoC"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
            }

            return lista;
        }











    }
}



