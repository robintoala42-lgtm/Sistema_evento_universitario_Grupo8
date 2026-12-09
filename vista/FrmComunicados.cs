using Microsoft.VisualBasic;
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
    public partial class FrmComunicados : Form
    {
        private ComunicadoControlador controlador =
            new ComunicadoControlador();

        private int idSeleccionado = 0;
        public FrmComunicados()
        {
            InitializeComponent();
            this.Load += FrmComunicados_Load;

            txtComunicado.KeyPress += SoloLetras_KeyPress;
            richTextBox1.KeyPress += SoloLetras_KeyPress;

            txtComunicado.TextChanged += SoloLetras_TextChanged;
            richTextBox1.TextChanged += SoloLetras_TextChanged;

            btnPublicar.Click += btnPublicar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnAtras.Click += btnAtras_Click;

            dataGridView1.CellClick += dataGridView1_CellClick;

        }
        private void FrmComunicados_Load(object sender, EventArgs e)
        {
            txtComunicado.Clear();

            cmbTipoComunicado.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbEventoRelacionado.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbDestinarios.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbEstado.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbTipoComunicado.Items.Clear();
            cmbTipoComunicado.Items.AddRange(new object[]
            {
                "Nuevo evento",
                "Recordatorio",
                "Cambio de horario",
                "Cambio de lugar",
                "Cancelación",
                "Requisitos de participación"
            });

            cmbEventoRelacionado.Items.Clear();
            cmbEventoRelacionado.Items.AddRange(new object[]
            {
                "Feria académica",
                "Concurso deportivo",
                "Evento cultural"
            });

            cmbDestinarios.Items.Clear();
            cmbDestinarios.Items.AddRange(new object[]
            {
                "Estudiantes",
                "Docentes",
                "Administradores",
                "Todos"
            });

            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new object[]
            {
                "Borrador",
                "Publicado",
                "Enviado"
            });

            cmbTipoComunicado.SelectedIndex = -1;
            cmbEventoRelacionado.SelectedIndex = -1;
            cmbDestinarios.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;

            ConfigurarTabla();
        }

        // CONFIGURAR TABLA
        private void ConfigurarTabla()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            ActualizarTabla();
        }

        private void ActualizarTabla()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = controlador.Listar();
        }

        // VALIDAR LETRAS AL ESCRIBIR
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

     
        private void SoloLetras_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox)
            {
                TextBox control = (TextBox)sender;
                int posicion = control.SelectionStart;

                string texto = control.Text;
                string limpio = "";

                foreach (char letra in texto)
                {
                    if (char.IsLetter(letra) ||
                        char.IsWhiteSpace(letra))
                    {
                        limpio += letra;
                    }
                }

                if (texto != limpio)
                {
                    control.Text = limpio;
                    control.SelectionStart =
                        Math.Min(posicion, limpio.Length);
                }
            }
            else if (sender is RichTextBox)
            {
                RichTextBox control = (RichTextBox)sender;
                int posicion = control.SelectionStart;

                string texto = control.Text;
                string limpio = "";

                foreach (char letra in texto)
                {
                    if (char.IsLetter(letra) ||
                        char.IsWhiteSpace(letra))
                    {
                        limpio += letra;
                    }
                }

                if (texto != limpio)
                {
                    control.Text = limpio;
                    control.SelectionStart =
                        Math.Min(posicion, limpio.Length);
                }
            }
        }

        // VALIDAR CAMPOS
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtComunicado.Text))
            {
                MessageBox.Show("Ingrese el título del comunicado.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtComunicado.Focus();
                return false;
            }

            if (cmbTipoComunicado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el tipo de comunicado.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbTipoComunicado.Focus();
                return false;
            }

            if (cmbEventoRelacionado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el evento relacionado.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbEventoRelacionado.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("Ingrese la descripción del comunicado.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                richTextBox1.Focus();
                return false;
            }

            if (cmbDestinarios.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione los destinatarios.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbDestinarios.Focus();
                return false;
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estado del comunicado.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbEstado.Focus();
                return false;
            }

            return true;
        }

        // OBTENER DATOS
        private Comunicado ObtenerDatos()
        {
            Comunicado comunicado = new Comunicado();

            comunicado.Id = idSeleccionado;
            comunicado.Titulo = txtComunicado.Text.Trim();
            comunicado.Tipo = cmbTipoComunicado.Text;
            comunicado.EventoRelacionado = cmbEventoRelacionado.Text;
            comunicado.Descripcion = richTextBox1.Text.Trim();
            comunicado.Destinatario = cmbDestinarios.Text;
            comunicado.Estado = cmbEstado.Text;

            comunicado.FechaPublicacion =
                dateTimePicker1.Value.ToString("dd/MM/yyyy");

            comunicado.FechaEnvio =
                dateTimePicker2.Value.ToString("dd/MM/yyyy");

            return comunicado;
        }

        // PUBLICAR
        private void btnPublicar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            Comunicado comunicado = ObtenerDatos();

            controlador.Agregar(comunicado);

            ActualizarTabla();
            LimpiarCampos();

            MessageBox.Show("Comunicado publicado correctamente.",
                "Registro exitoso", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // SELECCIONAR FILA
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(
                fila.Cells["Id"].Value);

            Comunicado comunicado =
                controlador.BuscarPorId(idSeleccionado);

            if (comunicado != null)
            {
                txtComunicado.Text = comunicado.Titulo;
                cmbTipoComunicado.Text = comunicado.Tipo;
                cmbEventoRelacionado.Text =
                    comunicado.EventoRelacionado;
                richTextBox1.Text = comunicado.Descripcion;
                cmbDestinarios.Text = comunicado.Destinatario;
                cmbEstado.Text = comunicado.Estado;

                dateTimePicker1.Value =
                    DateTime.ParseExact(
                        comunicado.FechaPublicacion,
                        "dd/MM/yyyy", null);

                dateTimePicker2.Value =
                    DateTime.ParseExact(
                        comunicado.FechaEnvio,
                        "dd/MM/yyyy", null);
            }
        }

        // BUSCAR POR ID
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string dato = Interaction.InputBox(
                "Ingrese el ID del comunicado:",
                "Buscar comunicado");

            if (string.IsNullOrWhiteSpace(dato))
                return;

            int id;

            if (!int.TryParse(dato, out id))
            {
                MessageBox.Show("Ingrese un ID válido.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Comunicado comunicado = controlador.BuscarPorId(id);

            if (comunicado == null)
            {
                MessageBox.Show("No se encontró el comunicado.",
                    "Búsqueda", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (Convert.ToInt32(
                    dataGridView1.Rows[i].Cells["Id"].Value) == id)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[i].Selected = true;
                    dataGridView1.CurrentCell =
                        dataGridView1.Rows[i].Cells["Id"];

                    dataGridView1_CellClick(
                        dataGridView1,
                        new DataGridViewCellEventArgs(0, i));

                    break;
                }
            }
        }

        // MODIFICAR
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un comunicado de la tabla.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos())
                return;

            Comunicado comunicado = ObtenerDatos();

            controlador.Modificar(comunicado);

            ActualizarTabla();
            LimpiarCampos();

            MessageBox.Show("Comunicado modificado correctamente.",
                "Modificación", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un comunicado de la tabla.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar este comunicado?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                controlador.Eliminar(idSeleccionado);

                ActualizarTabla();
                LimpiarCampos();

                MessageBox.Show("Comunicado eliminado correctamente.",
                    "Eliminación", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtComunicado.Clear();
            richTextBox1.Clear();

            cmbTipoComunicado.SelectedIndex = -1;
            cmbEventoRelacionado.SelectedIndex = -1;
            cmbDestinarios.SelectedIndex = -1;
            cmbEstado.SelectedIndex = -1;

            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;

            idSeleccionado = 0;

            dataGridView1.ClearSelection();

            txtComunicado.Focus();
        }

        // CANCELAR
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            MessageBox.Show("Operación cancelada.",
                "Cancelar", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // REGRESAR
        private void btnAtras_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal =
                Application.OpenForms["FrmPrincipal"] as FrmPrincipal;

            if (principal != null)
                principal.Show();

            this.Close();
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void txtTitulo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
