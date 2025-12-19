namespace SistemaControlInv.Views
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvProductos = new DataGridView();
            txtNombre = new TextBox();
            txtStock = new TextBox();
            txtStockMin = new TextBox();
            cmbProveedor = new ComboBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();

            dgvProductos.Location = new Point(12, 240);
            dgvProductos.Size = new Size(760, 300);
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.CellClick += dgvProductos_CellClick;

            label1.Text = "Nombre";
            label1.Location = new Point(12, 20);

            txtNombre.Location = new Point(130, 20);

            label2.Text = "Stock";
            label2.Location = new Point(12, 60);

            txtStock.Location = new Point(130, 60);

            label3.Text = "Stock Mínimo";
            label3.Location = new Point(12, 100);

            txtStockMin.Location = new Point(130, 100);

            label4.Text = "Proveedor";
            label4.Location = new Point(12, 140);

            cmbProveedor.Location = new Point(130, 140);
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(420, 20);
            btnGuardar.Click += btnGuardar_Click;

            btnActualizar.Text = "Actualizar";
            btnActualizar.Location = new Point(420, 60);
            btnActualizar.Click += btnActualizar_Click;

            btnEliminar.Text = "Eliminar";
            btnEliminar.Location = new Point(420, 100);
            btnEliminar.Click += btnEliminar_Click;

            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(420, 140);
            btnSalir.Click += btnSalir_Click;

            ClientSize = new Size(800, 560);
            Controls.Add(dgvProductos);
            Controls.Add(txtNombre);
            Controls.Add(txtStock);
            Controls.Add(txtStockMin);
            Controls.Add(cmbProveedor);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnSalir);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Text = "Gestión de Productos";

            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProductos;
        private TextBox txtNombre;
        private TextBox txtStock;
        private TextBox txtStockMin;
        private ComboBox cmbProveedor;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnSalir;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
