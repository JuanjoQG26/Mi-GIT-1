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
    public partial class ConsultarNotasE : Form
    {
        private int idUsuario;
        private Menu objMenu;
        public ConsultarNotasE(int idUsuario, Menu objMenu)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.objMenu = objMenu;
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            objMenu.Visible = true;
        }

        public int IdEstudiante(int idUsuario)
        {
            string sql = "SELECT IdEstudiante FROM Estudiantes WHERE IdUsuario = " + idUsuario;
            SqlDataReader tabla = ConexionBD.Consulta(sql);

            if (tabla != null && tabla.Read())
            {
                int idEstudiante = Convert.ToInt32(tabla["IdEstudiante"]);
                tabla.Close();
                return idEstudiante;
            }

            return -1;
        }

        private void MostrarNotas(int idEstudiante)
        {
            string sql = "SELECT Cursos.Nombre AS 'Materia', Notas.Nota, Notas.FechaRegistro " +
                "FROM Notas " +
                "INNER JOIN Cursos ON Notas.IdCurso = Cursos.IdCurso " +
                "WHERE Notas.IdEstudiante = "+ idEstudiante;

            SqlDataReader tabla = ConexionBD.Consulta(sql);
            TxtNotas.Clear();

            if (tabla != null)
            {
                while (tabla.Read())
                {
                    string materia = tabla["Materia"].ToString();
                    string nota = tabla["Nota"].ToString();
                    string fecha = Convert.ToDateTime(tabla["FechaRegistro"]).ToString("dd/MM/yyyy");

                    TxtNotas.AppendText("Materia: " + materia + "\tNota: " + nota + "\tFecha: " + fecha + "\n");

                }
                tabla.Close();
            }
            else
            {
                TxtNotas.AppendText("No hay notas registradas para este estudiante");
            }
        }

        private void ConsultarNotasE_Load(object sender, EventArgs e)
        {
            int idEstudiante = IdEstudiante(idUsuario);
            if (idEstudiante != -1)
            {
                MostrarNotas(idEstudiante);
            }
            else
            {
                MessageBox.Show("No se encontro el estudiante asociado a este usuario");
            }
        }
    }
}
