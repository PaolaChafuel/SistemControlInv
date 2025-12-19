using System;
using System.Windows.Forms;
using SistemaControlInv.Controllers;
using SistemaControlInv.Models;

namespace SistemaControlInv.Views
{
    public partial class FrmProductos : Form
    {
        ProductoController productoController = new ProductoController();
        ProveedorController proveedorController = new ProveedorController();

        private int productoIdSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();
            CargarProveedores();
            CargarProductos();
        }

        private void CargarProveedores()
        {
            cmbProveedor.DataSource = proveedorController.Listar();
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "ProveedorId";
            cmbProveedor.SelectedIndex = -1;
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = productoController.Listar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbProveedor.SelectedIndex == -1)
                {
                    MessageBox.Show("Seleccione un proveedor");
                    return;
                }

                Producto producto = new Producto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Stock = int.Parse(txtStock.Text),
                    StockMinimo = int.Parse(txtStockMin.Text),
                    ProveedorId = (int)cmbProveedor.SelectedValue
                };

                productoController.Crear(producto);
                CargarProductos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (productoIdSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto");
                return;
            }

            Producto producto = new Producto
            {
                ProductoId = productoIdSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Stock = int.Parse(txtStock.Text),
                StockMinimo = int.Parse(txtStockMin.Text),
                ProveedorId = (int)cmbProveedor.SelectedValue
            };

            productoController.Actualizar(producto);
            CargarProductos();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoIdSeleccionado == 0) return;

            productoController.Eliminar(productoIdSeleccionado);
            CargarProductos();
            Limpiar();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                productoIdSeleccionado = Convert.ToInt32(
                    dgvProductos.Rows[e.RowIndex].Cells["ProductoId"].Value
                );

                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
                txtStockMin.Text = dgvProductos.Rows[e.RowIndex].Cells["StockMinimo"].Value.ToString();
                cmbProveedor.SelectedValue = dgvProductos.Rows[e.RowIndex].Cells["ProveedorId"].Value;
            }
        }

        private void Limpiar()
        {
            productoIdSeleccionado = 0;
            txtNombre.Clear();
            txtStock.Clear();
            txtStockMin.Clear();
            cmbProveedor.SelectedIndex = -1;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
