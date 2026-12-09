namespace proyecto.vista
{
    partial class FrmEventos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEventos));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtNombre = new TextBox();
            cmbCategoria = new ComboBox();
            txtOrganizador = new TextBox();
            richTextBox1 = new RichTextBox();
            dateTimePicker2 = new DateTimePicker();
            txtLugar = new TextBox();
            cmbEstadoEvento = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            btnAtras = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-2, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(838, 470);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Image = (Image)resources.GetObject("label1.Image");
            label1.Location = new Point(69, 104);
            label1.Name = "label1";
            label1.Size = new Size(261, 28);
            label1.TabIndex = 1;
            label1.Text = "INFORMACION DEL EVENTO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Image = (Image)resources.GetObject("label2.Image");
            label2.Location = new Point(508, 104);
            label2.Name = "label2";
            label2.Size = new Size(211, 28);
            label2.TabIndex = 2;
            label2.Text = "DETALLES DEL EVENTO";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 145);
            label3.Name = "label3";
            label3.Size = new Size(138, 20);
            label3.TabIndex = 3;
            label3.Text = "Nombre del evento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 208);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 4;
            label4.Text = "Categoria";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 274);
            label5.Name = "label5";
            label5.Size = new Size(87, 20);
            label5.TabIndex = 5;
            label5.Text = "Descripcion";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 348);
            label6.Name = "label6";
            label6.Size = new Size(92, 20);
            label6.TabIndex = 6;
            label6.Text = "Organizador";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(461, 145);
            label7.Name = "label7";
            label7.Size = new Size(121, 20);
            label7.TabIndex = 7;
            label7.Text = "Fecha del evento";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(461, 208);
            label8.Name = "label8";
            label8.Size = new Size(103, 20);
            label8.TabIndex = 8;
            label8.Text = "Hora de inicio";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(461, 274);
            label9.Name = "label9";
            label9.Size = new Size(46, 20);
            label9.TabIndex = 9;
            label9.Text = "Lugar";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(461, 336);
            label10.Name = "label10";
            label10.Size = new Size(128, 20);
            label10.TabIndex = 10;
            label10.Text = "Estado del evento";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(37, 168);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(346, 27);
            txtNombre.TabIndex = 11;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Items.AddRange(new object[] { "", "Académico", "", "", "", "", "Cultural", "", "", "", "", "Deportivo" });
            cmbCategoria.Location = new Point(37, 231);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(346, 28);
            cmbCategoria.TabIndex = 12;
            // 
            // txtOrganizador
            // 
            txtOrganizador.Location = new Point(37, 371);
            txtOrganizador.Name = "txtOrganizador";
            txtOrganizador.Size = new Size(346, 27);
            txtOrganizador.TabIndex = 14;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(37, 293);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(346, 52);
            richTextBox1.TabIndex = 15;
            richTextBox1.Text = "";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CustomFormat = "HH:mm";
            dateTimePicker2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(474, 232);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.ShowUpDown = true;
            dateTimePicker2.Size = new Size(295, 27);
            dateTimePicker2.TabIndex = 17;
            // 
            // txtLugar
            // 
            txtLugar.Location = new Point(478, 297);
            txtLugar.Name = "txtLugar";
            txtLugar.Size = new Size(295, 27);
            txtLugar.TabIndex = 18;
            // 
            // cmbEstadoEvento
            // 
            cmbEstadoEvento.FormattingEnabled = true;
            cmbEstadoEvento.Items.AddRange(new object[] { "", "Disponible", "", "", "", "", "En curso", "", "", "", "", "Finalizado", "", "", "", "", "Cancelado" });
            cmbEstadoEvento.Location = new Point(474, 359);
            cmbEstadoEvento.Name = "cmbEstadoEvento";
            cmbEstadoEvento.Size = new Size(299, 28);
            cmbEstadoEvento.TabIndex = 19;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(474, 168);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(299, 27);
            dateTimePicker1.TabIndex = 20;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.Location = new Point(108, 427);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 21;
            button1.Text = "GUARDAR";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.AppWorkspace;
            button2.Location = new Point(363, 427);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 22;
            button2.Text = "LIMPIAR";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Location = new Point(478, 427);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 23;
            button3.Text = "CANCELAR";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.ForestGreen;
            button4.Location = new Point(236, 427);
            button4.Name = "button4";
            button4.Size = new Size(102, 29);
            button4.TabIndex = 24;
            button4.Text = "MODIFICAR";
            button4.UseVisualStyleBackColor = false;
            // 
            // btnAtras
            // 
            btnAtras.BackColor = Color.DarkSalmon;
            btnAtras.Location = new Point(689, 427);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(94, 29);
            btnAtras.TabIndex = 25;
            btnAtras.Text = "ATRAS";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Click += button5_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Silver;
            button5.Location = new Point(589, 427);
            button5.Name = "button5";
            button5.Size = new Size(94, 29);
            button5.TabIndex = 26;
            button5.Text = "Eliminar";
            button5.UseVisualStyleBackColor = false;
            // 
            // FrmEventos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(833, 468);
            Controls.Add(button5);
            Controls.Add(btnAtras);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(cmbEstadoEvento);
            Controls.Add(txtLugar);
            Controls.Add(dateTimePicker2);
            Controls.Add(richTextBox1);
            Controls.Add(txtOrganizador);
            Controls.Add(cmbCategoria);
            Controls.Add(txtNombre);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmEventos";
            Text = "FrmEventos";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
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
        private TextBox txtNombre;
        private ComboBox cmbCategoria;
        private TextBox txtOrganizador;
        private RichTextBox richTextBox1;
        private DateTimePicker dateTimePicker2;
        private TextBox txtLugar;
        private ComboBox cmbEstadoEvento;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button btnAtras;
        private Button button5;
    }
}