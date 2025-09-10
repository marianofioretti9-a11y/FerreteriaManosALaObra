namespace FerreteriaManosALaObra
{
    partial class FormDeposito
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
            lblGestionDeStock = new Label();
            cmbProducto = new ComboBox();
            nudCantidad = new NumericUpDown();
            btnIngresarStock = new Button();
            btnQuitar = new Button();
            dgvInventario = new DataGridView();
            btnVolverAlMenuPrincipal = new Button();
            btnCancelar = new Button();
            btnActualizar = new Button();
            lblNotificacionesGerencia = new Label();
            btnAlertasStockInsuficiemte = new Button();
            txtDescripcion = new TextBox();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).BeginInit();
            SuspendLayout();
            // 
            // lblGestionDeStock
            // 
            lblGestionDeStock.AutoSize = true;
            lblGestionDeStock.Location = new Point(126, 72);
            lblGestionDeStock.Name = "lblGestionDeStock";
            lblGestionDeStock.Size = new Size(120, 20);
            lblGestionDeStock.TabIndex = 0;
            lblGestionDeStock.Text = "Gestion de Stock";
            // 
            // cmbProducto
            // 
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(101, 123);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(151, 28);
            cmbProducto.TabIndex = 1;
            cmbProducto.Text = "Producto";
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(102, 179);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(150, 27);
            nudCantidad.TabIndex = 2;
            // 
            // btnIngresarStock
            // 
            btnIngresarStock.Location = new Point(231, 239);
            btnIngresarStock.Name = "btnIngresarStock";
            btnIngresarStock.Size = new Size(94, 29);
            btnIngresarStock.TabIndex = 3;
            btnIngresarStock.Text = "Ingresar";
            btnIngresarStock.UseVisualStyleBackColor = true;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(387, 239);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(94, 29);
            btnQuitar.TabIndex = 4;
            btnQuitar.Text = "Quitar";
            btnQuitar.UseVisualStyleBackColor = true;
            // 
            // dgvInventario
            // 
            dgvInventario.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventario.Location = new Point(12, 290);
            dgvInventario.Name = "dgvInventario";
            dgvInventario.RowHeadersWidth = 51;
            dgvInventario.Size = new Size(300, 95);
            dgvInventario.TabIndex = 5;
            // 
            // btnVolverAlMenuPrincipal
            // 
            btnVolverAlMenuPrincipal.Location = new Point(499, 409);
            btnVolverAlMenuPrincipal.Name = "btnVolverAlMenuPrincipal";
            btnVolverAlMenuPrincipal.Size = new Size(117, 29);
            btnVolverAlMenuPrincipal.TabIndex = 6;
            btnVolverAlMenuPrincipal.Text = "Volver al Menu Principal";
            btnVolverAlMenuPrincipal.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(649, 409);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(102, 29);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(376, 409);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // lblNotificacionesGerencia
            // 
            lblNotificacionesGerencia.AutoSize = true;
            lblNotificacionesGerencia.Location = new Point(315, 23);
            lblNotificacionesGerencia.Name = "lblNotificacionesGerencia";
            lblNotificacionesGerencia.Size = new Size(166, 20);
            lblNotificacionesGerencia.TabIndex = 9;
            lblNotificacionesGerencia.Text = "Notificaciones Gerencia";
            // 
            // btnAlertasStockInsuficiemte
            // 
            btnAlertasStockInsuficiemte.Location = new Point(499, 19);
            btnAlertasStockInsuficiemte.Name = "btnAlertasStockInsuficiemte";
            btnAlertasStockInsuficiemte.Size = new Size(213, 29);
            btnAlertasStockInsuficiemte.TabIndex = 10;
            btnAlertasStockInsuficiemte.Text = "Alertas Stock Insuficiente";
            btnAlertasStockInsuficiemte.UseVisualStyleBackColor = true;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(25, 257);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(125, 27);
            txtDescripcion.TabIndex = 11;
            txtDescripcion.Text = "Descripción";
            // 
            // FormDeposito
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDescripcion);
            Controls.Add(btnAlertasStockInsuficiemte);
            Controls.Add(lblNotificacionesGerencia);
            Controls.Add(btnActualizar);
            Controls.Add(btnCancelar);
            Controls.Add(btnVolverAlMenuPrincipal);
            Controls.Add(dgvInventario);
            Controls.Add(btnQuitar);
            Controls.Add(btnIngresarStock);
            Controls.Add(nudCantidad);
            Controls.Add(cmbProducto);
            Controls.Add(lblGestionDeStock);
            Name = "FormDeposito";
            Text = "FormDeposito";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvInventario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGestionDeStock;
        private ComboBox cmbProducto;
        private NumericUpDown nudCantidad;
        private Button btnIngresarStock;
        private Button btnQuitar;
        private DataGridView dgvInventario;
        private Button btnVolverAlMenuPrincipal;
        private Button btnCancelar;
        private Button btnActualizar;
        private Label lblNotificacionesGerencia;
        private Button btnAlertasStockInsuficiemte;
        private TextBox txtDescripcion;
    }
}