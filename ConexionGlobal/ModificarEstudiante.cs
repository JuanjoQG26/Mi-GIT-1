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
    public partial class ModificarEstudiante : Form
    {
        private Menu objMenu;
        public ModificarEstudiante(Menu objMenu)
        {
            InitializeComponent();
            this.objMenu = objMenu;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string documento = TxtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(documento))
            {
                MessageBox.Show("Ingrese un documento para buscar");
                return;
            }

            string sql = "SELECT Nombre, Documento, Edad, Email, Telefono FROM Estudiantes WHERE Documento = '" + documento + "';";
            SqlDataReader tabla = ConexionBD.Consulta(sql);

            if (tabla != null && tabla.Read())
            {
                TxtNombre.Text = tabla["Nombre"].ToString();
                TxtDocumento.Text = tabla["Documento"].ToString();
                TxtEdad.Text = tabla["Edad"].ToString();
                TxtEmail.Text = tabla["Email"].ToString();
                TxtTelefono.Text = tabla["Telefono"].ToString();

                GbActualizar.Enabled = true;
            }
            else
            {
                MessageBox.Show("Estudiante no encontrado");
            }
            tabla.Close();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Hide();
            objMenu.Visible = true;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = TxtNombre.Text.Trim();
            string documento = TxtDocumento.Text.Trim();
            int edad = Convert.ToInt32(TxtEdad.Text.Trim());
            string email = TxtEmail.Text.Trim();
            string telefono = TxtTelefono.Text.Trim();

            string docBuscar = TxtBuscar.Text.Trim();

            string sql = "UPDATE Estudiantes SET Nombre = '" + nombre + 
                "' , Edad = " + edad + ", Email = '" + email + "' , Telefono = '" +
                telefono + "' WHERE Documento = '" + docBuscar + "';";

            int filas = ConexionBD.Operar(sql);
            if (filas > 0)
            {
                MessageBox.Show("Datos actualizados correctamente");
                GbActualizar.Enabled = false;
                Limpiar();
            }
            else
            {
                MessageBox.Show("Error al actualizar los datos");
            }
        }

        public void Limpiar()
        {
            TxtBuscar.Clear();
            TxtNombre.Clear();
            TxtDocumento.Clear();
            TxtEdad.Clear();
            TxtEmail.Clear();
            TxtTelefono.Clear();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}
