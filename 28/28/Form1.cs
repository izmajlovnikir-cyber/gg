using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace _28
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void обПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа для работы с БД" , "ПО информацуия!");
        }

        private void deleteBTN_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Нужно выбрать одну строку!", "Внимание!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;


            if (dataGridView1.Rows[index].Cells[0].Value == null)
            {
                MessageBox.Show("Не все данные введены!", "Внимние!");
                return;
            }
            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
          

            string connectionString = "provider=Microsoft.Jet.OLEDB.4.0; Data Source=testDB.mdb";
            OleDbConnection myConnection = new OleDbConnection(connectionString);
            myConnection.Open();


            string query = $"DELETE FROM products WHERE ID = {id}";
            OleDbCommand command = new OleDbCommand(query, myConnection);

            if (command.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
            }
            else
            {
                MessageBox.Show("Данные удалены", "Отлично!!!");
            }
        }

        private void donBTN_Click(object sender, EventArgs e)
        {
            string connectionString = "provider=Microsoft.Jet.OLEDB.4.0; Data Source=testDB.mdb";
            OleDbConnection myConnection = new OleDbConnection(connectionString);
            myConnection.Open();

            string query = "SELECT * FROM products";
            OleDbCommand command = new OleDbCommand(query, myConnection);
            OleDbDataReader reader = command.ExecuteReader();

            if (reader.HasRows == false)
            {
                MessageBox.Show("Информация не найденая", "ОШИБКА!!!");
            }
            else
            {
                while (reader.Read()) 
                {
                    dataGridView1.Rows.Add(reader["ID"],
                        reader["name"],
                        reader["price"],
                        reader["quantity"]);
                }
            }

            reader.Close();
            myConnection.Close();
        }

        private void addBTN_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Нужно выбрать одну строку!", "Внимание!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;
            if (dataGridView1.Rows[index].Cells[0].Value == null ||
                dataGridView1.Rows[index].Cells[0].Value == null ||
                dataGridView1.Rows[index].Cells[0].Value == null ||
                dataGridView1.Rows[index].Cells[0].Value == null)
            {
                MessageBox.Show("Не все данные введены!", "Внимние!");
                return;
            }
            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
            string name = dataGridView1.Rows[index].Cells[1].Value.ToString();
            string price = dataGridView1.Rows[index].Cells[2].Value.ToString();
            string quantity = dataGridView1.Rows[index].Cells[3].Value.ToString();

            string connectionString = "provider=Microsoft.Jet.OLEDB.4.0; Data Source=testDB.mdb";
            OleDbConnection myConnection = new OleDbConnection(connectionString);
            myConnection.Open();


            string query = $"INSERT INTO products VALUES ('{id}' , '{name}' ,'{price}' ,'{quantity}')";
            OleDbCommand command = new OleDbCommand(query, myConnection);

            if (command.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
            }
            else
            {
                MessageBox.Show("Данные добавлены", "Отлично!!!");
            }
        }

        private void updtBTN_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 1)
            {
                MessageBox.Show("Нужно выбрать одну строку!", "Внимание!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;


            if (dataGridView1.Rows[index].Cells[0].Value == null ||
                dataGridView1.Rows[index].Cells[0].Value == null ||
                dataGridView1.Rows[index].Cells[0].Value == null ||
                dataGridView1.Rows[index].Cells[0].Value == null)
            {
                MessageBox.Show("Не все данные введены!", "Внимние!");
                return;
            }
            string id = dataGridView1.Rows[index].Cells[0].Value.ToString();
            string name = dataGridView1.Rows[index].Cells[1].Value.ToString();
            string price = dataGridView1.Rows[index].Cells[2].Value.ToString();
            string quantity = dataGridView1.Rows[index].Cells[3].Value.ToString();

            string connectionString = "provider=Microsoft.Jet.OLEDB.4.0; Data Source=testDB.mdb";
            OleDbConnection myConnection = new OleDbConnection(connectionString);
            myConnection.Open();


            string query = $"UPDATE products SET name = '{name}' , price = {price}, quantity = {quantity} WHERE ID = {id} ";
            OleDbCommand command = new OleDbCommand(query, myConnection);

            if (command.ExecuteNonQuery() != 1)
            {
                MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
            }
            else
            {
                MessageBox.Show("Данные обнавлены", "Отлично!!!");
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
