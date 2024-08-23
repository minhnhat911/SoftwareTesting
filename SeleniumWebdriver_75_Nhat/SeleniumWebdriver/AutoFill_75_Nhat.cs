using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeleniumWebdriver
{
    public partial class AutoFill_75_Nhat : Form
    {
        private IWebDriver driver_75_Nhat;
        public AutoFill_75_Nhat(IWebDriver webDriver)
        {
            InitializeComponent();    
            this.driver_75_Nhat = webDriver;          
        }

        private void btnSend_75_Nhat_Click(object sender, EventArgs e)
        {
            // Mở trang login
            driver_75_Nhat.Navigate().GoToUrl("https://opencart.abstracta.us/index.php?route=account/login");
            // Lấy giá trị từ TextBox trong AutoFill Form
            string email = txtEmail_75_Nhat.Text.Trim();
            string password = txtPass_75_Nhat.Text;

            // Tìm các thành phần và nhập dữ liệu
            try
            {
                IWebElement email_75_Nhat = driver_75_Nhat.FindElement(By.Id("input-email"));
                email_75_Nhat.Clear();
                email_75_Nhat.SendKeys(email);

                IWebElement pass_75_Nhat = driver_75_Nhat.FindElement(By.Name("password"));
                pass_75_Nhat.Clear();
                pass_75_Nhat.SendKeys(password);

                IWebElement clickLogin_75_Nhat = driver_75_Nhat.FindElement(By.CssSelector("input[type='submit'][value='Login']")); //Css Selector
                clickLogin_75_Nhat.Click();
            }
            catch (NoSuchElementException ex)
            {
                MessageBox.Show("Không tìm thấy phần tử trên trang web: " + ex.Message);
            }
        }

        private void btnForgot_75_Nhat_Click(object sender, EventArgs e)
        {
            try
            {
                driver_75_Nhat.FindElement(By.LinkText("Forgotten Password")).Click(); //Linktext
            }
            catch (NoSuchElementException ex)
            {
                MessageBox.Show("Không tìm thấy phần tử trên trang web: " + ex.Message);
            }
           
        }
    }
}
