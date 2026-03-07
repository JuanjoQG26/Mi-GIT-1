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
    public partial class ConsultarEstudiante : Form
    {
        private int id;
        private Menu objMenu;
        public ConsultarEstudiante(int id, Menu objMenu)
        {
            this.id = id;
            InitializeComponent();
            this.objMenu = objMenu;
        }

        public int IdEstudiante()
        {
            int idEstudiante = -1;

            string sql = "SELECT IdEstudiante FROM Estudiantes WHERE IdUsuario = " + id;

            SqlDataReader tabla = ConexionBD.Consulta(sql);
            if (tabla != null && tabla.Read())
            {
                idEstudiante = Convert.ToInt32(tabla["IdEstudiante"]);
            }
            if (tabla != null)
            {
                tabla.Close();
            }

            return idEstudiante;
        }

        public void CargarEstudiante()
        {
            string sql = "SELECT Nombre, Documento, Email, Telefono, Edad " +
                "FROM Estudiantes WHERE IdUsuario = " + id;
            SqlDataReader tabla = ConexionBD.Consulta(sql);

            if (tabla != null && tabla.Read())
            {
                TxtNombre.Text = tabla["Nombre"].ToString();
                TxtDocumento.Text = tabla["Documento"].ToString();
                TxtEmail.Text = tabla["Email"].ToString();
                TxtTel.Text = tabla["Telefono"].ToString();
                TxtEdad.Text = tabla["Edad"].ToString();
            }

            if (tabla != null)
            {
                tabla.Close();
            }
        }

        public void CargarMaterias()
        {
            int idEstudiante = IdEstudiante();

            if (idEstudiante == -1)
            {
                MessageBox.Show("No se encontro el estudiante");
                return;
            }

            string sql = "SELECT Cursos.Nombre FROM Cursos " +
                "INNER JOIN Notas ON Cursos.IdCurso = Notas.IdCurso " +
                "WHERE Notas.IdEstudiante = " + idEstudiante;

            SqlDataReader tabla = ConexionBD.Consulta(sql);

            if (tabla != null)
            {
                while (tabla.Read())
                {
                    TxtMaterias.Text = TxtMaterias.Text + tabla["Nombre"].ToString();
                }
                tabla.Close();
            }

        }

        private void ConsultarEstudiante_Load(object sender, EventArgs e)
        {
            CargarEstudiante();
            CargarMaterias();
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            objMenu.Visible = true;
        }
    }
}
