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
    public partial class FormInfo_75_Nhat : Form
    {
        public FormInfo_75_Nhat(string url_75_Nhat,string title_75_Nhat, string pageSource_75_Nhat)
        {
            InitializeComponent();
            txtUrl_Info_75_Nhat.Text = url_75_Nhat;
            txtTitle_75_Nhat.Text=title_75_Nhat;
            rtbPageSource_75_Nhat.Text = pageSource_75_Nhat;
        }
    }
}
