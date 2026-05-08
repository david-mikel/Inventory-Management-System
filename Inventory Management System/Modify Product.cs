using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Modify_Product : Form
    {

        BindingList<Part> addPartsList = new BindingList<Part>();
        Main_Screen mainScreen = (Main_Screen)Application.OpenForms["Main Screen"];
        private bool nonNumberEntered = false;

        public Modify_Product(Product product)
        {
            InitializeComponent();
            
            textBoxID.ReadOnly = true;
            textBoxID.Text = product.ProductID.ToString();
            textBoxName.Text = product.Name.ToString();
            textBoxInventory.Text = product.InStock.ToString();
            textBoxPrice.Text = decimal.Parse(product.Price.Substring(1)).ToString();
            textBoxMax.Text = product.Max.ToString();
            textBoxMin.Text = product.Min.ToString();

            var partsList = new BindingSource();
            partsList.DataSource = Inventory.AllParts;
            dataGridParts.DataSource = partsList;

            foreach(Part part in product.AssociatedParts)
            {
                addPartsList.Add(part);
            }
            var associatedPartsList = new BindingSource();
            associatedPartsList.DataSource = addPartsList;
            dataGridAssociatedParts.DataSource = associatedPartsList;
        }

        private void buttonModifyProductSave_Click(object sender, EventArgs e)
        {
            string tempID = textBoxID.Text;
            int intID = int.Parse(tempID);
            string stringName = textBoxName.Text;
            string tempPrice = textBoxPrice.Text;
            decimal decPrice = decimal.Parse(tempPrice);
            string tempInStock = textBoxInventory.Text;
            int intInStock = int.Parse(tempInStock);
            string tempMax = textBoxMax.Text;
            int intMax = int.Parse(tempMax);
            string tempMin = textBoxMin.Text;
            int intMin = int.Parse(tempMin);

            if (intMax < intMin)
            {
                MessageBox.Show("Minimum cannot be greater than the Maximum.");
                return;
            }

            if (intInStock > intMax)
            {
                MessageBox.Show("Cannot have that much inventory.");
                return;
            }

            if (intInStock < intMin)
            {
                MessageBox.Show("Cannot have that little inventory");
                return;
            }

            Product updatedProduct = new Product(intID, stringName, intInStock, decPrice, intMin, intMax);

            Inventory.updateProduct(intID, updatedProduct);

            foreach (Part part in addPartsList)
            {
                updatedProduct.addAssociatedPart(part);
            }

            Close();
            

        }

        private void buttonModifyProductCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonModifyProductAdd_Click(object sender, EventArgs e)
        {
            Part part = (Part)dataGridParts.CurrentRow.DataBoundItem;
            addPartsList.Add(part);
        }

        private void buttonModifyProductDelete_Click(object sender, EventArgs e)
        {
            if (dataGridAssociatedParts.RowCount == 0)
            {
                MessageBox.Show("There is nothing to delete.");
                return;
            }

            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this?", "Please Choose.", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    dataGridAssociatedParts.Rows.Remove(dataGridAssociatedParts.CurrentRow);
                }
                return;
            }
        }

        private void buttonModifyProductSearch_Click(object sender, EventArgs e)
        {
            Part found = Inventory.lookupPart(int.Parse(textBoxProductSearch.Text));

            foreach (DataGridViewRow row in dataGridParts.Rows)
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

        private void textBoxProductSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please search by Part ID");
                e.Handled = true;
            }
        }

        private void textBoxProductSearch_KeyDown(object sender, KeyEventArgs e)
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

        private void textBoxInventory_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                if (e.KeyCode != Keys.Back)
                {
                    nonNumberEntered = true;
                }
            }
        }

        private void textBoxPrice_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                if (e.KeyCode != Keys.Back && e.KeyCode != Keys.OemPeriod)
                {
                    nonNumberEntered = true;
                }
            }
        }

        private void textBoxMax_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                if (e.KeyCode != Keys.Back)
                {
                    nonNumberEntered = true;
                }
            }
        }

        private void textBoxMin_KeyDown(object sender, KeyEventArgs e)
        {
            nonNumberEntered = false;

            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                if (e.KeyCode != Keys.Back)
                {
                    nonNumberEntered = true;
                }
            }
        }

        private void textBoxInventory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Entry must be a number.");
                e.Handled = true;
            }
        }

        private void textBoxPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Entry must be a number.");
                e.Handled = true;
            }
        }

        private void textBoxMax_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Entry must be a number.");
                e.Handled = true;
            }
        }

        private void textBoxMin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Entry must be a number.");
                e.Handled = true;
            }
        }
    }
}
