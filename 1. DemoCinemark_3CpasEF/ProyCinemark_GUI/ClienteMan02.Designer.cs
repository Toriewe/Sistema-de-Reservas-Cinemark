namespace ProyReservasCinemark_GUI
{
    partial class ClienteMan02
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
            lblNombre = new Label();
            lblDNI = new Label();
            lblCorreo = new Label();
            lblApellidos = new Label();
            lblTelefono = new Label();
            lblNacimiento = new Label();
            lblSexo = new Label();
            lblDistrito = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDNI = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            cboSexo = new ComboBox();
            cboDistrito = new ComboBox();
            btnGrabar = new Button();
            btnCancelar = new Button();
            chkActivo = new CheckBox();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(32, 58);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(59, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombres:";
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(32, 100);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(30, 15);
            lblDNI.TabIndex = 0;
            lblDNI.Text = "DNI:";
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(32, 142);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(108, 15);
            lblCorreo.TabIndex = 0;
            lblCorreo.Text = "Correo electrónico:";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(340, 58);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(59, 15);
            lblApellidos.TabIndex = 0;
            lblApellidos.Text = "Apellidos:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(405, 142);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(56, 15);
            lblTelefono.TabIndex = 0;
            lblTelefono.Text = "Teléfono:";
            // 
            // lblNacimiento
            // 
            lblNacimiento.AutoSize = true;
            lblNacimiento.Location = new Point(252, 100);
            lblNacimiento.Name = "lblNacimiento";
            lblNacimiento.Size = new Size(120, 15);
            lblNacimiento.TabIndex = 0;
            lblNacimiento.Text = "Fecha de nacimiento:";
            // 
            // lblSexo
            // 
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(32, 182);
            lblSexo.Name = "lblSexo";
            lblSexo.Size = new Size(34, 15);
            lblSexo.TabIndex = 0;
            lblSexo.Text = "Sexo:";
            // 
            // lblDistrito
            // 
            lblDistrito.AutoSize = true;
            lblDistrito.Location = new Point(210, 182);
            lblDistrito.Name = "lblDistrito";
            lblDistrito.Size = new Size(48, 15);
            lblDistrito.TabIndex = 0;
            lblDistrito.Text = "Distrito:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(97, 53);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(210, 23);
            txtNombre.TabIndex = 1;
            txtNombre.TextChanged += textBox1_TextChanged;
            // 
            // txtApellido
            // 
            txtApellido.Location = new Point(405, 53);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(210, 23);
            txtApellido.TabIndex = 2;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(68, 97);
            txtDNI.MaxLength = 8;
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(99, 23);
            txtDNI.TabIndex = 3;
            txtDNI.TextChanged += textBox1_TextChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(467, 139);
            txtTelefono.MaxLength = 12;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(116, 23);
            txtTelefono.TabIndex = 6;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(146, 139);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(210, 23);
            txtCorreo.TabIndex = 5;
            txtCorreo.TextChanged += textBox1_TextChanged;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(378, 97);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(237, 23);
            dtpFechaNacimiento.TabIndex = 4;
            // 
            // cboSexo
            // 
            cboSexo.FormattingEnabled = true;
            cboSexo.Items.AddRange(new object[] { "Seleccione:", "M", "F" });
            cboSexo.Location = new Point(72, 179);
            cboSexo.Name = "cboSexo";
            cboSexo.Size = new Size(95, 23);
            cboSexo.TabIndex = 7;
            // 
            // cboDistrito
            // 
            cboDistrito.FormattingEnabled = true;
            cboDistrito.Location = new Point(264, 179);
            cboDistrito.Name = "cboDistrito";
            cboDistrito.Size = new Size(197, 23);
            cboDistrito.TabIndex = 8;
            cboDistrito.SelectedIndexChanged += cboDistrito_SelectedIndexChanged;
            // 
            // btnGrabar
            // 
            btnGrabar.Location = new Point(465, 261);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(75, 23);
            btnGrabar.TabIndex = 9;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = true;
            btnGrabar.Click += btnGrabar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(546, 261);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Location = new Point(523, 183);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(60, 19);
            chkActivo.TabIndex = 12;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // ClienteMan02
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 296);
            Controls.Add(chkActivo);
            Controls.Add(btnCancelar);
            Controls.Add(btnGrabar);
            Controls.Add(cboDistrito);
            Controls.Add(cboSexo);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellido);
            Controls.Add(txtDNI);
            Controls.Add(txtCorreo);
            Controls.Add(txtNombre);
            Controls.Add(lblNacimiento);
            Controls.Add(lblTelefono);
            Controls.Add(lblApellidos);
            Controls.Add(lblDistrito);
            Controls.Add(lblSexo);
            Controls.Add(lblCorreo);
            Controls.Add(lblDNI);
            Controls.Add(lblNombre);
            Name = "ClienteMan02";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nuevo Cliente";
            Load += ClienteMan02_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblDNI;
        private Label lblCorreo;
        private Label lblApellidos;
        private Label lblTelefono;
        private Label lblNacimiento;
        private Label lblSexo;
        private Label lblDistrito;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDNI;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private DateTimePicker dtpFechaNacimiento;
        private ComboBox cboSexo;
        private ComboBox cboDistrito;
        private Button btnGrabar;
        private Button btnCancelar;
        private CheckBox chkActivo;
    }
}