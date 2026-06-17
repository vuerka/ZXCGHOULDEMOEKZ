using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace demoekz
{
    public partial class MainForm : Form
    {
        private string _userRole;
        private MySqlDataAdapter _adapter;
        private DataTable _dt;
        public MainForm(string role)
        {
            InitializeComponent();
            this._userRole = role;
            if (_userRole != "Admin")
            {
                tabControl1.TabPages.Remove(tabUsers);
            }
        }

        private void LoadData(string sql, DataGridView dgv)
        {
            try
            {
                using (var conn = Db.Get())
                {
                    conn.Open();
                    _adapter = new MySqlDataAdapter(sql, conn);
                    new MySqlCommandBuilder(_adapter);
                    _dt = new DataTable();
                    _adapter.Fill(_dt);
                    dgv.DataSource = _dt;

                    // Проверка: если данных 0, выскочит сообщение
                    if (_dt.Rows.Count == 0) MessageBox.Show("База подключена, но в таблице 0 строк!");
                }
            }
            catch (Exception ex)
            {
                // Если что-то не так (пароль, имя таблицы), ты увидишь причину здесь
                MessageBox.Show("ОШИБКА БАЗЫ: " + ex.Message);
            }
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM products", dgvProducts);
        }

        private void tabControl1_SelectedIndexChanges(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab.Name == "tabCustomers") { LoadData("SELECT * FROM customers", dgvCustomers); }
            if (tabControl1.SelectedTab.Name == "tabProducts") { LoadData("SELECT * FROM products", dgvProducts); }
            if (tabControl1.SelectedTab.Name == "tabOrders") { LoadData("SELECT * FROM orders", dgvOrders); }
            if (tabControl1.SelectedTab.Name == "tabUsers") { LoadData("SELECT * FROM users", dgvUsers); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                _adapter.Update(_dt);
                MessageBox.Show("Данные сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault() is DataGridView currentGrid)
            {
                foreach (DataGridViewRow row in currentGrid.SelectedRows)
                {
                    currentGrid.Rows.Remove(row);
                }
                MessageBox.Show("Строка удалена, не забудьте сохранить изменения");
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm();
            string sql = @"SELECT c.name AS 'Заказчик', SUM(p.price * o.count) AS 'Сумма заказа' FROM orders o JOIN customers c ON o.customers_id = c.id JOIN products p ON o.products_id = p.id group by c.name;";

            LoadData(sql, rf.dataGridViewReport);
            rf.ShowDialog();
        }

        private void btnTestApi_Click(object sender, EventArgs e)
        {
            TestApi apiForm = new TestApi();
            apiForm.ShowDialog();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void MainForm_Load_1(object sender, EventArgs e)
        {
            LoadData("SELECT * FROM products", dgvProducts);
        }

       
    }
}

