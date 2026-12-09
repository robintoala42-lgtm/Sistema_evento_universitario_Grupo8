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
    public partial class FrmRegistrarAsistencia : Form
    {
        private AsistenciaControlador controlador = new AsistenciaControlador();
        private int idSeleccionado = 0;
        public FrmRegistrarAsistencia()
        {
            InitializeComponent();
            this.Load += FrmRegistrarAsistencia_Load;

            btnRegistrar.Click += btnRegistrar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnAtras.Click += btnAtras_Click;

            dgvAsistencia.CellClick += dgvAsistencia_CellClick;

            txtCategoria.KeyPress += SoloLetras_KeyPress;
            txtLugar.KeyPress += SoloLetras_KeyPress;
            txtObservacion.KeyPress += SoloLetras_KeyPress;

            txtCategoria.TextChanged += SoloLetras_TextChanged;
            txtLugar.TextChanged += SoloLetras_TextChanged;
            txtObservacion.TextChanged += SoloLetras_TextChanged;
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

        private void FrmRegistrarAsistencia_Load(object sender, EventArgs e)
        {
            cmbEvento.Items.Clear();
            cmbEvento.Items.Add("Evento de prueba 1");
            cmbEvento.Items.Add("Evento de prueba 2");
            cmbEvento.Items.Add("Evento de prueba 3");
            cmbEvento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvento.SelectedIndex = -1;

            cmbEstudiante.Items.Clear();
            cmbEstudiante.Items.Add("Estudiante de prueba 1");
            cmbEstudiante.Items.Add("Estudiante de prueba 2");
            cmbEstudiante.Items.Add("Estudiante de prueba 3");
            cmbEstudiante.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstudiante.SelectedIndex = -1;

            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Presente");
            cmbEstado.Items.Add("Ausente");
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.SelectedIndex = -1;

            dtpFechaEvento.Format = DateTimePickerFormat.Short;

            dtpHoraEntrada.Format = DateTimePickerFormat.Time;
            dtpHoraEntrada.ShowUpDown = true;

            ConfigurarTabla();
            ActualizarTabla();
        }

        // CONFIGURAR TABLA

        private void ConfigurarTabla()
        {
            dgvAsistencia.AutoGenerateColumns = false;
            dgvAsistencia.Columns.Clear();

            dgvAsistencia.ReadOnly = true;
            dgvAsistencia.AllowUserToAddRows = false;
            dgvAsistencia.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvAsistencia.MultiSelect = false;
            dgvAsistencia.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewTextBoxColumn colId =
                new DataGridViewTextBoxColumn();

            colId.Name = "Id";
            colId.DataPropertyName = "Id";
            colId.Visible = false;
            dgvAsistencia.Columns.Add(colId);

            DataGridViewTextBoxColumn colEvento =
                new DataGridViewTextBoxColumn();

            colEvento.Name = "Evento";
            colEvento.HeaderText = "Evento";
            colEvento.DataPropertyName = "Evento";
            dgvAsistencia.Columns.Add(colEvento);

            DataGridViewTextBoxColumn colEstudiante =
                new DataGridViewTextBoxColumn();

            colEstudiante.Name = "Estudiante";
            colEstudiante.HeaderText = "Estudiante";
            colEstudiante.DataPropertyName = "Estudiante";
            dgvAsistencia.Columns.Add(colEstudiante);

            DataGridViewTextBoxColumn colEstado =
                new DataGridViewTextBoxColumn();

            colEstado.Name = "Estado";
            colEstado.HeaderText = "Estado";
            colEstado.DataPropertyName = "Estado";
            dgvAsistencia.Columns.Add(colEstado);

            DataGridViewTextBoxColumn colObservacion =
                new DataGridViewTextBoxColumn();

            colObservacion.Name = "Observacion";
            colObservacion.HeaderText = "Observación";
            colObservacion.DataPropertyName = "Observacion";
            dgvAsistencia.Columns.Add(colObservacion);
        }

        private void ActualizarTabla()
        {
            dgvAsistencia.DataSource = null;
            dgvAsistencia.DataSource = controlador.Listar();
        }

        // VALIDAR SOLAMENTE LETRAS

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SoloLetras_TextChanged(object sender, EventArgs e)
        {
            TextBox caja = sender as TextBox;

            if (caja == null) return;

            string textoOriginal = caja.Text;

            string textoCorregido = new string(
                textoOriginal.Where(c =>
                    char.IsLetter(c) || char.IsWhiteSpace(c)).ToArray()
            );

            if (textoOriginal != textoCorregido)
            {
                int posicion = caja.SelectionStart;
                caja.Text = textoCorregido;
                caja.SelectionStart = Math.Min(posicion, caja.Text.Length);
            }
        }

        // VALIDAR CAMPOS

        private bool ValidarCampos()
        {
            if (cmbEvento.SelectedIndex == -1)
            {
                MostrarAdvertencia("Seleccione un evento.");
                cmbEvento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategoria.Text))
            {
                MostrarAdvertencia("Ingrese la categoría.");
                txtCategoria.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLugar.Text))
            {
                MostrarAdvertencia("Ingrese el lugar del evento.");
                txtLugar.Focus();
                return false;
            }

            if (cmbEstudiante.SelectedIndex == -1)
            {
                MostrarAdvertencia("Seleccione un estudiante.");
                cmbEstudiante.Focus();
                return false;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                MostrarAdvertencia("Seleccione el estado de asistencia.");
                cmbEstado.Focus();
                return false;
            }

            return true;
        }

        // OBTENER DATOS

        private Asistencia ObtenerDatos()
        {
            Asistencia asistencia = new Asistencia();

            asistencia.Id = idSeleccionado;
            asistencia.Evento = cmbEvento.Text;
            asistencia.Categoria = txtCategoria.Text.Trim();
            asistencia.FechaEvento =
                dtpFechaEvento.Value.ToString("dd/MM/yyyy");
            asistencia.Lugar = txtLugar.Text.Trim();
            asistencia.Estudiante = cmbEstudiante.Text;
            asistencia.HoraEntrada =
                dtpHoraEntrada.Value.ToString("HH:mm");

            asistencia.Estado = cmbEstado.Text;

            asistencia.Observacion =
                string.IsNullOrWhiteSpace(txtObservacion.Text)
                ? "Sin observación"
                : txtObservacion.Text.Trim();

            return asistencia;
        }

        // REGISTRAR

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            Asistencia asistencia = ObtenerDatos();

            controlador.Agregar(asistencia);

            ActualizarTabla();
            LimpiarCampos();

            MostrarCorrecto("Asistencia registrada correctamente.");
        }

        // LIMPIAR

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            MostrarCorrecto("Los campos se limpiaron correctamente.");
        }

        private void LimpiarCampos()
        {
            cmbEvento.SelectedIndex = -1;
            txtCategoria.Clear();
            txtLugar.Clear();
            cmbEstudiante.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;
            txtObservacion.Clear();

            dtpFechaEvento.Value = DateTime.Today;
            dtpHoraEntrada.Value = DateTime.Now;

            idSeleccionado = 0;
            dgvAsistencia.ClearSelection();
        }

        // CANCELAR

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            MostrarAdvertencia("La operación ha sido cancelada.");
        }

        // SELECCIONAR REGISTRO

        private void dgvAsistencia_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvAsistencia.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(
                fila.Cells["Id"].Value
            );

            Asistencia asistencia =
                controlador.BuscarPorId(idSeleccionado);

            if (asistencia != null)
            {
                CargarDatos(asistencia);
            }
        }

        private void CargarDatos(Asistencia asistencia)
        {
            cmbEvento.Text = asistencia.Evento;
            txtCategoria.Text = asistencia.Categoria;
            txtLugar.Text = asistencia.Lugar;
            cmbEstudiante.Text = asistencia.Estudiante;
            cmbEstado.Text = asistencia.Estado;

            txtObservacion.Text =
                asistencia.Observacion == "Sin observación"
                ? ""
                : asistencia.Observacion;

            dtpFechaEvento.Value = DateTime.ParseExact(
                asistencia.FechaEvento,
                "dd/MM/yyyy",
                null
            );

            dtpHoraEntrada.Value = DateTime.Today.Add(
                TimeSpan.Parse(asistencia.HoraEntrada)
            );
        }

        // BUSCAR

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cmbEvento.SelectedIndex == -1 ||
                cmbEstudiante.SelectedIndex == -1)
            {
                MostrarAdvertencia(
                    "Seleccione el evento y el estudiante que desea buscar."
                );
                return;
            }

            Asistencia asistencia =
                controlador.BuscarPorEventoYEstudiante(
                    cmbEvento.Text,
                    cmbEstudiante.Text
                );

            if (asistencia == null)
            {
                MostrarAdvertencia(
                    "No se encontró un registro de asistencia."
                );
                return;
            }

            idSeleccionado = asistencia.Id;

            for (int i = 0; i < dgvAsistencia.Rows.Count; i++)
            {
                if (Convert.ToInt32(
                    dgvAsistencia.Rows[i].Cells["Id"].Value
                ) == idSeleccionado)
                {
                    dgvAsistencia.ClearSelection();
                    dgvAsistencia.Rows[i].Selected = true;
                    dgvAsistencia.CurrentCell =
                        dgvAsistencia.Rows[i].Cells["Evento"];
                    break;
                }
            }

            CargarDatos(asistencia);
            MostrarCorrecto("Registro encontrado correctamente.");
        }

        // MODIFICAR

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MostrarAdvertencia(
                    "Seleccione un registro de la tabla."
                );
                return;
            }

            if (!ValidarCampos()) return;

            Asistencia asistencia = ObtenerDatos();

            controlador.Modificar(asistencia);

            ActualizarTabla();
            LimpiarCampos();

            MostrarCorrecto("Registro modificado correctamente.");
        }

        // ELIMINAR

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MostrarAdvertencia(
                    "Seleccione un registro de la tabla."
                );
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este registro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                controlador.Eliminar(idSeleccionado);

                ActualizarTabla();
                LimpiarCampos();

                MostrarCorrecto("Registro eliminado correctamente.");
            }
        }

        // ATRÁS

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Form principal = Application.OpenForms["FrmPrincipal"];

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
    }
}
