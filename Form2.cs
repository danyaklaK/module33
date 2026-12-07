using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Obuvnaya
{
    public partial class Form2 : Form
    {
        string connection = "Server=XBOOK_16\\SQLEXPRESS;Database=Modulee;Integrated Security=True;TrustServerCertificate=True";
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text; // Получае введённый пользователем логин из текстового поля textBox
            if (login == "")
            {
                MessageBox.Show("Поле должно быть заполнено!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                //Создаём объект подключения к базе данных, передавая строку подключения (connection)
                SqlConnection sqlConnection = new SqlConnection(connection);
                // Открываем соединение с базой данных
                sqlConnection.Open();
                //Формируем SQL-запрос для поиска пользователя по логину и паролю
                // Используем параметризованный запрос (с @login и @password), чтобы защититься от SQL-инъекций
                string query = "SELECT * FROM users WHERE login = @login";
                //создаём команду для выполнения запроса, передавая сам запрос и открытое подключение
                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
                // Добавляем параметр @login в команду - значение берётся из переменной login
                sqlCommand.Parameters.AddWithValue("login", login);
                //Выполняем запрос и получаем объект SqlDataReader для чтения результатов
                SqlDataReader reader = sqlCommand.ExecuteReader();
                // Проверяем, есть ли хотя бы одна строка в результате
                if (reader.Read())
                {
                    MessageBox.Show("Успешный вход!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form1 form1 = new Form1(); // Создаём экземпляр формы Form2
                    form1.user_id = Convert.ToInt32(reader[0]);
                    form1.Show(); //Отображаем форму Form2
                    this.Hide(); //Скрываем текущую форму (форму входа)
                }
                else
                {
                    MessageBox.Show("Неправильный логин!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                sqlConnection.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Произошла ошибка, попробуйте ещё раз!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
