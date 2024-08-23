using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using BusinessLayer;
using TransferObject;

namespace CoffeeManagement
{
    public partial class Login : Form
    {
        private LoginBL loginBL;
        public string Username() 
        {
            return txtUsername.Text;
        }

        public Login()
        {
            InitializeComponent();
            loginBL = new LoginBL();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        } 

        private bool UserLogin(Account account)
        {
            try
            {
                return (loginBL.Login(account));
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
            return true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user, pass;
            user = txtUsername.Text.Trim();
            pass = txtPassword.Text;

            Account acc = new Account(user, pass);

            if (UserLogin(acc))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                DialogResult result = MessageBox.Show("Tài khoản hoặc mật khẩu sai", "Error Mesage", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
