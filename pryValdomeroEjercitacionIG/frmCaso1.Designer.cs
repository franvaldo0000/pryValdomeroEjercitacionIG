namespace pryValdomeroEjercitacionIG
{
    partial class frmCaso1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCaso1));
            btnPresentar = new Button();
            lblNombre = new Label();
            lblApellido = new Label();
            lblCarrera = new Label();
            lblEdad = new Label();
            txtEdad = new TextBox();
            txtCarrera = new TextBox();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            lblPresentacion = new Label();
            SuspendLayout();
            // 
            // btnPresentar
            // 
            btnPresentar.Location = new Point(80, 249);
            btnPresentar.Name = "btnPresentar";
            btnPresentar.Size = new Size(213, 41);
            btnPresentar.TabIndex = 0;
            btnPresentar.Text = "Presentar";
            btnPresentar.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(89, 62);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(89, 103);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(51, 15);
            lblApellido.TabIndex = 2;
            lblApellido.Text = "Apellido";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Location = new Point(95, 186);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(45, 15);
            lblCarrera.TabIndex = 3;
            lblCarrera.Text = "Carrera";
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(107, 142);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(33, 15);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(212, 142);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(81, 23);
            txtEdad.TabIndex = 5;
            // 
            // txtCarrera
            // 
            txtCarrera.Location = new Point(212, 186);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(81, 23);
            txtCarrera.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(212, 59);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(81, 23);
            txtNombre.TabIndex = 7;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(212, 103);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(81, 23);
            txtApellido.TabIndex = 8;
            // 
            // lblPresentacion
            // 
            lblPresentacion.AutoSize = true;
            lblPresentacion.Location = new Point(107, 355);
            lblPresentacion.Name = "lblPresentacion";
            lblPresentacion.Size = new Size(75, 15);
            lblPresentacion.TabIndex = 9;
            lblPresentacion.Text = "Presentacion";
            // 
            // frmCaso1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 456);
            Controls.Add(lblPresentacion);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(txtCarrera);
            Controls.Add(txtEdad);
            Controls.Add(lblEdad);
            Controls.Add(lblCarrera);
            Controls.Add(lblApellido);
            Controls.Add(lblNombre);
            Controls.Add(btnPresentar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmCaso1";
            Text = "Presentación";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPresentar;
        private Label lblNombre;
        private Label lblApellido;
        private Label lblCarrera;
        private Label lblEdad;
        private TextBox txtEdad;
        private TextBox txtCarrera;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private Label lblPresentacion;
    }
}