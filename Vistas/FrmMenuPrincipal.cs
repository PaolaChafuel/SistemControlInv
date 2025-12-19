using SistemaControlInv.Views;
using System;
using System.Windows.Forms;

namespace SistemaControlInv
{
    public partial class FrmMenuPrincipal : Form
    {
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FrmProductos frm = new FrmProductos();
            frm.ShowDialog();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            FrmProveedores frm = new FrmProveedores();
            frm.ShowDialog();
        }

        private void btnEntradas_Click(object sender, EventArgs e)
        {
            FrmEntradas frm = new FrmEntradas();
            frm.ShowDialog();
        }

        private void btnStockBajo_Click(object sender, EventArgs e)
        {
            FrmStockBajo frm = new FrmStockBajo();
            frm.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmMenuPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
