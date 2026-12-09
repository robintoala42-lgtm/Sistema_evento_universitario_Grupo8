namespace proyecto.vista
{
    partial class FrmRegistrarAsistencia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistrarAsistencia));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cmbEvento = new ComboBox();
            txtCategoria = new TextBox();
            dtpFechaEvento = new DateTimePicker();
            txtLugar = new TextBox();
            cmbEstudiante = new ComboBox();
            dtpHoraEntrada = new DateTimePicker();
            cmbEstado = new ComboBox();
            txtObservacion = new TextBox();
            dgvAsistencia = new DataGridView();
            btnRegistrar = new Button();
            btnLimpiar = new Button();
            btnCancelar = new Button();
            btnBuscar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            btnAtras = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1072, 600);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(40, 171);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 1;
            label1.Text = "Evento";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 209);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 2;
            label2.Text = "Categoría";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(40, 249);
            label3.Name = "label3";
            label3.Size = new Size(145, 25);
            label3.TabIndex = 3;
            label3.Text = "Fecha del Evento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(40, 292);
            label4.Name = "label4";
            label4.Size = new Size(56, 25);
            label4.TabIndex = 4;
            label4.Text = "Lugar";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(562, 174);
            label5.Name = "label5";
            label5.Size = new Size(94, 25);
            label5.TabIndex = 5;
            label5.Text = "Estudiante";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(562, 212);
            label6.Name = "label6";
            label6.Size = new Size(141, 25);
            label6.TabIndex = 6;
            label6.Text = "Hora de entrada";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(562, 254);
            label7.Name = "label7";
            label7.Size = new Size(66, 25);
            label7.TabIndex = 7;
            label7.Text = "Estado";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(562, 295);
            label8.Name = "label8";
            label8.Size = new Size(111, 25);
            label8.TabIndex = 8;
            label8.Text = "Observación";
            // 
            // cmbEvento
            // 
            cmbEvento.FormattingEnabled = true;
            cmbEvento.Location = new Point(154, 168);
            cmbEvento.Name = "cmbEvento";
            cmbEvento.Size = new Size(319, 28);
            cmbEvento.TabIndex = 9;
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(154, 210);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(319, 27);
            txtCategoria.TabIndex = 10;
            // 
            // dtpFechaEvento
            // 
            dtpFechaEvento.Format = DateTimePickerFormat.Custom;
            dtpFechaEvento.Location = new Point(206, 249);
            dtpFechaEvento.Name = "dtpFechaEvento";
            dtpFechaEvento.Size = new Size(267, 27);
            dtpFechaEvento.TabIndex = 11;
            // 
            // txtLugar
            // 
            txtLugar.Location = new Point(154, 292);
            txtLugar.Name = "txtLugar";
            txtLugar.Size = new Size(319, 27);
            txtLugar.TabIndex = 12;
            // 
            // cmbEstudiante
            // 
            cmbEstudiante.FormattingEnabled = true;
            cmbEstudiante.Location = new Point(699, 171);
            cmbEstudiante.Name = "cmbEstudiante";
            cmbEstudiante.Size = new Size(334, 28);
            cmbEstudiante.TabIndex = 13;
            // 
            // dtpHoraEntrada
            // 
            dtpHoraEntrada.Format = DateTimePickerFormat.Custom;
            dtpHoraEntrada.Location = new Point(726, 210);
            dtpHoraEntrada.Name = "dtpHoraEntrada";
            dtpHoraEntrada.Size = new Size(307, 27);
            dtpHoraEntrada.TabIndex = 14;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(699, 251);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(334, 28);
            cmbEstado.TabIndex = 15;
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(699, 293);
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(334, 27);
            txtObservacion.TabIndex = 16;
            // 
            // dgvAsistencia
            // 
            dgvAsistencia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAsistencia.Location = new Point(22, 390);
            dgvAsistencia.Name = "dgvAsistencia";
            dgvAsistencia.RowHeadersWidth = 51;
            dgvAsistencia.Size = new Size(1022, 167);
            dgvAsistencia.TabIndex = 17;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.DarkCyan;
            btnRegistrar.ForeColor = SystemColors.ControlText;
            btnRegistrar.Location = new Point(187, 569);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 18;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = SystemColors.ActiveCaption;
            btnLimpiar.Location = new Point(311, 569);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 19;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.IndianRed;
            btnCancelar.Location = new Point(426, 569);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 20;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.OliveDrab;
            btnBuscar.Location = new Point(543, 569);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 21;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.DarkOrchid;
            btnModificar.Location = new Point(662, 569);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 22;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(776, 571);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Image = (Image)resources.GetObject("label9.Image");
            label9.Location = new Point(63, 123);
            label9.Name = "label9";
            label9.Size = new Size(239, 25);
            label9.TabIndex = 24;
            label9.Text = "INFORMACION DEL EVENTO";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.White;
            label10.Image = (Image)resources.GetObject("label10.Image");
            label10.Location = new Point(615, 123);
            label10.Name = "label10";
            label10.Size = new Size(221, 25);
            label10.TabIndex = 25;
            label10.Text = "REGISTRO DE ASISTENCIA";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Image = (Image)resources.GetObject("label11.Image");
            label11.Location = new Point(63, 351);
            label11.Name = "label11";
            label11.Size = new Size(227, 25);
            label11.TabIndex = 26;
            label11.Text = "ASISTENCIA REGISTRADAS";
            // 
            // btnAtras
            // 
            btnAtras.BackColor = Color.RosyBrown;
            btnAtras.Location = new Point(894, 569);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(94, 29);
            btnAtras.TabIndex = 27;
            btnAtras.Text = "Atras";
            btnAtras.UseVisualStyleBackColor = false;
            // 
            // FrmRegistrarAsistencia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 610);
            Controls.Add(btnAtras);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnBuscar);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvAsistencia);
            Controls.Add(txtObservacion);
            Controls.Add(cmbEstado);
            Controls.Add(dtpHoraEntrada);
            Controls.Add(cmbEstudiante);
            Controls.Add(txtLugar);
            Controls.Add(dtpFechaEvento);
            Controls.Add(txtCategoria);
            Controls.Add(cmbEvento);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmRegistrarAsistencia";
            Text = "FrmRegistrarAsistencia";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsistencia).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;

        private ComboBox cmbEvento;
        private ComboBox cmbEstudiante;
        private ComboBox cmbEstado;

        private TextBox txtCategoria;
        private TextBox txtLugar;
        private TextBox txtObservacion;

        private DateTimePicker dtpFechaEvento;
        private DateTimePicker dtpHoraEntrada;

        private DataGridView dgvAsistencia;

        private Button btnRegistrar;
        private Button btnLimpiar;
        private Button btnCancelar;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnAtras;
    }
}