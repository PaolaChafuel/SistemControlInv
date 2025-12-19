namespace SistemaControlInv.Views
{
    partial class FrmEntradas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtProductoId;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Label lblCantidad;

        private void InitializeComponent()
        {
            txtProductoId = new TextBox();
            txtCantidad = new TextBox();
            btnRegistrar = new Button();
            lblProducto = new Label();
            lblCantidad = new Label();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // txtProductoId
            // 
            txtProductoId.Location = new Point(120, 20);
            txtProductoId.Name = "txtProductoId";
            txtProductoId.Size = new Size(149, 31);
            txtProductoId.TabIndex = 1;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(120, 60);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(149, 31);
            txtCantidad.TabIndex = 3;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(120, 100);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(116, 37);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar Entrada";
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblProducto
            // 
            lblProducto.Location = new Point(20, 20);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(100, 23);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "ID Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.Location = new Point(20, 60);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(100, 23);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Firebrick;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(418, 228);
            btnSalir.Margin = new Padding(4, 5, 4, 5);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(91, 40);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmEntradas
            // 
            ClientSize = new Size(507, 271);
            Controls.Add(btnSalir);
            Controls.Add(lblProducto);
            Controls.Add(txtProductoId);
            Controls.Add(lblCantidad);
            Controls.Add(txtCantidad);
            Controls.Add(btnRegistrar);
            Name = "FrmEntradas";
            Text = "Entradas de Inventario";
            ResumeLayout(false);
            PerformLayout();
        }
        private Button btnSalir;
    }
}

