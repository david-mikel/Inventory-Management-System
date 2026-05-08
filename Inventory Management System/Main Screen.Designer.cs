namespace Inventory_Management_System
{
    partial class Main_Screen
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
            this.labelIMS = new System.Windows.Forms.Label();
            this.labelParts = new System.Windows.Forms.Label();
            this.buttonPartsSearch = new System.Windows.Forms.Button();
            this.textBoxPartsSearch = new System.Windows.Forms.TextBox();
            this.dataGridParts = new System.Windows.Forms.DataGridView();
            this.buttonPartsDelete = new System.Windows.Forms.Button();
            this.buttonPartsModify = new System.Windows.Forms.Button();
            this.buttonPartsAdd = new System.Windows.Forms.Button();
            this.buttonProductsAdd = new System.Windows.Forms.Button();
            this.buttonProductsModify = new System.Windows.Forms.Button();
            this.buttonProductsDelete = new System.Windows.Forms.Button();
            this.dataGridProducts = new System.Windows.Forms.DataGridView();
            this.textBoxProductsSearch = new System.Windows.Forms.TextBox();
            this.buttonProductSearch = new System.Windows.Forms.Button();
            this.labelProducts = new System.Windows.Forms.Label();
            this.buttonExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // labelIMS
            // 
            this.labelIMS.AutoSize = true;
            this.labelIMS.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelIMS.Location = new System.Drawing.Point(12, 9);
            this.labelIMS.Name = "labelIMS";
            this.labelIMS.Size = new System.Drawing.Size(268, 24);
            this.labelIMS.TabIndex = 0;
            this.labelIMS.Text = "Inventory Management System";
            // 
            // labelParts
            // 
            this.labelParts.AutoSize = true;
            this.labelParts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelParts.Location = new System.Drawing.Point(30, 86);
            this.labelParts.Name = "labelParts";
            this.labelParts.Size = new System.Drawing.Size(38, 16);
            this.labelParts.TabIndex = 1;
            this.labelParts.Text = "Parts";
            // 
            // buttonPartsSearch
            // 
            this.buttonPartsSearch.Location = new System.Drawing.Point(267, 70);
            this.buttonPartsSearch.Name = "buttonPartsSearch";
            this.buttonPartsSearch.Size = new System.Drawing.Size(57, 20);
            this.buttonPartsSearch.TabIndex = 2;
            this.buttonPartsSearch.Text = "Search";
            this.buttonPartsSearch.UseVisualStyleBackColor = true;
            this.buttonPartsSearch.Click += new System.EventHandler(this.buttonPartsSearch_Click);
            // 
            // textBoxPartsSearch
            // 
            this.textBoxPartsSearch.Location = new System.Drawing.Point(330, 71);
            this.textBoxPartsSearch.Name = "textBoxPartsSearch";
            this.textBoxPartsSearch.Size = new System.Drawing.Size(204, 20);
            this.textBoxPartsSearch.TabIndex = 3;
            this.textBoxPartsSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxPartsSearch_KeyDown);
            this.textBoxPartsSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxPartsSearch_KeyPress);
            // 
            // dataGridParts
            // 
            this.dataGridParts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridParts.Location = new System.Drawing.Point(33, 105);
            this.dataGridParts.Name = "dataGridParts";
            this.dataGridParts.RowHeadersVisible = false;
            this.dataGridParts.Size = new System.Drawing.Size(501, 238);
            this.dataGridParts.TabIndex = 4;
            // 
            // buttonPartsDelete
            // 
            this.buttonPartsDelete.Location = new System.Drawing.Point(470, 361);
            this.buttonPartsDelete.Name = "buttonPartsDelete";
            this.buttonPartsDelete.Size = new System.Drawing.Size(64, 32);
            this.buttonPartsDelete.TabIndex = 5;
            this.buttonPartsDelete.Text = "Delete";
            this.buttonPartsDelete.UseVisualStyleBackColor = true;
            this.buttonPartsDelete.Click += new System.EventHandler(this.buttonPartsDelete_Click);
            // 
            // buttonPartsModify
            // 
            this.buttonPartsModify.Location = new System.Drawing.Point(400, 361);
            this.buttonPartsModify.Name = "buttonPartsModify";
            this.buttonPartsModify.Size = new System.Drawing.Size(64, 32);
            this.buttonPartsModify.TabIndex = 6;
            this.buttonPartsModify.Text = "Modify";
            this.buttonPartsModify.UseVisualStyleBackColor = true;
            this.buttonPartsModify.Click += new System.EventHandler(this.buttonPartsModify_Click);
            // 
            // buttonPartsAdd
            // 
            this.buttonPartsAdd.Location = new System.Drawing.Point(330, 361);
            this.buttonPartsAdd.Name = "buttonPartsAdd";
            this.buttonPartsAdd.Size = new System.Drawing.Size(64, 32);
            this.buttonPartsAdd.TabIndex = 7;
            this.buttonPartsAdd.Text = "Add";
            this.buttonPartsAdd.UseVisualStyleBackColor = true;
            this.buttonPartsAdd.Click += new System.EventHandler(this.buttonPartsAdd_Click);
            // 
            // buttonProductsAdd
            // 
            this.buttonProductsAdd.Location = new System.Drawing.Point(845, 361);
            this.buttonProductsAdd.Name = "buttonProductsAdd";
            this.buttonProductsAdd.Size = new System.Drawing.Size(64, 32);
            this.buttonProductsAdd.TabIndex = 14;
            this.buttonProductsAdd.Text = "Add";
            this.buttonProductsAdd.UseVisualStyleBackColor = true;
            this.buttonProductsAdd.Click += new System.EventHandler(this.buttonProductsAdd_Click);
            // 
            // buttonProductsModify
            // 
            this.buttonProductsModify.Location = new System.Drawing.Point(915, 361);
            this.buttonProductsModify.Name = "buttonProductsModify";
            this.buttonProductsModify.Size = new System.Drawing.Size(64, 32);
            this.buttonProductsModify.TabIndex = 13;
            this.buttonProductsModify.Text = "Modify";
            this.buttonProductsModify.UseVisualStyleBackColor = true;
            this.buttonProductsModify.Click += new System.EventHandler(this.buttonProductsModify_Click);
            // 
            // buttonProductsDelete
            // 
            this.buttonProductsDelete.Location = new System.Drawing.Point(985, 361);
            this.buttonProductsDelete.Name = "buttonProductsDelete";
            this.buttonProductsDelete.Size = new System.Drawing.Size(64, 32);
            this.buttonProductsDelete.TabIndex = 12;
            this.buttonProductsDelete.Text = "Delete";
            this.buttonProductsDelete.UseVisualStyleBackColor = true;
            this.buttonProductsDelete.Click += new System.EventHandler(this.buttonProductsDelete_Click);
            // 
            // dataGridProducts
            // 
            this.dataGridProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridProducts.Location = new System.Drawing.Point(551, 105);
            this.dataGridProducts.Name = "dataGridProducts";
            this.dataGridProducts.RowHeadersVisible = false;
            this.dataGridProducts.Size = new System.Drawing.Size(501, 238);
            this.dataGridProducts.TabIndex = 11;
            // 
            // textBoxProductsSearch
            // 
            this.textBoxProductsSearch.Location = new System.Drawing.Point(845, 71);
            this.textBoxProductsSearch.Name = "textBoxProductsSearch";
            this.textBoxProductsSearch.Size = new System.Drawing.Size(204, 20);
            this.textBoxProductsSearch.TabIndex = 10;
            this.textBoxProductsSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxProductsSearch_KeyDown);
            this.textBoxProductsSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxProductsSearch_KeyPress);
            // 
            // buttonProductSearch
            // 
            this.buttonProductSearch.Location = new System.Drawing.Point(782, 70);
            this.buttonProductSearch.Name = "buttonProductSearch";
            this.buttonProductSearch.Size = new System.Drawing.Size(57, 20);
            this.buttonProductSearch.TabIndex = 9;
            this.buttonProductSearch.Text = "Search";
            this.buttonProductSearch.UseVisualStyleBackColor = true;
            this.buttonProductSearch.Click += new System.EventHandler(this.buttonProductSearch_Click);
            // 
            // labelProducts
            // 
            this.labelProducts.AutoSize = true;
            this.labelProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProducts.Location = new System.Drawing.Point(548, 86);
            this.labelProducts.Name = "labelProducts";
            this.labelProducts.Size = new System.Drawing.Size(60, 16);
            this.labelProducts.TabIndex = 8;
            this.labelProducts.Text = "Products";
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(984, 418);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(64, 32);
            this.buttonExit.TabIndex = 15;
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Main_Screen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 462);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonProductsAdd);
            this.Controls.Add(this.buttonProductsModify);
            this.Controls.Add(this.buttonProductsDelete);
            this.Controls.Add(this.dataGridProducts);
            this.Controls.Add(this.textBoxProductsSearch);
            this.Controls.Add(this.buttonProductSearch);
            this.Controls.Add(this.labelProducts);
            this.Controls.Add(this.buttonPartsAdd);
            this.Controls.Add(this.buttonPartsModify);
            this.Controls.Add(this.buttonPartsDelete);
            this.Controls.Add(this.dataGridParts);
            this.Controls.Add(this.textBoxPartsSearch);
            this.Controls.Add(this.buttonPartsSearch);
            this.Controls.Add(this.labelParts);
            this.Controls.Add(this.labelIMS);
            this.Name = "Main_Screen";
            this.Text = "Main Screen";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelIMS;
        private System.Windows.Forms.Label labelParts;
        private System.Windows.Forms.Button buttonPartsSearch;
        private System.Windows.Forms.TextBox textBoxPartsSearch;
        private System.Windows.Forms.DataGridView dataGridParts;
        private System.Windows.Forms.Button buttonPartsDelete;
        private System.Windows.Forms.Button buttonPartsModify;
        private System.Windows.Forms.Button buttonPartsAdd;
        private System.Windows.Forms.Button buttonProductsAdd;
        private System.Windows.Forms.Button buttonProductsModify;
        private System.Windows.Forms.Button buttonProductsDelete;
        private System.Windows.Forms.DataGridView dataGridProducts;
        private System.Windows.Forms.TextBox textBoxProductsSearch;
        private System.Windows.Forms.Button buttonProductSearch;
        private System.Windows.Forms.Label labelProducts;
        private System.Windows.Forms.Button buttonExit;
    }
}

