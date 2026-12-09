using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto.vista
{
    public partial class FrmEventos : Form
    {
        public FrmEventos()
        {
            InitializeComponent();
            this.Load += FrmEventos_Load;

            txtNombre.KeyPress += SoloLetras_KeyPress;
            txtOrganizador.KeyPress += SoloLetras_KeyPress;
            txtLugar.KeyPress += SoloLetras_KeyPress;
            richTextBox1.KeyPress += SoloLetras_KeyPress;

            button1.Click += button1_Click;
            btnAtras.Click += btnAtras_Click;

        }
        private void FrmEventos_Load(object sender, EventArgs e)
        {
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstadoEvento.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbCategoria.Items.Clear();
            cmbCategoria.Items.AddRange(new object[]
            {
                "Académico",
                "Cultural",
                "Deportivo",
                "Social",
                "Tecnológico"
            });

            cmbEstadoEvento.Items.Clear();
            cmbEstadoEvento.Items.AddRange(new object[]
            {
                "Disponible",
                "En curso",
                "Finalizado",
                "Cancelado"
            });
        }

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del evento.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cmbCategoria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione la categoría del evento.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("Ingrese la descripción del evento.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                richTextBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOrganizador.Text))
            {
                MessageBox.Show("Ingrese el nombre del organizador.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtOrganizador.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLugar.Text))
            {
                MessageBox.Show("Ingrese el lugar del evento.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtLugar.Focus();
                return;
            }

            if (cmbEstadoEvento.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estado del evento.",
                    "Advertencia", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbEstadoEvento.Focus();
                return;
            }

            MessageBox.Show("Todos los campos están completos.",
                "Correcto", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            FrmPrincipal principal =
                Application.OpenForms["FrmPrincipal"] as FrmPrincipal;

            if (principal != null)
                principal.Show();
            else
            {
                principal = new FrmPrincipal();
                principal.Show();
            }

            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
  
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
