using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto.vista
{
    public partial class FrmPrincipalEs : Form
    {
        public FrmPrincipalEs()
        {
            InitializeComponent();
        }

        private void iNICIOToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void inscribirseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmInscripcion formulario = new FrmInscripcion();
            formulario.Show();
            this.Hide();
        }

        private void eventosDisponiblesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmEventosDisponible formulario = new FrmEventosDisponible();
            formulario.Show();
            this.Hide();
        }

        private void misInscripcionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMisInscripciones formulario = new FrmMisInscripciones();
            formulario.Show();
            this.Hide();
        }

        private void comunicadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMisComunicados formulario = new FrmMisComunicados();
            formulario.Show();
            this.Hide();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
    "¿Está seguro de que desea cerrar sesión?",
    "Confirmar cierre de sesión",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
