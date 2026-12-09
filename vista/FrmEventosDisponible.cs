using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using proyecto.controlador;

namespace proyecto.vista
{
    public partial class FrmEventosDisponible : Form
    {
        private EventoDisponibleControlador controlador =
    new EventoDisponibleControlador();
        public FrmEventosDisponible()
        {
            InitializeComponent();
            this.Load += FrmEventosDisponibles_Load;
            btnAtras.Click += btnAtras_Click;
        }
        private void FrmEventosDisponibles_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = controlador.Listar();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Form principal = Application.OpenForms["FrmPrincipalEs"];

            if (principal != null)
                principal.Show();

            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmEventosDisponible_Load(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
