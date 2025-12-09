using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

        }
        private void userNameField_Enter(object sender, EventArgs e)
        {

        }

        private void userNameField_Leave(object sender, EventArgs e)
        {

        }

        private void loginField_Enter(object sender, EventArgs e)
        {

            
        }

        private void loginField_Leave(object sender, EventArgs e)
        {
   
        }

        private void passField_Enter(object sender, EventArgs e)
        {

        }

        private void passField_Leave(object sender, EventArgs e)
        {

        }
        private void buttonRegister_Click(object sender, EventArgs e)
        {
            if (userNameField.Text == "Введите имя")
            {
                MessageBox.Show("Введите свое имя!");

                return;
            }
            if (passField.Text == "Введите ваш пароль")
            {
                MessageBox.Show("Придумайте пароль!");

                return;
            }
            if (loginField.Text == "Введите вашу почту")
            {
                MessageBox.Show("Введите свою почту!");

                return;
            }
            if (isUserExist())
                return;

            DB db = new DB();
            MySqlCommand command = new MySqlCommand("INSERT INTO `users` (`id`, `login`, `pass`, `name`) VALUES(NULL, @log, @pss, @ml)", db.GetConnection());

            command.Parameters.Add("@log", MySqlDbType.VarChar).Value = loginField.Text;
            command.Parameters.Add("@pss", MySqlDbType.VarChar).Value = passField.Text;
            command.Parameters.Add("@ml", MySqlDbType.VarChar).Value = userNameField.Text;

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Регистрация прошла успешно!");
            }
            else
                MessageBox.Show("Регистрация не прошла, проверьте данные!");

            db.closeConnection();




        }

        public Boolean isUserExist()
        {
            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` = @uL", db.GetConnection());
            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = loginField.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Такой логин уже существует");
                return true;

            }

            else
                return false;
        }
        private void label5_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 bronform = new Form1();
            bronform.Show();
        }

        private void registerLabel_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form1 loginform = new Form1();
            loginform.Show();
        }
    }
}
