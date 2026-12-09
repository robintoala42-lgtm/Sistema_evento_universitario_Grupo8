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
    public partial class FrmMisInscripciones : Form
    {
        private MisInscripcionesControlador controlador =
    new MisInscripcionesControlador();
        public FrmMisInscripciones()
        {
            InitializeComponent();
            this.Load += FrmMisInscripciones_Load;
            btnAtras.Click += btnAtras_Click;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmMisInscripciones_Load(object sender, EventArgs e)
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
    }
}
