namespace proyecto.vista
{
    partial class FrmPrincipalEs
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
            iNICIOToolStripMenuItem = new ToolStripMenuItem();
            eventosDisponiblesToolStripMenuItem = new ToolStripMenuItem();
            inscribirseToolStripMenuItem = new ToolStripMenuItem();
            misInscripcionesToolStripMenuItem = new ToolStripMenuItem();
            comunicadosToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { iNICIOToolStripMenuItem, eventosDisponiblesToolStripMenuItem, inscribirseToolStripMenuItem, misInscripcionesToolStripMenuItem, comunicadosToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // iNICIOToolStripMenuItem
            // 
            iNICIOToolStripMenuItem.Name = "iNICIOToolStripMenuItem";
            iNICIOToolStripMenuItem.Size = new Size(59, 24);
            iNICIOToolStripMenuItem.Text = "Inicio";
            iNICIOToolStripMenuItem.Click += iNICIOToolStripMenuItem_Click;
            // 
            // eventosDisponiblesToolStripMenuItem
            // 
            eventosDisponiblesToolStripMenuItem.Name = "eventosDisponiblesToolStripMenuItem";
            eventosDisponiblesToolStripMenuItem.Size = new Size(156, 24);
            eventosDisponiblesToolStripMenuItem.Text = "Eventos Disponibles";
            eventosDisponiblesToolStripMenuItem.Click += eventosDisponiblesToolStripMenuItem_Click;
            // 
            // inscribirseToolStripMenuItem
            // 
            inscribirseToolStripMenuItem.Name = "inscribirseToolStripMenuItem";
            inscribirseToolStripMenuItem.Size = new Size(89, 24);
            inscribirseToolStripMenuItem.Text = "Inscribirse";
            inscribirseToolStripMenuItem.Click += inscribirseToolStripMenuItem_Click;
            // 
            // misInscripcionesToolStripMenuItem
            // 
            misInscripcionesToolStripMenuItem.Name = "misInscripcionesToolStripMenuItem";
            misInscripcionesToolStripMenuItem.Size = new Size(135, 24);
            misInscripcionesToolStripMenuItem.Text = "Mis Inscripciones";
            misInscripcionesToolStripMenuItem.Click += misInscripcionesToolStripMenuItem_Click;
            // 
            // comunicadosToolStripMenuItem
            // 
            comunicadosToolStripMenuItem.Name = "comunicadosToolStripMenuItem";
            comunicadosToolStripMenuItem.Size = new Size(117, 24);
            comunicadosToolStripMenuItem.Text = "Comunicados ";
            comunicadosToolStripMenuItem.Click += comunicadosToolStripMenuItem_Click;
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(52, 24);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // FrmPrincipalEs
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipalEs";
            Text = "FrmPrincipalEs";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem iNICIOToolStripMenuItem;
        private ToolStripMenuItem eventosDisponiblesToolStripMenuItem;
        private ToolStripMenuItem inscribirseToolStripMenuItem;
        private ToolStripMenuItem misInscripcionesToolStripMenuItem;
        private ToolStripMenuItem comunicadosToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
    }
}