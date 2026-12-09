namespace proyecto.vista
{
    partial class FrmUsuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuarios));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtNombre = new TextBox();
            txtContrasena = new TextBox();
            txtUsuario = new TextBox();
            txtApellido = new TextBox();
            cmbEstado = new ComboBox();
            cmbRol = new ComboBox();
            dgvUsuario = new DataGridView();
            btnRegistrar = new Button();
            btnEditar = new Button();
            btnConsultar = new Button();
            btnDesactivar = new Button();
            btnMenu = new Button();
            chkMostrar = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuario).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1, -11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(883, 604);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(435, 153);
            label1.Name = "label1";
            label1.Size = new Size(72, 23);
            label1.TabIndex = 1;
            label1.Text = "Apellido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(435, 191);
            label2.Name = "label2";
            label2.Size = new Size(97, 23);
            label2.TabIndex = 2;
            label2.Text = "Contraseña";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(435, 228);
            label3.Name = "label3";
            label3.Size = new Size(61, 23);
            label3.TabIndex = 3;
            label3.Text = "Estado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(46, 226);
            label4.Name = "label4";
            label4.Size = new Size(34, 23);
            label4.TabIndex = 4;
            label4.Text = "Rol";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(41, 186);
            label5.Name = "label5";
            label5.Size = new Size(68, 23);
            label5.TabIndex = 5;
            label5.Text = "Usuario";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(41, 147);
            label6.Name = "label6";
            label6.Size = new Size(73, 23);
            label6.TabIndex = 6;
            label6.Text = "Nombre";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Image = (Image)resources.GetObject("label7.Image");
            label7.Location = new Point(85, 112);
            label7.Name = "label7";
            label7.Size = new Size(166, 20);
            label7.TabIndex = 7;
            label7.Text = "GESTION DE USUARIOS";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Image = (Image)resources.GetObject("label8.Image");
            label8.Location = new Point(85, 267);
            label8.Name = "label8";
            label8.Size = new Size(142, 20);
            label8.TabIndex = 8;
            label8.Text = "LISTA DE USUARIOS";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(126, 146);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(262, 27);
            txtNombre.TabIndex = 9;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(557, 186);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(279, 27);
            txtContrasena.TabIndex = 10;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(126, 179);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(262, 27);
            txtUsuario.TabIndex = 11;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(557, 149);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(279, 27);
            txtApellido.TabIndex = 12;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(557, 219);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(279, 28);
            cmbEstado.TabIndex = 13;
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(126, 219);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(262, 28);
            cmbRol.TabIndex = 14;
            // 
            // dgvUsuario
            // 
            dgvUsuario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuario.Location = new Point(22, 290);
            dgvUsuario.Name = "dgvUsuario";
            dgvUsuario.RowHeadersWidth = 51;
            dgvUsuario.Size = new Size(844, 143);
            dgvUsuario.TabIndex = 15;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(12, 450);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(187, 41);
            btnRegistrar.TabIndex = 16;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(244, 450);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(166, 41);
            btnEditar.TabIndex = 17;
            btnEditar.Text = "EDITAR";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnConsultar
            // 
            btnConsultar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConsultar.Location = new Point(462, 450);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(185, 41);
            btnConsultar.TabIndex = 18;
            btnConsultar.Text = "CONSULTAR";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // btnDesactivar
            // 
            btnDesactivar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDesactivar.Location = new Point(683, 450);
            btnDesactivar.Name = "btnDesactivar";
            btnDesactivar.Size = new Size(191, 41);
            btnDesactivar.TabIndex = 19;
            btnDesactivar.Text = "DESACTIVAR";
            btnDesactivar.UseVisualStyleBackColor = true;
            // 
            // btnMenu
            // 
            btnMenu.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMenu.Location = new Point(12, 497);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(862, 38);
            btnMenu.TabIndex = 20;
            btnMenu.Text = "IR AL MENU PRINCIPAL";
            btnMenu.UseVisualStyleBackColor = true;
            // 
            // chkMostrar
            // 
            chkMostrar.AutoSize = true;
            chkMostrar.Location = new Point(842, 192);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.Size = new Size(18, 17);
            chkMostrar.TabIndex = 21;
            chkMostrar.UseVisualStyleBackColor = true;
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(886, 587);
            Controls.Add(chkMostrar);
            Controls.Add(btnMenu);
            Controls.Add(btnDesactivar);
            Controls.Add(btnConsultar);
            Controls.Add(btnEditar);
            Controls.Add(btnRegistrar);
            Controls.Add(dgvUsuario);
            Controls.Add(cmbRol);
            Controls.Add(cmbEstado);
            Controls.Add(txtApellido);
            Controls.Add(txtUsuario);
            Controls.Add(txtContrasena);
            Controls.Add(txtNombre);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FrmUsuarios";
            Text = "FrmUsuarios";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUsuario).EndInit();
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
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private ComboBox cmbEstado;
        private ComboBox cmbRol;
        private DataGridView dgvUsuario;
        private Button btnRegistrar;
        private Button btnEditar;
        private Button btnConsultar;
        private Button btnDesactivar;
        private Button btnMenu;
        private CheckBox chkMostrar;
    }
}