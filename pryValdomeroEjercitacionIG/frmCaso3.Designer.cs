namespace pryValdomeroEjercitacionIG
{
    partial class frmCaso3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCaso3));
            button1 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cmbDesde = new ComboBox();
            cmbHasta = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(289, 266);
            button1.Name = "button1";
            button1.Size = new Size(103, 50);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(176, 142);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 1;
            label1.Text = "Valor:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(257, 139);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(176, 23);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(176, 189);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 3;
            label2.Text = "Desde:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(176, 231);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 4;
            label3.Text = "Hacia:";
            // 
            // cmbDesde
            // 
            cmbDesde.FormattingEnabled = true;
            cmbDesde.Items.AddRange(new object[] { "Metros", "Centímetro" });
            cmbDesde.Location = new Point(257, 186);
            cmbDesde.Name = "cmbDesde";
            cmbDesde.Size = new Size(111, 23);
            cmbDesde.TabIndex = 5;
            // 
            // cmbHasta
            // 
            cmbHasta.FormattingEnabled = true;
            cmbHasta.Items.AddRange(new object[] { "Metros", "Centímetro" });
            cmbHasta.Location = new Point(257, 231);
            cmbHasta.Name = "cmbHasta";
            cmbHasta.Size = new Size(111, 23);
            cmbHasta.TabIndex = 6;
            // 
            // frmCaso3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbHasta);
            Controls.Add(cmbDesde);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCaso3";
            Text = "Conversor de Unidades";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private Label label3;
        private ComboBox cmbDesde;
        private ComboBox cmbHasta;
    }
}