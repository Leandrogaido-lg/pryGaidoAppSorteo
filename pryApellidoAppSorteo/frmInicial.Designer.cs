namespace pryApellidoAppSorteo
{
    partial class frmInicio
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
            btnRegistrar = new Button();
            lblNombre = new Label();
            lblFecha = new Label();
            lblCant_participantes = new Label();
            txtNombre = new TextBox();
            dtpFecha = new DateTimePicker();
            cbxCant_Participantes = new ComboBox();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.DodgerBlue;
            btnRegistrar.Font = new Font("Segoe UI", 16F);
            btnRegistrar.Location = new Point(562, 345);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(147, 47);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 16F);
            lblNombre.Location = new Point(119, 104);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(201, 30);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre del Sorteo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 16F);
            lblFecha.Location = new Point(132, 156);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(178, 30);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha Del Sorteo";
            // 
            // lblCant_participantes
            // 
            lblCant_participantes.AutoSize = true;
            lblCant_participantes.Font = new Font("Segoe UI", 16F);
            lblCant_participantes.Location = new Point(61, 207);
            lblCant_participantes.Name = "lblCant_participantes";
            lblCant_participantes.Size = new Size(259, 30);
            lblCant_participantes.TabIndex = 4;
            lblCant_participantes.Text = "Cantidad de participantes";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 12F);
            txtNombre.Location = new Point(326, 108);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 29);
            txtNombre.TabIndex = 5;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.CalendarFont = new Font("Segoe UI", 16F);
            dtpFecha.Location = new Point(326, 163);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 6;
            // 
            // cbxCant_Participantes
            // 
            cbxCant_Participantes.Enabled = false;
            cbxCant_Participantes.Font = new Font("Segoe UI", 12F);
            cbxCant_Participantes.FormattingEnabled = true;
            cbxCant_Participantes.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            cbxCant_Participantes.Location = new Point(326, 211);
            cbxCant_Participantes.Name = "cbxCant_Participantes";
            cbxCant_Participantes.Size = new Size(200, 29);
            cbxCant_Participantes.TabIndex = 7;
            cbxCant_Participantes.TextChanged += cbxCant_Participantes_TextChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.DodgerBlue;
            btnCancelar.Font = new Font("Segoe UI", 16F);
            btnCancelar.Location = new Point(409, 345);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(147, 47);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // frmInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 404);
            Controls.Add(cbxCant_Participantes);
            Controls.Add(dtpFecha);
            Controls.Add(txtNombre);
            Controls.Add(lblCant_participantes);
            Controls.Add(lblFecha);
            Controls.Add(lblNombre);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Name = "frmInicio";
            Text = "Sorteo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblNombre;
        private Label lblFecha;
        private Label lblCant_participantes;
        private TextBox txtNombre;
        private DateTimePicker dtpFecha;
        private ComboBox cbxCant_Participantes;
        private Button btnCancelar;
    }
}
