using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConexionGlobal
{
    public partial class Menu : Form
    {
        private int id;
        private string rol;
        private Login objLogin;
        public Menu(int id, string rol, Login objLogin)
        {
            InitializeComponent();
            this.id = id;
            this.rol = rol;
            this.objLogin = objLogin;

            if (rol == "Admin")
            {
                MenuEstudiante.Enabled = false;
            }
            if (rol == "Docente")
            {
                MenuAdmin.Enabled = false;
                MenuEstudiante.Enabled= false;
            }
            if (rol == "Estudiante")
            {
                MenuDocente.Enabled = false;
                MenuAdmin.Enabled= false;
            }
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            objLogin.limpiar();
            this.Hide();
            objLogin.Visible = true;
        }

        private void consultarInformacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConsultarEstudiante objConsultarEstudiante = new ConsultarEstudiante(id, this);
            objConsultarEstudiante.Show();
        }

        private void consultarNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConsultarNotasE objNotas = new ConsultarNotasE(id, this);
            objNotas.Show();
        }

        private void agregaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            AgregarEstudiante objAgregarE = new AgregarEstudiante(id, this);
            objAgregarE.Show();
        }

        private void modificarEstudianteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            ModificarEstudiante objModificarE = new ModificarEstudiante(this);
            objModificarE.Show();
        }

        private void eliminarEstudianteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            EliminarEstudiante objEliminarE = new EliminarEstudiante(this);
            objEliminarE.Show();
        }

        private void agregarNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            AgregarNotas objNotas = new AgregarNotas(id, this);
            objNotas.Show();
        }
    }
}
