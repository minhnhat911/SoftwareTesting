using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TransferObject;
using BusinessLayer;
using System.Data.SqlClient;

namespace CoffeeManagement.Supplier
{
    public partial class FrmAddSupplier_75_Nhat : Form
    {
        private bool isEdit = false;
        private string supplierIdBeingEdited = "";
        private SupplierBL supplierBL;

        public FrmAddSupplier_75_Nhat()
        {
            InitializeComponent();
            supplierBL = new SupplierBL();
        }

        public void LoadDataForEdit(string id, string name, string address)
        {
            isEdit = true;
            supplierIdBeingEdited = id;
            txtId_75_Nhat.Text = id;
            txtName_75_Nhat.Text = name;
            txtAddress_75_Nhat.Text = address;
            txtId_75_Nhat.Enabled = false;
        }

        private void btnSave_75_Nhat_Click(object sender, EventArgs e)
        {
            string id, name, address;
            id = txtId_75_Nhat.Text.Trim();
            name = txtName_75_Nhat.Text.Trim();
            address = txtAddress_75_Nhat.Text.Trim();

            TransferObject.Supplier supplier = new TransferObject.Supplier(id, name, address);

            if (isEdit)
                supplierBL.UpdateSupplier(supplier);
            else
                supplierBL.AddSupplier(supplier);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
