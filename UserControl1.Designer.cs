namespace Obuvnaya
{
    partial class UserControl1
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.manufacturer_name = new System.Windows.Forms.Label();
            this.razdelenie = new System.Windows.Forms.Label();
            this.product_name = new System.Windows.Forms.Label();
            this.current_price = new System.Windows.Forms.Label();
            this.category_name = new System.Windows.Forms.Label();
            this.quantity = new System.Windows.Forms.Label();
            this.composition = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(15, 14);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(130, 118);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // manufacturer_name
            // 
            this.manufacturer_name.AutoSize = true;
            this.manufacturer_name.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.manufacturer_name.Location = new System.Drawing.Point(199, 14);
            this.manufacturer_name.Name = "manufacturer_name";
            this.manufacturer_name.Size = new System.Drawing.Size(74, 13);
            this.manufacturer_name.TabIndex = 1;
            this.manufacturer_name.Text = "Производство";
            // 
            // razdelenie
            // 
            this.razdelenie.AutoSize = true;
            this.razdelenie.BackColor = System.Drawing.Color.Transparent;
            this.razdelenie.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.razdelenie.Location = new System.Drawing.Point(399, 14);
            this.razdelenie.Name = "razdelenie";
            this.razdelenie.Size = new System.Drawing.Size(16, 19);
            this.razdelenie.TabIndex = 2;
            this.razdelenie.Text = "|";
            // 
            // product_name
            // 
            this.product_name.AutoSize = true;
            this.product_name.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.product_name.Location = new System.Drawing.Point(470, 14);
            this.product_name.Name = "product_name";
            this.product_name.Size = new System.Drawing.Size(80, 13);
            this.product_name.TabIndex = 3;
            this.product_name.Text = "Наименование";
            // 
            // current_price
            // 
            this.current_price.AutoSize = true;
            this.current_price.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.current_price.Location = new System.Drawing.Point(548, 86);
            this.current_price.Name = "current_price";
            this.current_price.Size = new System.Drawing.Size(32, 13);
            this.current_price.TabIndex = 4;
            this.current_price.Text = "Цена";
            // 
            // category_name
            // 
            this.category_name.AutoSize = true;
            this.category_name.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.category_name.Location = new System.Drawing.Point(151, 56);
            this.category_name.Name = "category_name";
            this.category_name.Size = new System.Drawing.Size(56, 13);
            this.category_name.TabIndex = 5;
            this.category_name.Text = "Категория";
            // 
            // quantity
            // 
            this.quantity.AutoSize = true;
            this.quantity.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.quantity.Location = new System.Drawing.Point(151, 86);
            this.quantity.Name = "quantity";
            this.quantity.Size = new System.Drawing.Size(62, 13);
            this.quantity.TabIndex = 6;
            this.quantity.Text = "Количество";
            // 
            // composition
            // 
            this.composition.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.composition.Location = new System.Drawing.Point(151, 116);
            this.composition.Name = "composition";
            this.composition.Size = new System.Drawing.Size(1297, 32);
            this.composition.TabIndex = 7;
            this.composition.Text = "Состав";
            this.composition.Click += new System.EventHandler(this.label7_Click);
            // 
            // UserControl1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(246)))), ((int)(((byte)(231)))));
            this.Controls.Add(this.composition);
            this.Controls.Add(this.quantity);
            this.Controls.Add(this.category_name);
            this.Controls.Add(this.current_price);
            this.Controls.Add(this.product_name);
            this.Controls.Add(this.razdelenie);
            this.Controls.Add(this.manufacturer_name);
            this.Controls.Add(this.pictureBox1);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(1451, 148);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label manufacturer_name;
        private System.Windows.Forms.Label razdelenie;
        private System.Windows.Forms.Label product_name;
        private System.Windows.Forms.Label current_price;
        private System.Windows.Forms.Label category_name;
        private System.Windows.Forms.Label quantity;
        private System.Windows.Forms.Label composition;
    }
}
