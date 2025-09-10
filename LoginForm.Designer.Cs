namespace FerreteriaManosALaObra
{
    partial class LoginForm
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
            lblUsuario = new Label();
            lblContraseña = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            cmbRol = new ComboBox();
            cmbAdministrador = new ComboBox();
            cmbDeposito = new ComboBox();
            btnIngresar = new Button();
            cmbVendedor = new ComboBox();
            cmbGerente = new ComboBox();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(68, 55);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(59, 20);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario";
            lblUsuario.Click += label1_Click;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Location = new Point(54, 129);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(83, 20);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "Contraseña";
            lblContraseña.Click += label2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(34, 79);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(34, 152);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 4;
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(23, 209);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(151, 28);
            cmbRol.TabIndex = 6;
            cmbRol.Text = "Rol";
            // 
            // cmbAdministrador
            // 
            cmbAdministrador.FormattingEnabled = true;
            cmbAdministrador.Location = new Point(180, 209);
            cmbAdministrador.Name = "cmbAdministrador";
            cmbAdministrador.Size = new Size(160, 28);
            cmbAdministrador.TabIndex = 7;
            cmbAdministrador.Text = "Administrador";
            // 
            // cmbDeposito
            // 
            cmbDeposito.FormattingEnabled = true;
            cmbDeposito.Location = new Point(180, 243);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.Size = new Size(160, 28);
            cmbDeposito.TabIndex = 8;
            cmbDeposito.Text = "Deposito";
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(392, 384);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(94, 29);
            btnIngresar.TabIndex = 9;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            // 
            // cmbVendedor
            // 
            cmbVendedor.FormattingEnabled = true;
            cmbVendedor.Location = new Point(180, 277);
            cmbVendedor.Name = "cmbVendedor";
            cmbVendedor.Size = new Size(160, 28);
            cmbVendedor.TabIndex = 10;
            cmbVendedor.Text = "Vendedor";
            // 
            // cmbGerente
            // 
            cmbGerente.FormattingEnabled = true;
            cmbGerente.Location = new Point(180, 311);
            cmbGerente.Name = "cmbGerente";
            cmbGerente.Size = new Size(160, 28);
            cmbGerente.TabIndex = 11;
            cmbGerente.Text = "Gerente";
            cmbGerente.SelectedIndexChanged += cmbGerente_SelectedIndexChanged;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(573, 384);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(cmbGerente);
            Controls.Add(cmbVendedor);
            Controls.Add(btnIngresar);
            Controls.Add(cmbDeposito);
            Controls.Add(cmbAdministrador);
            Controls.Add(cmbRol);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lblContraseña);
            Controls.Add(lblUsuario);
            Name = "LoginForm";
            Text = "LoginForm";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private Label lblContraseña;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox cmbRol;
        private ComboBox cmbAdministrador;
        private ComboBox cmbDeposito;
        private Button btnIngresar;
        private ComboBox cmbVendedor;
        private ComboBox cmbGerente;
        private Button btnCancelar;
    }
}