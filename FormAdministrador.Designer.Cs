namespace FerreteriaManosALaObra
{
    partial class FormAdministrador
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
            RegistroDeProductos = new GroupBox();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            txtCategoria = new TextBox();
            txtPrecio = new TextBox();
            nudStockMinimo = new NumericUpDown();
            btnRegistrarProducto = new Button();
            dgvProductos = new DataGridView();
            btnCancelarRegistro = new Button();
            btnVolverAlMenuPrincipal = new Button();
            ((System.ComponentModel.ISupportInitialize)nudStockMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // RegistroDeProductos
            // 
            RegistroDeProductos.Location = new Point(69, 35);
            RegistroDeProductos.Name = "RegistroDeProductos";
            RegistroDeProductos.Size = new Size(289, 48);
            RegistroDeProductos.TabIndex = 0;
            RegistroDeProductos.TabStop = false;
            RegistroDeProductos.Text = "Registro de Productos";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(69, 104);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 1;
            txtCodigo.Text = "Codigo";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(69, 156);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 2;
            txtNombre.Text = "Nombre";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(69, 209);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(125, 27);
            txtDescripcion.TabIndex = 3;
            txtDescripcion.Text = "Descripcion";
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(69, 259);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(125, 27);
            txtCategoria.TabIndex = 4;
            txtCategoria.Text = "Categoria";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(69, 311);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 5;
            txtPrecio.Text = "Precio";
            // 
            // nudStockMinimo
            // 
            nudStockMinimo.Location = new Point(69, 358);
            nudStockMinimo.Name = "nudStockMinimo";
            nudStockMinimo.Size = new Size(125, 27);
            nudStockMinimo.TabIndex = 6;
            // 
            // btnRegistrarProducto
            // 
            btnRegistrarProducto.Location = new Point(238, 391);
            btnRegistrarProducto.Name = "btnRegistrarProducto";
            btnRegistrarProducto.Size = new Size(136, 29);
            btnRegistrarProducto.TabIndex = 7;
            btnRegistrarProducto.Text = "Registrar Producto";
            btnRegistrarProducto.UseVisualStyleBackColor = true;
            // 
            // dgvProductos
            // 
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(303, 104);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(300, 249);
            dgvProductos.TabIndex = 8;
            // 
            // btnCancelarRegistro
            // 
            btnCancelarRegistro.Location = new Point(590, 391);
            btnCancelarRegistro.Name = "btnCancelarRegistro";
            btnCancelarRegistro.Size = new Size(94, 29);
            btnCancelarRegistro.TabIndex = 9;
            btnCancelarRegistro.Text = "Cancelar";
            btnCancelarRegistro.UseVisualStyleBackColor = true;
            // 
            // btnVolverAlMenuPrincipal
            // 
            btnVolverAlMenuPrincipal.Location = new Point(414, 391);
            btnVolverAlMenuPrincipal.Name = "btnVolverAlMenuPrincipal";
            btnVolverAlMenuPrincipal.Size = new Size(139, 29);
            btnVolverAlMenuPrincipal.TabIndex = 10;
            btnVolverAlMenuPrincipal.Text = "Volver al Menú Principal";
            btnVolverAlMenuPrincipal.UseVisualStyleBackColor = true;
            // 
            // FormAdministrador
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVolverAlMenuPrincipal);
            Controls.Add(btnCancelarRegistro);
            Controls.Add(dgvProductos);
            Controls.Add(btnRegistrarProducto);
            Controls.Add(nudStockMinimo);
            Controls.Add(txtPrecio);
            Controls.Add(txtCategoria);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(RegistroDeProductos);
            Name = "FormAdministrador";
            Text = "FormAdministrador";
            ((System.ComponentModel.ISupportInitialize)nudStockMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox RegistroDeProductos;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private TextBox txtCategoria;
        private TextBox txtPrecio;
        private NumericUpDown nudStockMinimo;
        private Button btnRegistrarProducto;
        private DataGridView dgvProductos;
        private Button btnCancelarRegistro;
        private Button btnVolverAlMenuPrincipal;
    }
}