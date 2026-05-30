using MySql.Data.MySqlClient;
using System.Data;


namespace ekz13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DB db = DB.GetInstance();
            DataTable dataTable = new DataTable();
            MySqlDataAdapter adp = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand($"SELECT * FROM `user` WHERE login='{textBox1.Text}' AND password='{textBox2.Text}' AND role='1'", db.GetConnection());

            adp.SelectCommand = command;
            adp.Fill(dataTable);

            if (dataTable.Rows.Count == 1 )
            {
                AdminForm adm = new AdminForm();
                adm.Show();
            }
            else
            {
                MySqlCommand command1 = new MySqlCommand($"SELECT * FROM `user` WHERE login='{textBox1.Text}' AND password='{textBox2.Text}' AND role='2'", db.GetConnection());

                adp.SelectCommand = command1;
                adp.Fill(dataTable);

                if (dataTable.Rows.Count == 1)
                {
                    UserForm us = new UserForm();
                    us.Show();
                }
                else
                {
                    MySqlCommand command2 = new MySqlCommand($"SELECT * FROM `user` WHERE login='{textBox1.Text}' AND password='{textBox2.Text}' AND role='3'", db.GetConnection());

                    adp.SelectCommand = command2;
                    adp.Fill(dataTable);

                    if (dataTable.Rows.Count == 1)
                    {
                        ManagerForm managerForm = new ManagerForm();
                        managerForm.Show();
                    }
                }
            }
        }
    }
}
