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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void buttonBron_Click(object sender, EventArgs e)
        {
            DB2 db = new DB2();
            MySqlCommand command = new MySqlCommand("INSERT INTO `users_bron` (`data`, `time`, `name`) VALUES(@log, @pss, @nam)", db.GetConnection());

            command.Parameters.Add("@log", MySqlDbType.VarChar).Value = DataField.Text;
            command.Parameters.Add("@pss", MySqlDbType.VarChar).Value = TimeField.Text;
            command.Parameters.Add("@nam", MySqlDbType.VarChar).Value = textBox1.Text;

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Бронь прошла успешно!");
            }
            else
                MessageBox.Show("Бронь не прошла, эта дата и время уже заняты!");

            db.closeConnection();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 bronform = new Form3();
            bronform.Show();
        }
    }
}
