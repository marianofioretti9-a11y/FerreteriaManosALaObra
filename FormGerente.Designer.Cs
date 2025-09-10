namespace FerreteriaManosALaObra
{
    partial class FormGerente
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
            dgvAlertas = new DataGridView();
            btnExportarReporte = new Button();
            btnVolverAlMenuPrincipal = new Button();
            btnCancelar = new Button();
            btnNotificarAlDeposito = new Button();
            cmbProducto = new ComboBox();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            numericUpDown1 = new NumericUpDown();
            txtPrecio = new TextBox();
            lblAlertasStockinsuficiente = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAlertas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // dgvAlertas
            // 
            dgvAlertas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlertas.Location = new Point(314, 237);
            dgvAlertas.Name = "dgvAlertas";
            dgvAlertas.RowHeadersWidth = 51;
            dgvAlertas.Size = new Size(349, 119);
            dgvAlertas.TabIndex = 1;
            dgvAlertas.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnExportarReporte
            // 
            btnExportarReporte.Location = new Point(216, 387);
            btnExportarReporte.Name = "btnExportarReporte";
            btnExportarReporte.Size = new Size(143, 29);
            btnExportarReporte.TabIndex = 2;
            btnExportarReporte.Text = "Exportar Reporte";
            btnExportarReporte.UseVisualStyleBackColor = true;
            // 
            // btnVolverAlMenuPrincipal
            // 
            btnVolverAlMenuPrincipal.Location = new Point(408, 387);
            btnVolverAlMenuPrincipal.Name = "btnVolverAlMenuPrincipal";
            btnVolverAlMenuPrincipal.Size = new Size(164, 29);
            btnVolverAlMenuPrincipal.TabIndex = 3;
            btnVolverAlMenuPrincipal.Text = "Volver al Menu Principal";
            btnVolverAlMenuPrincipal.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(598, 387);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(153, 29);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnNotificarAlDeposito
            // 
            btnNotificarAlDeposito.Location = new Point(314, 22);
            btnNotificarAlDeposito.Name = "btnNotificarAlDeposito";
            btnNotificarAlDeposito.Size = new Size(242, 29);
            btnNotificarAlDeposito.TabIndex = 5;
            btnNotificarAlDeposito.Text = "Notificar Reporte a Deposito";
            btnNotificarAlDeposito.UseVisualStyleBackColor = true;
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(108, 145);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(131, 28);
            cmbProducto.TabIndex = 6;
            cmbProducto.Text = "Producto";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(114, 55);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 7;
            txtCodigo.Text = "Codigo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(114, 102);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 8;
            txtNombre.Text = "Nombre";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(108, 237);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(131, 27);
            numericUpDown1.TabIndex = 9;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(108, 195);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(131, 27);
            txtPrecio.TabIndex = 10;
            txtPrecio.Text = "Precio";
            // 
            // lblAlertasStockinsuficiente
            // 
            lblAlertasStockinsuficiente.AutoSize = true;
            lblAlertasStockinsuficiente.Location = new Point(314, 214);
            lblAlertasStockinsuficiente.Name = "lblAlertasStockinsuficiente";
            lblAlertasStockinsuficiente.Size = new Size(174, 20);
            lblAlertasStockinsuficiente.TabIndex = 11;
            lblAlertasStockinsuficiente.Text = "Alertas Stock Insuficiente";
            // 
            // FormGerente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(763, 450);
            Controls.Add(lblAlertasStockinsuficiente);
            Controls.Add(txtPrecio);
            Controls.Add(numericUpDown1);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(cmbProducto);
            Controls.Add(btnNotificarAlDeposito);
            Controls.Add(btnCancelar);
            Controls.Add(btnVolverAlMenuPrincipal);
            Controls.Add(btnExportarReporte);
            Controls.Add(dgvAlertas);
            Name = "FormGerente";
            Text = "FormGerente";
            ((System.ComponentModel.ISupportInitialize)dgvAlertas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvAlertas;
        private Button btnExportarReporte;
        private Button btnVolverAlMenuPrincipal;
        private Button btnCancelar;
        private Button btnNotificarAlDeposito;
        private ComboBox cmbProducto;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private NumericUpDown numericUpDown1;
        private TextBox txtPrecio;
        private Label lblAlertasStockinsuficiente;
    }
}