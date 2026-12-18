namespace ProyReservasCinemark_GUI
{
    partial class FuncionMan02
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dtpFecha = new DateTimePicker();
            dtpFin = new DateTimePicker();
            dtpInicio = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            btnAgregar = new Button();
            btnCancelar = new Button();
            cboProyeccion = new ComboBox();
            cboSede = new ComboBox();
            cboPelicula = new ComboBox();
            cboSala = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 51);
            label1.Name = "label1";
            label1.Size = new Size(140, 20);
            label1.TabIndex = 0;
            label1.Text = "Tipo de proyeccion:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(385, 51);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 1;
            label2.Text = "Sede:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 123);
            label3.Name = "label3";
            label3.Size = new Size(144, 20);
            label3.TabIndex = 2;
            label3.Text = "Nombre de pelicula:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(385, 123);
            label4.Name = "label4";
            label4.Size = new Size(117, 20);
            label4.TabIndex = 3;
            label4.Text = "Numero de sala:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(46, 193);
            label5.Name = "label5";
            label5.Size = new Size(140, 20);
            label5.TabIndex = 8;
            label5.Text = "Fecha de la funcion:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(192, 188);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(164, 27);
            dtpFecha.TabIndex = 9;
            // 
            // dtpFin
            // 
            dtpFin.CustomFormat = "HH:mm";
            dtpFin.Format = DateTimePickerFormat.Custom;
            dtpFin.Location = new Point(448, 254);
            dtpFin.Name = "dtpFin";
            dtpFin.ShowUpDown = true;
            dtpFin.Size = new Size(121, 27);
            dtpFin.TabIndex = 10;
            // 
            // dtpInicio
            // 
            dtpInicio.CustomFormat = "HH:mm";
            dtpInicio.Format = DateTimePickerFormat.Custom;
            dtpInicio.Location = new Point(158, 254);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.ShowUpDown = true;
            dtpInicio.Size = new Size(124, 27);
            dtpInicio.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 259);
            label6.Name = "label6";
            label6.Size = new Size(106, 20);
            label6.TabIndex = 12;
            label6.Text = "Hora de inicio:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(353, 259);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 13;
            label7.Text = "Hora acaba:";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(446, 321);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 14;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(578, 321);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // cboProyeccion
            // 
            cboProyeccion.FormattingEnabled = true;
            cboProyeccion.Location = new Point(211, 48);
            cboProyeccion.Name = "cboProyeccion";
            cboProyeccion.Size = new Size(112, 28);
            cboProyeccion.TabIndex = 16;
            // 
            // cboSede
            // 
            cboSede.FormattingEnabled = true;
            cboSede.Location = new Point(436, 48);
            cboSede.Name = "cboSede";
            cboSede.Size = new Size(176, 28);
            cboSede.TabIndex = 17;
            cboSede.SelectedIndexChanged += cboSede_SelectedIndexChanged;
            // 
            // cboPelicula
            // 
            cboPelicula.FormattingEnabled = true;
            cboPelicula.Location = new Point(196, 120);
            cboPelicula.Name = "cboPelicula";
            cboPelicula.Size = new Size(116, 28);
            cboPelicula.TabIndex = 18;
            // 
            // cboSala
            // 
            cboSala.FormattingEnabled = true;
            cboSala.Location = new Point(503, 120);
            cboSala.Name = "cboSala";
            cboSala.Size = new Size(109, 28);
            cboSala.TabIndex = 19;
            // 
            // Funciones02
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 391);
            Controls.Add(cboSala);
            Controls.Add(cboPelicula);
            Controls.Add(cboSede);
            Controls.Add(cboProyeccion);
            Controls.Add(btnCancelar);
            Controls.Add(btnAgregar);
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
            Name = "Funciones02";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva funcion";
            FormClosing += Funciones02_FormClosing;
            Load += Funciones02_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private DateTimePicker dtpFecha;
        private DateTimePicker dtpFin;
        private DateTimePicker dtpInicio;
        private Label label6;
        private Label label7;
        private Button btnAgregar;
        private Button btnCancelar;
        private ComboBox cboProyeccion;
        private ComboBox cboSede;
        private ComboBox cboPelicula;
        private ComboBox cboSala;
    }
}