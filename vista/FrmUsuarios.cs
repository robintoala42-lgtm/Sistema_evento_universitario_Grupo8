using proyecto.controlador;
using proyecto.modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto.vista
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioControlador controlador =
          new UsuarioControlador();

        private readonly BindingSource origenDatos =
            new BindingSource();

        private int idSeleccionado = 0;

        public FrmUsuarios()
        {
            InitializeComponent();

            // Conectar eventos
            this.Load += FrmUsuarios_Load;

            btnRegistrar.Click += btnRegistrar_Click;
            btnConsultar.Click += btnConsultar_Click;
            btnEditar.Click += btnEditar_Click;
            btnDesactivar.Click += btnDesactivar_Click;
            btnMenu.Click += btnMenu_Click;

            dgvUsuario.CellClick += dgvUsuario_CellClick;

            txtNombre.KeyPress += txtNombre_KeyPress;
            txtApellido.KeyPress += txtApellido_KeyPress;
            txtUsuario.KeyPress += txtUsuario_KeyPress;
            txtContrasena.KeyPress += txtContrasena_KeyPress;

            txtUsuario.TextChanged += txtUsuario_TextChanged;

            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
        }

        // CARGAR FORMULARIO
        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Estudiante");
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.SelectedIndex = -1;

            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Activo");
            cmbEstado.Items.Add("Inactivo");
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.SelectedIndex = -1;

            txtContrasena.UseSystemPasswordChar = true;
            chkMostrar.Checked = false;
            ConfigurarTabla();

            MostrarUsuarios();
        }

        // CONFIGURAR TABLA
        private void ConfigurarTabla()
        {
            dgvUsuario.ReadOnly = true;
            dgvUsuario.AllowUserToAddRows = false;
            dgvUsuario.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsuario.MultiSelect = false;

            dgvUsuario.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvUsuario.RowHeadersVisible = false;

            dgvUsuario.AutoGenerateColumns = true;
            dgvUsuario.DataSource = null;

            origenDatos.DataSource = controlador.ObtenerUsuarios();

            dgvUsuario.DataSource = origenDatos;

            // Cambiar encabezados
            if (dgvUsuario.Columns["UsuarioNombre"] != null)
                dgvUsuario.Columns["UsuarioNombre"].HeaderText = "Usuario";

            if (dgvUsuario.Columns["Contrasena"] != null)
                dgvUsuario.Columns["Contrasena"].HeaderText = "Contraseña";
        }

        // MOSTRAR USUARIOS
        public void MostrarUsuarios()
        {
            origenDatos.DataSource = null;
            origenDatos.DataSource = controlador.ObtenerUsuarios();

            dgvUsuario.DataSource = origenDatos;

            if (dgvUsuario.Columns["UsuarioNombre"] != null)
                dgvUsuario.Columns["UsuarioNombre"].HeaderText = "Usuario";

            if (dgvUsuario.Columns["Contrasena"] != null)
                dgvUsuario.Columns["Contrasena"].HeaderText = "Contraseña";
        }

        // VALIDAR NOMBRE
        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // VALIDAR APELLIDO
        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // VALIDAR USUARIO
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != '@' &&
                e.KeyChar != '.' &&
                e.KeyChar != '_' &&
                e.KeyChar != '-' &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // CONVERTIR USUARIO A MINUSCULAS
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            int posicion = txtUsuario.SelectionStart;

            string texto = txtUsuario.Text.ToLower();

            if (txtUsuario.Text != texto)
            {
                txtUsuario.Text = texto;
                txtUsuario.SelectionStart = posicion;
            }
        }

        // EVITAR ESPACIOS EN CONTRASEÑA
        private void txtContrasena_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // OBTENER DATOS DEL FORMULARIO
        private Usuario ObtenerDatosFormulario()
        {
            Usuario usuario = new Usuario();

            usuario.Id = idSeleccionado;
            usuario.Nombre = txtNombre.Text.Trim();
            usuario.Apellido = txtApellido.Text.Trim();
            usuario.UsuarioNombre = txtUsuario.Text.Trim();
            usuario.Contrasena = txtContrasena.Text;
            usuario.Rol = cmbRol.SelectedItem?.ToString() ?? "";
            usuario.Estado = cmbEstado.SelectedItem?.ToString() ?? "";

            return usuario;
        }

        // REGISTRAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuario = ObtenerDatosFormulario();

                controlador.AgregarUsuario(usuario);

                MostrarUsuarios();
                LimpiarFormulario();

                MessageBox.Show(
                    "Usuario registrado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // SELECCIONAR FILA DE LA TABLA
        private void dgvUsuario_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Usuario usuario =
                    (Usuario)dgvUsuario.Rows[e.RowIndex].DataBoundItem;

                idSeleccionado = usuario.Id;

                txtNombre.Text = usuario.Nombre;
                txtApellido.Text = usuario.Apellido;
                txtUsuario.Text = usuario.UsuarioNombre;
                txtContrasena.Text = usuario.Contrasena;

                cmbRol.SelectedItem = usuario.Rol;
                cmbEstado.SelectedItem = usuario.Estado;
            }
        }

        // CONSULTAR
        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un usuario de la tabla.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Usuario usuario = controlador.BuscarUsuario(idSeleccionado);

            if (usuario != null)
            {
                MessageBox.Show(
                    "Usuario: " + usuario.UsuarioNombre +
                    "\nNombre: " + usuario.Nombre +
                    "\nApellido: " + usuario.Apellido +
                    "\nRol: " + usuario.Rol +
                    "\nEstado: " + usuario.Estado,
                    "Información del usuario",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // EDITAR
        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show(
                        "Seleccione un usuario para editar.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                Usuario usuario = ObtenerDatosFormulario();

                bool resultado = controlador.ModificarUsuario(usuario);

                if (resultado)
                {
                    MostrarUsuarios();
                    LimpiarFormulario();

                    MessageBox.Show(
                        "Usuario modificado correctamente.",
                        "Modificación exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al modificar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // DESACTIVAR
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show(
                    "Seleccione un usuario para desactivar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de desactivar este usuario?",
                "Confirmar desactivación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                controlador.DesactivarUsuario(idSeleccionado);

                MostrarUsuarios();
                LimpiarFormulario();

                MessageBox.Show(
                    "Usuario desactivado correctamente.",
                    "Desactivación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // LIMPIAR FORMULARIO
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtUsuario.Clear();
            txtContrasena.Clear();

            cmbRol.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;

            idSeleccionado = 0;

            dgvUsuario.ClearSelection();

            txtNombre.Focus();
        }

        // REGRESAR AL MENU PRINCIPAL
        private void btnMenu_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal = new FrmPrincipal();

            principal.Show();
            this.Hide();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrar.Checked)
            {
                txtContrasena.UseSystemPasswordChar = false;
            }
            else
            {
                txtContrasena.UseSystemPasswordChar = true;
            }
        }
    }
}