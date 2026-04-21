
using Asignacion3.Controllers;
using Asignacion3.Models;
using Asignacion3.View;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Asignacion3.View
{
    public partial class Contactos : System.Web.UI.Page
    {
        // Instanciamos el controlador que creaste en la carpeta Controllers
        private ContactoController _controlador = new ContactoController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarContactos();
            }
        }

        private void CargarContactos()
        {
            try
            {
                gvContactos.DataSource = _controlador.ObtenerContactos();
                gvContactos.DataBind();
            }
            catch (SqlException sqlEx)
            {
                MostrarMensaje("Error de BD: " + sqlEx.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error: " + ex.Message, false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                Contacto objContacto = new Contacto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };

                try
                {
                    if (string.IsNullOrEmpty(hfIdContacto.Value))
                    {
                        _controlador.CrearContacto(objContacto);
                    }
                    else
                    {
                        objContacto.Id = Convert.ToInt32(hfIdContacto.Value);
                        _controlador.ActualizarContacto(objContacto);
                    }

                    MostrarMensaje("Contacto guardado exitosamente.", true);
                    LimpiarCampos();
                    CargarContactos();
                }
                catch (SqlException sqlEx)
                {
                    MostrarMensaje("Error de BD al guardar: " + sqlEx.Message, false);
                }
                catch (Exception ex)
                {
                    MostrarMensaje("Error del sistema: " + ex.Message, false);
                }
            }
        }

        protected void gvContactos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int idContacto = Convert.ToInt32(e.CommandArgument);
                CargarDatosEnFormulario(idContacto);
            }
        }

        private void CargarDatosEnFormulario(int id)
        {
            try
            {
                DataTable dt = _controlador.ObtenerContactos();
                DataRow[] filas = dt.Select("id = " + id);

                if (filas.Length > 0)
                {
                    DataRow dr = filas[0];
                    hfIdContacto.Value = dr["id"].ToString();
                    txtNombre.Text = dr["nombre"].ToString();
                    txtApellido.Text = dr["apellido"].ToString();
                    txtCorreo.Text = dr["correo"].ToString();
                    txtTelefono.Text = dr["telefono"].ToString();
                    txtDireccion.Text = dr["direccion"].ToString();

                    lblMensaje.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al recuperar datos: " + ex.Message, false);
            }
        }

        protected void gvContactos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int idContacto = Convert.ToInt32(gvContactos.DataKeys[e.RowIndex].Value);
                _controlador.EliminarContacto(idContacto);
                MostrarMensaje("Contacto eliminado.", true);
                CargarContactos();
            }
            catch (SqlException sqlEx)
            {
                MostrarMensaje("Error de BD al eliminar: " + sqlEx.Message, false);
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error del sistema: " + ex.Message, false);
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            hfIdContacto.Value = string.Empty;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            lblMensaje.Visible = false;
        }

        private void MostrarMensaje(string mensaje, bool esExito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = esExito ? "alert alert-success" : "alert alert-danger";
            lblMensaje.Visible = true;
        }
    }
}