namespace ConexionGlobal
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenuEstudiante = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarInformacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarNotasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuDocente = new System.Windows.Forms.ToolStripMenuItem();
            this.agregaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarEstudianteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarEstudianteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.agregarNotasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultarNotasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarDocenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarDocenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eliminarDocenteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.crearCursosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editarCursosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cerrarSesionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuEstudiante,
            this.MenuDocente,
            this.MenuAdmin,
            this.cerrarSesionToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(812, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenuEstudiante
            // 
            this.MenuEstudiante.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultarInformacionToolStripMenuItem,
            this.consultarNotasToolStripMenuItem});
            this.MenuEstudiante.Name = "MenuEstudiante";
            this.MenuEstudiante.Size = new System.Drawing.Size(92, 24);
            this.MenuEstudiante.Text = "Estudiante";
            // 
            // consultarInformacionToolStripMenuItem
            // 
            this.consultarInformacionToolStripMenuItem.Name = "consultarInformacionToolStripMenuItem";
            this.consultarInformacionToolStripMenuItem.Size = new System.Drawing.Size(238, 26);
            this.consultarInformacionToolStripMenuItem.Text = "Consultar Informacion";
            this.consultarInformacionToolStripMenuItem.Click += new System.EventHandler(this.consultarInformacionToolStripMenuItem_Click);
            // 
            // consultarNotasToolStripMenuItem
            // 
            this.consultarNotasToolStripMenuItem.Name = "consultarNotasToolStripMenuItem";
            this.consultarNotasToolStripMenuItem.Size = new System.Drawing.Size(238, 26);
            this.consultarNotasToolStripMenuItem.Text = "Consultar Notas";
            this.consultarNotasToolStripMenuItem.Click += new System.EventHandler(this.consultarNotasToolStripMenuItem_Click);
            // 
            // MenuDocente
            // 
            this.MenuDocente.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregaToolStripMenuItem,
            this.modificarEstudianteToolStripMenuItem,
            this.eliminarEstudianteToolStripMenuItem,
            this.toolStripSeparator1,
            this.agregarNotasToolStripMenuItem,
            this.consultarNotasToolStripMenuItem1});
            this.MenuDocente.Name = "MenuDocente";
            this.MenuDocente.Size = new System.Drawing.Size(79, 24);
            this.MenuDocente.Text = "Docente";
            // 
            // agregaToolStripMenuItem
            // 
            this.agregaToolStripMenuItem.Name = "agregaToolStripMenuItem";
            this.agregaToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.agregaToolStripMenuItem.Text = "Agregar Estudiante";
            this.agregaToolStripMenuItem.Click += new System.EventHandler(this.agregaToolStripMenuItem_Click);
            // 
            // modificarEstudianteToolStripMenuItem
            // 
            this.modificarEstudianteToolStripMenuItem.Name = "modificarEstudianteToolStripMenuItem";
            this.modificarEstudianteToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.modificarEstudianteToolStripMenuItem.Text = "Modificar Estudiante";
            this.modificarEstudianteToolStripMenuItem.Click += new System.EventHandler(this.modificarEstudianteToolStripMenuItem_Click);
            // 
            // eliminarEstudianteToolStripMenuItem
            // 
            this.eliminarEstudianteToolStripMenuItem.Name = "eliminarEstudianteToolStripMenuItem";
            this.eliminarEstudianteToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.eliminarEstudianteToolStripMenuItem.Text = "Eliminar Estudiante";
            this.eliminarEstudianteToolStripMenuItem.Click += new System.EventHandler(this.eliminarEstudianteToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(226, 6);
            // 
            // agregarNotasToolStripMenuItem
            // 
            this.agregarNotasToolStripMenuItem.Name = "agregarNotasToolStripMenuItem";
            this.agregarNotasToolStripMenuItem.Size = new System.Drawing.Size(229, 26);
            this.agregarNotasToolStripMenuItem.Text = "Agregar Notas";
            this.agregarNotasToolStripMenuItem.Click += new System.EventHandler(this.agregarNotasToolStripMenuItem_Click);
            // 
            // consultarNotasToolStripMenuItem1
            // 
            this.consultarNotasToolStripMenuItem1.Name = "consultarNotasToolStripMenuItem1";
            this.consultarNotasToolStripMenuItem1.Size = new System.Drawing.Size(229, 26);
            this.consultarNotasToolStripMenuItem1.Text = "Consultar Notas";
            // 
            // MenuAdmin
            // 
            this.MenuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarDocenteToolStripMenuItem,
            this.modificarDocenteToolStripMenuItem,
            this.eliminarDocenteToolStripMenuItem,
            this.toolStripSeparator2,
            this.crearCursosToolStripMenuItem,
            this.editarCursosToolStripMenuItem});
            this.MenuAdmin.Name = "MenuAdmin";
            this.MenuAdmin.Size = new System.Drawing.Size(118, 24);
            this.MenuAdmin.Text = "Administrador";
            // 
            // agregarDocenteToolStripMenuItem
            // 
            this.agregarDocenteToolStripMenuItem.Name = "agregarDocenteToolStripMenuItem";
            this.agregarDocenteToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.agregarDocenteToolStripMenuItem.Text = "Agregar Docente";
            // 
            // modificarDocenteToolStripMenuItem
            // 
            this.modificarDocenteToolStripMenuItem.Name = "modificarDocenteToolStripMenuItem";
            this.modificarDocenteToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.modificarDocenteToolStripMenuItem.Text = "Modificar Docente";
            // 
            // eliminarDocenteToolStripMenuItem
            // 
            this.eliminarDocenteToolStripMenuItem.Name = "eliminarDocenteToolStripMenuItem";
            this.eliminarDocenteToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.eliminarDocenteToolStripMenuItem.Text = "Eliminar Docente";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(213, 6);
            // 
            // crearCursosToolStripMenuItem
            // 
            this.crearCursosToolStripMenuItem.Name = "crearCursosToolStripMenuItem";
            this.crearCursosToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.crearCursosToolStripMenuItem.Text = "Crear Cursos";
            // 
            // editarCursosToolStripMenuItem
            // 
            this.editarCursosToolStripMenuItem.Name = "editarCursosToolStripMenuItem";
            this.editarCursosToolStripMenuItem.Size = new System.Drawing.Size(216, 26);
            this.editarCursosToolStripMenuItem.Text = "Editar Cursos";
            // 
            // cerrarSesionToolStripMenuItem
            // 
            this.cerrarSesionToolStripMenuItem.Name = "cerrarSesionToolStripMenuItem";
            this.cerrarSesionToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
            this.cerrarSesionToolStripMenuItem.Text = "Cerrar Sesion";
            this.cerrarSesionToolStripMenuItem.Click += new System.EventHandler(this.cerrarSesionToolStripMenuItem_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 488);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuEstudiante;
        private System.Windows.Forms.ToolStripMenuItem consultarInformacionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarNotasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuDocente;
        private System.Windows.Forms.ToolStripMenuItem MenuAdmin;
        private System.Windows.Forms.ToolStripMenuItem agregaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificarEstudianteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarEstudianteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem agregarNotasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultarNotasToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem agregarDocenteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificarDocenteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eliminarDocenteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem crearCursosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editarCursosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cerrarSesionToolStripMenuItem;
    }
}