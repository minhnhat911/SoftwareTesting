using System;
using System.Drawing.Printing;
using System.Threading;
using System.Windows.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace SeleniumWebdriver
{
    public partial class FrmSelenium_75_Nhat : Form
    {
        private IWebDriver driver_75_Nhat;

        public FrmSelenium_75_Nhat()
        {
            InitializeComponent();
            // Tắt màn hình đen
            ChromeDriverService chrome_75_Nhat = ChromeDriverService.CreateDefaultService();
            chrome_75_Nhat.HideCommandPromptWindow = true;     
            driver_75_Nhat = new ChromeDriver(chrome_75_Nhat);
        }

        private void btnOpen_75_Nhat_Click(object sender, EventArgs e)
        {
            // Điều hướng trình duyệt 
            string url_75_Nhat = "https://www.google.com/";

            if (string.IsNullOrWhiteSpace(txtUrl_75_Nhat.Text))
            {
                driver_75_Nhat.Navigate().GoToUrl(url_75_Nhat);
            }
            else
            {
                driver_75_Nhat.Navigate().GoToUrl(txtUrl_75_Nhat.Text);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Đóng trình duyệt khi form bị đóng
            driver_75_Nhat.Quit();
            base.OnFormClosed(e);
        }

        private void btnInfo_75_Nhat_Click(object sender, EventArgs e)
        {
            string link_hientai_75_Nhat = driver_75_Nhat.Url;
            string urlTitle_75_Nhat = driver_75_Nhat.Title;
            string pageSource_75_Nhat = driver_75_Nhat.PageSource;

            FormInfo_75_Nhat infoForm = new FormInfo_75_Nhat(link_hientai_75_Nhat, urlTitle_75_Nhat, pageSource_75_Nhat);

            // Thiết lập form info hiển thị trong panel
            infoForm.TopLevel = false;
            infoForm.FormBorderStyle = FormBorderStyle.None;
            infoForm.Dock = DockStyle.Fill;
     
            panelMain_75_Nhat.Controls.Clear();
            panelMain_75_Nhat.Controls.Add(infoForm);
            infoForm.Show();
        }

        private void btnNavigate_75_Nhat_Click(object sender, EventArgs e)
        {
            FrmNavigation_75_Nhat navForm = new FrmNavigation_75_Nhat(driver_75_Nhat);

            navForm.TopLevel = false;
            navForm.FormBorderStyle = FormBorderStyle.None;
            navForm.Dock = DockStyle.Fill;

            panelMain_75_Nhat.Controls.Clear();
            panelMain_75_Nhat.Controls.Add(navForm);
            navForm.Show();
        }

        private void btnLogin_75_Nhat_Click(object sender, EventArgs e)
        {
            // Mở trang login
            driver_75_Nhat.Navigate().GoToUrl("https://opencart.abstracta.us/index.php?route=account/login");
            // Clear panel trước khi add form mới
            panelMain_75_Nhat.Controls.Clear();

            // Tạo thể hiện của form AutoFill
            AutoFill_75_Nhat autoFillForm = new AutoFill_75_Nhat(driver_75_Nhat);
            autoFillForm.TopLevel = false;
            autoFillForm.FormBorderStyle = FormBorderStyle.None;
            autoFillForm.Dock = DockStyle.Fill;
            panelMain_75_Nhat.Controls.Add(autoFillForm);
            autoFillForm.Show();                     
        }

        private void btnAutoFind_75_Nhat_Click(object sender, EventArgs e)
        {
            txtSearch_75_Nhat.Visible = true;
            btnFind_75_Nhat.Visible = true;
            panelMain_75_Nhat.Controls.Clear();
                       
        }

        private void btnFind_75_Nhat_Click(object sender, EventArgs e)
        {
            string search_75_Nhat = txtSearch_75_Nhat.Text;
            try
            {
                //Find By.XPath
                //*[@id="search"]/input
                driver_75_Nhat.FindElement(By.XPath("//*[@id=\"search\"]/input")).SendKeys(search_75_Nhat); 
                //Timf bang Cass
                driver_75_Nhat.FindElement(By.CssSelector("button.btn.btn-default.btn-lg")).Click();

            }
            catch (NoSuchElementException ex)
            {
                MessageBox.Show("Không tìm thấy phần tử trên trang web: " + ex.Message);
            }
        }

        private void btnUpload_75_Nhat_Click(object sender, EventArgs e)
        {
            driver_75_Nhat.Navigate().GoToUrl("https://demo.guru99.com/test/upload/");
            IWebElement fileInput = driver_75_Nhat.FindElement(By.Id("uploadfile_0"));
            driver_75_Nhat.FindElement(By.Id("submitbutton")).Click();
            
            fileInput.SendKeys(@"E:\avt2.jpg");

        }

        private void btnAlert_75_Nhat_Click(object sender, EventArgs e)
        {
            txtSearch_75_Nhat.Visible = true;
            driver_75_Nhat.Navigate().GoToUrl("https://demo.guru99.com/test/delete_customer.php");
            driver_75_Nhat.FindElement(By.Name("cusid")).SendKeys("53920");
            driver_75_Nhat.FindElement(By.Name("submit")).Submit();
            IAlert alert = driver_75_Nhat.SwitchTo().Alert();

            // Lấy và hiển thị thông báo từ Alert
            string alertMessage = alert.Text;
            txtSearch_75_Nhat.Text = alertMessage;

            Thread.Sleep(5000);

            // Chấp nhận Alert
            alert.Accept();

        }

        private void btnAlert_Cancel_75_Nhat_Click(object sender, EventArgs e)
        {
            txtSearch_75_Nhat.Visible = true;
            driver_75_Nhat.Navigate().GoToUrl("https://demo.guru99.com/test/delete_customer.php");
            driver_75_Nhat.FindElement(By.Name("cusid")).SendKeys("53920");
            driver_75_Nhat.FindElement(By.Name("submit")).Submit();
            IAlert alert = driver_75_Nhat.SwitchTo().Alert();

            // Lấy và hiển thị thông báo từ Alert
            string alertMessage = alert.Text;
            txtSearch_75_Nhat.Text = alertMessage;

            Thread.Sleep(5000);

            // Chấp nhận Alert
            alert.Dismiss();
        }        
    }
}
