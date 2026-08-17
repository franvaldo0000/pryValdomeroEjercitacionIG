namespace pryValdomeroEjercitacionIG
{
    partial class frmCaso2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCaso2));
            txtNumero2 = new TextBox();
            txtNumero1 = new TextBox();
            lblApellido = new Label();
            lbl = new Label();
            btnSumar = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            lblResultado = new Label();
            lblTotal = new Label();
            txtResultado = new TextBox();
            SuspendLayout();
            // 
            // txtNumero2
            // 
            txtNumero2.Location = new Point(209, 94);
            txtNumero2.Name = "txtNumero2";
            txtNumero2.Size = new Size(81, 23);
            txtNumero2.TabIndex = 12;
            // 
            // txtNumero1
            // 
            txtNumero1.Location = new Point(209, 50);
            txtNumero1.Name = "txtNumero1";
            txtNumero1.Size = new Size(81, 23);
            txtNumero1.TabIndex = 11;
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(86, 94);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(66, 15);
            lblApellido.TabIndex = 10;
            lblApellido.Text = "Número  2:";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(86, 53);
            lbl.Name = "lbl";
            lbl.Size = new Size(66, 15);
            lbl.TabIndex = 9;
            lbl.Text = "Número  1:";
            lbl.Click += lbl_Click;
            // 
            // btnSumar
            // 
            btnSumar.Location = new Point(72, 145);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(45, 38);
            btnSumar.TabIndex = 13;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(256, 145);
            button1.Name = "button1";
            button1.Size = new Size(45, 38);
            button1.TabIndex = 14;
            button1.Text = "÷";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(195, 145);
            button2.Name = "button2";
            button2.Size = new Size(45, 38);
            button2.TabIndex = 15;
            button2.Text = "X";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(135, 145);
            button3.Name = "button3";
            button3.Size = new Size(45, 38);
            button3.TabIndex = 16;
            button3.Text = "-";
            button3.UseVisualStyleBackColor = true;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(86, 226);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(66, 15);
            lblResultado.TabIndex = 17;
            lblResultado.Text = "Número  1:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(195, 267);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(66, 15);
            lblTotal.TabIndex = 18;
            lblTotal.Text = "Número  1:";
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(180, 223);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(81, 23);
            txtResultado.TabIndex = 19;
            // 
            // frmCaso2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 376);
            Controls.Add(txtResultado);
            Controls.Add(lblTotal);
            Controls.Add(lblResultado);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(btnSumar);
            Controls.Add(txtNumero2);
            Controls.Add(txtNumero1);
            Controls.Add(lblApellido);
            Controls.Add(lbl);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCaso2";
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumero2;
        private TextBox txtNumero1;
        private Label lblApellido;
        private Label lbl;
        private Button btnSumar;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label lblResultado;
        private Label lblTotal;
        private TextBox txtResultado;
    }
}