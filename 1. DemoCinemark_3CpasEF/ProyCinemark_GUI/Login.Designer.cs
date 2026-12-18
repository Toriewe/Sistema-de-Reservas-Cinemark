namespace ProyCinemark_GUI
{
    partial class Login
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
            btnIngresar = new Button();
            label1 = new Label();
            label2 = new Label();
            txtUsuario = new TextBox();
            txtContrasena = new TextBox();
            btnCerrar = new Button();
            lblInicio = new Label();
            lnkRegistrarse = new LinkLabel();
            SuspendLayout();
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(72, 193);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(161, 23);
            btnIngresar.TabIndex = 0;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(72, 83);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 1;
            label1.Text = "Usuario:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(72, 137);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 2;
            label2.Text = "Contraseña:";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(72, 101);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(161, 23);
            txtUsuario.TabIndex = 3;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(72, 155);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(161, 23);
            txtContrasena.TabIndex = 4;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(112, 256);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(121, 49);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(75, 15);
            lblInicio.TabIndex = 5;
            lblInicio.Text = "Iniciar sesión";
            lblInicio.Click += label3_Click;
            // 
            // lnkRegistrarse
            // 
            lnkRegistrarse.ActiveLinkColor = Color.DarkRed;
            lnkRegistrarse.AutoSize = true;
            lnkRegistrarse.LinkBehavior = LinkBehavior.AlwaysUnderline;
            lnkRegistrarse.LinkColor = Color.Red;
            lnkRegistrarse.Location = new Point(63, 228);
            lnkRegistrarse.Name = "lnkRegistrarse";
            lnkRegistrarse.Size = new Size(184, 15);
            lnkRegistrarse.TabIndex = 6;
            lnkRegistrarse.TabStop = true;
            lnkRegistrarse.Text = "¿No tienes una cuenta? Regístrate";
            lnkRegistrarse.TextAlign = ContentAlignment.MiddleCenter;
            lnkRegistrarse.VisitedLinkColor = Color.Red;
            lnkRegistrarse.LinkClicked += lnkRegistrarse_LinkClicked;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(305, 291);
            Controls.Add(lnkRegistrarse);
            Controls.Add(lblInicio);
            Controls.Add(txtContrasena);
            Controls.Add(txtUsuario);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCerrar);
            Controls.Add(btnIngresar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Iniciar sesión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnIngresar;
        private Label label1;
        private Label label2;
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnCerrar;
        private Label lblInicio;
        private LinkLabel lnkRegistrarse;
    }
}