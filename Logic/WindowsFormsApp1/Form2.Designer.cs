namespace WindowsFormsApp1
{
    partial class Form2
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">true, если управляемый ресурс должен быть удален; иначе false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewDishes = new System.Windows.Forms.DataGridView();
            this.txtDishId = new System.Windows.Forms.TextBox();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.btnFindById = new System.Windows.Forms.Button();
            this.btnByCategory = new System.Windows.Forms.Button();
            this.btnByCountry = new System.Windows.Forms.Button();
            this.btnByWeight = new System.Windows.Forms.Button();
            this.btnUpdateDish = new System.Windows.Forms.Button();
            this.btnDeleteDish = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDishes)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewDishes
            // 
            this.dataGridViewDishes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDishes.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewDishes.Name = "dataGridViewDishes";
            this.dataGridViewDishes.RowHeadersWidth = 51;
            this.dataGridViewDishes.Size = new System.Drawing.Size(628, 300);
            this.dataGridViewDishes.TabIndex = 0;
            // 
            // txtDishId
            // 
            this.txtDishId.Location = new System.Drawing.Point(4, 370);
            this.txtDishId.Name = "txtDishId";
            this.txtDishId.Size = new System.Drawing.Size(100, 22);
            this.txtDishId.TabIndex = 1;
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(98, 330);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(100, 23);
            this.btnShowAll.TabIndex = 2;
            this.btnShowAll.Text = "Показать все";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnAddDish
            // 
            this.btnAddDish.Location = new System.Drawing.Point(220, 330);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(100, 23);
            this.btnAddDish.TabIndex = 3;
            this.btnAddDish.Text = "Добавить";
            this.btnAddDish.UseVisualStyleBackColor = true;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // btnFindById
            // 
            this.btnFindById.Location = new System.Drawing.Point(344, 330);
            this.btnFindById.Name = "btnFindById";
            this.btnFindById.Size = new System.Drawing.Size(100, 23);
            this.btnFindById.TabIndex = 4;
            this.btnFindById.Text = "Найти по ID";
            this.btnFindById.UseVisualStyleBackColor = true;
            this.btnFindById.Click += new System.EventHandler(this.btnFindById_Click);
            // 
            // btnByCategory
            // 
            this.btnByCategory.Location = new System.Drawing.Point(472, 330);
            this.btnByCategory.Name = "btnByCategory";
            this.btnByCategory.Size = new System.Drawing.Size(170, 23);
            this.btnByCategory.TabIndex = 5;
            this.btnByCategory.Text = "Фильтр по категории";
            this.btnByCategory.UseVisualStyleBackColor = true;
            this.btnByCategory.Click += new System.EventHandler(this.btnByCategory_Click);
            // 
            // btnByCountry
            // 
            this.btnByCountry.Location = new System.Drawing.Point(110, 370);
            this.btnByCountry.Name = "btnByCountry";
            this.btnByCountry.Size = new System.Drawing.Size(120, 23);
            this.btnByCountry.TabIndex = 6;
            this.btnByCountry.Text = "Фильтр по стране";
            this.btnByCountry.UseVisualStyleBackColor = true;
            this.btnByCountry.Click += new System.EventHandler(this.btnByCountry_Click);
            // 
            // btnByWeight
            // 
            this.btnByWeight.Location = new System.Drawing.Point(244, 370);
            this.btnByWeight.Name = "btnByWeight";
            this.btnByWeight.Size = new System.Drawing.Size(120, 23);
            this.btnByWeight.TabIndex = 7;
            this.btnByWeight.Text = "Фильтр по весу";
            this.btnByWeight.UseVisualStyleBackColor = true;
            this.btnByWeight.Click += new System.EventHandler(this.btnByWeight_Click);
            // 
            // btnUpdateDish
            // 
            this.btnUpdateDish.Location = new System.Drawing.Point(377, 370);
            this.btnUpdateDish.Name = "btnUpdateDish";
            this.btnUpdateDish.Size = new System.Drawing.Size(120, 23);
            this.btnUpdateDish.TabIndex = 8;
            this.btnUpdateDish.Text = "Обновить";
            this.btnUpdateDish.UseVisualStyleBackColor = true;
            this.btnUpdateDish.Click += new System.EventHandler(this.btnUpdateDish_Click);
            // 
            // btnDeleteDish
            // 
            this.btnDeleteDish.Location = new System.Drawing.Point(520, 370);
            this.btnDeleteDish.Name = "btnDeleteDish";
            this.btnDeleteDish.Size = new System.Drawing.Size(120, 23);
            this.btnDeleteDish.TabIndex = 9;
            this.btnDeleteDish.Text = "Удалить";
            this.btnDeleteDish.UseVisualStyleBackColor = true;
            this.btnDeleteDish.Click += new System.EventHandler(this.btnDeleteDish_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(1, 352);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "Введите ID:";
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(659, 420);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDeleteDish);
            this.Controls.Add(this.btnUpdateDish);
            this.Controls.Add(this.btnByWeight);
            this.Controls.Add(this.btnByCountry);
            this.Controls.Add(this.btnByCategory);
            this.Controls.Add(this.btnFindById);
            this.Controls.Add(this.btnAddDish);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.txtDishId);
            this.Controls.Add(this.dataGridViewDishes);
            this.Name = "Form2";
            this.Text = "Меню ресторана";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDishes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewDishes;
        private System.Windows.Forms.TextBox txtDishId;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnAddDish;
        private System.Windows.Forms.Button btnFindById;
        private System.Windows.Forms.Button btnByCategory;
        private System.Windows.Forms.Button btnByCountry;
        private System.Windows.Forms.Button btnByWeight;
        private System.Windows.Forms.Button btnUpdateDish;
        private System.Windows.Forms.Button btnDeleteDish;
        private System.Windows.Forms.Label label1;
    }
}
