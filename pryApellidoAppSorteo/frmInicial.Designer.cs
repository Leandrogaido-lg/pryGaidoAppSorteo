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
            lblNombre_del_sorteo = new Label();
            lblFecha = new Label();
            lblCant_participantes = new Label();
            txtNombre = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            mtbCantParticipantes = new MaskedTextBox();
            SuspendLayout();
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.DodgerBlue;
            btnRegistrar.Font = new Font("Segoe UI", 12F);
            btnRegistrar.Location = new Point(414, 234);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 40);
            btnRegistrar.TabIndex = 0;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblNombre_del_sorteo
            // 
            lblNombre_del_sorteo.AutoSize = true;
            lblNombre_del_sorteo.Font = new Font("Segoe UI", 16F);
            lblNombre_del_sorteo.Location = new Point(27, 53);
            lblNombre_del_sorteo.Name = "lblNombre_del_sorteo";
            lblNombre_del_sorteo.Size = new Size(201, 30);
            lblNombre_del_sorteo.TabIndex = 1;
            lblNombre_del_sorteo.Text = "Nombre del Sorteo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 16F);
            lblFecha.Location = new Point(27, 105);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(178, 30);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha Del Sorteo";
            // 
            // lblCant_participantes
            // 
            lblCant_participantes.AutoSize = true;
            lblCant_participantes.Font = new Font("Segoe UI", 16F);
            lblCant_participantes.Location = new Point(27, 156);
            lblCant_participantes.Name = "lblCant_participantes";
            lblCant_participantes.Size = new Size(259, 30);
            lblCant_participantes.TabIndex = 4;
            lblCant_participantes.Text = "Cantidad de participantes";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 12F);
            txtNombre.Location = new Point(292, 53);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 29);
            txtNombre.TabIndex = 5;
            txtNombre.TextChanged += txtNombre_del_sorteo_TextChanged;
            txtNombre.KeyPress += txtNombre_KeyPress;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 16F);
            dateTimePicker1.Location = new Point(292, 112);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 6;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // mtbCantParticipantes
            // 
            mtbCantParticipantes.Font = new Font("Segoe UI", 12F);
            mtbCantParticipantes.Location = new Point(292, 156);
            mtbCantParticipantes.Mask = "0000";
            mtbCantParticipantes.Name = "mtbCantParticipantes";
            mtbCantParticipantes.Size = new Size(200, 29);
            mtbCantParticipantes.TabIndex = 7;
            // 
            // frmInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 286);
            Controls.Add(mtbCantParticipantes);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtNombre);
            Controls.Add(lblCant_participantes);
            Controls.Add(lblFecha);
            Controls.Add(lblNombre_del_sorteo);
            Controls.Add(btnRegistrar);
            Name = "frmInicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sorteo";
            //TextChanged += f;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblNombre_del_sorteo;
        private Label lblFecha;
        private Label lblCant_participantes;
        private TextBox txtNombre;
        private DateTimePicker dateTimePicker1;
        private MaskedTextBox mtbCantParticipantes;
    }
}
