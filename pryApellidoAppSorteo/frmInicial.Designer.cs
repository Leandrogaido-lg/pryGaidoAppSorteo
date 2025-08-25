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
            txtCant_participantes = new TextBox();
            txtNombre_del_sorteo = new TextBox();
            dateTimePicker1 = new DateTimePicker();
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
            // lblNombre_del_sorteo
            // 
            lblNombre_del_sorteo.AutoSize = true;
            lblNombre_del_sorteo.Font = new Font("Segoe UI", 16F);
            lblNombre_del_sorteo.Location = new Point(119, 104);
            lblNombre_del_sorteo.Name = "lblNombre_del_sorteo";
            lblNombre_del_sorteo.Size = new Size(201, 30);
            lblNombre_del_sorteo.TabIndex = 1;
            lblNombre_del_sorteo.Text = "Nombre del Sorteo";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 16F);
            lblFecha.Location = new Point(132, 156);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(176, 30);
            lblFecha.TabIndex = 3;
            lblFecha.Text = "Fecha del Sorteo";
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
            // txtCant_participantes
            // 
            txtCant_participantes.Font = new Font("Segoe UI", 16F);
            txtCant_participantes.Location = new Point(326, 204);
            txtCant_participantes.Name = "txtCant_participantes";
            txtCant_participantes.Size = new Size(149, 36);
            txtCant_participantes.TabIndex = 5;
            txtCant_participantes.TextChanged += textBox3_TextChanged;
            // 
            // txtNombre_del_sorteo
            // 
            txtNombre_del_sorteo.Font = new Font("Segoe UI", 16F);
            txtNombre_del_sorteo.Location = new Point(326, 101);
            txtNombre_del_sorteo.Name = "txtNombre_del_sorteo";
            txtNombre_del_sorteo.Size = new Size(149, 36);
            txtNombre_del_sorteo.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 16F);
            dateTimePicker1.Location = new Point(326, 163);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // frmInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(721, 404);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtNombre_del_sorteo);
            Controls.Add(txtCant_participantes);
            Controls.Add(lblCant_participantes);
            Controls.Add(lblFecha);
            Controls.Add(lblNombre_del_sorteo);
            Controls.Add(btnRegistrar);
            Name = "frmInicio";
            Text = "Sorteo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistrar;
        private Label lblNombre_del_sorteo;
        private Label lblFecha;
        private Label lblCant_participantes;
        private TextBox txtCant_participantes;
        private TextBox txtNombre_del_sorteo;
        private DateTimePicker dateTimePicker1;
    }
}
