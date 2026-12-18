namespace WinFormsView
{
    partial class MainForm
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
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnEditProduct = new System.Windows.Forms.Button();
            this.btnDeleteProduct = new System.Windows.Forms.Button();
            this.btnAddEaten = new System.Windows.Forms.Button();
            this.btnRemoveEaten = new System.Windows.Forms.Button();
            this.btnNewDay = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.dgvEaten = new System.Windows.Forms.DataGridView();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btn_ResetProfile = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEaten)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Location = new System.Drawing.Point(33, 170);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(153, 23);
            this.btnAddProduct.TabIndex = 1;
            this.btnAddProduct.Text = "Добавить продукт";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnEditProduct
            // 
            this.btnEditProduct.Location = new System.Drawing.Point(215, 170);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(153, 23);
            this.btnEditProduct.TabIndex = 2;
            this.btnEditProduct.Text = "Редактировать продукт";
            this.btnEditProduct.UseVisualStyleBackColor = true;
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);
            // 
            // btnDeleteProduct
            // 
            this.btnDeleteProduct.Location = new System.Drawing.Point(406, 170);
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Size = new System.Drawing.Size(153, 23);
            this.btnDeleteProduct.TabIndex = 3;
            this.btnDeleteProduct.Text = "Удалить продукт";
            this.btnDeleteProduct.UseVisualStyleBackColor = true;
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);
            // 
            // btnAddEaten
            // 
            this.btnAddEaten.Location = new System.Drawing.Point(33, 336);
            this.btnAddEaten.Name = "btnAddEaten";
            this.btnAddEaten.Size = new System.Drawing.Size(153, 23);
            this.btnAddEaten.TabIndex = 4;
            this.btnAddEaten.Text = "Добавить съеденное";
            this.btnAddEaten.UseVisualStyleBackColor = true;
            this.btnAddEaten.Click += new System.EventHandler(this.btnAddEaten_Click);
            // 
            // btnRemoveEaten
            // 
            this.btnRemoveEaten.Location = new System.Drawing.Point(215, 336);
            this.btnRemoveEaten.Name = "btnRemoveEaten";
            this.btnRemoveEaten.Size = new System.Drawing.Size(153, 23);
            this.btnRemoveEaten.TabIndex = 5;
            this.btnRemoveEaten.Text = "Удалить съеденное";
            this.btnRemoveEaten.UseVisualStyleBackColor = true;
            this.btnRemoveEaten.Click += new System.EventHandler(this.btnRemoveEaten_Click);
            // 
            // btnNewDay
            // 
            this.btnNewDay.Location = new System.Drawing.Point(33, 415);
            this.btnNewDay.Name = "btnNewDay";
            this.btnNewDay.Size = new System.Drawing.Size(153, 23);
            this.btnNewDay.TabIndex = 6;
            this.btnNewDay.Text = "Новый день";
            this.btnNewDay.UseVisualStyleBackColor = true;
            this.btnNewDay.Click += new System.EventHandler(this.btnNewDay_Click);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(25, 55);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(534, 93);
            this.dgvProducts.TabIndex = 7;
            // 
            // dgvEaten
            // 
            this.dgvEaten.AllowUserToAddRows = false;
            this.dgvEaten.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEaten.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEaten.Location = new System.Drawing.Point(25, 214);
            this.dgvEaten.MultiSelect = false;
            this.dgvEaten.Name = "dgvEaten";
            this.dgvEaten.ReadOnly = true;
            this.dgvEaten.RowHeadersWidth = 51;
            this.dgvEaten.RowTemplate.Height = 24;
            this.dgvEaten.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEaten.Size = new System.Drawing.Size(534, 93);
            this.dgvEaten.TabIndex = 8;
            // 
            // btnStats
            // 
            this.btnStats.Location = new System.Drawing.Point(406, 336);
            this.btnStats.Name = "btnStats";
            this.btnStats.Size = new System.Drawing.Size(153, 23);
            this.btnStats.TabIndex = 9;
            this.btnStats.Text = "Статистика";
            this.btnStats.UseVisualStyleBackColor = true;
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(406, 415);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(153, 23);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btn_ResetProfile
            // 
            this.btn_ResetProfile.Location = new System.Drawing.Point(215, 415);
            this.btn_ResetProfile.Name = "btn_ResetProfile";
            this.btn_ResetProfile.Size = new System.Drawing.Size(153, 23);
            this.btn_ResetProfile.TabIndex = 11;
            this.btn_ResetProfile.Text = "Новый профиль";
            this.btn_ResetProfile.UseVisualStyleBackColor = true;
            this.btn_ResetProfile.Click += new System.EventHandler(this.btn_ResetProfile_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(583, 450);
            this.Controls.Add(this.btn_ResetProfile);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.dgvEaten);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.btnNewDay);
            this.Controls.Add(this.btnRemoveEaten);
            this.Controls.Add(this.btnAddEaten);
            this.Controls.Add(this.btnDeleteProduct);
            this.Controls.Add(this.btnEditProduct);
            this.Controls.Add(this.btnAddProduct);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainForm";
            this.Text = "ProfileForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEaten)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnAddEaten;
        private System.Windows.Forms.Button btnRemoveEaten;
        private System.Windows.Forms.Button btnNewDay;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridView dgvEaten;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btn_ResetProfile;
    }
}