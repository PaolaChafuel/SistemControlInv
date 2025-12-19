using System;
using System.Windows.Forms;
using SistemaControlInv.Controllers;
using SistemaControlInv.Models;

namespace SistemaControlInv.Views
{
    public partial class FrmEntradas : Form
    {
        EntradaController controller = new EntradaController();

        public FrmEntradas()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Entrada e1 = new Entrada
            {
                ProductoId = int.Parse(txtProductoId.Text),
                Cantidad = int.Parse(txtCantidad.Text)
            };

            controller.RegistrarEntrada(e1);
            MessageBox.Show("Entrada registrada y stock actualizado");
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
