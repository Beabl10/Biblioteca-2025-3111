namespace PrestamosBiblioteca
{
    partial class frmPrestamos
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblEstudiante;
        private System.Windows.Forms.TextBox txtEstudiante;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpPrestamo;
        private System.Windows.Forms.Label lblDias;
        private System.Windows.Forms.TextBox txtDias;
        private System.Windows.Forms.Label lblFechaLimite;
        private System.Windows.Forms.Label lblDevuelto;
        private System.Windows.Forms.DateTimePicker dtpDevolucion;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Label lblMoraAcumulada;
        private System.Windows.Forms.Button btnPrestar;
        private System.Windows.Forms.Button btnDevolver;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblEstudiante = new System.Windows.Forms.Label();
            txtEstudiante = new System.Windows.Forms.TextBox();
            lblCodigo = new System.Windows.Forms.Label();
            txtCodigo = new System.Windows.Forms.TextBox();
            lblTitulo = new System.Windows.Forms.Label();
            txtTitulo = new System.Windows.Forms.TextBox();
            lblFecha = new System.Windows.Forms.Label();
            dtpPrestamo = new System.Windows.Forms.DateTimePicker();
            lblDias = new System.Windows.Forms.Label();
            txtDias = new System.Windows.Forms.TextBox();
            lblFechaLimite = new System.Windows.Forms.Label();
            lblDevuelto = new System.Windows.Forms.Label();
            dtpDevolucion = new System.Windows.Forms.DateTimePicker();
            lblResultado = new System.Windows.Forms.Label();
            lblMoraAcumulada = new System.Windows.Forms.Label();
            btnPrestar = new System.Windows.Forms.Button();
            btnDevolver = new System.Windows.Forms.Button();
            btnSalir = new System.Windows.Forms.Button();
            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblEstudiante
            // 
            lblEstudiante.AutoSize = true;
            lblEstudiante.Location = new System.Drawing.Point(20, 25);
            lblEstudiante.Name = "lblEstudiante";
            lblEstudiante.Size = new System.Drawing.Size(65, 15);
            lblEstudiante.TabIndex = 0;
            lblEstudiante.Text = "Estudiante:";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new System.Drawing.Point(95, 22);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new System.Drawing.Size(220, 23);
            txtEstudiante.TabIndex = 1;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new System.Drawing.Point(345, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new System.Drawing.Size(49, 15);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new System.Drawing.Point(400, 22);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new System.Drawing.Size(100, 23);
            txtCodigo.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new System.Drawing.Point(20, 62);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(41, 15);
            lblTitulo.TabIndex = 4;
            lblTitulo.Text = "Título:";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new System.Drawing.Point(95, 59);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new System.Drawing.Size(220, 23);
            txtTitulo.TabIndex = 5;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new System.Drawing.Point(345, 62);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new System.Drawing.Size(41, 15);
            lblFecha.TabIndex = 6;
            lblFecha.Text = "Fecha:";
            // 
            // dtpPrestamo
            // 
            dtpPrestamo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpPrestamo.Location = new System.Drawing.Point(400, 59);
            dtpPrestamo.Name = "dtpPrestamo";
            dtpPrestamo.Size = new System.Drawing.Size(110, 23);
            dtpPrestamo.TabIndex = 7;
            // 
            // lblDias
            // 
            lblDias.AutoSize = true;
            lblDias.Location = new System.Drawing.Point(530, 62);
            lblDias.Name = "lblDias";
            lblDias.Size = new System.Drawing.Size(32, 15);
            lblDias.TabIndex = 8;
            lblDias.Text = "Días:";
            // 
            // txtDias
            // 
            txtDias.Location = new System.Drawing.Point(570, 59);
            txtDias.Name = "txtDias";
            txtDias.Size = new System.Drawing.Size(55, 23);
            txtDias.TabIndex = 9;
            // 
            // lblFechaLimite
            // 
            lblFechaLimite.AutoSize = true;
            lblFechaLimite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblFechaLimite.Location = new System.Drawing.Point(20, 102);
            lblFechaLimite.Name = "lblFechaLimite";
            lblFechaLimite.Size = new System.Drawing.Size(85, 15);
            lblFechaLimite.TabIndex = 10;
            lblFechaLimite.Text = "Fecha límite: -";
            // 
            // lblDevuelto
            // 
            lblDevuelto.AutoSize = true;
            lblDevuelto.Location = new System.Drawing.Point(20, 138);
            lblDevuelto.Name = "lblDevuelto";
            lblDevuelto.Size = new System.Drawing.Size(69, 15);
            lblDevuelto.TabIndex = 11;
            lblDevuelto.Text = "Devuelto el:";
            // 
            // dtpDevolucion
            // 
            dtpDevolucion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDevolucion.Location = new System.Drawing.Point(95, 134);
            dtpDevolucion.Name = "dtpDevolucion";
            dtpDevolucion.Size = new System.Drawing.Size(120, 23);
            dtpDevolucion.TabIndex = 12;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new System.Drawing.Point(245, 138);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new System.Drawing.Size(167, 15);
            lblResultado.TabIndex = 13;
            lblResultado.Text = "Retraso: 0 días  Mora: RD$ 0.00";
            // 
            // lblMoraAcumulada
            // 
            lblMoraAcumulada.AutoSize = true;
            lblMoraAcumulada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblMoraAcumulada.ForeColor = System.Drawing.Color.DarkBlue;
            lblMoraAcumulada.Location = new System.Drawing.Point(20, 174);
            lblMoraAcumulada.Name = "lblMoraAcumulada";
            lblMoraAcumulada.Size = new System.Drawing.Size(155, 15);
            lblMoraAcumulada.TabIndex = 14;
            lblMoraAcumulada.Text = "Mora acumulada: RD$ 0.00";
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new System.Drawing.Point(20, 212);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new System.Drawing.Size(110, 32);
            btnPrestar.TabIndex = 15;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            btnPrestar.Click += btnPrestar_Click;
            // 
            // btnDevolver
            // 
            btnDevolver.Location = new System.Drawing.Point(145, 212);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new System.Drawing.Size(110, 32);
            btnDevolver.TabIndex = 16;
            btnDevolver.Text = "Devolver";
            btnDevolver.UseVisualStyleBackColor = true;
            btnDevolver.Click += btnDevolver_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new System.Drawing.Point(515, 212);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new System.Drawing.Size(110, 32);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmPrestamos
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(255, 224, 192);
            ClientSize = new System.Drawing.Size(650, 265);
            Controls.Add(btnSalir);
            Controls.Add(btnDevolver);
            Controls.Add(btnPrestar);
            Controls.Add(lblMoraAcumulada);
            Controls.Add(lblResultado);
            Controls.Add(dtpDevolucion);
            Controls.Add(lblDevuelto);
            Controls.Add(lblFechaLimite);
            Controls.Add(txtDias);
            Controls.Add(lblDias);
            Controls.Add(dtpPrestamo);
            Controls.Add(lblFecha);
            Controls.Add(txtTitulo);
            Controls.Add(lblTitulo);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Controls.Add(txtEstudiante);
            Controls.Add(lblEstudiante);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmPrestamos";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Biblioteca - Préstamos (frmPrestamos)";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
