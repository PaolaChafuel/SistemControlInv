using System.Windows.Forms;
using SistemaControlInv.Controllers;

namespace SistemaControlInv.Views
{
    public partial class FrmStockBajo : Form
    {
        ProductoController controller = new ProductoController();

        public FrmStockBajo()
        {
            InitializeComponent();
            dgvStockBajo.DataSource = controller.ObtenerStockBajo();
        }

        private void dgvStockBajo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
