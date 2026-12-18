namespace ProyReservasCinemark_GUI
{
    partial class ClienteMan01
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
            pnlRegistros = new Panel();
            ((System.ComponentModel.ISupportInitialize)dtgDatos).BeginInit();
            pnlRegistros.SuspendLayout();
            SuspendLayout();
            // 
            // lblIngreso
            // 
            lblIngreso.AutoSize = true;
            lblIngreso.Location = new Point(12, 35);
            lblIngreso.Name = "lblIngreso";
            lblIngreso.Size = new Size(135, 15);
            lblIngreso.TabIndex = 0;
            lblIngreso.Text = "Ingrese filtro por cliente:";
            // 
            // txtFiltro
            // 
            txtFiltro.Location = new Point(153, 32);
            txtFiltro.Name = "txtFiltro";
            txtFiltro.Size = new Size(245, 23);
            txtFiltro.TabIndex = 1;
            txtFiltro.TextChanged += txtFiltro_TextChanged;
            // 
            // lblRegistro
            // 
            lblRegistro.Anchor = AnchorStyles.None;
            lblRegistro.AutoSize = true;
            lblRegistro.Location = new Point(9, 11);
            lblRegistro.Name = "lblRegistro";
            lblRegistro.Size = new Size(58, 15);
            lblRegistro.TabIndex = 2;
            lblRegistro.Text = "Registros:";
            // 
            // dtgDatos
            // 
            dtgDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtgDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgDatos.Location = new Point(12, 86);
            dtgDatos.Name = "dtgDatos";
            dtgDatos.RowHeadersWidth = 51;
            dtgDatos.Size = new Size(751, 218);
            dtgDatos.TabIndex = 6;
            dtgDatos.CellContentClick += dtgDatos_CellContentClick;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAgregar.Location = new Point(388, 373);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnActualizar.Location = new Point(469, 373);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEliminar.Location = new Point(550, 373);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCerrar.Location = new Point(688, 373);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 5;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // lblRegistros
            // 
            lblRegistros.Anchor = AnchorStyles.None;
            lblRegistros.AutoSize = true;
            lblRegistros.BorderStyle = BorderStyle.FixedSingle;
            lblRegistros.Location = new Point(73, 11);
            lblRegistros.Name = "lblRegistros";
            lblRegistros.Size = new Size(81, 17);
            lblRegistros.TabIndex = 5;
            lblRegistros.Text = "                        ";
            // 
            // pnlRegistros
            // 
            pnlRegistros.Controls.Add(lblRegistros);
            pnlRegistros.Controls.Add(lblRegistro);
            pnlRegistros.Location = new Point(592, 24);
            pnlRegistros.Name = "pnlRegistros";
            pnlRegistros.Size = new Size(171, 39);
            pnlRegistros.TabIndex = 7;
            pnlRegistros.Paint += pnlRegistros_Paint;
            // 
            // ClienteMan01
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(775, 408);
            Controls.Add(pnlRegistros);
            Controls.Add(btnCerrar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnAgregar);
            Controls.Add(dtgDatos);
            Controls.Add(txtFiltro);
            Controls.Add(lblIngreso);
            Name = "ClienteMan01";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mantenimiento de Clientes";
            Load += ClienteMan_Load;
            ((System.ComponentModel.ISupportInitialize)dtgDatos).EndInit();
            pnlRegistros.ResumeLayout(false);
            pnlRegistros.PerformLayout();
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
        private Panel pnlRegistros;
    }
}