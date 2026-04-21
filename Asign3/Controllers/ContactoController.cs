using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Asignacion3.Models;

namespace Asignacion3.Controllers
{
    public class ContactoController
    {
        private string strConexion;

        public ContactoController()
        {
            var cnn = ConfigurationManager.ConnectionStrings["cnx"];

            if (cnn == null)
                throw new Exception("No existe la cadena de conexión 'cnx' en el Web.config.");

            strConexion = cnn.ConnectionString;
        }

        public DataTable ObtenerContactos()
        {
            using (SqlConnection conn = new SqlConnection(strConexion))
            using (SqlCommand cmd = new SqlCommand("sp_LeerContacto", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void CrearContacto(Contacto contacto)
        {
            using (SqlConnection conn = new SqlConnection(strConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_CrearContacto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@nombre", contacto.Nombre);
                    cmd.Parameters.AddWithValue("@apellido", contacto.Apellido);
                    cmd.Parameters.AddWithValue("@correo", contacto.Correo);
                    cmd.Parameters.AddWithValue("@telefono", contacto.Telefono);
                    cmd.Parameters.AddWithValue("@direccion", contacto.Direccion);
                    cmd.Parameters.AddWithValue("@creado_por", "system_user");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarContacto(Contacto contacto)
        {
            using (SqlConnection conn = new SqlConnection(strConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_ActualizarContacto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", contacto.Id);
                    cmd.Parameters.AddWithValue("@nombre", contacto.Nombre);
                    cmd.Parameters.AddWithValue("@apellido", contacto.Apellido);
                    cmd.Parameters.AddWithValue("@correo", contacto.Correo);
                    cmd.Parameters.AddWithValue("@telefono", contacto.Telefono);
                    cmd.Parameters.AddWithValue("@direccion", contacto.Direccion);
                    cmd.Parameters.AddWithValue("@modificado_por", "system_user");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarContacto(int id)
        {
            using (SqlConnection conn = new SqlConnection(strConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EliminarContacto", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}