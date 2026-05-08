namespace Inventory_Management_System
{
    partial class Modify_Product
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
            this.buttonModifyProductSave = new System.Windows.Forms.Button();
            this.buttonModifyProductCancel = new System.Windows.Forms.Button();
            this.buttonModifyProductDelete = new System.Windows.Forms.Button();
            this.buttonModifyProductAdd = new System.Windows.Forms.Button();
            this.textBoxProductSearch = new System.Windows.Forms.TextBox();
            this.buttonModifyProductSearch = new System.Windows.Forms.Button();
            this.dataGridAssociatedParts = new System.Windows.Forms.DataGridView();
            this.labelAssociatedParts = new System.Windows.Forms.Label();
            this.dataGridParts = new System.Windows.Forms.DataGridView();
            this.labelAllCandidateParts = new System.Windows.Forms.Label();
            this.textBoxMin = new System.Windows.Forms.TextBox();
            this.labelMin = new System.Windows.Forms.Label();
            this.textBoxMax = new System.Windows.Forms.TextBox();
            this.labelMax = new System.Windows.Forms.Label();
            this.textBoxPrice = new System.Windows.Forms.TextBox();
            this.labelPrice = new System.Windows.Forms.Label();
            this.textBoxInventory = new System.Windows.Forms.TextBox();
            this.labelInventory = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxID = new System.Windows.Forms.TextBox();
            this.labelID = new System.Windows.Forms.Label();
            this.labelModifyProduct = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonModifyProductSave
            // 
            this.buttonModifyProductSave.Location = new System.Drawing.Point(635, 395);
            this.buttonModifyProductSave.Name = "buttonModifyProductSave";
            this.buttonModifyProductSave.Size = new System.Drawing.Size(64, 32);
            this.buttonModifyProductSave.TabIndex = 45;
            this.buttonModifyProductSave.Text = "Save";
            this.buttonModifyProductSave.UseVisualStyleBackColor = true;
            this.buttonModifyProductSave.Click += new System.EventHandler(this.buttonModifyProductSave_Click);
            // 
            // buttonModifyProductCancel
            // 
            this.buttonModifyProductCancel.Location = new System.Drawing.Point(705, 395);
            this.buttonModifyProductCancel.Name = "buttonModifyProductCancel";
            this.buttonModifyProductCancel.Size = new System.Drawing.Size(64, 32);
            this.buttonModifyProductCancel.TabIndex = 44;
            this.buttonModifyProductCancel.Text = "Cancel";
            this.buttonModifyProductCancel.UseVisualStyleBackColor = true;
            this.buttonModifyProductCancel.Click += new System.EventHandler(this.buttonModifyProductCancel_Click);
            // 
            // buttonModifyProductDelete
            // 
            this.buttonModifyProductDelete.Location = new System.Drawing.Point(705, 348);
            this.buttonModifyProductDelete.Name = "buttonModifyProductDelete";
            this.buttonModifyProductDelete.Size = new System.Drawing.Size(64, 32);
            this.buttonModifyProductDelete.TabIndex = 43;
            this.buttonModifyProductDelete.Text = "Delete";
            this.buttonModifyProductDelete.UseVisualStyleBackColor = true;
            this.buttonModifyProductDelete.Click += new System.EventHandler(this.buttonModifyProductDelete_Click);
            // 
            // buttonModifyProductAdd
            // 
            this.buttonModifyProductAdd.Location = new System.Drawing.Point(705, 173);
            this.buttonModifyProductAdd.Name = "buttonModifyProductAdd";
            this.buttonModifyProductAdd.Size = new System.Drawing.Size(64, 32);
            this.buttonModifyProductAdd.TabIndex = 42;
            this.buttonModifyProductAdd.Text = "Add";
            this.buttonModifyProductAdd.UseVisualStyleBackColor = true;
            this.buttonModifyProductAdd.Click += new System.EventHandler(this.buttonModifyProductAdd_Click);
            // 
            // textBoxProductSearch
            // 
            this.textBoxProductSearch.Location = new System.Drawing.Point(584, 34);
            this.textBoxProductSearch.Name = "textBoxProductSearch";
            this.textBoxProductSearch.Size = new System.Drawing.Size(204, 20);
            this.textBoxProductSearch.TabIndex = 41;
            this.textBoxProductSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxProductSearch_KeyDown);
            this.textBoxProductSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxProductSearch_KeyPress);
            // 
            // buttonModifyProductSearch
            // 
            this.buttonModifyProductSearch.Location = new System.Drawing.Point(521, 33);
            this.buttonModifyProductSearch.Name = "buttonModifyProductSearch";
            this.buttonModifyProductSearch.Size = new System.Drawing.Size(57, 20);
            this.buttonModifyProductSearch.TabIndex = 40;
            this.buttonModifyProductSearch.Text = "Search";
            this.buttonModifyProductSearch.UseVisualStyleBackColor = true;
            this.buttonModifyProductSearch.Click += new System.EventHandler(this.buttonModifyProductSearch_Click);
            // 
            // dataGridAssociatedParts
            // 
            this.dataGridAssociatedParts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridAssociatedParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridAssociatedParts.Location = new System.Drawing.Point(287, 232);
            this.dataGridAssociatedParts.Name = "dataGridAssociatedParts";
            this.dataGridAssociatedParts.RowHeadersVisible = false;
            this.dataGridAssociatedParts.Size = new System.Drawing.Size(501, 110);
            this.dataGridAssociatedParts.TabIndex = 39;
            // 
            // labelAssociatedParts
            // 
            this.labelAssociatedParts.AutoSize = true;
            this.labelAssociatedParts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAssociatedParts.Location = new System.Drawing.Point(284, 213);
            this.labelAssociatedParts.Name = "labelAssociatedParts";
            this.labelAssociatedParts.Size = new System.Drawing.Size(206, 16);
            this.labelAssociatedParts.TabIndex = 38;
            this.labelAssociatedParts.Text = "Parts Associated with this Product";
            // 
            // dataGridParts
            // 
            this.dataGridParts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridParts.Location = new System.Drawing.Point(287, 57);
            this.dataGridParts.Name = "dataGridParts";
            this.dataGridParts.RowHeadersVisible = false;
            this.dataGridParts.Size = new System.Drawing.Size(501, 110);
            this.dataGridParts.TabIndex = 37;
            // 
            // labelAllCandidateParts
            // 
            this.labelAllCandidateParts.AutoSize = true;
            this.labelAllCandidateParts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAllCandidateParts.Location = new System.Drawing.Point(284, 38);
            this.labelAllCandidateParts.Name = "labelAllCandidateParts";
            this.labelAllCandidateParts.Size = new System.Drawing.Size(121, 16);
            this.labelAllCandidateParts.TabIndex = 36;
            this.labelAllCandidateParts.Text = "All Candidate Parts";
            // 
            // textBoxMin
            // 
            this.textBoxMin.Location = new System.Drawing.Point(197, 229);
            this.textBoxMin.Name = "textBoxMin";
            this.textBoxMin.Size = new System.Drawing.Size(76, 20);
            this.textBoxMin.TabIndex = 35;
            this.textBoxMin.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxMin_KeyDown);
            this.textBoxMin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMin_KeyPress);
            // 
            // labelMin
            // 
            this.labelMin.AutoSize = true;
            this.labelMin.Location = new System.Drawing.Point(153, 232);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(24, 13);
            this.labelMin.TabIndex = 34;
            this.labelMin.Text = "Min";
            // 
            // textBoxMax
            // 
            this.textBoxMax.Location = new System.Drawing.Point(51, 229);
            this.textBoxMax.Name = "textBoxMax";
            this.textBoxMax.Size = new System.Drawing.Size(76, 20);
            this.textBoxMax.TabIndex = 33;
            this.textBoxMax.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxMax_KeyDown);
            this.textBoxMax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxMax_KeyPress);
            // 
            // labelMax
            // 
            this.labelMax.AutoSize = true;
            this.labelMax.Location = new System.Drawing.Point(13, 232);
            this.labelMax.Name = "labelMax";
            this.labelMax.Size = new System.Drawing.Size(27, 13);
            this.labelMax.TabIndex = 32;
            this.labelMax.Text = "Max";
            // 
            // textBoxPrice
            // 
            this.textBoxPrice.Location = new System.Drawing.Point(81, 203);
            this.textBoxPrice.Name = "textBoxPrice";
            this.textBoxPrice.Size = new System.Drawing.Size(136, 20);
            this.textBoxPrice.TabIndex = 31;
            this.textBoxPrice.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxPrice_KeyDown);
            this.textBoxPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxPrice_KeyPress);
            // 
            // labelPrice
            // 
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(13, 206);
            this.labelPrice.Name = "labelPrice";
            this.labelPrice.Size = new System.Drawing.Size(31, 13);
            this.labelPrice.TabIndex = 30;
            this.labelPrice.Text = "Price";
            // 
            // textBoxInventory
            // 
            this.textBoxInventory.Location = new System.Drawing.Point(81, 177);
            this.textBoxInventory.Name = "textBoxInventory";
            this.textBoxInventory.Size = new System.Drawing.Size(136, 20);
            this.textBoxInventory.TabIndex = 29;
            this.textBoxInventory.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxInventory_KeyDown);
            this.textBoxInventory.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxInventory_KeyPress);
            // 
            // labelInventory
            // 
            this.labelInventory.AutoSize = true;
            this.labelInventory.Location = new System.Drawing.Point(13, 180);
            this.labelInventory.Name = "labelInventory";
            this.labelInventory.Size = new System.Drawing.Size(51, 13);
            this.labelInventory.TabIndex = 28;
            this.labelInventory.Text = "Inventory";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(81, 151);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(136, 20);
            this.textBoxName.TabIndex = 27;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(13, 154);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(35, 13);
            this.labelName.TabIndex = 26;
            this.labelName.Text = "Name";
            // 
            // textBoxID
            // 
            this.textBoxID.Location = new System.Drawing.Point(81, 125);
            this.textBoxID.Name = "textBoxID";
            this.textBoxID.Size = new System.Drawing.Size(136, 20);
            this.textBoxID.TabIndex = 25;
            // 
            // labelID
            // 
            this.labelID.AutoSize = true;
            this.labelID.Location = new System.Drawing.Point(13, 128);
            this.labelID.Name = "labelID";
            this.labelID.Size = new System.Drawing.Size(18, 13);
            this.labelID.TabIndex = 24;
            this.labelID.Text = "ID";
            // 
            // labelModifyProduct
            // 
            this.labelModifyProduct.AutoSize = true;
            this.labelModifyProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelModifyProduct.Location = new System.Drawing.Point(12, 9);
            this.labelModifyProduct.Name = "labelModifyProduct";
            this.labelModifyProduct.Size = new System.Drawing.Size(135, 24);
            this.labelModifyProduct.TabIndex = 23;
            this.labelModifyProduct.Text = "Modify Product";
            // 
            // Modify_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 434);
            this.Controls.Add(this.buttonModifyProductSave);
            this.Controls.Add(this.buttonModifyProductCancel);
            this.Controls.Add(this.buttonModifyProductDelete);
            this.Controls.Add(this.buttonModifyProductAdd);
            this.Controls.Add(this.textBoxProductSearch);
            this.Controls.Add(this.buttonModifyProductSearch);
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
            this.Controls.Add(this.labelModifyProduct);
            this.Name = "Modify_Product";
            this.Text = "Product";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridAssociatedParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridParts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonModifyProductSave;
        private System.Windows.Forms.Button buttonModifyProductCancel;
        private System.Windows.Forms.Button buttonModifyProductDelete;
        private System.Windows.Forms.Button buttonModifyProductAdd;
        private System.Windows.Forms.TextBox textBoxProductSearch;
        private System.Windows.Forms.Button buttonModifyProductSearch;
        private System.Windows.Forms.DataGridView dataGridAssociatedParts;
        private System.Windows.Forms.Label labelAssociatedParts;
        private System.Windows.Forms.DataGridView dataGridParts;
        private System.Windows.Forms.Label labelAllCandidateParts;
        private System.Windows.Forms.TextBox textBoxMin;
        private System.Windows.Forms.Label labelMin;
        private System.Windows.Forms.TextBox textBoxMax;
        private System.Windows.Forms.Label labelMax;
        private System.Windows.Forms.TextBox textBoxPrice;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.TextBox textBoxInventory;
        private System.Windows.Forms.Label labelInventory;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxID;
        private System.Windows.Forms.Label labelID;
        private System.Windows.Forms.Label labelModifyProduct;
    }
}