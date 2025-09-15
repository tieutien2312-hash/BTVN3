using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTVN3
{
    public partial class frmDatHang : Form
    {
        public frmDatHang()
        {
            InitializeComponent();
        }

        private void btnDH_Click(object sender, EventArgs e)
        {
            lblTTKH.Text = "Thông tin đặt hàng:\n" +
                $"Khách hàng: {txtKH.Text}\n" +
                $"Điện thoại: {txtSDT.Text}\n" +
                "Sản phẩm đặt mua:\n";
            foreach (ListViewItem item in lsvDSSP.SelectedItems)
            {
                lblTTKH.Text += $"- {item.Text}\n";
            }

            lblTTKH.Text += "Cách thanh toán: " + cbbTT.SelectedItem?.ToString();

        }
    }
}
