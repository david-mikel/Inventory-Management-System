using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Main_Screen : Form
    {
        private bool nonNumberEntered = false;

        public Main_Screen()
        {
            InitializeComponent();
            loadList();
        }

        public void loadList()
        {
            Inventory.initialList();

            var tempPart = new BindingSource();
            tempPart.DataSource = Inventory.AllParts;
            dataGridParts.DataSource = tempPart;

            dataGridParts.Columns["PartID"].HeaderText = "Part ID";
            dataGridParts.Columns["Name"].HeaderText = "Name";
            dataGridParts.Columns["InStock"].HeaderText = "Inventory";
            dataGridParts.Columns["Price"].HeaderText = "Price";
            dataGridParts.Columns["Min"].HeaderText = "Min";
            dataGridParts.Columns["Max"].HeaderText = "Max";

            var tempProd = new BindingSource();
            tempProd.DataSource = Inventory.Products;
            dataGridProducts.DataSource = tempProd;

            dataGridProducts.Columns["ProductID"].HeaderText = "Product ID";
            dataGridProducts.Columns["Name"].HeaderText = "Name";
            dataGridProducts.Columns["InStock"].HeaderText = "Inventory";
            dataGridProducts.Columns["Price"].HeaderText = "Price";
            dataGridProducts.Columns["Min"].HeaderText = "Min";
            dataGridProducts.Columns["Max"].HeaderText = "Max";
        }

        private void buttonPartsAdd_Click(object sender, EventArgs e)
        {
            new Add_Part().ShowDialog();
        }

        private void buttonPartsModify_Click(object sender, EventArgs e)
        {
            if(dataGridParts.CurrentRow.DataBoundItem.GetType() == typeof(Inventory_Management_System.Inhouse))
            {
                Inhouse inHouse = (Inhouse)dataGridParts.CurrentRow.DataBoundItem;
                new Modify_Part(inHouse).ShowDialog();
            }
            else
            {
                Outsourced outsourced = (Outsourced)dataGridParts.CurrentRow.DataBoundItem;
                new Modify_Part(outsourced).ShowDialog();
            }
        }

        private void buttonProductsAdd_Click(object sender, EventArgs e)
        {
            new Add_Product().ShowDialog();
        }

        private void buttonProductsModify_Click(object sender, EventArgs e)
        {
            Product currentProduct = (Product)dataGridProducts.CurrentRow.DataBoundItem;
            new Modify_Product(currentProduct).ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonPartsDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this?","Please Choose.", MessageBoxButtons.YesNo);
            if(result == DialogResult.Yes)
            {
                dataGridParts.Rows.Remove(dataGridParts.CurrentRow);
            }
            else return;
        }

        private void buttonProductsDelete_Click(object sender, EventArgs e)
        {
            
            DialogResult result = MessageBox.Show("Are you sure you want to delete this?", "Please Choose.", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                Product product = (Product)dataGridProducts.CurrentRow.DataBoundItem;
                
                if (product.AssociatedParts.Count == 0 )
                {
                    dataGridProducts.Rows.Remove(dataGridProducts.CurrentRow);
                }
                else          
                {
                    MessageBox.Show("Cannot delete product with associated parts.");
                    return;
                }
            }
            else return;
            
        }

        private void buttonPartsSearch_Click(object sender, EventArgs e)
        {
                                   
            Part found = Inventory.lookupPart(int.Parse(textBoxPartsSearch.Text));

            foreach(DataGridViewRow row in dataGridParts.Rows)
            {
                Part part = (Part)row.DataBoundItem;
               
                if (part.PartID == found.PartID)
                {
                    row.Selected = true;
                    break;
                }
                else
                {
                    row.Selected = false;
                    MessageBox.Show("No Part Found.");
                    break;
                }
            }
            
        }

        private void textBoxPartsSearch_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode == Keys.D0 || e.KeyCode > Keys.D9) 
            {
                if (e.KeyCode != Keys.Back)
                {
                    nonNumberEntered = true;
                }
            }
        }

        private void textBoxPartsSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please search by Part ID");
                e.Handled = true;
            }
        }
        private void buttonProductSearch_Click(object sender, EventArgs e)
        {
            Product found = Inventory.lookupProduct(int.Parse(textBoxProductsSearch.Text));

            foreach (DataGridViewRow row in dataGridProducts.Rows)
            {
                Product product = (Product)row.DataBoundItem;


                if (product.ProductID == found.ProductID)
                {
                    row.Selected = true;
                    break;
                }
                else
                {
                    row.Selected = false;
                    MessageBox.Show("No Product Found.");
                    break;
                }
            }
        }

        private void textBoxProductsSearch_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode == Keys.D0 || e.KeyCode > Keys.D9)
            {
                if (e.KeyCode != Keys.Back)
                {
                    nonNumberEntered = true;
                }
            }
        }

        private void textBoxProductsSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please search by Product ID");
                e.Handled = true;
            }
        }
    }
}
