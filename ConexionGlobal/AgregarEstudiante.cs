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
    public partial class AgregarEstudiante : Form
    {
        private int idUsuario;
        private Menu objMenu;
        public AgregarEstudiante(int idUsuario, Menu objMenu)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.objMenu = objMenu;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = TxtNombre.Text.Trim();
            string documento = TxtDocumento.Text.Trim();
            int edad = Convert.ToInt32(TxtEdad.Text.Trim());
            string email = TxtEmail.Text.Trim();
            string telefono = TxtTelefono.Text.Trim();
            string usuario = TxtUsuario.Text.Trim();
            string clave = TxtClave.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(documento) ||
                string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Debe llenar todos los campos obligatorios");
                return;
            }

            try
            {
                //INSERTAR EL USUARIO
                string sqlUsuario = "INSERT INTO Usuarios (NombreUsuario, Clave, Rol) " +
                    "VALUES ('" + usuario + "', '" + clave + "', 'Estudiante');";
                int filasUsuario = ConexionBD.Operar(sqlUsuario);

                if (filasUsuario <= 0)
                {
                    MessageBox.Show("Error al registrar usuario");
                    return;
                }

                //OBTENER EL ULTIMO IDUSUARIO
                string sqlId = "SELECT MAX(IdUsuario) FROM Usuarios WHERE NombreUsuario = '" + usuario + "';";
                SqlDataReader tabla = ConexionBD.Consulta(sqlId);

                int idUsuarioNuevo = 0;
                if (tabla != null && tabla.Read())
                {
                    idUsuarioNuevo = Convert.ToInt32(tabla[0]);
                }
                tabla.Close();

                if (idUsuarioNuevo == 0)
                {
                    MessageBox.Show("No se pudo encontrar el ID del usuario");
                    return;
                }

                //Obtner el idDocente del docente
                int idDocente = IdDocente();

                if (idDocente == 0)
                {
                    MessageBox.Show("No se pudo obtener el ID del docente");
                    return;
                }

                //Insertar el estudiante
                string sqlEstudiante = "INSERT INTO Estudiantes(IdUsuario, Nombre, Documento, Edad, Email, Telefono, IdDocente) " +
                    "VALUES (" + idUsuarioNuevo + ", '" + nombre + "', '" + documento + "', " + edad + ", '" + email + "', '" + telefono + "', " + idDocente + ");";
                int filasEstudiante = ConexionBD.Operar(sqlEstudiante);
                //cmd.Parameters.AddWithValue("@idUsuarioNuevo", idUsuarioNuevo);

                if (filasEstudiante > 0)
                {
                    MessageBox.Show("Estudiante registrado con exito");
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al registrar estudiante");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error " + ex.Message);
            }
        }

        public int IdDocente()
        {
            string sql = "SELECT IdDocente FROM Docentes WHERE IdUsuario = " + idUsuario;
            SqlDataReader tabla = ConexionBD.Consulta(sql);

            if (tabla != null && tabla.Read())
            {
                int idDocente = Convert.ToInt32(tabla["IdDocente"]);
                tabla.Close();
                return idDocente;
            }
            return 0;
        }

        public void limpiar()
        {
            TxtNombre.Clear();
            TxtDocumento.Clear();
            TxtEdad.Clear();
            TxtEmail.Clear();
            TxtTelefono.Clear();
            TxtUsuario.Clear();
            TxtClave.Clear();
            TxtNombre.Focus();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.Hide();
            objMenu.Visible = true;
        }
    }
}
