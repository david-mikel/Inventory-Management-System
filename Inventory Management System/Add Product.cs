using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Add_Product : Form
    {
        BindingList<Part> addPartsList = new BindingList<Part>();
        private bool nonNumberEntered = false;

        public Add_Product()
        {
            InitializeComponent();

            textBoxID.ReadOnly = true;

            var partsList = new BindingSource();
            partsList.DataSource = Inventory.AllParts;
            dataGridParts.DataSource = partsList;

            var associatedPartsList = new BindingSource();
            associatedPartsList.DataSource = addPartsList;
            dataGridAssociatedParts.DataSource = associatedPartsList;
        }

        private void buttonAddProductCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonAddProductSave_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text == "" || textBoxInventory.Text == "" || textBoxPrice.Text == "" || textBoxMin.Text == "" || textBoxMax.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            if (int.Parse(textBoxMax.Text) < int.Parse(textBoxMin.Text))
            {
                MessageBox.Show("Maximum must be more than minimum.");
                return;
            }
            if (int.Parse(textBoxInventory.Text) > int.Parse(textBoxMax.Text))
            {
                MessageBox.Show("You cannot have more inventory than the maximum allowed.");
                return;
            }
            if (int.Parse(textBoxInventory.Text) < int.Parse(textBoxMin.Text))
            {
                MessageBox.Show("You cannot have less inventory than the minimum allowed.");
                return;
            }


            Product addedProduct = new Product((Inventory.Products.Count + 1), textBoxName.Text, int.Parse(textBoxInventory.Text), decimal.Parse(textBoxPrice.Text), int.Parse(textBoxMin.Text), int.Parse(textBoxMax.Text));
            Inventory.addProduct(addedProduct);

            foreach (Part part in addPartsList)
            {
                addedProduct.addAssociatedPart(part);
            }

            Close();
        }

        private void buttonAddProductAdd_Click(object sender, EventArgs e)
        {
            Part part = (Part)dataGridParts.CurrentRow.DataBoundItem;
            addPartsList.Add(part);
        }

        private void buttonAddProductSearch_Click(object sender, EventArgs e)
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

        private void buttonAddProductDelete_Click(object sender, EventArgs e)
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