namespace Inventory_Management_System
{
    partial class Add_Product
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
            this.labelAddProduct = new System.Windows.Forms.Label();
            this.labelID = new System.Windows.Forms.Label();
            this.textBoxID = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxInventory = new System.Windows.Forms.TextBox();
            this.labelInventory = new System.Windows.Forms.Label();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.textBoxMax = new System.Windows.Forms.TextBox();
            this.labelMax = new System.Windows.Forms.Label();
            this.textBoxMin = new System.Windows.Forms.TextBox();
            this.labelMin = new System.Windows.Forms.Label();
            this.dataGridParts = new System.Windows.Forms.DataGridView();
            this.labelAllCandidateParts = new System.Windows.Forms.Label();
            this.dataGridAssociatedParts = new System.Windows.Forms.DataGridView();
            this.labelAssociatedParts = new System.Windows.Forms.Label();
            this.textBoxProductSearch = new System.Windows.Forms.TextBox();
            this.buttonAddProductSearch = new System.Windows.Forms.Button();
            this.buttonAddProductAdd = new System.Windows.Forms.Button();
            this.buttonAddProductDelete = new System.Windows.Forms.Button();
            this.buttonAddProductCancel = new System.Windows.Forms.Button();
            this.buttonAddProductSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).BeginInit();
            this.SuspendLayout();
            // 
            // labelAddProduct
            // 
            this.labelAddProduct.AutoSize = true;
            this.labelAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddProduct.Location = new System.Drawing.Point(12, 9);
            this.labelAddProduct.Name = "labelAddProduct";
            this.labelAddProduct.Size = new System.Drawing.Size(115, 24);
            this.labelAddProduct.TabIndex = 0;
            this.labelAddProduct.Text = "Add Product";
            // 
            // labelID
            // 
            this.labelID.AutoSize = true;
            this.labelID.Location = new System.Drawing.Point(13, 128);
            this.labelID.Name = "labelID";
            this.labelID.Size = new System.Drawing.Size(18, 13);
            this.labelID.TabIndex = 1;
            this.labelID.Text = "ID";
            // 
            // textBoxID
            // 
            this.textBoxID.Location = new System.Drawing.Point(81, 125);
            this.textBoxID.Name = "textBoxID";
            this.textBoxID.Size = new System.Drawing.Size(136, 20);
            this.textBoxID.TabIndex = 2;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(81, 151);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(136, 20);
            this.textBoxName.TabIndex = 4;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(13, 154);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(35, 13);
            this.labelName.TabIndex = 3;
            this.labelName.Text = "Name";
            // 
            // textBoxInventory
            // 
            this.textBoxInventory.Location = new System.Drawing.Point(81, 177);
            this.textBoxInventory.Name = "textBoxInventory";
            this.textBoxInventory.Size = new System.Drawing.Size(136, 20);
            this.textBoxInventory.TabIndex = 6;
            this.textBoxInventory.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxInventory_KeyDown);
            this.textBoxInventory.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxInventory_KeyPress);
            // 
            // labelInventory
            // 
            this.labelInventory.AutoSize = true;
            this.labelInventory.Location = new System.Drawing.Point(13, 180);
            this.labelInventory.Name = "labelInventory";
            this.labelInventory.Size = new System.Drawing.Size(51, 13);
            this.labelInventory.TabIndex = 5;
            this.labelInventory.Text = "Inventory";
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(81, 203);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(136, 20);
            this.textBoxPrice.TabIndex = 8;
            this.textBoxPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxPrice_KeyDown);
            this.textBoxPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxPrice_KeyPress);
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(13, 206);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(31, 13);
            this.labelPrice.TabIndex = 7;
            this.labelPrice.Text = "Price";
            // 
            // textBoxMax
            // 
            this.textBoxMax.Location = new System.Drawing.Point(51, 229);
            this.textBoxMax.Name = "textBoxMax";
            this.textBoxMax.Size = new System.Drawing.Size(76, 20);
            this.textBoxMax.TabIndex = 10;
            this.textBoxMax.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxMax_KeyDown);
            this.textBoxMax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMax_KeyPress);
            // 
            // labelMax
            // 
            this.labelMax.AutoSize = true;
            this.labelMax.Location = new System.Drawing.Point(13, 232);
            this.labelMax.Name = "labelMax";
            this.labelMax.Size = new System.Drawing.Size(27, 13);
            this.labelMax.TabIndex = 9;
            this.labelMax.Text = "Max";
            // 
            // textBoxMin
            // 
            this.textBoxMin.Location = new System.Drawing.Point(197, 229);
            this.textBoxMin.Name = "textBoxMin";
            this.textBoxMin.Size = new System.Drawing.Size(76, 20);
            this.textBoxMin.TabIndex = 12;
            this.textBoxMin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxMin_KeyDown);
            this.textBoxMin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMin_KeyPress);
            // 
            // labelMin
            // 
            this.labelMin.AutoSize = true;
            this.labelMin.Location = new System.Drawing.Point(153, 232);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(24, 13);
            this.labelMin.TabIndex = 11;
            this.labelMin.Text = "Min";
            // 
            // dataGridParts
            // 
            this.dataGridParts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridParts.Location = new System.Drawing.Point(287, 57);
            this.dataGridParts.Name = "dataGridParts";
            this.dataGridParts.RowHeadersVisible = false;
            this.dataGridParts.Size = new System.Drawing.Size(501, 110);
            this.dataGridParts.TabIndex = 14;
            // 
            // labelAllCandidateParts
            // 
            this.labelAllCandidateParts.AutoSize = true;
            this.labelAllCandidateParts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAllCandidateParts.Location = new System.Drawing.Point(284, 38);
            this.labelAllCandidateParts.Name = "labelAllCandidateParts";
            this.labelAllCandidateParts.Size = new System.Drawing.Size(121, 16);
            this.labelAllCandidateParts.TabIndex = 13;
            this.labelAllCandidateParts.Text = "All Candidate Parts";
            // 
            // dataGridAssociatedParts
            // 
            this.dataGridAssociatedParts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridAssociatedParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAssociatedParts.Location = new System.Drawing.Point(287, 232);
            this.dataGridAssociatedParts.Name = "dataGridAssociatedParts";
            this.dataGridAssociatedParts.RowHeadersVisible = false;
            this.dataGridAssociatedParts.Size = new System.Drawing.Size(501, 110);
            this.dataGridAssociatedParts.TabIndex = 16;
            // 
            // labelAssociatedParts
            // 
            this.labelAssociatedParts.AutoSize = true;
            this.labelAssociatedParts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAssociatedParts.Location = new System.Drawing.Point(284, 213);
            this.labelAssociatedParts.Name = "labelAssociatedParts";
            this.labelAssociatedParts.Size = new System.Drawing.Size(206, 16);
            this.labelAssociatedParts.TabIndex = 15;
            this.labelAssociatedParts.Text = "Parts Associated with this Product";
            // 
            // textBoxProductSearch
            // 
            this.textBoxProductSearch.Location = new System.Drawing.Point(584, 34);
            this.textBoxProductSearch.Name = "textBoxProductSearch";
            this.textBoxProductSearch.Size = new System.Drawing.Size(204, 20);
            this.textBoxProductSearch.TabIndex = 18;
            this.textBoxProductSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxProductSearch_KeyDown);
            this.textBoxProductSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxProductSearch_KeyPress);
            // 
            // buttonAddProductSearch
            // 
            this.buttonAddProductSearch.Location = new System.Drawing.Point(521, 33);
            this.buttonAddProductSearch.Name = "buttonAddProductSearch";
            this.buttonAddProductSearch.Size = new System.Drawing.Size(57, 20);
            this.buttonAddProductSearch.TabIndex = 17;
            this.buttonAddProductSearch.Text = "Search";
            this.buttonAddProductSearch.UseVisualStyleBackColor = true;
            this.buttonAddProductSearch.Click += new System.EventHandler(this.buttonAddProductSearch_Click);
            // 
            // buttonAddProductAdd
            // 
            this.buttonAddProductAdd.Location = new System.Drawing.Point(705, 173);
            this.buttonAddProductAdd.Name = "buttonAddProductAdd";
            this.buttonAddProductAdd.Size = new System.Drawing.Size(64, 32);
            this.buttonAddProductAdd.TabIndex = 19;
            this.buttonAddProductAdd.Text = "Add";
            this.buttonAddProductAdd.UseVisualStyleBackColor = true;
            this.buttonAddProductAdd.Click += new System.EventHandler(this.buttonAddProductAdd_Click);
            // 
            // buttonAddProductDelete
            // 
            this.buttonAddProductDelete.Location = new System.Drawing.Point(705, 348);
            this.buttonAddProductDelete.Name = "buttonAddProductDelete";
            this.buttonAddProductDelete.Size = new System.Drawing.Size(64, 32);
            this.buttonAddProductDelete.TabIndex = 20;
            this.buttonAddProductDelete.Text = "Delete";
            this.buttonAddProductDelete.UseVisualStyleBackColor = true;
            this.buttonAddProductDelete.Click += new System.EventHandler(this.buttonAddProductDelete_Click);
            // 
            // buttonAddProductCancel
            // 
            this.buttonAddProductCancel.Location = new System.Drawing.Point(705, 395);
            this.buttonAddProductCancel.Name = "buttonAddProductCancel";
            this.buttonAddProductCancel.Size = new System.Drawing.Size(64, 32);
            this.buttonAddProductCancel.TabIndex = 21;
            this.buttonAddProductCancel.Text = "Cancel";
            this.buttonAddProductCancel.UseVisualStyleBackColor = true;
            this.buttonAddProductCancel.Click += new System.EventHandler(this.buttonAddProductCancel_Click);
            // 
            // buttonAddProductSave
            // 
            this.buttonAddProductSave.Location = new System.Drawing.Point(635, 395);
            this.buttonAddProductSave.Name = "buttonAddProductSave";
            this.buttonAddProductSave.Size = new System.Drawing.Size(64, 32);
            this.buttonAddProductSave.TabIndex = 22;
            this.buttonAddProductSave.Text = "Save";
            this.buttonAddProductSave.UseVisualStyleBackColor = true;
            this.buttonAddProductSave.Click += new System.EventHandler(this.buttonAddProductSave_Click);
            // 
            // Add_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 435);
            this.Controls.Add(this.buttonAddProductSave);
            this.Controls.Add(this.buttonAddProductCancel);
            this.Controls.Add(this.buttonAddProductDelete);
            this.Controls.Add(this.buttonAddProductAdd);
            this.Controls.Add(this.textBoxProductSearch);
            this.Controls.Add(this.buttonAddProductSearch);
            this.Controls.Add(this.dataGridAssociatedParts);
            this.Controls.Add(this.labelAssociatedParts);
            this.Controls.Add(this.dataGridParts);
            this.Controls.Add(this.labelAllCandidateParts);
            this.Controls.Add(this.textBoxMin);
            this.Controls.Add(this.labelMin);
            this.Controls.Add(this.textBoxMax);
            this.Controls.Add(this.labelMax);
            this.Controls.Add(this.textBoxPrice);
            this.Controls.Add(this.labelPrice);
            this.Controls.Add(this.textBoxInventory);
            this.Controls.Add(this.labelInventory);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.textBoxID);
            this.Controls.Add(this.labelID);
            this.Controls.Add(this.labelAddProduct);
            this.Name = "Add_Product";
            this.Text = "Product";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelAddProduct;
        private System.Windows.Forms.Label labelID;
        private System.Windows.Forms.TextBox textBoxID;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxInventory;
        private System.Windows.Forms.Label labelInventory;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.TextBox textBoxMax;
        private System.Windows.Forms.Label labelMax;
        private System.Windows.Forms.TextBox textBoxMin;
        private System.Windows.Forms.Label labelMin;
        private System.Windows.Forms.DataGridView dataGridParts;
        private System.Windows.Forms.Label labelAllCandidateParts;
        private System.Windows.Forms.DataGridView dataGridAssociatedParts;
        private System.Windows.Forms.Label labelAssociatedParts;
        private System.Windows.Forms.TextBox textBoxProductSearch;
        private System.Windows.Forms.Button buttonAddProductSearch;
        private System.Windows.Forms.Button buttonAddProductAdd;
        private System.Windows.Forms.Button buttonAddProductDelete;
        private System.Windows.Forms.Button buttonAddProductCancel;
        private System.Windows.Forms.Button buttonAddProductSave;
    }
}