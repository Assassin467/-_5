namespace WinFormsView
{
    partial class ProductEditForm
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
            this.lblName = new System.Windows.Forms.Label();
            this.lblProteins = new System.Windows.Forms.Label();
            this.lblFats = new System.Windows.Forms.Label();
            this.lblCarbs = new System.Windows.Forms.Label();
            this.lblCalories = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtProteins = new System.Windows.Forms.TextBox();
            this.txtFats = new System.Windows.Forms.TextBox();
            this.txtCarbs = new System.Windows.Forms.TextBox();
            this.txtCalories = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(32, 42);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(73, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Название";
            // 
            // lblProteins
            // 
            this.lblProteins.AutoSize = true;
            this.lblProteins.Location = new System.Drawing.Point(32, 86);
            this.lblProteins.Name = "lblProteins";
            this.lblProteins.Size = new System.Drawing.Size(107, 16);
            this.lblProteins.TabIndex = 1;
            this.lblProteins.Text = "Белки (на 100 г)";
            // 
            // lblFats
            // 
            this.lblFats.AutoSize = true;
            this.lblFats.Location = new System.Drawing.Point(32, 128);
            this.lblFats.Name = "lblFats";
            this.lblFats.Size = new System.Drawing.Size(105, 16);
            this.lblFats.TabIndex = 2;
            this.lblFats.Text = "Жиры (на 100 г)";
            // 
            // lblCarbs
            // 
            this.lblCarbs.AutoSize = true;
            this.lblCarbs.Location = new System.Drawing.Point(32, 174);
            this.lblCarbs.Name = "lblCarbs";
            this.lblCarbs.Size = new System.Drawing.Size(131, 16);
            this.lblCarbs.TabIndex = 3;
            this.lblCarbs.Text = "Углеводы (на 100 г)";
            // 
            // lblCalories
            // 
            this.lblCalories.AutoSize = true;
            this.lblCalories.Location = new System.Drawing.Point(32, 214);
            this.lblCalories.Name = "lblCalories";
            this.lblCalories.Size = new System.Drawing.Size(208, 16);
            this.lblCalories.TabIndex = 4;
            this.lblCalories.Text = "Калорийность (0 — рассчитать)";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(276, 42);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 22);
            this.txtName.TabIndex = 5;
            // 
            // txtProteins
            // 
            this.txtProteins.Location = new System.Drawing.Point(276, 83);
            this.txtProteins.Name = "txtProteins";
            this.txtProteins.Size = new System.Drawing.Size(100, 22);
            this.txtProteins.TabIndex = 6;
            // 
            // txtFats
            // 
            this.txtFats.Location = new System.Drawing.Point(276, 125);
            this.txtFats.Name = "txtFats";
            this.txtFats.Size = new System.Drawing.Size(100, 22);
            this.txtFats.TabIndex = 7;
            // 
            // txtCarbs
            // 
            this.txtCarbs.Location = new System.Drawing.Point(276, 174);
            this.txtCarbs.Name = "txtCarbs";
            this.txtCarbs.Size = new System.Drawing.Size(100, 22);
            this.txtCarbs.TabIndex = 8;
            // 
            // txtCalories
            // 
            this.txtCalories.Location = new System.Drawing.Point(276, 211);
            this.txtCalories.Name = "txtCalories";
            this.txtCalories.Size = new System.Drawing.Size(100, 22);
            this.txtCalories.TabIndex = 9;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(64, 276);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 10;
            this.btnOk.Text = "\tOK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(261, 276);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // ProductEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(424, 328);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtCalories);
            this.Controls.Add(this.txtCarbs);
            this.Controls.Add(this.txtFats);
            this.Controls.Add(this.txtProteins);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblCalories);
            this.Controls.Add(this.lblCarbs);
            this.Controls.Add(this.lblFats);
            this.Controls.Add(this.lblProteins);
            this.Controls.Add(this.lblName);
            this.Name = "ProductEditForm";
            this.Text = "EatenEditForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblProteins;
        private System.Windows.Forms.Label lblFats;
        private System.Windows.Forms.Label lblCarbs;
        private System.Windows.Forms.Label lblCalories;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtProteins;
        private System.Windows.Forms.TextBox txtFats;
        private System.Windows.Forms.TextBox txtCarbs;
        private System.Windows.Forms.TextBox txtCalories;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}