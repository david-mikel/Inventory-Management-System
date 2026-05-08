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
    public partial class Add_Part : Form
    {
        private bool nonNumberEntered = false;

        public Add_Part()
        {
            InitializeComponent();
            textBoxID.ReadOnly = true;
        }



        private void radioButtonInHouse_CheckedChanged(object sender, EventArgs e)
        {
            labelMachineIDCompanyName.Text = "Machine ID";
        }

        private void radioButtonOutsourced_CheckedChanged(object sender, EventArgs e)
        {
            labelMachineIDCompanyName.Text = "Company Name";
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text == "" || textBoxInventory.Text == "" || textBoxPriceCost.Text == "" || textBoxMin.Text == "" || textBoxMax.Text == "" || textBoxMachineIDCompanyName.Text == "")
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

            if(radioButtonInHouse.Checked) 
            {
                Inhouse inHouse = new Inhouse((Inventory.AllParts.Count + 1), textBoxName.Text, decimal.Parse(textBoxPriceCost.Text), int.Parse(textBoxInventory.Text), int.Parse(textBoxMin.Text), int.Parse(textBoxMax.Text), int.Parse(textBoxMachineIDCompanyName.Text));            
                Inventory.addPart(inHouse);
            }
            else
            {
                Outsourced outsourced = new Outsourced((Inventory.AllParts.Count + 1), textBoxName.Text, decimal.Parse(textBoxPriceCost.Text), int.Parse(textBoxInventory.Text), int.Parse(textBoxMin.Text), int.Parse(textBoxMax.Text), textBoxMachineIDCompanyName.Text);
                Inventory.addPart(outsourced);
            }


            Close();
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

        private void textBoxInventory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Entry must be a number.");
                e.Handled = true;
            }
        }

        private void textBoxPriceCost_KeyDown(object sender, KeyEventArgs e)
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

        private void textBoxMachineIDCompanyName_KeyDown(object sender, KeyEventArgs e)
        {
            if(radioButtonInHouse.Checked)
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
        }

        private void textBoxPriceCost_KeyPress(object sender, KeyPressEventArgs e)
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

        private void textBoxMachineIDCompanyName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (radioButtonInHouse.Checked)
            {
                if (nonNumberEntered == true)
                {
                    MessageBox.Show("Entry must be a number.");
                    e.Handled = true;
                }
            }
        }
    }
}
