namespace proyecto.vista
{
    partial class FrmReportes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmReportes));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            dtpFechaFinal = new DateTimePicker();
            dtpFechaInicial = new DateTimePicker();
            cmbEvento = new ComboBox();
            this.btnGenerarReporte = new Button();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtTotalInscritos = new TextBox();
            txtTotalEvento = new TextBox();
            txtTotalAsistente = new TextBox();
            dataGridView1 = new DataGridView();
            this.btnLimpiar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1005, 543);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(33, 137);
            label1.Name = "label1";
            label1.Size = new Size(62, 23);
            label1.TabIndex = 1;
            label1.Text = "Evento";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(561, 158);
            label2.Name = "label2";
            label2.Size = new Size(94, 23);
            label2.TabIndex = 2;
            label2.Text = "Fecha Final";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(33, 176);
            label3.Name = "label3";
            label3.Size = new Size(103, 23);
            label3.TabIndex = 3;
            label3.Text = "Fecha Inicial";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Image = (Image)resources.GetObject("label4.Image");
            label4.Location = new Point(87, 98);
            label4.Name = "label4";
            label4.Size = new Size(219, 20);
            label4.TabIndex = 4;
            label4.Text = "GENERAR REPORTE DE EVENTO";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Image = (Image)resources.GetObject("label5.Image");
            label5.Location = new Point(87, 216);
            label5.Name = "label5";
            label5.Size = new Size(205, 20);
            label5.TabIndex = 5;
            label5.Text = "RESUMEN DE PARTICIPACION";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Image = (Image)resources.GetObject("label6.Image");
            label6.Location = new Point(87, 325);
            label6.Name = "label6";
            label6.Size = new Size(169, 20);
            label6.TabIndex = 6;
            label6.Text = "DETALLES DEL REPORTE";
            // 
            // dtpFechaFinal
            // 
            dtpFechaFinal.Format = DateTimePickerFormat.Custom;
            dtpFechaFinal.Location = new Point(669, 154);
            dtpFechaFinal.Name = "dtpFechaFinal";
            dtpFechaFinal.Size = new Size(217, 27);
            dtpFechaFinal.TabIndex = 7;
            // 
            // dtpFechaInicial
            // 
            dtpFechaInicial.Format = DateTimePickerFormat.Custom;
            dtpFechaInicial.Location = new Point(144, 169);
            dtpFechaInicial.Name = "dtpFechaInicial";
            dtpFechaInicial.Size = new Size(225, 27);
            dtpFechaInicial.TabIndex = 8;
            // 
            // cmbEvento
            // 
            cmbEvento.FormattingEnabled = true;
            cmbEvento.Location = new Point(141, 132);
            cmbEvento.Name = "cmbEvento";
            cmbEvento.Size = new Size(228, 28);
            cmbEvento.TabIndex = 9;
            // 
            // btnGenerarReporte
            // 
            this.btnGenerarReporte.BackColor = Color.RoyalBlue;
            this.btnGenerarReporte.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnGenerarReporte.Location = new Point(35, 485);
            this.btnGenerarReporte.Name = "btnGenerarReporte";
            this.btnGenerarReporte.Size = new Size(286, 45);
            this.btnGenerarReporte.TabIndex = 10;
            this.btnGenerarReporte.Text = "GENERAR REPORTE";
            this.btnGenerarReporte.UseVisualStyleBackColor = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(33, 264);
            label7.Name = "label7";
            label7.Size = new Size(167, 25);
            label7.TabIndex = 11;
            label7.Text = "TOTAL DE EVENTOS";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(344, 266);
            label8.Name = "label8";
            label8.Size = new Size(180, 25);
            label8.TabIndex = 12;
            label8.Text = "TOTAL DE INSCRITOS";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(669, 266);
            label9.Name = "label9";
            label9.Size = new Size(189, 25);
            label9.TabIndex = 13;
            label9.Text = "TOTAL DE ASISTENTES";
            // 
            // txtTotalInscritos
            // 
            txtTotalInscritos.Location = new Point(530, 267);
            txtTotalInscritos.Name = "txtTotalInscritos";
            txtTotalInscritos.Size = new Size(64, 27);
            txtTotalInscritos.TabIndex = 14;
            // 
            // txtTotalEvento
            // 
            txtTotalEvento.Location = new Point(206, 264);
            txtTotalEvento.Name = "txtTotalEvento";
            txtTotalEvento.Size = new Size(64, 27);
            txtTotalEvento.TabIndex = 15;
            txtTotalEvento.TextChanged += textBox2_TextChanged;
            // 
            // txtTotalAsistente
            // 
            txtTotalAsistente.Location = new Point(864, 264);
            txtTotalAsistente.Name = "txtTotalAsistente";
            txtTotalAsistente.Size = new Size(64, 27);
            txtTotalAsistente.TabIndex = 16;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(19, 351);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(963, 118);
            dataGridView1.TabIndex = 17;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = SystemColors.ActiveCaption;
            this.btnLimpiar.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.btnLimpiar.Location = new Point(344, 485);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new Size(311, 45);
            this.btnLimpiar.TabIndex = 18;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = SystemColors.ActiveCaptionText;
            btnCancelar.Location = new Point(669, 485);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(297, 45);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 542);
            Controls.Add(btnCancelar);
            Controls.Add(this.btnLimpiar);
            Controls.Add(dataGridView1);
            Controls.Add(txtTotalAsistente);
            Controls.Add(txtTotalEvento);
            Controls.Add(txtTotalInscritos);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(this.btnGenerarReporte);
            Controls.Add(cmbEvento);
            Controls.Add(dtpFechaInicial);
            Controls.Add(dtpFechaFinal);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmReportes";
            Text = "FrmReportes";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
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
        private DateTimePicker dtpFechaInicial;
        private DateTimePicker dtpFechaFinal;
        private ComboBox cmbEvento;
        private Button btnGenerarReporte;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtTotalInscritos;
        private TextBox txtTotalEvento;
        private TextBox txtTotalAsistente;
        private DataGridView dataGridView1;
        private Button btnLimpiar;
        private Button btnCancelar;
    }
}