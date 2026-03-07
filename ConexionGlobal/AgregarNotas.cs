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
    public partial class AgregarNotas : Form
    {
        private int idUsuario;
        private int idDocente = 0;
        private int idEstudiante = 0;
        private int idCurso = 0;
        private Menu objMenu;
        public AgregarNotas(int idUsuario, Menu objMenu)
        {
            InitializeComponent();
            this.idUsuario = idUsuario;
            this.objMenu = objMenu;
        }

        public int IdDocente()
        {
            try
            {
                string sql = "SELECT IdDocente FROM Docentes WHERE IdUsuario = "+ idUsuario + ";";
                SqlDataReader tabla = ConexionBD.Consulta(sql);

                if (tabla != null && tabla.Read())
                {
                    idDocente = Convert.ToInt32(tabla["IdDocente"]);
                }
                tabla.Close();
                return idDocente;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener el docente " + ex.Message);
            }
            return 0;
        }

        private void AgregarNotas_Load(object sender, EventArgs e)
        {
            idDocente = IdDocente();
            if (idDocente == 0)
            {
                MessageBox.Show("No se encontro el docente asociado al usuario actual");
                this.Close();
            }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            string documento = TxtDocumento.Text.Trim();

            if (documento == "")
            {
                MessageBox.Show("Debe ingresar el documento del estudiante");
                return;
            }

            try
            {
                

                string sql = "SELECT IdEstudiante, Nombre FROM Estudiantes " +
                    "WHERE Documento = '" + documento + "' AND IdDocente = " + idDocente
                    + ";";
                SqlDataReader tabla = ConexionBD.Consulta(sql);

                if (tabla != null && tabla.Read())
                {
                    idEstudiante = Convert.ToInt32(tabla["IdEstudiante"]);
                    TxtLeer.Text = tabla["Nombre"].ToString();
                    GbxCurso.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se encontro el estudiante o no pertence a este docente");
                }
                tabla.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al buscar el estudiante " + ex.Message);
            }

        }

        private void BtnBuscarC_Click(object sender, EventArgs e)
        {
            string codigo = TxtCodigo.Text;
            if (codigo == "")
            {
                MessageBox.Show("Ingrese el codigo del curso");
                return;
            }
            try
            {
                string sql = "SELECT IdCurso, Nombre FROM Cursos " +
                    "WHERE CodigoCurso = '" + codigo + "' AND IdDocente = " + idDocente
                    + ";";
                SqlDataReader tabla = ConexionBD.Consulta(sql);

                if (tabla != null && tabla.Read())
                {
                    idCurso = Convert.ToInt32(tabla["IdCurso"]);
                    TxtNombreC.Text = tabla["Nombre"].ToString();
                    GbxNotas.Enabled = true;
                }
                else
                {
                    MessageBox.Show("No se encontro el curso o no pertence a este docente");

                }
                tabla.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al buscar el curso " + ex.Message);
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (idEstudiante == 0 || idCurso == 0)
            {
                MessageBox.Show("debe buscar primero estudiante y curso");
                return;
            }

            decimal nota;
            if (!decimal.TryParse(TxtNota.Text.Trim(), out nota) || nota < 0 || nota > 5)
            {
                MessageBox.Show("Ingrese una nota valida (0 a 5)");
                return;
            }
            // Convertir la nota al formato SQL (punto decimal)
            string notaSQL = nota.ToString(System.Globalization.CultureInfo.InvariantCulture);

            try
            {
                string sql = "INSERT INTO Notas(IdEstudiante, IdCurso, Nota) VALUES " +
                    "(" + idEstudiante + ", " + idCurso + ", " + notaSQL + ");";
                int filas = ConexionBD.Operar(sql);

                if (filas > 0)
                {
                    MessageBox.Show("Nota registrada con exito");
                    limpiar();
                }
                else
                {
                    MessageBox.Show("Error al registrar la nota");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al guardar la nota " + ex.Message);
            }
        }

        public void limpiar()
        {
            TxtDocumento.Clear();
            TxtLeer.Clear();
            TxtCodigo.Clear();
            TxtNombreC.Clear();
            TxtNota.Clear();
            GbxCurso.Enabled = false;
            GbxNotas.Enabled = false;
            idEstudiante = 0;
            idCurso = 0;
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Hide();
            objMenu.Visible = true;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
    }
}
