using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using proyecto.modelo;
using proyecto.controlador;

namespace proyecto.vista
{
    public partial class FrmInscripcion : Form
    {
        private InscripcionControlador controlador =
    new InscripcionControlador();
        public FrmInscripcion()
        {
            InitializeComponent();
            this.Load += FrmInscripcion_Load;

            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnAtras.Click += btnAtras_Click;

            txtEstudiante.KeyPress += SoloLetras_KeyPress;
            txtEstudiante.TextChanged += SoloLetras_TextChanged;
        }
        private void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void MostrarCorrecto(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Correcto",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // CARGAR FORMULARIO

        private void FrmInscripcion_Load(object sender, EventArgs e)
        {
            // INFORMACION DEL EVENTO DE PRUEBA

            txtEvento.Text = "Feria Universitaria";
            txtEvento.ReadOnly = true;

            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("Académica");
            cmbCategoria.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbCategoria.SelectedIndex = 0;

            dtpFechaEvento.Format =
                DateTimePickerFormat.Short;
            dtpFechaEvento.Value = new DateTime(2027, 1, 15);
            dtpFechaEvento.Enabled = false;

            dtpHoraInicio.Format =
                DateTimePickerFormat.Custom;
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Value =
                DateTime.Today.Add(new TimeSpan(9, 0, 0));
            dtpHoraInicio.Enabled = false;

            // DATOS DE INSCRIPCION

            dtpFechaInscripcion.Format =
                DateTimePickerFormat.Short;
            dtpFechaInscripcion.Value = DateTime.Today;
            dtpFechaInscripcion.Enabled = false;

            rdbPresencial.Checked = false;
            rdbVirtual.Checked = false;

            cmbDisponibilidad.Items.Clear();
            cmbDisponibilidad.Items.Add("Disponible");
            cmbDisponibilidad.Items.Add("Cupos limitados");
            cmbDisponibilidad.Items.Add("Cupos agotados");

            cmbDisponibilidad.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbDisponibilidad.SelectedIndex = -1;

            ConfigurarTabla();
            ActualizarTabla();
        }

        // CONFIGURAR TABLA

        private void ConfigurarTabla()
        {
            dgvInscripciones.AutoGenerateColumns = false;
            dgvInscripciones.Columns.Clear();

            dgvInscripciones.ReadOnly = true;
            dgvInscripciones.AllowUserToAddRows = false;
            dgvInscripciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvInscripciones.MultiSelect = false;

            dgvInscripciones.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewTextBoxColumn colId =
                new DataGridViewTextBoxColumn();

            colId.Name = "Id";
            colId.DataPropertyName = "Id";
            colId.Visible = false;
            dgvInscripciones.Columns.Add(colId);

            DataGridViewTextBoxColumn colEvento =
                new DataGridViewTextBoxColumn();

            colEvento.Name = "Evento";
            colEvento.HeaderText = "Evento";
            colEvento.DataPropertyName = "Evento";
            dgvInscripciones.Columns.Add(colEvento);

            DataGridViewTextBoxColumn colEstudiante =
                new DataGridViewTextBoxColumn();

            colEstudiante.Name = "Estudiante";
            colEstudiante.HeaderText = "Estudiante";
            colEstudiante.DataPropertyName = "Estudiante";
            dgvInscripciones.Columns.Add(colEstudiante);

            DataGridViewTextBoxColumn colModalidad =
                new DataGridViewTextBoxColumn();

            colModalidad.Name = "Modalidad";
            colModalidad.HeaderText = "Modalidad";
            colModalidad.DataPropertyName = "Modalidad";
            dgvInscripciones.Columns.Add(colModalidad);

            DataGridViewTextBoxColumn colDisponibilidad =
                new DataGridViewTextBoxColumn();

            colDisponibilidad.Name = "Disponibilidad";
            colDisponibilidad.HeaderText = "Disponibilidad";
            colDisponibilidad.DataPropertyName = "Disponibilidad";
            dgvInscripciones.Columns.Add(colDisponibilidad);
        }

        private void ActualizarTabla()
        {
            dgvInscripciones.DataSource = null;
            dgvInscripciones.DataSource = controlador.Listar();
        }

        // VALIDACION DE LETRAS

        private void SoloLetras_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SoloLetras_TextChanged(
            object sender, EventArgs e)
        {
            TextBox caja = sender as TextBox;

            if (caja == null) return;

            string original = caja.Text;

            string corregido = new string(
                original.Where(c =>
                    char.IsLetter(c) ||
                    char.IsWhiteSpace(c)).ToArray()
            );

            if (original != corregido)
            {
                int posicion = caja.SelectionStart;

                caja.Text = corregido;

                caja.SelectionStart =
                    Math.Min(posicion, caja.Text.Length);
            }
        }

        // VALIDAR CAMPOS

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtEstudiante.Text))
            {
                MostrarAdvertencia(
                    "Ingrese el nombre del estudiante."
                );

                txtEstudiante.Focus();
                return false;
            }

