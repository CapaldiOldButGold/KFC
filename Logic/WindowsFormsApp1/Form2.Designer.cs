namespace WindowsFormsApp1
{
    partial class Form2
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
            this.listBoxDishes = new System.Windows.Forms.ListBox();
            this.txtDishId = new System.Windows.Forms.TextBox();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnByWeight = new System.Windows.Forms.Button();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.btnUpdateDish = new System.Windows.Forms.Button();
            this.btnFindById = new System.Windows.Forms.Button();
            this.btnByCategory = new System.Windows.Forms.Button();
            this.btnDeleteDish = new System.Windows.Forms.Button();
            this.btnByCountry = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listBoxDishes
            // 
            this.listBoxDishes.FormattingEnabled = true;
            this.listBoxDishes.ItemHeight = 16;
            this.listBoxDishes.Location = new System.Drawing.Point(12, 12);
            this.listBoxDishes.Name = "listBoxDishes";
            this.listBoxDishes.Size = new System.Drawing.Size(352, 372);
            this.listBoxDishes.TabIndex = 0;
            this.listBoxDishes.SelectedIndexChanged += new System.EventHandler(this.listBoxDishes_SelectedIndexChanged);
            // 
            // txtDishId
            // 
            this.txtDishId.Location = new System.Drawing.Point(533, 23);
            this.txtDishId.Name = "txtDishId";
            this.txtDishId.Size = new System.Drawing.Size(51, 22);
            this.txtDishId.TabIndex = 1;
            this.txtDishId.TextChanged += new System.EventHandler(this.txtDishId_TextChanged);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(389, 86);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(156, 27);
            this.btnShowAll.TabIndex = 2;
            this.btnShowAll.Text = "показать все блюда";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnByWeight
            // 
            this.btnByWeight.Location = new System.Drawing.Point(598, 147);
            this.btnByWeight.Name = "btnByWeight";
            this.btnByWeight.Size = new System.Drawing.Size(154, 24);
            this.btnByWeight.TabIndex = 3;
            this.btnByWeight.Text = "поиск по весу";
            this.btnByWeight.UseVisualStyleBackColor = true;
            this.btnByWeight.Click += new System.EventHandler(this.btnByWeight_Click);
            // 
            // btnAddDish
            // 
            this.btnAddDish.Location = new System.Drawing.Point(389, 147);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(156, 24);
            this.btnAddDish.TabIndex = 4;
            this.btnAddDish.Text = "добавить блюдо";
            this.btnAddDish.UseVisualStyleBackColor = true;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // btnUpdateDish
            // 
            this.btnUpdateDish.Location = new System.Drawing.Point(598, 201);
            this.btnUpdateDish.Name = "btnUpdateDish";
            this.btnUpdateDish.Size = new System.Drawing.Size(154, 27);
            this.btnUpdateDish.TabIndex = 5;
            this.btnUpdateDish.Text = "редактировать блюдо";
            this.btnUpdateDish.UseVisualStyleBackColor = true;
            this.btnUpdateDish.Click += new System.EventHandler(this.btnUpdateDish_Click);
            // 
            // btnFindById
            // 
            this.btnFindById.Location = new System.Drawing.Point(389, 201);
            this.btnFindById.Name = "btnFindById";
            this.btnFindById.Size = new System.Drawing.Size(156, 27);
            this.btnFindById.TabIndex = 6;
            this.btnFindById.Text = "Найти по id";
            this.btnFindById.UseVisualStyleBackColor = true;
            this.btnFindById.Click += new System.EventHandler(this.btnFindById_Click);
            // 
            // btnByCategory
            // 
            this.btnByCategory.Location = new System.Drawing.Point(389, 262);
            this.btnByCategory.Name = "btnByCategory";
            this.btnByCategory.Size = new System.Drawing.Size(156, 29);
            this.btnByCategory.TabIndex = 7;
            this.btnByCategory.Text = "поиск по категории";
            this.btnByCategory.UseVisualStyleBackColor = true;
            this.btnByCategory.Click += new System.EventHandler(this.btnByCategory_Click);
            // 
            // btnDeleteDish
            // 
            this.btnDeleteDish.Location = new System.Drawing.Point(598, 262);
            this.btnDeleteDish.Name = "btnDeleteDish";
            this.btnDeleteDish.Size = new System.Drawing.Size(154, 29);
            this.btnDeleteDish.TabIndex = 8;
            this.btnDeleteDish.Text = "удалить блюдо";
            this.btnDeleteDish.UseVisualStyleBackColor = true;
            this.btnDeleteDish.Click += new System.EventHandler(this.btnDeleteDish_Click);
            // 
            // btnByCountry
            // 
            this.btnByCountry.Location = new System.Drawing.Point(598, 86);
            this.btnByCountry.Name = "btnByCountry";
            this.btnByCountry.Size = new System.Drawing.Size(154, 27);
            this.btnByCountry.TabIndex = 9;
            this.btnByCountry.Text = "поиск по стране";
            this.btnByCountry.UseVisualStyleBackColor = true;
            this.btnByCountry.Click += new System.EventHandler(this.btnByCountry_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(386, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Введите id блюда";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 400);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnByCountry);
            this.Controls.Add(this.btnDeleteDish);
            this.Controls.Add(this.btnByCategory);
            this.Controls.Add(this.btnFindById);
            this.Controls.Add(this.btnUpdateDish);
            this.Controls.Add(this.btnAddDish);
            this.Controls.Add(this.btnByWeight);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.txtDishId);
            this.Controls.Add(this.listBoxDishes);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxDishes;
        private System.Windows.Forms.TextBox txtDishId;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnByWeight;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Button btnUpdateDish;
        private System.Windows.Forms.Button btnFindById;
        private System.Windows.Forms.Button btnByCategory;
        private System.Windows.Forms.Button btnDeleteDish;
        private System.Windows.Forms.Button btnByCountry;
        private System.Windows.Forms.Label label1;
    }
}