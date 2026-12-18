namespace ProyCinemark_GUI
{
    partial class RegistroUsuario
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
            lblTitulo = new Label();
            lblUsuario = new Label();
            lblContrasena = new Label();
            lblConfirmar = new Label();
            txtUsuario = new TextBox();
            txtContrasena = new TextBox();
            txtConfirmar = new TextBox();
            btnRegistrar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(113, 37);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(74, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Crear cuenta";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(72, 66);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(50, 15);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(72, 119);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(70, 15);
            lblContrasena.TabIndex = 0;
            lblContrasena.Text = "Contraseña:";
            // 
            // lblConfirmar
            // 
            lblConfirmar.AutoSize = true;
            lblConfirmar.Location = new Point(72, 172);
            lblConfirmar.Name = "lblConfirmar";
            lblConfirmar.Size = new Size(125, 15);
            lblConfirmar.TabIndex = 0;
            lblConfirmar.Text = "Confirmar contraseña:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(72, 84);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(161, 23);
            txtUsuario.TabIndex = 1;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(72, 137);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(161, 23);
            txtContrasena.TabIndex = 2;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // txtConfirmar
            // 
            txtConfirmar.Location = new Point(72, 190);
            txtConfirmar.Name = "txtConfirmar";
            txtConfirmar.Size = new Size(161, 23);
            txtConfirmar.TabIndex = 3;
            txtConfirmar.UseSystemPasswordChar = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(72, 219);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(161, 23);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Crear cuenta";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Location = new Point(112, 248);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // RegistroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(305, 291);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrar);
            Controls.Add(txtConfirmar);
            Controls.Add(txtContrasena);
            Controls.Add(txtUsuario);
            Controls.Add(lblConfirmar);
            Controls.Add(lblContrasena);
            Controls.Add(lblUsuario);
            Controls.Add(lblTitulo);
            Name = "RegistroUsuario";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de usuario";
            Load += RegistroUsuario_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblUsuario;
        private Label lblContrasena;
        private Label lblConfirmar;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private TextBox txtConfirmar;
        private Button btnRegistrar;
        private Button btnCancelar;
    }
}