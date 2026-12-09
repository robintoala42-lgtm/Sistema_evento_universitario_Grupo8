namespace proyecto.vista
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            inicioToolStripMenuItem = new ToolStripMenuItem();
            eventosToolStripMenuItem1 = new ToolStripMenuItem();
            asistenciaToolStripMenuItem1 = new ToolStripMenuItem();
            comunicadosToolStripMenuItem1 = new ToolStripMenuItem();
            reportesToolStripMenuItem1 = new ToolStripMenuItem();
            salirToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { inicioToolStripMenuItem, eventosToolStripMenuItem1, asistenciaToolStripMenuItem1, comunicadosToolStripMenuItem1, reportesToolStripMenuItem1, salirToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(721, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // inicioToolStripMenuItem
            // 
            inicioToolStripMenuItem.Name = "inicioToolStripMenuItem";
            inicioToolStripMenuItem.Size = new Size(59, 24);
            inicioToolStripMenuItem.Text = "Inicio";
            inicioToolStripMenuItem.Click += inicioToolStripMenuItem_Click_1;
            // 
            // eventosToolStripMenuItem1
            // 
            eventosToolStripMenuItem1.Name = "eventosToolStripMenuItem1";
            eventosToolStripMenuItem1.Size = new Size(74, 24);
            eventosToolStripMenuItem1.Text = "Eventos";
            eventosToolStripMenuItem1.Click += eventosToolStripMenuItem1_Click;
            // 
            // asistenciaToolStripMenuItem1
            // 
            asistenciaToolStripMenuItem1.Name = "asistenciaToolStripMenuItem1";
            asistenciaToolStripMenuItem1.Size = new Size(89, 24);
            asistenciaToolStripMenuItem1.Text = "Asistencia";
            asistenciaToolStripMenuItem1.Click += asistenciaToolStripMenuItem1_Click;
            // 
            // comunicadosToolStripMenuItem1
            // 
            comunicadosToolStripMenuItem1.Name = "comunicadosToolStripMenuItem1";
            comunicadosToolStripMenuItem1.Size = new Size(113, 24);
            comunicadosToolStripMenuItem1.Text = "Comunicados";
            comunicadosToolStripMenuItem1.Click += comunicadosToolStripMenuItem1_Click;
            // 
            // reportesToolStripMenuItem1
            // 
            reportesToolStripMenuItem1.Name = "reportesToolStripMenuItem1";
            reportesToolStripMenuItem1.Size = new Size(82, 24);
            reportesToolStripMenuItem1.Text = "Reportes";
            reportesToolStripMenuItem1.Click += reportesToolStripMenuItem1_Click;
            // 
            // salirToolStripMenuItem1
            // 
            salirToolStripMenuItem1.Name = "salirToolStripMenuItem1";
            salirToolStripMenuItem1.Size = new Size(52, 24);
            salirToolStripMenuItem1.Text = "Salir";
            salirToolStripMenuItem1.Click += salirToolStripMenuItem1_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(721, 477);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "\tSistema de Gestión de Eventos";
            WindowState = FormWindowState.Maximized;
            Load += FrmPrincipal_Load;
            Click += comunicadosToolStripMenuItem1_Click;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem inicioToolStripMenuItem;
        private ToolStripMenuItem eventosToolStripMenuItem1;
        private ToolStripMenuItem asistenciaToolStripMenuItem1;
        private ToolStripMenuItem comunicadosToolStripMenuItem1;
        private ToolStripMenuItem reportesToolStripMenuItem1;
        private ToolStripMenuItem salirToolStripMenuItem1;
    }
}