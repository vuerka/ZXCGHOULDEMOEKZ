using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using System.Text.RegularExpressions;

namespace demoekz
{
    public partial class TestApi : Form
    {
        public TestApi()
        {
            InitializeComponent();
        }

        private async void btnGetApi_Click(object sender, EventArgs e)
        {
            HttpClient client = new HttpClient();
            string json = await client.GetStringAsync("http://localhost:4444/TransferSimulator/fullName");

            string name = json.Split('"')[3];
            label1.Text = name;
            label1.ForeColor = Regex.IsMatch(name, @"^[а-яА-ЯёЁ\s\-]+$") ? Color.Green : Color.Red;
        }
    }
}
