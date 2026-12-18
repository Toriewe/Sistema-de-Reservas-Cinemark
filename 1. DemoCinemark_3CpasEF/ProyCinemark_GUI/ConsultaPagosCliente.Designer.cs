namespace ProyCinemark_GUI
{
    partial class ConsultaPagosCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConsultaPagosCliente));
            lblCodigo = new Label();
            lblFedes = new Label();
            lblFeHas = new Label();
            txtCodigoCliente = new TextBox();
            btnBuscarCliente = new Button();
            lblCliente = new Label();
            dtpFechaDesde = new DateTimePicker();
            dtpFechaHasta = new DateTimePicker();
            btnConsultar = new Button();
            dtgPagos = new DataGridView();
            lblPagos1 = new Label();
            lblPagos2 = new Label();
            lblTotalPagado = new Label();
            lblCantidadPagos = new Label();
            btnCerrar = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dtgPagos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(22, 85);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(103, 15);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código de cliente:";
            // 
            // lblFedes
            // 
            lblFedes.AutoSize = true;
            lblFedes.Location = new Point(22, 131);
            lblFedes.Name = "lblFedes";
            lblFedes.Size = new Size(75, 15);
            lblFedes.TabIndex = 0;
            lblFedes.Text = "Fecha desde:";
            // 
            // lblFeHas
            // 
            lblFeHas.AutoSize = true;
            lblFeHas.Location = new Point(236, 131);
            lblFeHas.Name = "lblFeHas";
            lblFeHas.Size = new Size(72, 15);
            lblFeHas.TabIndex = 0;
            lblFeHas.Text = "Fecha hasta:";
            // 
            // txtCodigoCliente
            // 
            txtCodigoCliente.Location = new Point(131, 81);
            txtCodigoCliente.Name = "txtCodigoCliente";
            txtCodigoCliente.Size = new Size(100, 23);
            txtCodigoCliente.TabIndex = 1;
            txtCodigoCliente.KeyDown += txtCodigoCliente_KeyDown;
            // 
            // btnBuscarCliente
            // 
            btnBuscarCliente.Location = new Point(257, 81);
            btnBuscarCliente.Name = "btnBuscarCliente";
            btnBuscarCliente.Size = new Size(75, 23);
            btnBuscarCliente.TabIndex = 2;
            btnBuscarCliente.Text = "Buscar";
            btnBuscarCliente.UseVisualStyleBackColor = true;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            // 
            // lblCliente
            // 
            lblCliente.BorderStyle = BorderStyle.FixedSingle;
            lblCliente.Location = new Point(338, 81);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(263, 23);
            lblCliente.TabIndex = 0;
            lblCliente.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpFechaDesde
            // 
            dtpFechaDesde.Format = DateTimePickerFormat.Short;
            dtpFechaDesde.Location = new Point(103, 125);
            dtpFechaDesde.Name = "dtpFechaDesde";
            dtpFechaDesde.Size = new Size(84, 23);
            dtpFechaDesde.TabIndex = 3;
            // 
            // dtpFechaHasta
            // 
            dtpFechaHasta.Format = DateTimePickerFormat.Short;
            dtpFechaHasta.Location = new Point(314, 125);
            dtpFechaHasta.Name = "dtpFechaHasta";
            dtpFechaHasta.Size = new Size(84, 23);
            dtpFechaHasta.TabIndex = 4;
            // 
            // btnConsultar
            // 
            btnConsultar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConsultar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConsultar.Location = new Point(594, 119);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(116, 34);
            btnConsultar.TabIndex = 5;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // dtgPagos
            // 
            dtgPagos.AllowUserToAddRows = false;
            dtgPagos.AllowUserToDeleteRows = false;
            dtgPagos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtgPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgPagos.Location = new Point(22, 166);
            dtgPagos.Name = "dtgPagos";
            dtgPagos.ReadOnly = true;
            dtgPagos.RowHeadersVisible = false;
            dtgPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgPagos.Size = new Size(688, 148);
            dtgPagos.TabIndex = 6;
            // 
            // lblPagos1
            // 
            lblPagos1.Anchor = AnchorStyles.Bottom;
            lblPagos1.AutoSize = true;
            lblPagos1.Location = new Point(3, 14);
            lblPagos1.Name = "lblPagos1";
            lblPagos1.Size = new Size(109, 15);
            lblPagos1.TabIndex = 0;
            lblPagos1.Text = "Cantidad de pagos:";
            // 
            // lblPagos2
            // 
            lblPagos2.Anchor = AnchorStyles.Bottom;
            lblPagos2.AutoSize = true;
            lblPagos2.Location = new Point(207, 14);
            lblPagos2.Name = "lblPagos2";
            lblPagos2.Size = new Size(79, 15);
            lblPagos2.TabIndex = 0;
            lblPagos2.Text = "Total pagado:";
            // 
            // lblTotalPagado
            // 
            lblTotalPagado.Anchor = AnchorStyles.Bottom;
            lblTotalPagado.BorderStyle = BorderStyle.FixedSingle;
            lblTotalPagado.Location = new Point(292, 10);
            lblTotalPagado.Name = "lblTotalPagado";
            lblTotalPagado.Size = new Size(94, 23);
            lblTotalPagado.TabIndex = 0;
            lblTotalPagado.Text = "S/ 0.00";
            lblTotalPagado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCantidadPagos
            // 
            lblCantidadPagos.Anchor = AnchorStyles.Bottom;
            lblCantidadPagos.BorderStyle = BorderStyle.FixedSingle;
            lblCantidadPagos.Location = new Point(118, 10);
            lblCantidadPagos.Name = "lblCantidadPagos";
            lblCantidadPagos.Size = new Size(47, 23);
            lblCantidadPagos.TabIndex = 0;
            lblCantidadPagos.Text = "0";
            lblCantidadPagos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCerrar
            // 
            btnCerrar.Anchor = AnchorStyles.Bottom;
            btnCerrar.Location = new Point(649, 378);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(75, 23);
            btnCerrar.TabIndex = 7;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(22, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(59, 47);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Location = new Point(89, 21);
            label1.Name = "label1";
            label1.Size = new Size(445, 34);
            label1.TabIndex = 0;
            label1.Text = "¡Bienvenido! Aquí podrás consultar los pagos de cada cliente dentro de un periodo, revisar sus fechas, medios de pago y montos, y conocer el total abonado.";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblTotalPagado);
            panel1.Controls.Add(lblPagos2);
            panel1.Controls.Add(lblPagos1);
            panel1.Controls.Add(lblCantidadPagos);
            panel1.Location = new Point(22, 360);
            panel1.Name = "panel1";
            panel1.Size = new Size(395, 41);
            panel1.TabIndex = 9;
            // 
            // ConsultaPagosCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(736, 409);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(dtgPagos);
            Controls.Add(dtpFechaHasta);
            Controls.Add(dtpFechaDesde);
            Controls.Add(btnConsultar);
            Controls.Add(btnCerrar);
            Controls.Add(btnBuscarCliente);
            Controls.Add(txtCodigoCliente);
            Controls.Add(lblFeHas);
            Controls.Add(lblFedes);
            Controls.Add(label1);
            Controls.Add(lblCliente);
            Controls.Add(lblCodigo);
            Name = "ConsultaPagosCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Consulta pagos por cliente";
            Load += ConsultaPagosCliente_Load;
            ((System.ComponentModel.ISupportInitialize)dtgPagos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblFedes;
        private Label lblFeHas;
        private TextBox txtCodigoCliente;
        private Button btnBuscarCliente;
        private Label lblCliente;
        private DateTimePicker dtpFechaDesde;
        private DateTimePicker dtpFechaHasta;
        private Button btnConsultar;
        private DataGridView dtgPagos;
        private Label lblPagos1;
        private Label lblPagos2;
        private Label lblTotalPagado;
        private Label lblCantidadPagos;
        private Button btnCerrar;
        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
    }
}