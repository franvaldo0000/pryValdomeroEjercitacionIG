namespace pryValdomeroEjercitacionIG
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            presentacionToolStripMenuItem = new ToolStripMenuItem();
            presentacionToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { presentacionToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // presentacionToolStripMenuItem
            // 
            presentacionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { presentacionToolStripMenuItem1 });
            presentacionToolStripMenuItem.Name = "presentacionToolStripMenuItem";
            presentacionToolStripMenuItem.Size = new Size(67, 20);
            presentacionToolStripMenuItem.Text = "Semana1";
            // 
            // presentacionToolStripMenuItem1
            // 
            presentacionToolStripMenuItem1.Name = "presentacionToolStripMenuItem1";
            presentacionToolStripMenuItem1.Size = new Size(180, 22);
            presentacionToolStripMenuItem1.Text = "Presentación";
            presentacionToolStripMenuItem1.Click += presentacionToolStripMenuItem1_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmPrincipal";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem presentacionToolStripMenuItem;
        private ToolStripMenuItem presentacionToolStripMenuItem1;
    }
}
