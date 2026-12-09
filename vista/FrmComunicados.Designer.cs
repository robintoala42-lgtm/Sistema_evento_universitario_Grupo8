namespace proyecto.vista
{
    partial class FrmComunicados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmComunicados));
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
            label11 = new Label();
            txtComunicado = new TextBox();
            cmbTipoComunicado = new ComboBox();
            cmbEventoRelacionado = new ComboBox();
            richTextBox1 = new RichTextBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            cmbDestinarios = new ComboBox();
            cmbEstado = new ComboBox();
            dataGridView1 = new DataGridView();
            btnPublicar = new Button();
            btnLimpiar = new Button();
            btnCancelar = new Button();
            btnBuscar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnAtras = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1066, 600);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(32, 160);
            label1.Name = "label1";
            label1.Size = new Size(183, 23);
            label1.TabIndex = 1;
            label1.Text = "Titulo del Comunicado";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(32, 198);
            label2.Name = "label2";
            label2.Size = new Size(169, 23);
            label2.TabIndex = 2;
            label2.Text = "Tipo de Comunicado";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(32, 233);
            label3.Name = "label3";
            label3.Size = new Size(160, 23);
            label3.TabIndex = 3;
            label3.Text = "Evento Relacionado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(32, 274);
            label4.Name = "label4";
            label4.Size = new Size(98, 23);
            label4.TabIndex = 4;
            label4.Text = "Descripción";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(569, 172);
            label5.Name = "label5";
            label5.Size = new Size(170, 23);
            label5.TabIndex = 5;
            label5.Text = "Fecha de Publicación";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(569, 213);
            label6.Name = "label6";
            label6.Size = new Size(124, 23);
            label6.TabIndex = 6;
            label6.Text = "Fecha de envío";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(569, 252);
            label7.Name = "label7";
            label7.Size = new Size(94, 23);
            label7.TabIndex = 7;
            label7.Text = "Destinarios";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(569, 293);
            label8.Name = "label8";
            label8.Size = new Size(61, 23);
            label8.TabIndex = 8;
            label8.Text = "Estado";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Image = (Image)resources.GetObject("label9.Image");
            label9.Location = new Point(45, 119);
            label9.Name = "label9";
            label9.Size = new Size(296, 25);
            label9.TabIndex = 9;
            label9.Text = "INFORMACION DEL COMUNICADO";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.WhiteSmoke;
            label10.Image = (Image)resources.GetObject("label10.Image");
            label10.Location = new Point(596, 119);
            label10.Name = "label10";
            label10.Size = new Size(258, 25);
            label10.TabIndex = 10;
            label10.Text = "DETALLES DE LA PUBLICACION";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.White;
            label11.Image = (Image)resources.GetObject("label11.Image");
            label11.Location = new Point(62, 356);
            label11.Name = "label11";
            label11.Size = new Size(253, 25);
            label11.TabIndex = 11;
            label11.Text = "COMUNICADOS PUBLICADOS";
            label11.TextAlign = ContentAlignment.TopRight;
            // 
            // txtComunicado
            // 
            txtComunicado.Location = new Point(231, 160);
            txtComunicado.Name = "txtComunicado";
            txtComunicado.Size = new Size(279, 27);
            txtComunicado.TabIndex = 12;
            // 
            // cmbTipoComunicado
            // 
            cmbTipoComunicado.FormattingEnabled = true;
            cmbTipoComunicado.Location = new Point(231, 193);
            cmbTipoComunicado.Name = "cmbTipoComunicado";
            cmbTipoComunicado.Size = new Size(279, 28);
            cmbTipoComunicado.TabIndex = 13;
            // 
            // cmbEventoRelacionado
            // 
            cmbEventoRelacionado.FormattingEnabled = true;
            cmbEventoRelacionado.Location = new Point(231, 233);
            cmbEventoRelacionado.Name = "cmbEventoRelacionado";
            cmbEventoRelacionado.Size = new Size(279, 28);
            cmbEventoRelacionado.TabIndex = 14;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(162, 273);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(348, 59);
            richTextBox1.TabIndex = 15;
            richTextBox1.Text = "";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(762, 210);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 16;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(762, 169);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 17;
            // 
            // cmbDestinarios
            // 
            cmbDestinarios.FormattingEnabled = true;
            cmbDestinarios.Location = new Point(717, 247);
            cmbDestinarios.Name = "cmbDestinarios";
            cmbDestinarios.Size = new Size(295, 28);
            cmbDestinarios.TabIndex = 18;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(717, 288);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(295, 28);
            cmbEstado.TabIndex = 19;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 397);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1030, 163);
            dataGridView1.TabIndex = 20;
            // 
            // btnPublicar
            // 
            btnPublicar.BackColor = Color.RoyalBlue;
            btnPublicar.Location = new Point(205, 571);
            btnPublicar.Name = "btnPublicar";
            btnPublicar.Size = new Size(94, 29);
            btnPublicar.TabIndex = 21;
            btnPublicar.Text = "Publicar";
            btnPublicar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.DarkTurquoise;
            btnLimpiar.Location = new Point(322, 571);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 22;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.IndianRed;
            btnCancelar.Location = new Point(440, 571);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 23;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.YellowGreen;
            btnBuscar.Location = new Point(556, 571);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 24;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.MediumOrchid;
            btnModificar.Location = new Point(672, 571);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 25;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += button5_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Location = new Point(788, 571);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 26;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnAtras
            // 
            btnAtras.BackColor = Color.RosyBrown;
            btnAtras.Location = new Point(900, 571);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new Size(94, 29);
            btnAtras.TabIndex = 27;
            btnAtras.Text = "Atras";
            btnAtras.UseVisualStyleBackColor = false;
            // 
            // FrmComunicados
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1064, 600);
            Controls.Add(btnAtras);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnBuscar);
            Controls.Add(btnCancelar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnPublicar);
            Controls.Add(dataGridView1);
            Controls.Add(cmbEstado);
            Controls.Add(cmbDestinarios);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(richTextBox1);
            Controls.Add(cmbEventoRelacionado);
            Controls.Add(cmbTipoComunicado);
            Controls.Add(txtComunicado);
            Controls.Add(label11);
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
            Name = "FrmComunicados";
            Text = "FrmComunicados";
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
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txtComunicado;
        private ComboBox cmbTipoComunicado;
        private ComboBox cmbEventoRelacionado;
        private RichTextBox richTextBox1;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private ComboBox cmbDestinarios;
        private ComboBox cmbEstado;
        private DataGridView dataGridView1;
        private Button btnPublicar;
        private Button btnLimpiar;
        private Button btnCancelar;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnAtras;
    }
}