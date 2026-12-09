using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using proyecto.controlador;
using proyecto.modelo;

namespace proyecto.vista
{
    public partial class FrmReportes : Form
    {
        private ReporteControlador controlador =
    new ReporteControlador();
        public FrmReportes()
        {
            InitializeComponent();
            this.Load += FrmReportes_Load;
            btnGenerarReporte.Click += btnGenerarReporte_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnCancelar.Click += btnCancelar_Click;
        }
        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cmbEvento.Items.Clear();
            cmbEvento.Items.Add("Todos los eventos");

            List<ReporteEvento> reportes = controlador.Listar();

            foreach (ReporteEvento reporte in reportes)
            {
                cmbEvento.Items.Add(reporte.Evento);
            }

            cmbEvento.SelectedIndex = 0;

            dtpFechaInicial.Value = DateTime.Today;
            dtpFechaFinal.Value = DateTime.Today;

            txtTotalEvento.ReadOnly = true;
            txtTotalInscritos.ReadOnly = true;
            txtTotalAsistente.ReadOnly = true;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            txtTotalEvento.Clear();
            txtTotalInscritos.Clear();
            txtTotalAsistente.Clear();
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            if (dtpFechaInicial.Value.Date > dtpFechaFinal.Value.Date)
            {
                MessageBox.Show(
                    "La fecha inicial no puede ser mayor que la fecha final.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            List<ReporteEvento> reportes = controlador.Listar();
            List<ReporteEvento> resultados =
                new List<ReporteEvento>();

            foreach (ReporteEvento reporte in reportes)
            {
                if (cmbEvento.Text == "Todos los eventos" ||
                    reporte.Evento == cmbEvento.Text)
                {
                    resultados.Add(reporte);
                }
            }

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = resultados;

            int totalEventos = resultados.Count;
            int totalInscritos = 0;
            int totalAsistentes = 0;

            foreach (ReporteEvento reporte in resultados)
            {
                totalInscritos += reporte.Inscritos;
                totalAsistentes += reporte.Presentes;
            }

            txtTotalEvento.Text = totalEventos.ToString();
            txtTotalInscritos.Text = totalInscritos.ToString();
            txtTotalAsistente.Text = totalAsistentes.ToString();

            if (resultados.Count == 0)
            {
                MessageBox.Show(
                    "No se encontraron reportes.",
                    "Información",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cmbEvento.SelectedIndex = 0;

            dtpFechaInicial.Value = DateTime.Today;
            dtpFechaFinal.Value = DateTime.Today;

            dataGridView1.DataSource = null;

            txtTotalEvento.Clear();
            txtTotalInscritos.Clear();
            txtTotalAsistente.Clear();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Form principal = Application.OpenForms["FrmPrincipal"];

            if (principal != null)
                principal.Show();

            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
