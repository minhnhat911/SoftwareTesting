using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BusinessLayer;

namespace CoffeeManagement.Supplier
{
    public partial class FrmSupplier : Form
    {
        public FrmSupplier()
        {
            InitializeComponent();
        }

        private void FrmSupplier_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }
        private void LoadSuppliers()
        {
            try
            {
                SupplierBL supplierBL = new SupplierBL();
                dgrSupplier_75_Nhat.DataSource = null; // Xóa source cũ
                dgrSupplier_75_Nhat.DataSource = supplierBL.GetSuppliers(); // Gán danh sách mới
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddSupplier_75_Nhat_Click(object sender, EventArgs e)
        {
            FrmAddSupplier_75_Nhat frmAdd = new FrmAddSupplier_75_Nhat();
            if (frmAdd.ShowDialog(this) == DialogResult.OK)
            {
                LoadSuppliers(); // Chỉ load lại khi thêm thành công
            }
        }

        private void btnDelete_75_Nhat_Click(object sender, EventArgs e)
        {
            if (dgrSupplier_75_Nhat.SelectedRows.Count > 0)
            {
                string id = dgrSupplier_75_Nhat.SelectedRows[0].Cells["id"].Value.ToString();

                DialogResult result = MessageBox.Show("Xác nhận xóa nhà cung cấp?", "Xóa", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    SupplierBL bl = new SupplierBL();
                    bl.DeleteSupplier(id);
                    LoadSuppliers();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnUpdate_75_Nhat_Click(object sender, EventArgs e)
        {
            if (dgrSupplier_75_Nhat.SelectedRows.Count > 0)
            {
                string id = dgrSupplier_75_Nhat.SelectedRows[0].Cells["id"].Value.ToString();
                string name = dgrSupplier_75_Nhat.SelectedRows[0].Cells["name"].Value.ToString();
                string address = dgrSupplier_75_Nhat.SelectedRows[0].Cells["address"].Value.ToString();

                FrmAddSupplier_75_Nhat frm = new FrmAddSupplier_75_Nhat();
                frm.LoadDataForEdit(id, name, address);
                if (frm.ShowDialog() == DialogResult.OK)
                    LoadSuppliers();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
