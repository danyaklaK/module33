namespace Obuvnaya
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.manufacturer_name = new System.Windows.Forms.Label();
            this.product_name = new System.Windows.Forms.Label();
            this.category_name = new System.Windows.Forms.Label();
            this.current_price = new System.Windows.Forms.Label();
            this.quantity = new System.Windows.Forms.Label();
            this.composition = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // manufacturer_name
            // 
            this.manufacturer_name.AutoSize = true;
            this.manufacturer_name.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.manufacturer_name.Location = new System.Drawing.Point(135, 12);
            this.manufacturer_name.Name = "manufacturer_name";
            this.manufacturer_name.Size = new System.Drawing.Size(74, 13);
            this.manufacturer_name.TabIndex = 1;
            this.manufacturer_name.Text = "Производство";
            // 
            // product_name
            // 
            this.product_name.AutoSize = true;
            this.product_name.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.product_name.Location = new System.Drawing.Point(135, 40);
            this.product_name.Name = "product_name";
            this.product_name.Size = new System.Drawing.Size(80, 13);
            this.product_name.TabIndex = 2;
            this.product_name.Text = "Наименование";
            // 
            // category_name
            // 
            this.category_name.AutoSize = true;
            this.category_name.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.category_name.Location = new System.Drawing.Point(135, 68);
            this.category_name.Name = "category_name";
            this.category_name.Size = new System.Drawing.Size(56, 13);
            this.category_name.TabIndex = 3;
            this.category_name.Text = "Категория";
            // 
            // current_price
            // 
            this.current_price.AutoSize = true;
            this.current_price.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.current_price.Location = new System.Drawing.Point(135, 99);
            this.current_price.Name = "current_price";
            this.current_price.Size = new System.Drawing.Size(32, 13);
            this.current_price.TabIndex = 4;
            this.current_price.Text = "Цена";
            // 
            // quantity
            // 
            this.quantity.AutoSize = true;
            this.quantity.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.quantity.Location = new System.Drawing.Point(12, 127);
            this.quantity.Name = "quantity";
            this.quantity.Size = new System.Drawing.Size(62, 13);
            this.quantity.TabIndex = 5;
            this.quantity.Text = "Количество";
            // 
            // composition
            // 
            this.composition.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.composition.Location = new System.Drawing.Point(12, 153);
            this.composition.Name = "composition";
            this.composition.Size = new System.Drawing.Size(615, 75);
            this.composition.TabIndex = 6;
            this.composition.Text = "Состав";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(615, 21);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 7;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(615, 61);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(121, 21);
            this.textBox1.TabIndex = 8;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(633, 90);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 30);
            this.button1.TabIndex = 9;
            this.button1.Text = "Заказать";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 84);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(633, 169);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 59);
            this.button2.TabIndex = 10;
            this.button2.Text = "Выход из заказа";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1275, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.composition);
            this.Controls.Add(this.quantity);
            this.Controls.Add(this.current_price);
            this.Controls.Add(this.category_name);
            this.Controls.Add(this.product_name);
            this.Controls.Add(this.manufacturer_name);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form3";
            this.Text = "Заказ";
            this.Load += new System.EventHandler(this.Form3_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label manufacturer_name;
        private System.Windows.Forms.Label product_name;
        private System.Windows.Forms.Label category_name;
        private System.Windows.Forms.Label current_price;
        private System.Windows.Forms.Label quantity;
        private System.Windows.Forms.Label composition;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}