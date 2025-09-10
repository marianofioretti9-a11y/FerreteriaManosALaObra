namespace FerreteriaManosALaObra
{
    partial class FormVendedor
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
            btnConsultar = new Button();
            dgvResultado = new DataGridView();
            btnVolverAlMenuPrincipal = new Button();
            btnCancelar = new Button();
            cmbProducto = new ComboBox();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            btnCobrar = new Button();
            txtPrecio = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvResultado).BeginInit();
            SuspendLayout();
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(326, 181);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(94, 29);
            btnConsultar.TabIndex = 1;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += button1_Click;
            // 
            // dgvResultado
            // 
            dgvResultado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultado.Location = new Point(59, 231);
            dgvResultado.Name = "dgvResultado";
            dgvResultado.RowHeadersWidth = 51;
            dgvResultado.Size = new Size(361, 156);
            dgvResultado.TabIndex = 2;
            // 
            // btnVolverAlMenuPrincipal
            // 
            btnVolverAlMenuPrincipal.Location = new Point(431, 399);
            btnVolverAlMenuPrincipal.Name = "btnVolverAlMenuPrincipal";
            btnVolverAlMenuPrincipal.Size = new Size(132, 29);
            btnVolverAlMenuPrincipal.TabIndex = 3;
            btnVolverAlMenuPrincipal.Text = "Volver al Menú Principal";
            btnVolverAlMenuPrincipal.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(601, 399);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(59, 133);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(125, 28);
            cmbProducto.TabIndex = 5;
            cmbProducto.Text = "Producto";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(59, 34);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 6;
            txtCodigo.Text = "Codigo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(59, 83);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 7;
            txtNombre.Text = "Nombre";
            // 
            // btnCobrar
            // 
            btnCobrar.Location = new Point(310, 399);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(94, 29);
            btnCobrar.TabIndex = 8;
            btnCobrar.Text = "Cobrar";
            btnCobrar.UseVisualStyleBackColor = true;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(59, 181);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 9;
            txtPrecio.Text = "Precio";
            // 
            // FormVendedor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPrecio);
            Controls.Add(btnCobrar);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(cmbProducto);
            Controls.Add(btnCancelar);
            Controls.Add(btnVolverAlMenuPrincipal);
            Controls.Add(dgvResultado);
            Controls.Add(btnConsultar);
            Name = "FormVendedor";
            Text = "FormVendedor";
            ((System.ComponentModel.ISupportInitialize)dgvResultado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnConsultar;
        private DataGridView dgvResultado;
        private Button btnVolverAlMenuPrincipal;
        private Button btnCancelar;
        private ComboBox cmbProducto;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private Button btnCobrar;
        private TextBox txtPrecio;
    }
}