using Obuvnaya;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Obuvnaya
{
    public partial class Form1 : Form
    {
        public int user_id;
        string connection = "Server=XBOOK_16\\SQLEXPRESS;Database=Modulee;Integrated Security=True;TrustServerCertificate=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connection))
            {
                sqlConnection.Open();

                string query1 = "SELECT * FROM users WHERE user_id = " + user_id;
                SqlCommand sqlCommand = new SqlCommand(query1, sqlConnection);
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    label1.Text = reader[1].ToString() + " " + reader[2].ToString() + " " + reader[3].ToString();
                }
                reader.Close();

                string query = @"SELECT
                    products.product_id,
                    manufacturers.manufacturer_name,
                    products.product_name,
                    categories.category_name,
                    stock_items.available_quantity,
                    products.composition,
                    products.current_price,
                    products.image_file,
                    order_items.order_id
                FROM products
                JOIN manufacturers ON products.manufacturer_id = manufacturers.manufacturer_id
                JOIN subcategories ON products.subcategory_id = subcategories.subcategory_id
                JOIN categories ON subcategories.category_id = categories.category_id
                JOIN stock_items ON products.product_id = stock_items.product_id
                JOIN order_items ON products.product_id = order_items.product_id";

                SqlCommand sqlCommandd = new SqlCommand(query, sqlConnection);
                SqlDataReader readerr = sqlCommandd.ExecuteReader();

                flowLayoutPanel1.Controls.Clear();

                string shownProducts = ",";

                while (readerr.Read())
                {
                    int productId = Convert.ToInt32(readerr["product_id"]);
                    if (shownProducts.Contains("," + productId + ","))
                    {
                        continue;
                    }
                    shownProducts += productId + ",";
                    UserControl1 card = new UserControl1();

                    decimal price = Convert.ToDecimal(readerr["current_price"]);


                    if (readerr["order_id"] == DBNull.Value)
                    {
                        price = price * 0.75m;
                    }

                    card.Card(
                        readerr["manufacturer_name"].ToString(),
                        readerr["product_name"].ToString(),
                        readerr["category_name"].ToString(),
                        Convert.ToInt32(readerr["available_quantity"]),
                        readerr["composition"].ToString(),
                        price,
                        readerr["image_file"].ToString(),
                        productId
                    );

                    card.ProductSelected += Card_ProductSelected;

                    flowLayoutPanel1.Controls.Add(card);
                }
                readerr.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connection);
            sqlConnection.Open();

            string query = @"SELECT
                products.product_id,
                manufacturers.manufacturer_name,
                products.product_name,
                categories.category_name,
                stock_items.available_quantity,
                products.composition,
                products.current_price,
                products.image_file,
                order_items.order_id
            FROM products
            JOIN manufacturers ON products.manufacturer_id = manufacturers.manufacturer_id
            JOIN subcategories ON products.subcategory_id = subcategories.subcategory_id
            JOIN categories ON subcategories.category_id = categories.category_id
            JOIN stock_items ON products.product_id = stock_items.product_id
            JOIN order_items ON products.product_id = order_items.product_id";

            if (comboBox1.SelectedIndex == 1)
                query += " ORDER BY products.current_price ASC";
            else if (comboBox1.SelectedIndex == 2)
                query += " ORDER BY products.current_price DESC";

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            flowLayoutPanel1.Controls.Clear();
            string shownProducts = ",";

            while (reader.Read())
            {
                int productId = Convert.ToInt32(reader["product_id"]);
                if (shownProducts.Contains("," + productId + ","))
                {
                    continue;
                }
                shownProducts += productId + ",";

                UserControl1 userControl = new UserControl1();
                decimal price = Convert.ToDecimal(reader["current_price"]);

                if (reader["order_id"] == DBNull.Value)
                {
                    price = price * 0.75m;
                }

                userControl.Card(
                    reader["manufacturer_name"].ToString(),
                    reader["product_name"].ToString(),
                    reader["category_name"].ToString(),
                    Convert.ToInt32(reader["available_quantity"]),
                    reader["composition"].ToString(),
                    price,
                    reader["image_file"].ToString(),
                    productId
                );

                userControl.ProductSelected += Card_ProductSelected;

                flowLayoutPanel1.Controls.Add(userControl);
            }
            reader.Close();
            sqlConnection.Close();
        }

        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(connection);
            sqlConnection.Open();

            string query = @"SELECT
                products.product_id,
                manufacturers.manufacturer_name,
                products.product_name,
                categories.category_name,
                stock_items.available_quantity,
                products.composition,
                products.current_price,
                products.image_file,
                order_items.order_id
            FROM products
            JOIN manufacturers ON products.manufacturer_id = manufacturers.manufacturer_id
            JOIN subcategories ON products.subcategory_id = subcategories.subcategory_id
            JOIN categories ON subcategories.category_id = categories.category_id
            JOIN stock_items ON products.product_id = stock_items.product_id
            JOIN order_items ON products.product_id = order_items.product_id";

            if (comboBox2.SelectedIndex == 1)
                query += " WHERE categories.category_name LIKE @category"; //LIKE оператор SQL для поиска по совпадению с шаблоном
            else if (comboBox2.SelectedIndex == 2)
                query += " WHERE categories.category_name LIKE @category";
            else if (comboBox2.SelectedIndex == 3)
                query += " WHERE categories.category_name LIKE @category";

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

            if (comboBox2.SelectedIndex == 1)
                sqlCommand.Parameters.AddWithValue("@category", "%Детская обувь%");
            else if (comboBox2.SelectedIndex == 2)
                sqlCommand.Parameters.AddWithValue("@category", "%Женская обувь%");
            else if (comboBox2.SelectedIndex == 3)
                sqlCommand.Parameters.AddWithValue("@category", "%Мужская обувь%");

            SqlDataReader reader = sqlCommand.ExecuteReader();

            flowLayoutPanel1.Controls.Clear();
            string shownProducts = ",";

            while (reader.Read())
            {
                int productId = Convert.ToInt32(reader["product_id"]);
                if (shownProducts.Contains("," + productId + ","))
                {
                    continue;
                }
                shownProducts += productId + ",";

                UserControl1 userControl = new UserControl1();
                decimal price = Convert.ToDecimal(reader["current_price"]);

                if (reader["order_id"] == DBNull.Value)
                {
                    price = price * 0.75m;
                }

                userControl.Card(
                    reader["manufacturer_name"].ToString(),
                    reader["product_name"].ToString(),
                    reader["category_name"].ToString(),
                    Convert.ToInt32(reader["available_quantity"]),
                    reader["composition"].ToString(),
                    price,
                    reader["image_file"].ToString(),
                    productId
                );

                userControl.ProductSelected += Card_ProductSelected;

                flowLayoutPanel1.Controls.Add(userControl);
            }
            reader.Close();
            sqlConnection.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim(); //удаление всех начальных и конечных символов
            SqlConnection sqlConnection = new SqlConnection(connection);
            sqlConnection.Open();

            string query = @"SELECT
                products.product_id,
                manufacturers.manufacturer_name,
                products.product_name,
                categories.category_name,
                stock_items.available_quantity,
                products.composition,
                products.current_price,
                products.image_file,
                order_items.order_id
            FROM products
            JOIN manufacturers ON products.manufacturer_id = manufacturers.manufacturer_id
            JOIN subcategories ON products.subcategory_id = subcategories.subcategory_id
            JOIN categories ON subcategories.category_id = categories.category_id
            JOIN stock_items ON products.product_id = stock_items.product_id
            JOIN order_items ON products.product_id = order_items.product_id
            WHERE products.product_name LIKE @search";

            string searchPattern = "%" + search + "%"; //обозначает любое кол-во любых символов

            SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@search", searchPattern);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            flowLayoutPanel1.Controls.Clear();
            string proverka = ",";

            while (reader.Read())
            {
                int productId = Convert.ToInt32(reader["product_id"]);
                if (proverka.Contains("," + productId + ","))
                {
                    continue;
                }
                proverka += productId + ",";

                UserControl1 userControl = new UserControl1();
                decimal price = Convert.ToDecimal(reader["current_price"]);

                if (reader["order_id"] == DBNull.Value)
                {
                    price = price * 0.75m;
                }

                userControl.Card(
                    reader["manufacturer_name"].ToString(),
                    reader["product_name"].ToString(),
                    reader["category_name"].ToString(),
                    Convert.ToInt32(reader["available_quantity"]),
                    reader["composition"].ToString(),
                    price,
                    reader["image_file"].ToString(),
                    productId
                );

                userControl.ProductSelected += Card_ProductSelected;

                flowLayoutPanel1.Controls.Add(userControl);
            }
            reader.Close();
            sqlConnection.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void Card_ProductSelected(object sender, EventArgs e)
        {
            UserControl1 selectedCard = (UserControl1)sender;
            Form3 form3 = new Form3(selectedCard.productId, user_id);
            form3.ShowDialog();
        }
    }
}