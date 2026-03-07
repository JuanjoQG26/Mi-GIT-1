namespace ConexionGlobal
{
    partial class AgregarNotas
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TxtDocumento = new System.Windows.Forms.TextBox();
            this.BtnBuscar = new System.Windows.Forms.Button();
            this.TxtLeer = new System.Windows.Forms.TextBox();
            this.GbxCurso = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TxtCodigo = new System.Windows.Forms.TextBox();
            this.BtnBuscarC = new System.Windows.Forms.Button();
            this.TxtNombreC = new System.Windows.Forms.TextBox();
            this.GbxNotas = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.TxtNota = new System.Windows.Forms.TextBox();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.BtnLimpiar = new System.Windows.Forms.Button();
            this.BtnSalir = new System.Windows.Forms.Button();
            this.GbxCurso.SuspendLayout();
            this.GbxNotas.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(388, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Agregar Notas";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(81, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Documento";
            // 
            // TxtDocumento
            // 
            this.TxtDocumento.Location = new System.Drawing.Point(190, 82);
            this.TxtDocumento.Name = "TxtDocumento";
            this.TxtDocumento.Size = new System.Drawing.Size(100, 22);
            this.TxtDocumento.TabIndex = 2;
            // 
            // BtnBuscar
            // 
            this.BtnBuscar.Location = new System.Drawing.Point(528, 80);
            this.BtnBuscar.Name = "BtnBuscar";
            this.BtnBuscar.Size = new System.Drawing.Size(75, 23);
            this.BtnBuscar.TabIndex = 3;
            this.BtnBuscar.Text = "Buscar";
            this.BtnBuscar.UseVisualStyleBackColor = true;
            this.BtnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // TxtLeer
            // 
            this.TxtLeer.Location = new System.Drawing.Point(362, 82);
            this.TxtLeer.Name = "TxtLeer";
            this.TxtLeer.ReadOnly = true;
            this.TxtLeer.Size = new System.Drawing.Size(100, 22);
            this.TxtLeer.TabIndex = 4;
            // 
            // GbxCurso
            // 
            this.GbxCurso.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.GbxCurso.Controls.Add(this.TxtNombreC);
            this.GbxCurso.Controls.Add(this.BtnBuscarC);
            this.GbxCurso.Controls.Add(this.TxtCodigo);
            this.GbxCurso.Controls.Add(this.label3);
            this.GbxCurso.Enabled = false;
            this.GbxCurso.Location = new System.Drawing.Point(13, 126);
            this.GbxCurso.Name = "GbxCurso";
            this.GbxCurso.Size = new System.Drawing.Size(775, 96);
            this.GbxCurso.TabIndex = 5;
            this.GbxCurso.TabStop = false;
            this.GbxCurso.Text = "Curso";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(109, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Codigo del curso";
            // 
            // TxtCodigo
            // 
            this.TxtCodigo.Location = new System.Drawing.Point(135, 35);
            this.TxtCodigo.Name = "TxtCodigo";
            this.TxtCodigo.Size = new System.Drawing.Size(100, 22);
            this.TxtCodigo.TabIndex = 1;
            // 
            // BtnBuscarC
            // 
            this.BtnBuscarC.Location = new System.Drawing.Point(515, 33);
            this.BtnBuscarC.Name = "BtnBuscarC";
            this.BtnBuscarC.Size = new System.Drawing.Size(75, 23);
            this.BtnBuscarC.TabIndex = 2;
            this.BtnBuscarC.Text = "Buscar";
            this.BtnBuscarC.UseVisualStyleBackColor = true;
            this.BtnBuscarC.Click += new System.EventHandler(this.BtnBuscarC_Click);
            // 
            // TxtNombreC
            // 
            this.TxtNombreC.Location = new System.Drawing.Point(349, 34);
            this.TxtNombreC.Name = "TxtNombreC";
            this.TxtNombreC.ReadOnly = true;
            this.TxtNombreC.Size = new System.Drawing.Size(100, 22);
            this.TxtNombreC.TabIndex = 3;
            // 
            // GbxNotas
            // 
            this.GbxNotas.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.GbxNotas.Controls.Add(this.BtnGuardar);
            this.GbxNotas.Controls.Add(this.TxtNota);
            this.GbxNotas.Controls.Add(this.label4);
            this.GbxNotas.Enabled = false;
            this.GbxNotas.Location = new System.Drawing.Point(13, 249);
            this.GbxNotas.Name = "GbxNotas";
            this.GbxNotas.Size = new System.Drawing.Size(775, 119);
            this.GbxNotas.TabIndex = 6;
            this.GbxNotas.TabStop = false;
            this.GbxNotas.Text = "Notas";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "Nota";
            // 
            // TxtNota
            // 
            this.TxtNota.Location = new System.Drawing.Point(122, 43);
            this.TxtNota.Name = "TxtNota";
            this.TxtNota.Size = new System.Drawing.Size(100, 22);
            this.TxtNota.TabIndex = 1;
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.Location = new System.Drawing.Point(325, 41);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(75, 23);
            this.BtnGuardar.TabIndex = 2;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = true;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // BtnLimpiar
            // 
            this.BtnLimpiar.Location = new System.Drawing.Point(620, 82);
            this.BtnLimpiar.Name = "BtnLimpiar";
            this.BtnLimpiar.Size = new System.Drawing.Size(75, 23);
            this.BtnLimpiar.TabIndex = 7;
            this.BtnLimpiar.Text = "Limpiar";
            this.BtnLimpiar.UseVisualStyleBackColor = true;
            this.BtnLimpiar.Click += new System.EventHandler(this.BtnLimpiar_Click);
            // 
            // BtnSalir
            // 
            this.BtnSalir.Location = new System.Drawing.Point(713, 80);
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Size = new System.Drawing.Size(75, 23);
            this.BtnSalir.TabIndex = 8;
            this.BtnSalir.Text = "Salir";
            this.BtnSalir.UseVisualStyleBackColor = true;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // AgregarNotas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 407);
            this.Controls.Add(this.BtnSalir);
            this.Controls.Add(this.BtnLimpiar);
            this.Controls.Add(this.GbxNotas);
            this.Controls.Add(this.GbxCurso);
            this.Controls.Add(this.TxtLeer);
            this.Controls.Add(this.BtnBuscar);
            this.Controls.Add(this.TxtDocumento);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AgregarNotas";
            this.Text = "AgregarNotas";
            this.Load += new System.EventHandler(this.AgregarNotas_Load);
            this.GbxCurso.ResumeLayout(false);
            this.GbxCurso.PerformLayout();
            this.GbxNotas.ResumeLayout(false);
            this.GbxNotas.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxtDocumento;
        private System.Windows.Forms.Button BtnBuscar;
        private System.Windows.Forms.TextBox TxtLeer;
        private System.Windows.Forms.GroupBox GbxCurso;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TxtNombreC;
        private System.Windows.Forms.Button BtnBuscarC;
        private System.Windows.Forms.TextBox TxtCodigo;
        private System.Windows.Forms.GroupBox GbxNotas;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.TextBox TxtNota;
        private System.Windows.Forms.Button BtnLimpiar;
        private System.Windows.Forms.Button BtnSalir;
    }
}