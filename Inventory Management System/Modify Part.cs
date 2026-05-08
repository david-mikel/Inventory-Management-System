using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public partial class Modify_Part : Form
    {
        Main_Screen mainScreen = (Main_Screen)Application.OpenForms["Main Screen"];
        private bool nonNumberEntered = false;


        public Modify_Part(Inhouse inHouse)
        {
            InitializeComponent();

            textBoxID.Text = inHouse.PartID.ToString();
            textBoxID.ReadOnly = true;
            textBoxName.Text = inHouse.Name;
            textBoxPriceCost.Text = decimal.Parse(inHouse.Price.Substring(1)).ToString();
            textBoxInventory.Text = inHouse.InStock.ToString();
            textBoxMin.Text = inHouse.Min.ToString();
            textBoxMax.Text = inHouse.Max.ToString();
            textBoxMachineIDCompanyName.Text = inHouse.MachineID.ToString();
        }
        public Modify_Part(Outsourced outsourced)
        {
            InitializeComponent();

            textBoxID.Text = outsourced.PartID.ToString();
            textBoxID.ReadOnly = true;
            textBoxName.Text = outsourced.Name;
            textBoxPriceCost.Text = decimal.Parse(outsourced.Price.Substring(1)).ToString();
            textBoxInventory.Text = outsourced.InStock.ToString();
            textBoxMin.Text = outsourced.Min.ToString();
            textBoxMax.Text = outsourced.Max.ToString();
            textBoxMachineIDCompanyName.Text = outsourced.CompanyName;

            radioButtonOutsourced.Checked = true;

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
            string tempID = textBoxID.Text;
            int intID = int.Parse(tempID);
            string stringName = textBoxName.Text;
            string tempPrice = textBoxPriceCost.Text;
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

            if (radioButtonInHouse.Checked)
            {
                string tempMachine = textBoxMachineIDCompanyName.Text;
                int intMachine = int.Parse(tempMachine);

                Inhouse inHouse = new Inhouse(intID, stringName, decPrice, intInStock, intMin, intMax, intMachine);
                Inventory.updatePart(intID, inHouse);
                radioButtonInHouse.Checked = true;

            }                
      
            else
            {
                string stringCompany = textBoxMachineIDCompanyName.Text;

                Outsourced outsourced = new Outsourced(intID, stringName, decPrice, intInStock, intMin, intMax, stringCompany);
                Inventory.updatePart(intID, outsourced);
                radioButtonOutsourced.Checked = true;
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

        private void textBoxInventory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Entry must be a number.");
                e.Handled = true;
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
