using System;
using System.Windows.Forms;
using SistemaControlInv.Controllers;
using SistemaControlInv.Models;

namespace SistemaControlInv.Views
{
    public partial class FrmProveedores : Form
    {
        private ProveedorController controller = new ProveedorController();
        private int proveedorIdSeleccionado = 0;

        public FrmProveedores()
        {
            InitializeComponent();
            CargarProveedores();
        }

        private void CargarProveedores()
        {
            dgvProveedores.DataSource = null;
            dgvProveedores.DataSource = controller.Listar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Proveedor proveedor = new Proveedor
                {
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                controller.Crear(proveedor);
                CargarProveedores();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (proveedorIdSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un proveedor");
                return;
            }

            Proveedor proveedor = new Proveedor
            {
                ProveedorId = proveedorIdSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            controller.Actualizar(proveedor);
            CargarProveedores();
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null) return;

            int id = Convert.ToInt32(
                dgvProveedores.CurrentRow.Cells["ProveedorId"].Value
            );

            controller.Eliminar(id);
            CargarProveedores();
            Limpiar();
        }

        private void dgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                proveedorIdSeleccionado = Convert.ToInt32(
                    dgvProveedores.Rows[e.RowIndex].Cells["ProveedorId"].Value
                );

                txtNombre.Text = dgvProveedores.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtTelefono.Text = dgvProveedores.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
                txtEmail.Text = dgvProveedores.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            }
        }

        private void Limpiar()
        {
            proveedorIdSeleccionado = 0;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
