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
    public partial class FrmNavigation_75_Nhat : Form
    {
        private IWebDriver driver_75_Nhat;
        public FrmNavigation_75_Nhat(IWebDriver webDriver)
        {
            InitializeComponent();
            this.driver_75_Nhat = webDriver;
        }

        private void btnBack_75_Nhat_Click(object sender, EventArgs e)
        {
            driver_75_Nhat.Navigate().Back();
        }

        private void btnForward_75_Nhat_Click(object sender, EventArgs e)
        {
            driver_75_Nhat.Navigate().Forward();
        }

        private void btnRefresh_75_Nhat_Click(object sender, EventArgs e)
        {
            driver_75_Nhat.Navigate().Refresh();
        }
    }
}
