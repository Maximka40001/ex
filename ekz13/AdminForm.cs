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

namespace ekz13
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            DB db = DB.GetInstance();
            DataTable dataTable = new DataTable();
            MySqlDataAdapter adp = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand(@"
            SELECT
            o.`idorder`,
            o.`article`,
            ou.`fio` AS `user`,
            os.`name` AS `status`,
            o.`adress`,
            o.`date_order`,
            o.`date_delivery`,
            o.`compound`
            
            FROM `order` o
            LEFT JOIN `user` ou ON ou.iduser=o.user
            LEFT JOIN `status` os ON os.idstatus=o.status
            ", db.GetConnection());

            adp.SelectCommand = command;
            adp.Fill(dataTable);

            dataGridView1.DataSource = dataTable;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DB db = DB.GetInstance();
            DataGridViewRow dgv = dataGridView1.SelectedRows[0];
            int id = Convert.ToInt32(dgv.Cells["idorder"].Value);

            MySqlCommand command1 = new MySqlCommand($"DELETE FROM `order` WHERE (`idorder`='{id}')", db.GetConnection());

            command1.ExecuteNonQuery();



            MessageBox.Show("удалил");

            AdminForm_Load(sender, e);
        }
    }
}
