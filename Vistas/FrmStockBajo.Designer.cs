namespace SistemaControlInv.Views
{
    partial class FrmStockBajo
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvStockBajo;

        private void InitializeComponent()
        {
            dgvStockBajo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStockBajo).BeginInit();
            SuspendLayout();
            // 
            // dgvStockBajo
            // 
            dgvStockBajo.ColumnHeadersHeight = 34;
            dgvStockBajo.Dock = DockStyle.Fill;
            dgvStockBajo.Location = new Point(0, 0);
            dgvStockBajo.Name = "dgvStockBajo";
            dgvStockBajo.RowHeadersWidth = 62;
            dgvStockBajo.Size = new Size(684, 346);
            dgvStockBajo.TabIndex = 0;
            dgvStockBajo.CellContentClick += dgvStockBajo_CellContentClick;
            // 
            // FrmStockBajo
            // 
            ClientSize = new Size(684, 346);
            Controls.Add(dgvStockBajo);
            Name = "FrmStockBajo";
            Text = "Reporte de Stock Bajo";
            ((System.ComponentModel.ISupportInitialize)dgvStockBajo).EndInit();
            ResumeLayout(false);
        }
    }
}
