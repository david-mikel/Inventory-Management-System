using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inventory_Management_System
{
    public class Inventory
    {
        public static BindingList<Product> Products = new BindingList<Product>();
        public static BindingList<Part> AllParts = new BindingList<Part>();

        public static void initialList()
        {
            Product testProduct = new Product(1, "Test Product", 1, 1.00m, 1, 2);
            Products.Add(testProduct);

            Part testPartMachineID = new Inhouse(1, "Test Machine", 1.00m, 1, 1, 2, 100);
            Part testPartCompany = new Outsourced(2, "Test Company", 1.00m, 1, 1, 2, "Test Co.");
            AllParts.Add(testPartMachineID);
            AllParts.Add(testPartCompany);

        }
        public static void addProduct(Product product)
        {
            Products.Add(product);
        }
        public static bool removeProduct(int productID)
        {
            bool success = false;
            foreach (Product product in Products)
            {
                if (productID == product.ProductID)
                {
                    Products.Remove(product);
                    return success = true;
                }
                else
                {
                    MessageBox.Show("Sorry, can't delete this item.");
                    return success = false;
                }
            }
            return success;
        }
        public static Product lookupProduct(int productID)
        {
            foreach (Product product in Products)
            {
                if (product.ProductID == productID)
                {
                    return product;
                }
            }
            Product blankProduct = new Inventory_Management_System.Product();
            return blankProduct;
        }
        public static void updateProduct(int productID, Product updatedProduct)
        {
            removeProduct(productID);
            addProduct(updatedProduct);
        }
        public static void addPart(Part part)
        {
            AllParts.Add(part);
        }
        public static bool deletePart(int part)
        {
            Part toDelete = lookupPart(part);
            if (toDelete == null)
            {
                return false;
            }
            else
            {
                AllParts.Remove(toDelete);
                return true;
            }
        }
        public static Part lookupPart(int partID)
        {
            foreach (Part part in AllParts)
            {
                if (part.PartID == partID)
                {
                    return part;
                }
            }
            Part blankPart = new Inhouse();
            return blankPart;
        }
        public static void updatePart(int partID, Part part)
        {
            deletePart(partID);
            addPart(part);
        }
    }
}
