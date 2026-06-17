using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoekz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var conn = Db.Get())
            {
                conn.Open();
                // Проверяем блокировку
                var cmdTry = new MySqlCommand("SELECT captcha_attempts FROM users Where login=@1", conn);
                cmdTry.Parameters.AddWithValue("@1", txtLogin.Text);
                var attempts = cmdTry.ExecuteScalar();

                if (attempts != null && Convert.ToInt32(attempts) <= 0)
                {
                    MessageBox.Show("Блокировка, решите капчу.");
                    CaptchaForm f = new CaptchaForm(txtLogin.Text);
                    f.ShowDialog();
                    return;
                }

                // Проверка входа
                var cmd = new MySqlCommand("SELECT role FROM users WHERE login=@1 AND password=@p", conn);
                cmd.Parameters.AddWithValue("@1", txtLogin.Text);
                cmd.Parameters.AddWithValue("@p", txtPass.Text);
                var role = cmd.ExecuteScalar();

                if (role != null)
                {
                    string userRole = role.ToString();
                    new MySqlCommand($"UPDATE users SET captcha_attempts=3 WHERE login='{txtLogin.Text}'", conn).ExecuteNonQuery();
                    MessageBox.Show("Успех Вы вошли в аккаунт; " + role.ToString());
                    MainForm main = new MainForm(userRole);
                    main.Show();
                    this.Hide();

                }else
                {
                    new MySqlCommand($"UPDATE users SET captcha_attempts=captcha_attempts-1 WHERE login='{txtLogin.Text}'", conn).ExecuteNonQuery();
                    MessageBox.Show("Неверные данные!");
                }
            }
        }
    }
}