            if (!rdbPresencial.Checked &&
                !rdbVirtual.Checked)
            {
                MostrarAdvertencia(
                    "Seleccione una modalidad."
                );

                return false;
            }

            if (cmbDisponibilidad.SelectedIndex == -1)
            {
                MostrarAdvertencia(
                    "Seleccione la disponibilidad."
                );

                cmbDisponibilidad.Focus();
                return false;
            }

            if (cmbDisponibilidad.Text == "Cupos agotados")
            {
                MostrarAdvertencia(
                    "No hay cupos disponibles para este evento."
                );

                cmbDisponibilidad.Focus();
                return false;
            }

            return true;
        }

        // OBTENER DATOS

        private Inscripcion ObtenerDatos()
        {
            Inscripcion inscripcion = new Inscripcion();

            inscripcion.Evento = txtEvento.Text;
            inscripcion.Categoria = cmbCategoria.Text;

            inscripcion.FechaEvento =
                dtpFechaEvento.Value.ToString("dd/MM/yyyy");

            inscripcion.HoraInicio =
                dtpHoraInicio.Value.ToString("HH:mm");

            inscripcion.Estudiante =
                txtEstudiante.Text.Trim();

            inscripcion.Modalidad =
                rdbPresencial.Checked
                ? "Presencial"
                : "Virtual";

            inscripcion.FechaInscripcion =
                dtpFechaInscripcion.Value.ToString("dd/MM/yyyy");

            inscripcion.Disponibilidad =
                cmbDisponibilidad.Text;

            return inscripcion;
        }

        // GUARDAR INSCRIPCION

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            Inscripcion inscripcion = ObtenerDatos();

            controlador.Agregar(inscripcion);

            ActualizarTabla();
            LimpiarCampos();

            MostrarCorrecto(
                "Inscripción registrada correctamente."
            );
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            MostrarCorrecto(
                "Los campos se limpiaron correctamente."
            );
        }

        private void LimpiarCampos()
        {
            txtEstudiante.Clear();

            rdbPresencial.Checked = false;
            rdbVirtual.Checked = false;

            cmbDisponibilidad.SelectedIndex = -1;

            dtpFechaInscripcion.Value = DateTime.Today;

            dgvInscripciones.ClearSelection();
        }

        // CANCELAR

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            MostrarAdvertencia(
                "La operación ha sido cancelada."
            );
        }

        // ATRAS

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Form principal =
                Application.OpenForms["FrmPrincipalEs"];

            if (principal != null)
            {
                principal.Show();
            }
            else
            {
                new FrmPrincipal().Show();
            }

            this.Close();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void picFondo_Click(object sender, EventArgs e)
        {

        }

        private void btnAtras_Click_1(object sender, EventArgs e)
        {

        }
    }
}
