using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionGlobal
{
    public partial class EliminarEstudiante : Form
    {
        private Menu objMenu;
        private int idEstudiante = 0;
        private string documento = "";
        public EliminarEstudiante(Menu objMenu)
        {
            InitializeComponent();
            this.objMenu = objMenu;
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Hide();
            objMenu.Visible = true;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            documento = TxtBuscar.Text;
            if (string.IsNullOrEmpty(documento))
            {
                MessageBox.Show("Por favor ingrese el documento del estudiante");
                return;
            }

            try
            {
                string sql = "SELECT * FROM Estudiantes WHERE Documento = '" + documento + "';";
                SqlDataReader tabla = ConexionBD.Consulta(sql);

                if (tabla != null && tabla.Read())
                {
                    idEstudiante = Convert.ToInt32(tabla["IdEstudiante"]);
                    TxtNombre.Text = tabla["Nombre"].ToString();
                    TxtDocumento.Text = tabla["Documento"].ToString();
                    TxtEdad.Text = tabla["Edad"].ToString();
                    TxtEmail.Text = tabla["Email"].ToString();
                    TxtTel.Text = tabla["Telefono"].ToString();

                    GbxEliminar.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se encontro ningun estudiante con este documento");
                    limpiar();
                    GbxEliminar.Enabled = false;
                }

                if (tabla != null)
                {
                    tabla.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al encontrar el estudiante " + ex.Message);
            }
        }

        public void limpiar()
        {
            TxtBuscar.Clear();
            TxtNombre.Clear();
            TxtDocumento.Clear();
            TxtEdad.Clear();
            TxtEmail.Clear();
            TxtTel.Clear();
            idEstudiante = 0;
            documento = "";
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idEstudiante == 0)
            {
                MessageBox.Show("Debe buscar primero un estudiante");
                return;
            }

            try
            {
                string sqlId = "SELECT IdUsuario FROM Estudiantes WHERE Documento = '" + documento + "';";
                SqlDataReader tabla = ConexionBD.Consulta(sqlId);

                int idUsuario = 0;
                if (tabla != null && tabla.Read())
                {
                    idUsuario = Convert.ToInt32(tabla["IdUsuario"]);
                }
                tabla.Close();
                if (idUsuario == 0)
                {
                    MessageBox.Show("No se encontro ningun estudiante con ese documento");
                    return;
                }

                string sqlEliminarE = "DELETE FROM Estudiantes WHERE Documento = '" + documento + "';";
                int filas = ConexionBD.Operar(sqlEliminarE);

                string sqlEliminarU = "DELETE FROM Usuarios WHERE IdUsuario = " + idUsuario + ";";
                int filasUsuario = ConexionBD.Operar(sqlEliminarU);

                if (filas > 0 && filasUsuario > 0)
                {
                    MessageBox.Show("Estudiante eliminado con exito");
                    limpiar();
                }
                else
                {
                    MessageBox.Show("No se encontro ningun estudiante con ese documento");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el estudiante "+ ex.Message);
            }
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
    }
}
