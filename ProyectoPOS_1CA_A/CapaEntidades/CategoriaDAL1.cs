using ProyectoPOS_1CA_A.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS_1CA_A.CapaEntidades
{
    public class CategoriaDAL1
    {
        public class CategoriaDAL
        {
            public DataTable Listar()
            {
                DataTable dt = new DataTable();

                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = "SELECT id, NombreCategoria, Descripcion FROM Categoria";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cn.Open();

                        new SqlDataAdapter(cmd).Fill(dt);
                        // SqlDataAdapter ejecuta el SELECT y guarda el resultado en dt
                    }
                }
                return dt;
            }
                
                     // MÉTODO: Insertar nueva categoría

        public int Insertar(Categoria c)

            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    // SCOPE_IDENTITY devuelve el ID recién insertado
                    string sql = @"INSERT INTO Categoria (NombreCategoria, Descripcion)
                    VALUES (@NombreCategoria, @Descripcion);
                    SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@NombreCategoria", c.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", (object)c.Descripcion ?? DBNull.Value);

                        cn.Open();

                        // ExecuteScalar devuelve un solo valor (el ID)
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }

            // MÉTODO: Actualizar categoría existente

            public bool Actualizar(Categoria c)
            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = @"UPDATE Categoria SET
                   NombreCategoria=@NombreCategoria,
                   Descripcion=@Descripcion
                   WHERE id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", c.Id);
                        cmd.Parameters.AddWithValue("@NombreCategoria", c.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", (object)c.Descripcion ?? DBNull.Value);
                        /*La línea de código agrega un parámetro llamado @descripcion al comando SQL. Si la propiedad 
                         * c.Descripcion en C# es null, se envía un valor NULL a la base de datos (usando DBNull.Value); 
                         * de lo contrario, se envía el valor real de la descripción.*/

                        cn.Open();

                        // ExecuteNonQuery devuelve número de filas afectadas
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            // MÉTODO: Eliminar categoría por ID

            public bool Eliminar(int id)
            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = "DELETE FROM Categoria WHERE id=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        cn.Open();

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }

            // MÉTODO: Buscar por filtro parcial (Nombre o Descripción)

            public DataTable Buscar(string filtro)
            {
                DataTable dt = new DataTable();

                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = @"SELECT id, NombreCategoria, Descripcion
                               FROM Categoria
                               WHERE NombreCategoria LIKE @filtro 
                                  OR Descripcion LIKE @filtro";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        // %filtro% coincide con cualquier parte del texto
                        cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                        cn.Open();

                        new SqlDataAdapter(cmd).Fill(dt);
                    }
                }
                return dt;
            }
            // MÉTODO NUEVO: ¿Existe una categoría con ese nombre?
            // (Validación para INSERTAR)

            public bool ExisteNombre(string nombre)
            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = "SELECT COUNT(*) FROM Categoria WHERE NombreCategoria = @NombreCategoria";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@NombreCategoria", nombre);

                        cn.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            // MÉTODO NUEVO: ¿Existe el nombre en OTRA categoría?
            // (Validación para EDITAR sin permitir duplicados)

            public bool ExisteNombreEnOtraCategoria(string nombre, int id)
            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = @"SELECT COUNT(*) 
                               FROM Categoria 
                               WHERE NombreCategoria = @NombreCategoria AND id <> @id";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@NombreCategoria", nombre);
                        cmd.Parameters.AddWithValue("@id", id);

                        cn.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }


            // MÉTODO NUEVO: Validar relación FK
            // ¿Tiene productos asociados?

            public bool TieneProductosAsociados(int idCategoria)
            {
                using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
                {
                    string sql = @"SELECT COUNT(*) 
                               FROM Producto 
                               WHERE id = @idCategoria";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@idCategoria", idCategoria);

                        cn.Open();
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
               // Este método sirve para llenar el ComboBox de clientes.
public static List<Cliente> ListarActivos()
            {
                List<Cliente> lista = new List<Cliente>();

                using (SqlConnection con = new SqlConnection(Conexion.Cadena))
                {
                    string sql = "SELECT * FROM cliente WHERE Estado = 1";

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

    }






            
    
