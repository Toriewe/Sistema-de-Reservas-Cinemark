namespace ProyReservasCinemark_GUI
{
    partial class PeliculaMan02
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
            txtSinopsis = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            txtTitulo = new TextBox();
            dtpFechaEstreno = new DateTimePicker();
            txtDuracion = new TextBox();
            lblTitulo = new Label();
            lblSinopsis = new Label();
            lblFecha = new Label();
            lblDuracion = new Label();
            lblGenero = new Label();
            lblClasificacion = new Label();
            cboGenero = new ComboBox();
            cboClasificacion = new ComboBox();
            SuspendLayout();
            // 
            // txtSinopsis
            // 
            txtSinopsis.BackColor = Color.WhiteSmoke;
            txtSinopsis.BorderStyle = BorderStyle.FixedSingle;
            txtSinopsis.ForeColor = Color.Black;
            txtSinopsis.Location = new Point(86, 114);
            txtSinopsis.Multiline = true;
            txtSinopsis.Name = "txtSinopsis";
            txtSinopsis.Size = new Size(385, 81);
            txtSinopsis.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Transparent;
            btnGuardar.FlatAppearance.BorderColor = Color.FloralWhite;
            btnGuardar.FlatAppearance.BorderSize = 2;
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            btnGuardar.ForeColor = Color.Black;
            btnGuardar.Location = new Point(337, 243);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 28);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseCompatibleTextRendering = true;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Transparent;
            btnCancelar.FlatAppearance.BorderColor = Color.FloralWhite;
            btnCancelar.FlatAppearance.BorderSize = 2;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            btnCancelar.ForeColor = Color.Black;
            btnCancelar.Location = new Point(418, 243);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 28);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = Color.White;
            txtTitulo.BorderStyle = BorderStyle.FixedSingle;
            txtTitulo.ForeColor = Color.Black;
            txtTitulo.Location = new Point(74, 30);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(220, 23);
            txtTitulo.TabIndex = 12;
            // 
            // dtpFechaEstreno
            // 
            dtpFechaEstreno.Format = DateTimePickerFormat.Short;
            dtpFechaEstreno.Location = new Point(131, 214);
            dtpFechaEstreno.Name = "dtpFechaEstreno";
            dtpFechaEstreno.Size = new Size(95, 23);
            dtpFechaEstreno.TabIndex = 15;
            // 
            // txtDuracion
            // 
            txtDuracion.BackColor = Color.White;
            txtDuracion.BorderStyle = BorderStyle.FixedSingle;
            txtDuracion.ForeColor = Color.Black;
            txtDuracion.Location = new Point(401, 30);
            txtDuracion.Name = "txtDuracion";
            txtDuracion.Size = new Size(52, 23);
            txtDuracion.TabIndex = 13;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = SystemColors.Control;
            lblTitulo.CausesValidation = false;
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.Location = new Point(27, 32);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(41, 15);
            lblTitulo.TabIndex = 17;
            lblTitulo.Text = "Título:";
            // 
            // lblSinopsis
            // 
            lblSinopsis.AutoSize = true;
            lblSinopsis.ForeColor = Color.Black;
            lblSinopsis.Location = new Point(27, 116);
            lblSinopsis.Name = "lblSinopsis";
            lblSinopsis.Size = new Size(53, 15);
            lblSinopsis.TabIndex = 17;
            lblSinopsis.Text = "Sinopsis:";
            lblSinopsis.Click += lblSinopsis_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.ForeColor = Color.Black;
            lblFecha.Location = new Point(27, 218);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(98, 15);
            lblFecha.TabIndex = 17;
            lblFecha.Text = "Fecha de estrena:";
            lblFecha.Click += lblSinopsis_Click;
            // 
            // lblDuracion
            // 
            lblDuracion.AutoSize = true;
            lblDuracion.ForeColor = Color.Black;
            lblDuracion.Location = new Point(337, 32);
            lblDuracion.Name = "lblDuracion";
            lblDuracion.Size = new Size(58, 15);
            lblDuracion.TabIndex = 17;
            lblDuracion.Text = "Duración:";
            lblDuracion.Click += lblSinopsis_Click;
            // 
            // lblGenero
            // 
            lblGenero.AutoSize = true;
            lblGenero.ForeColor = Color.Black;
            lblGenero.Location = new Point(27, 73);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(48, 15);
            lblGenero.TabIndex = 17;
            lblGenero.Text = "Género:";
            lblGenero.Click += lblSinopsis_Click;
            // 
            // lblClasificacion
            // 
            lblClasificacion.AutoSize = true;
            lblClasificacion.ForeColor = Color.Black;
            lblClasificacion.Location = new Point(253, 73);
            lblClasificacion.Name = "lblClasificacion";
            lblClasificacion.Size = new Size(77, 15);
            lblClasificacion.TabIndex = 17;
            lblClasificacion.Text = "Clasificación:";
            lblClasificacion.Click += lblSinopsis_Click;
            // 
            // cboGenero
            // 
            cboGenero.ForeColor = Color.Black;
            cboGenero.FormattingEnabled = true;
            cboGenero.Location = new Point(81, 70);
            cboGenero.Name = "cboGenero";
            cboGenero.Size = new Size(132, 23);
            cboGenero.TabIndex = 18;
            cboGenero.SelectedIndexChanged += cboGenero_SelectedIndexChanged;
            // 
            // cboClasificacion
            // 
            cboClasificacion.ForeColor = Color.Black;
            cboClasificacion.FormattingEnabled = true;
            cboClasificacion.Location = new Point(336, 70);
            cboClasificacion.Name = "cboClasificacion";
            cboClasificacion.Size = new Size(132, 23);
            cboClasificacion.TabIndex = 18;
            cboClasificacion.SelectedIndexChanged += cboClasificacion_SelectedIndexChanged;
            // 
            // PeliculaMan02
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 283);
            Controls.Add(cboClasificacion);
            Controls.Add(cboGenero);
            Controls.Add(lblClasificacion);
            Controls.Add(lblGenero);
            Controls.Add(lblDuracion);
            Controls.Add(lblFecha);
            Controls.Add(lblSinopsis);
            Controls.Add(lblTitulo);
            Controls.Add(dtpFechaEstreno);
            Controls.Add(txtDuracion);
            Controls.Add(txtTitulo);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(txtSinopsis);
            ForeColor = Color.White;
            Name = "PeliculaMan02";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva Película";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox txtSinopsis;
        private Button btnGuardar;
        private Button btnCancelar;
        private TextBox txtTitulo;
        private DateTimePicker dtpFechaEstreno;
        private TextBox txtDuracion;
        private Label lblTitulo;
        private Label lblSinopsis;
        private Label lblFecha;
        private Label lblDuracion;
        private Label lblGenero;
        private Label lblClasificacion;
        private ComboBox cboGenero;
        private ComboBox cboClasificacion;
    }
}