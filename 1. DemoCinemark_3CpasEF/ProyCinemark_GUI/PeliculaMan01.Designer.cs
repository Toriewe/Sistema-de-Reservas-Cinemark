namespace ProyReservasCinemark_GUI
{
    partial class PeliculaMan01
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
            lblIngreso = new Label();
            txtFiltro = new TextBox();
            lblRegistro = new Label();
            dtgDatos = new DataGridView();
            btnAgregar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnCerrar = new Button();
            lblRegistros = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dtgDatos).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Location = new Point(12, 35);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(92, 15);
            lblIngreso.TabIndex = 0;
            lblIngreso.Text = "Ingrese película:";
            // 
            // txtFiltro
            // 
            txtFiltro.Location = new Point(110, 32);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.Size = new Size(245, 23);
            txtFiltro.TabIndex = 1;
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            // 
            // lblRegistro
            // 
            lblRegistro.Anchor = AnchorStyles.Bottom;
            lblRegistro.AutoSize = true;
            lblRegistro.Location = new Point(29, 11);
            lblRegistro.Name = "lblRegistro";
            lblRegistro.Size = new Size(58, 15);
            lblRegistro.TabIndex = 2;
            lblRegistro.Text = "Registros:";
            // 
            // dtgDatos
            // 
            dtgDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtgDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgDatos.Location = new Point(12, 83);
            dtgDatos.Name = "dtgDatos";
            dtgDatos.RowHeadersWidth = 51;
            dtgDatos.Size = new Size(712, 225);
            dtgDatos.TabIndex = 6;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Bottom;
            btnAgregar.Location = new Point(373, 371);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Bottom;
            btnActualizar.Location = new Point(454, 371);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Bottom;
            btnEliminar.Location = new Point(535, 373);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom;
            btnCerrar.Location = new Point(649, 373);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblRegistros
            // 
            lblRegistros.Anchor = AnchorStyles.Bottom;
            lblRegistros.AutoSize = true;
            lblRegistros.BorderStyle = BorderStyle.FixedSingle;
            lblRegistros.Location = new Point(92, 11);
            lblRegistros.Name = "lblRegistros";
            lblRegistros.Size = new Size(81, 17);
            lblRegistros.TabIndex = 5;
            lblRegistros.Text = "                        ";
            // 
            // panel1
            // 
            panel1.Controls.Add(lblRegistro);
            panel1.Controls.Add(lblRegistros);
            panel1.Location = new Point(535, 24);
            panel1.Name = "panel1";
            panel1.Size = new Size(189, 39);
            panel1.TabIndex = 7;
            // 
            // PeliculaMan01
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(736, 409);
            Controls.Add(panel1);
            Controls.Add(btnCerrar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(dtgDatos);
            Controls.Add(txtFiltro);
            Controls.Add(lblIngreso);
            Name = "PeliculaMan01";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mantenimiento de Películas";
            Load += PeliculaMan01_Load;
            ((System.ComponentModel.ISupportInitialize)dtgDatos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIngreso;
        private TextBox txtFiltro;
        private Label lblRegistro;
        private DataGridView dtgDatos;
        private Button btnAgregar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnCerrar;
        private Label lblRegistros;
        private Panel panel1;
    }
}