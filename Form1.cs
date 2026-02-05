using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shopping_List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddNewItem_Click(object sender, EventArgs e)
        {
            if(textBoxNewItem.Text == "")
            {
                MessageBox.Show("Please enter an item");
            }
            else
            {
                if(DoesListBoxContainItem(textBoxNewItem.Text) == true)
                {
                    MessageBox.Show("This Item is already in the list");
                    textBoxNewItem.Clear();
                    return;
                }
                listBoxMaster.Items.Add(textBoxNewItem.Text);
                textBoxNewItem.Clear();
                SaveMasterList();
            }
        }
        
        private bool DoesListBoxContainItem(string item)
        {
            for (int i = 0; i < listBoxMaster.Items.Count; i++) 
            {
                if (listBoxMaster.Items[i].ToString().ToUpper() == item.ToUpper())
                {
                    return true;
                }

                
            }
            return false;
        }
        private void SaveMasterList()
        {
            //we will save it to a comma seperated values file csv
            Directory.CreateDirectory(Application.StartupPath + "//Data");
            if(File.Exists(Application.StartupPath + "//Data//MasterList.csv"))
            {
                File.Delete(Application.StartupPath + "//Data//Masterlist.csv");
            }

            string AllItems = "";
            for (int i = 0;i < listBoxMaster.Items.Count;i++)
            {
                AllItems += listBoxMaster.Items[i].ToString() + ",";

            }
            File.WriteAllText(Application.StartupPath + "//Data//MasterList.csv", AllItems);
        }

        private void LoadMasterList()
        {
            if(File.Exists(Application.StartupPath + "//Data//MasterList.csv") == false)
            {
                return;
            }
            string allItems = File.ReadAllText(Application.StartupPath + "//Data//MasterList.csv");
            string[] items = allItems.Split(',');
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] != "")
                {
                    listBoxMaster.Items.Add(items[i]);  
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMasterList();
        }

        private void btnDeleteMasterItem_Click(object sender, EventArgs e)
        {
            if(listBoxMaster.Items.Count == 0)
            {
                return;
            }
            
            if(listBoxMaster.SelectedItems.Count == 1)
            {
                listBoxMaster.Items.Remove(listBoxMaster.SelectedItems[0]);
            }

            SaveMasterList();
        }

        private void btnClearMasterList_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete all items in master list?","Warning" , MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }


            listBoxMaster.Items.Clear();
            SaveMasterList();
        }

        private void buttonClearSelectedList_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete all items in Shopping list?", "Warning", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            listBoxShoppingList.Items.Clear();

        }

        private void btnTransferMasterItemToSelected_Click(object sender, EventArgs e)
        {
            if(listBoxMaster.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item from the master list tp add to the shopping list.");
                return;
            }

            listBoxShoppingList.Items.Add(listBoxMaster.SelectedItems[0]);
        }

        private void buttonDeletSelectedFromSelected_Click(object sender, EventArgs e)
        {
            if (listBoxShoppingList.Items.Count == 0)
            {
                return;
            }

            if (listBoxShoppingList.SelectedItems.Count == 1)
            {
                listBoxShoppingList.Items.Remove(listBoxShoppingList.SelectedItems[0]);
            }

            SaveMasterList();
        }
    }
}
