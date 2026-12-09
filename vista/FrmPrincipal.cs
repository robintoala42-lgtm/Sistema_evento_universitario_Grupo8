using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto.vista
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void inicioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void inicioToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmUsuarios formulario = new FrmUsuarios();
            formulario.Show();
            this.Hide();
        }

        private void eventosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmEventos formulario = new FrmEventos();
            formulario.Show();
            this.Hide();
        }

        private void asistenciaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmRegistrarAsistencia formulario = new FrmRegistrarAsistencia();
            formulario.Show();
            this.Hide();
        }

        private void comunicadosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmComunicados formulario = new FrmComunicados();
            formulario.Show();
            this.Hide();
        }

        private void reportesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmReportes formulario = new FrmReportes();
            formulario.Show();
            this.Hide();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del sistema?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Gracias por utilizar el Sistema de Eventos Universitarios.",
                    "Hasta pronto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Application.Exit();
            }
        }
    }
}

