namespace proyecto.vista
{
    partial class FrmInscripcion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmInscripcion));
            picFondo = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtEvento = new TextBox();
            cmbCategoria = new ComboBox();
            dtpFechaEvento = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txtEstudiante = new TextBox();
            rdbPresencial = new RadioButton();
            rdbVirtual = new RadioButton();
            dtpFechaInscripcion = new DateTimePicker();
            cmbDisponibilidad = new ComboBox();
            dgvInscripciones = new DataGridView();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            btnCancelar = new Button();
            btnAtras = new Button();
            ((System.ComponentModel.ISupportInitialize)picFondo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInscripciones).BeginInit();
            SuspendLayout();
            // 
            // picFondo
            // 
            picFondo.Image = (Image)resources.GetObject("picFondo.Image");
            picFondo.Location = new Point(-1, -2);
            picFondo.Name = "picFondo";
            picFondo.Size = new Size(963, 541);
            picFondo.TabIndex = 0;
            picFondo.TabStop = false;
            picFondo.Click += picFondo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Image = (Image)resources.GetObject("label1.Image");
            label1.Location = new Point(89, 113);
            label1.Name = "label1";
            label1.Size = new Size(239, 25);
            label1.TabIndex = 1;
            label1.Text = "INFORMACION DEL EVENTO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Image = (Image)resources.GetObject("label2.Image");
            label2.Location = new Point(545, 113);
            label2.Name = "label2";
            label2.Size = new Size(234, 25);
            label2.TabIndex = 2;
            label2.Text = "DATOS DE LA INSCRIPCION";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Image = (Image)resources.GetObject("label3.Image");
            label3.Location = new Point(46, 331);
            label3.Name = "label3";
            label3.Size = new Size(258, 25);
            label3.TabIndex = 3;
            label3.Text = "INSCRIPCIONES REGISTRADAS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 150);
            label4.Name = "label4";
            label4.Size = new Size(138, 20);
            label4.TabIndex = 4;
            label4.Text = "Nombre del evento";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 215);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 5;
            label5.Text = "Categoria";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 247);
            label6.Name = "label6";
            label6.Size = new Size(117, 20);
            label6.TabIndex = 6;
            label6.Text = "Fecha de evento";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 279);
            label7.Name = "label7";
            label7.Size = new Size(100, 20);
            label7.TabIndex = 7;
            label7.Text = "hora de inicio";
            // 
            // txtEvento
            // 
            txtEvento.Location = new Point(57, 173);
            txtEvento.Name = "txtEvento";
            txtEvento.Size = new Size(361, 27);
            txtEvento.TabIndex = 8;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(159, 207);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(268, 28);
            cmbCategoria.TabIndex = 9;
            // 
            // dtpFechaEvento
            // 
            dtpFechaEvento.Format = DateTimePickerFormat.Custom;
            dtpFechaEvento.Location = new Point(159, 242);
            dtpFechaEvento.Name = "dtpFechaEvento";
            dtpFechaEvento.Size = new Size(259, 27);
            dtpFechaEvento.TabIndex = 10;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(159, 279);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(250, 27);
            dtpHoraInicio.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(508, 155);
            label8.Name = "label8";
            label8.Size = new Size(78, 20);
            label8.TabIndex = 12;
            label8.Text = "Estudiante";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(508, 193);
            label9.Name = "label9";
            label9.Size = new Size(82, 20);
            label9.TabIndex = 13;
            label9.Text = "Modalidad";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(508, 232);
            label10.Name = "label10";
            label10.Size = new Size(143, 20);
            label10.TabIndex = 14;
            label10.Text = "Fecha de Inscripcion";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(508, 279);
            label11.Name = "label11";
            label11.Size = new Size(107, 20);
            label11.TabIndex = 15;
            label11.Text = "Disponibilidad";
            // 
            // txtEstudiante
            // 
            txtEstudiante.Location = new Point(592, 152);
            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Size = new Size(342, 27);
            txtEstudiante.TabIndex = 16;
            // 
            // rdbPresencial
            // 
            rdbPresencial.AutoSize = true;
            rdbPresencial.Location = new Point(624, 189);
            rdbPresencial.Name = "rdbPresencial";
            rdbPresencial.Size = new Size(96, 24);
            rdbPresencial.TabIndex = 17;
            rdbPresencial.TabStop = true;
            rdbPresencial.Text = "Presencial";
            rdbPresencial.UseVisualStyleBackColor = true;
            // 
            // rdbVirtual
            // 
            rdbVirtual.AutoSize = true;
            rdbVirtual.Location = new Point(751, 191);
            rdbVirtual.Name = "rdbVirtual";
            rdbVirtual.Size = new Size(73, 24);
            rdbVirtual.TabIndex = 18;
            rdbVirtual.TabStop = true;
            rdbVirtual.Text = "Virtual";
            rdbVirtual.UseVisualStyleBackColor = true;
            // 
            // dtpFechaInscripcion
            // 
            dtpFechaInscripcion.Format = DateTimePickerFormat.Short;
            dtpFechaInscripcion.Location = new Point(668, 225);
            dtpFechaInscripcion.Name = "dtpFechaInscripcion";
            dtpFechaInscripcion.Size = new Size(250, 27);
            dtpFechaInscripcion.TabIndex = 19;
            // 
            // cmbDisponibilidad
            // 
            cmbDisponibilidad.FormattingEnabled = true;
            cmbDisponibilidad.Location = new Point(651, 271);
            cmbDisponibilidad.Name = "cmbDisponibilidad";
            cmbDisponibilidad.Size = new Size(221, 28);
            cmbDisponibilidad.TabIndex = 20;
            // 
            // dgvInscripciones
            // 
            dgvInscripciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInscripciones.Location = new Point(21, 359);
            dgvInscripciones.Name = "dgvInscripciones";
            dgvInscripciones.RowHeadersWidth = 51;
            dgvInscripciones.Size = new Size(913, 116);
            dgvInscripciones.TabIndex = 21;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.DarkSeaGreen;
            btnGuardar.Location = new Point(245, 496);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Brown;
            btnLimpiar.Location = new Point(391, 496);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 23;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.LightGray;
            btnCancelar.Location = new Point(545, 496);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 24;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnAtras
            // 
            btnAtras.BackColor = Color.RosyBrown;
            btnAtras.Location = new Point(700, 496);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(94, 29);
            btnAtras.TabIndex = 25;
            btnAtras.Text = "ATRAS";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += btnAtras_Click_1;
            // 
            // FrmInscripcion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 537);
            Controls.Add(btnAtras);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvInscripciones);
            Controls.Add(cmbDisponibilidad);
            Controls.Add(dtpFechaInscripcion);
            Controls.Add(rdbVirtual);
            Controls.Add(rdbPresencial);
            Controls.Add(txtEstudiante);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpFechaEvento);
            Controls.Add(cmbCategoria);
            Controls.Add(txtEvento);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(picFondo);
            Name = "FrmInscripcion";
            Text = "FrmInscripcion";
            ((System.ComponentModel.ISupportInitialize)picFondo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInscripciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picFondo;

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

        private TextBox txtEvento;
        private TextBox txtEstudiante;

        private ComboBox cmbCategoria;
        private ComboBox cmbDisponibilidad;

        private DateTimePicker dtpFechaEvento;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpFechaInscripcion;

        private RadioButton rdbPresencial;
        private RadioButton rdbVirtual;

        private DataGridView dgvInscripciones;

        private Button btnGuardar;
        private Button btnLimpiar;
        private Button btnCancelar;
        private Button btnAtras;
    }
}