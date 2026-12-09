using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto.vista
{
    public partial class Frmlogin : Form
    {
        private ErrorProvider errores;
        public Frmlogin()
        {
            InitializeComponent();

            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // Limitar caracteres
            txtUsuario.MaxLength = 30;
            txtContrasena.MaxLength = 25;

            // Ocultar contraseña
            txtContrasena.UseSystemPasswordChar = true;

            // Asociar eventos
            txtUsuario.KeyPress += txtUsuario_KeyPress;


        }

        // Permitir letras, números y guion bajo
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != '_' &&
                e.KeyChar != '@' &&
                e.KeyChar != '.' &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Botón INGRESAR
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // Si ambos campos están vacíos
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) &&
                string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Debe ingresar los datos completos.",
                    "Campos obligatorios",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsuario.Focus();
                return;
            }

            // Si falta el usuario
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Debe ingresar el usuario.",
                    "Usuario obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsuario.Focus();
                return;
            }

            // Si falta la contraseña
            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Debe ingresar la contraseña.",
                    "Contraseña obligatoria",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtContrasena.Focus();
                return;
            }

            // Comprobar usuario y contraseña
            if (txtUsuario.Text.Trim() == "admin@universidad.edu" &&
                txtContrasena.Text == "Admin123*")
            {
                MessageBox.Show("¡Bienvenido administrador!",
                    "Acceso exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                FrmUsuarios formulario = new FrmUsuarios();

                formulario.FormClosed += (s, args) => this.Close();

                this.Hide();
                formulario.Show();
            }

            // ACCESO ESTUDIANTE
            else if (txtUsuario.Text.Trim() == "estudiante@universidad.edu" &&
                     txtContrasena.Text == "Estudiante123*")
            {
                MessageBox.Show("¡Bienvenido estudiante!",
                    "Acceso exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                FrmPrincipalEs formulario = new FrmPrincipalEs();

                formulario.FormClosed += (s, args) => this.Close();

                this.Hide();
                formulario.Show();
            }

            // DATOS INCORRECTOS
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.",
                    "Error de acceso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtContrasena.Clear();
                txtUsuario.Focus();
            }
        }

        
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtContrasena.UseSystemPasswordChar = false;
            }
            else
            {
                txtContrasena.UseSystemPasswordChar = true;
            }
        }
        private void Frmlogin_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }
    }
}
