using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoekz
{
    public partial class CaptchaForm : Form
    {
        private string login;
        public CaptchaForm(string userLogin)
        {
            InitializeComponent();
            this.login = userLogin;
            Caprcha1.AllowDrop = true;
            Caprcha2.AllowDrop = true;
            Caprcha3.AllowDrop = true;
            Caprcha4.AllowDrop = true;
        }

        private void CheckPuzzle()
        {
            if (Caprcha1.Tag?.ToString() == "1" &&
                Caprcha2.Tag?.ToString() == "2" &&
                Caprcha3.Tag?.ToString() == "3" &&
                Caprcha4.Tag?.ToString() == "4")
            {
                MessageBox.Show("Каптча пройдена");

                using (var conn = Db.Get())
                {
                    conn.Open();
                    string query = $"UPDATE users SET captcha_attempts = 3 WHERE login='{this.login}'";
                    new MySqlCommand(query, conn).ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }


        private void PicSource_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox pic = sender as PictureBox;
            if (pic.Image != null)
            {
                DoDragDrop(pic, DragDropEffects.Move);
            }
        }

        private void PicCaptha_DrapEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void PicCaptcha_DragDrop(object sender, DragEventArgs e)
        {
            PictureBox Captcha = sender as PictureBox;
            PictureBox CorrCaptcha = (PictureBox)e.Data.GetData(typeof(PictureBox));

            Captcha.Image = CorrCaptcha.Image;
            Captcha.Tag = CorrCaptcha.Tag;

            CorrCaptcha.Image = null;

            CheckPuzzle();
        }
    }
}
