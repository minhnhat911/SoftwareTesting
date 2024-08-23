using CoffeeManagement.Supplier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeeManagement
{
    public partial class CoffeeShop : Form
    {
        public CoffeeShop()
        {
            InitializeComponent();
        }

        private void CoffeeShop_Load(object sender, EventArgs e)
        {
            this.Show();
            this.Enabled = false;
   
            Login login = new Login();
            DialogResult result = login.ShowDialog();
            string user;
            user = login.Username(); 

            if (result == DialogResult.OK)
            {
                this.Enabled = true;
                lblWelcome.Text = "Welcome " + user;
            }
            else
                Application.Exit();
        }

        private void Addform(Form form)
        {
            form.TopLevel = false;
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(form);

            form.Dock = DockStyle.Fill;
            form.FormBorderStyle = FormBorderStyle.None;

            form.Show();
        }
        private void btnSuppliew_Click(object sender, EventArgs e)
        {
            Addform(new FrmSupplier());
        }
    }
}
