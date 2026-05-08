namespace PB_Practica01.UI
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblApellido = new Label();
            txtApellido = new TextBox();
            lblMatricula = new Label();
            txtMatricula = new TextBox();
            lblCarrera = new Label();
            txtCarrera = new TextBox();
            btnRegistrar = new Button();
            btnCargar = new Button();
            dgvEstudiantes = new DataGridView();
            lblMensaje = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(34, 37);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.ForeColor = SystemColors.Highlight;
            txtNombre.Location = new Point(126, 37);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 1;
            txtNombre.Text = "-";
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(34, 78);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(69, 20);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido:";
            // 
            // txtApellido
            // 
            txtApellido.ForeColor = SystemColors.Highlight;
            txtApellido.Location = new Point(126, 78);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 27);
            txtApellido.TabIndex = 3;
            txtApellido.Text = "-";
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new Point(34, 126);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(74, 20);
            lblMatricula.TabIndex = 4;
            lblMatricula.Text = "Matrícula:";
            // 
            // txtMatricula
            // 
            txtMatricula.ForeColor = SystemColors.Highlight;
            txtMatricula.Location = new Point(126, 123);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(125, 27);
            txtMatricula.TabIndex = 5;
            txtMatricula.Text = "-";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Location = new Point(34, 173);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(60, 20);
            lblCarrera.TabIndex = 6;
            lblCarrera.Text = "Carrera:";
            // 
            // txtCarrera
            // 
            txtCarrera.ForeColor = SystemColors.Highlight;
            txtCarrera.Location = new Point(126, 170);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(125, 27);
            txtCarrera.TabIndex = 7;
            txtCarrera.Text = "-";
            // 
            // btnRegistrar
            // 
            btnRegistrar.ForeColor = SystemColors.ActiveCaptionText;
            btnRegistrar.Location = new Point(34, 215);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(148, 35);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(34, 278);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(103, 38);
            btnCargar.TabIndex = 9;
            btnCargar.Text = "Cargar Lista";
            btnCargar.UseVisualStyleBackColor = true;
            // 
            // dgvEstudiantes
            // 
            dgvEstudiantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstudiantes.Location = new Point(167, 256);
            dgvEstudiantes.Name = "dgvEstudiantes";
            dgvEstudiantes.RowHeadersWidth = 51;
            dgvEstudiantes.Size = new Size(594, 151);
            dgvEstudiantes.TabIndex = 10;
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(167, 410);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(15, 20);
            lblMensaje.TabIndex = 11;
            lblMensaje.Text = "-";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMensaje);
            Controls.Add(dgvEstudiantes);
            Controls.Add(btnCargar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCarrera);
            Controls.Add(lblCarrera);
            Controls.Add(txtMatricula);
            Controls.Add(lblMatricula);
            Controls.Add(txtApellido);
            Controls.Add(lblApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmPrincipal";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblApellido;
        private TextBox txtApellido;
        private Label lblMatricula;
        private TextBox txtMatricula;
        private Label lblCarrera;
        private TextBox txtCarrera;
        private Button btnRegistrar;
        private Button btnCargar;
        private DataGridView dgvEstudiantes;
        private Label lblMensaje;
    }
}
