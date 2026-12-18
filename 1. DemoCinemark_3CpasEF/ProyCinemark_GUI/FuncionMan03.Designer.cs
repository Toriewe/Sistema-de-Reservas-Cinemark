namespace ProyReservasCinemark_GUI
{
    partial class FuncionMan03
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
            cboSala = new ComboBox();
            cboPelicula = new ComboBox();
            cboSede = new ComboBox();
            cboProyeccion = new ComboBox();
            btnCancelar = new Button();
            btnActualizar = new Button();
            label7 = new Label();
            label6 = new Label();
            dtpInicio = new DateTimePicker();
            dtpFin = new DateTimePicker();
            dtpFecha = new DateTimePicker();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label8 = new Label();
            lblCodigo = new Label();
            SuspendLayout();
            // 
            // cboSala
            // 
            cboSala.FormattingEnabled = true;
            cboSala.Location = new Point(473, 116);
            cboSala.Name = "cboSala";
            cboSala.Size = new Size(109, 28);
            cboSala.TabIndex = 35;
            // 
            // cboPelicula
            // 
            cboPelicula.FormattingEnabled = true;
            cboPelicula.Location = new Point(223, 188);
            cboPelicula.Name = "cboPelicula";
            cboPelicula.Size = new Size(186, 28);
            cboPelicula.TabIndex = 34;
            // 
            // cboSede
            // 
            cboSede.FormattingEnabled = true;
            cboSede.Location = new Point(478, 44);
            cboSede.Name = "cboSede";
            cboSede.Size = new Size(252, 28);
            cboSede.TabIndex = 33;
            cboSede.SelectedIndexChanged += cboSede_SelectedIndexChanged;
            // 
            // cboProyeccion
            // 
            cboProyeccion.FormattingEnabled = true;
            cboProyeccion.Location = new Point(219, 116);
            cboProyeccion.Name = "cboProyeccion";
            cboProyeccion.Size = new Size(134, 28);
            cboProyeccion.TabIndex = 32;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(636, 332);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 31;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(504, 332);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 30;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(427, 261);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 29;
            label7.Text = "Hora acaba:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(427, 191);
            label6.Name = "label6";
            label6.Size = new Size(106, 20);
            label6.TabIndex = 28;
            label6.Text = "Hora de inicio:";
            // 
            // dtpInicio
            // 
            dtpInicio.CustomFormat = "HH:mm";
            dtpInicio.Format = DateTimePickerFormat.Custom;
            dtpInicio.Location = new Point(539, 186);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.ShowUpDown = true;
            dtpInicio.Size = new Size(124, 27);
            dtpInicio.TabIndex = 27;
            // 
            // dtpFin
            // 
            dtpFin.CustomFormat = "HH:mm";
            dtpFin.Format = DateTimePickerFormat.Custom;
            dtpFin.Location = new Point(539, 256);
            dtpFin.Name = "dtpFin";
            dtpFin.ShowUpDown = true;
            dtpFin.Size = new Size(121, 27);
            dtpFin.TabIndex = 26;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(219, 256);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(164, 27);
            dtpFecha.TabIndex = 25;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(73, 261);
            label5.Name = "label5";
            label5.Size = new Size(140, 20);
            label5.TabIndex = 24;
            label5.Text = "Fecha de la funcion:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(427, 119);
            label4.Name = "label4";
            label4.Size = new Size(40, 20);
            label4.TabIndex = 23;
            label4.Text = "Sala:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(73, 191);
            label3.Name = "label3";
            label3.Size = new Size(144, 20);
            label3.TabIndex = 22;
            label3.Text = "Nombre de pelicula:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(427, 47);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 21;
            label2.Text = "Sede:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(73, 119);
            label1.Name = "label1";
            label1.Size = new Size(140, 20);
            label1.TabIndex = 20;
            label1.Text = "Tipo de proyeccion:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(73, 49);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 36;
            label8.Text = "Codigo:";
            // 
            // lblCodigo
            // 
            lblCodigo.BorderStyle = BorderStyle.FixedSingle;
            lblCodigo.Location = new Point(140, 49);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(92, 25);
            lblCodigo.TabIndex = 37;
            // 
            // Funciones03
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(803, 390);
            Controls.Add(lblCodigo);
            Controls.Add(label8);
            Controls.Add(cboSala);
            Controls.Add(cboPelicula);
            Controls.Add(cboSede);
            Controls.Add(cboProyeccion);
            Controls.Add(btnCancelar);
            Controls.Add(btnActualizar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dtpInicio);
            Controls.Add(dtpFin);
            Controls.Add(dtpFecha);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Funciones03";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Actualizar funcion";
            FormClosing += Funciones03_FormClosing;
            Load += Funciones03_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboSala;
        private ComboBox cboPelicula;
        private ComboBox cboSede;
        private ComboBox cboProyeccion;
        private Button btnCancelar;
        private Button btnActualizar;
        private Label label7;
        private Label label6;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private DateTimePicker dtpFecha;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label8;
        private Label lblCodigo;
    }
}