using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Obuvnaya
{
    public partial class Form3 : Form
    {
        string connection = "Server=XBOOK_16\\SQLEXPRESS;Database=Modulee;Integrated Security=True;TrustServerCertificate=True";
        private int currentProductId;
        private int currentUserId;

        public Form3(int productId, int userId)
        {
            InitializeComponent();
            currentProductId = productId;
            currentUserId = userId;
        }

        private void Form3_Load_1(object sender, EventArgs e)
        {
            LoadProductData();
            LoadSizes();
        }

        private void LoadProductData()
        {
            using (SqlConnection sqlConnection = new SqlConnection(connection))
            {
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
                WHERE products.product_id = @id";

                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.Parameters.AddWithValue("@id", currentProductId);
                SqlDataReader reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    manufacturer_name.Text = "Производство: " + reader["manufacturer_name"].ToString();
                    product_name.Text = "Наименование: " + reader["product_name"].ToString();
                    category_name.Text = "Категория: " + reader["category_name"].ToString();

                    decimal price = Convert.ToDecimal(reader["current_price"]);
                    if (reader["order_id"] == DBNull.Value)
                    {
                        price = price * 0.75m;
                    }
                    current_price.Text = "Цена со скидкой: " + price.ToString("F2") + " ₽";

                    composition.Text = "Состав: " + reader["composition"].ToString();

                    int qty = Convert.ToInt32(reader["available_quantity"]);
                    quantity.Text = "В наличии: " + qty.ToString() + " шт.";

                    string imgPath = System.IO.Path.Combine(Application.StartupPath, reader["image_file"].ToString());
                    if (System.IO.File.Exists(imgPath))
                        pictureBox1.Image = System.Drawing.Image.FromFile(imgPath);
                }
                reader.Close();
            }
        }

        private void LoadSizes()
        {
            using (SqlConnection sqlConnection = new SqlConnection(connection))
            {
                sqlConnection.Open();
                string query = "SELECT size_value FROM sizes";
                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);
                SqlDataReader reader = sqlCommand.ExecuteReader();

                comboBox1.Items.Clear();

                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["size_value"].ToString());
                }
                reader.Close();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите размер!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string quantityStr = textBox1.Text.Trim();

            if (quantityStr == "")
            {
                MessageBox.Show("Введите количество!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderQuantity;

            try
            {
                orderQuantity = Convert.ToInt32(quantityStr);
            }
            catch
            {
                MessageBox.Show("Введите корректное число!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (orderQuantity <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedSize = comboBox1.SelectedItem.ToString();

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connection))
                {
                    sqlConnection.Open();

                    string checkQuery = @"SELECT 
                                            stock_items.available_quantity, 
                                            products.current_price,
                                            order_items.order_id
                                          FROM products
                                          JOIN stock_items ON products.product_id = stock_items.product_id
                                          JOIN order_items ON products.product_id = order_items.product_id
                                          WHERE products.product_id = @id";

                    SqlCommand sqlCommand = new SqlCommand(checkQuery, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@id", currentProductId);
                    SqlDataReader reader = sqlCommand.ExecuteReader();

                    int availableQty = 0;
                    decimal price = 0;

                    if (reader.Read())
                    {
                        availableQty = Convert.ToInt32(reader["available_quantity"]);
                        price = Convert.ToDecimal(reader["current_price"]);


                        if (reader["order_id"] == DBNull.Value)
                        {
                            price = price * 0.75m;
                        }
                    }
                    reader.Close();

                    if (orderQuantity > availableQty)
                    {
                        MessageBox.Show($"На складе недостаточно товара! В наличии - {availableQty} шт",
                                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string message = $"Вы уверены, что хотите оформить заказ: {product_name.Text}, размер: {selectedSize} в количестве: {orderQuantity}?";
                    DialogResult result = MessageBox.Show(message, "Подтверждение заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.No)
                    {
                        return;
                    }

                    string insertOrder = "INSERT INTO orders (user_id, order_date) VALUES (@user_id, GETDATE())"; //вставляем заказ
                    sqlCommand = new SqlCommand(insertOrder, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@user_id", currentUserId);
                    sqlCommand.ExecuteNonQuery();


                    string getOrderId = "SELECT order_id FROM orders WHERE user_id = @user_id ORDER BY order_date DESC, order_id DESC"; //получаем id последнего заказа
                    sqlCommand = new SqlCommand(getOrderId, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@user_id", currentUserId);
                    int orderId = Convert.ToInt32(sqlCommand.ExecuteScalar());

                    string getSizeId = "SELECT size_id FROM sizes WHERE size_value = @size"; //получаем id размера
                    sqlCommand = new SqlCommand(getSizeId, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@size", selectedSize);
                    int sizeId = Convert.ToInt32(sqlCommand.ExecuteScalar());

                    string insertItem = @"INSERT INTO order_items (order_id, product_id, size_id, quantity, unit_price) 
                                          VALUES (@order_id, @product_id, @size_id, @quantity, @unit_price)";

                    sqlCommand = new SqlCommand(insertItem, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@order_id", orderId);
                    sqlCommand.Parameters.AddWithValue("@product_id", currentProductId);
                    sqlCommand.Parameters.AddWithValue("@size_id", sizeId);
                    sqlCommand.Parameters.AddWithValue("@quantity", orderQuantity);
                    sqlCommand.Parameters.AddWithValue("@unit_price", price);
                    sqlCommand.ExecuteNonQuery();

                    string updateStock = "UPDATE stock_items SET available_quantity = available_quantity - @qty WHERE product_id = @id"; //вычитаем кол-во из склада при оформлении заказа
                    sqlCommand = new SqlCommand(updateStock, sqlConnection);
                    sqlCommand.Parameters.AddWithValue("@qty", orderQuantity);
                    sqlCommand.Parameters.AddWithValue("@id", currentProductId);
                    sqlCommand.ExecuteNonQuery();
                }

                MessageBox.Show("Товар добавлен в заказ!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}