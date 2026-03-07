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
    public partial class Login : Form
    {
        public Login()
        {
            ConexionBD.AbrirConexion();
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = TxtUsuario.Text;
            string clave = TxtClave.Text;

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Debe ingresar usuario y contraseña");
                return;
            }

            string sql = "SELECT * FROM Usuarios WHERE NombreUsuario = '" + usuario +
                "' AND Clave = '" + clave + "';";
            SqlDataReader tabla = ConexionBD.Consulta(sql);

            if (tabla != null) //si hay datos
            {
                if (tabla.Read())
                {

                    int id = Convert.ToInt32(tabla["IdUsuario"]);
                    string rol = tabla["Rol"].ToString();
                    Menu objMenu = new Menu(id, rol, this);
                    MessageBox.Show("Bienvenido " + usuario + " (" + rol + ")");
                    objMenu.Show();
                    this.Visible = false;
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                    TxtUsuario.Clear();
                    TxtClave.Clear();
                    TxtUsuario.Focus();
                }

                    tabla.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
                TxtUsuario.Clear();
                TxtClave.Clear();
                TxtUsuario.Focus();
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            ConexionBD.CerrarConexion();
            Application.Exit();
        }

        public void limpiar()
        {
            TxtUsuario.Clear();
            TxtClave.Clear();
            TxtUsuario.Focus();
        }
    }
}
