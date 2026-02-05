namespace Shopping_List
{
    partial class Form1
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
            this.listBoxMaster = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxNewItem = new System.Windows.Forms.TextBox();
            this.btnAddNewItem = new System.Windows.Forms.Button();
            this.btnDeleteMasterItem = new System.Windows.Forms.Button();
            this.btnClearMasterList = new System.Windows.Forms.Button();
            this.btnTransferMasterItemToSelected = new System.Windows.Forms.Button();
            this.buttonClearSelectedList = new System.Windows.Forms.Button();
            this.buttonDeletSelectedFromSelected = new System.Windows.Forms.Button();
            this.listBoxShoppingList = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // listBoxMaster
            // 
            this.listBoxMaster.FormattingEnabled = true;
            this.listBoxMaster.Location = new System.Drawing.Point(23, 170);
            this.listBoxMaster.Name = "listBoxMaster";
            this.listBoxMaster.Size = new System.Drawing.Size(245, 290);
            this.listBoxMaster.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Master List of Items";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(382, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Selected List of Items";
            // 
            // textBoxNewItem
            // 
            this.textBoxNewItem.Location = new System.Drawing.Point(23, 44);
            this.textBoxNewItem.Name = "textBoxNewItem";
            this.textBoxNewItem.Size = new System.Drawing.Size(196, 20);
            this.textBoxNewItem.TabIndex = 4;
            // 
            // btnAddNewItem
            // 
            this.btnAddNewItem.Location = new System.Drawing.Point(23, 79);
            this.btnAddNewItem.Name = "btnAddNewItem";
            this.btnAddNewItem.Size = new System.Drawing.Size(196, 23);
            this.btnAddNewItem.TabIndex = 5;
            this.btnAddNewItem.Text = "Add Item";
            this.btnAddNewItem.UseVisualStyleBackColor = true;
            this.btnAddNewItem.Click += new System.EventHandler(this.btnAddNewItem_Click);
            // 
            // btnDeleteMasterItem
            // 
            this.btnDeleteMasterItem.Location = new System.Drawing.Point(23, 137);
            this.btnDeleteMasterItem.Name = "btnDeleteMasterItem";
            this.btnDeleteMasterItem.Size = new System.Drawing.Size(196, 23);
            this.btnDeleteMasterItem.TabIndex = 6;
            this.btnDeleteMasterItem.Text = "Delete Selected Item from Master List";
            this.btnDeleteMasterItem.UseVisualStyleBackColor = true;
            this.btnDeleteMasterItem.Click += new System.EventHandler(this.btnDeleteMasterItem_Click);
            // 
            // btnClearMasterList
            // 
            this.btnClearMasterList.Location = new System.Drawing.Point(23, 108);
            this.btnClearMasterList.Name = "btnClearMasterList";
            this.btnClearMasterList.Size = new System.Drawing.Size(196, 23);
            this.btnClearMasterList.TabIndex = 7;
            this.btnClearMasterList.Text = "Clear Master List";
            this.btnClearMasterList.UseVisualStyleBackColor = true;
            this.btnClearMasterList.Click += new System.EventHandler(this.btnClearMasterList_Click);
            // 
            // btnTransferMasterItemToSelected
            // 
            this.btnTransferMasterItemToSelected.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransferMasterItemToSelected.Location = new System.Drawing.Point(298, 45);
            this.btnTransferMasterItemToSelected.Name = "btnTransferMasterItemToSelected";
            this.btnTransferMasterItemToSelected.Size = new System.Drawing.Size(50, 415);
            this.btnTransferMasterItemToSelected.TabIndex = 8;
            this.btnTransferMasterItemToSelected.Text = ">>>>>>>>>>";
            this.btnTransferMasterItemToSelected.UseVisualStyleBackColor = true;
            this.btnTransferMasterItemToSelected.Click += new System.EventHandler(this.btnTransferMasterItemToSelected_Click);
            // 
            // buttonClearSelectedList
            // 
            this.buttonClearSelectedList.Location = new System.Drawing.Point(369, 108);
            this.buttonClearSelectedList.Name = "buttonClearSelectedList";
            this.buttonClearSelectedList.Size = new System.Drawing.Size(196, 23);
            this.buttonClearSelectedList.TabIndex = 10;
            this.buttonClearSelectedList.Text = "Clear Selected List (Delete All)";
            this.buttonClearSelectedList.UseVisualStyleBackColor = true;
            this.buttonClearSelectedList.Click += new System.EventHandler(this.buttonClearSelectedList_Click);
            // 
            // buttonDeletSelectedFromSelected
            // 
            this.buttonDeletSelectedFromSelected.Location = new System.Drawing.Point(369, 137);
            this.buttonDeletSelectedFromSelected.Name = "buttonDeletSelectedFromSelected";
            this.buttonDeletSelectedFromSelected.Size = new System.Drawing.Size(196, 23);
            this.buttonDeletSelectedFromSelected.TabIndex = 9;
            this.buttonDeletSelectedFromSelected.Text = "Delete Selected Item From Selected List";
            this.buttonDeletSelectedFromSelected.UseVisualStyleBackColor = true;
            this.buttonDeletSelectedFromSelected.Click += new System.EventHandler(this.buttonDeletSelectedFromSelected_Click);
            // 
            // listBoxShoppingList
            // 
            this.listBoxShoppingList.FormattingEnabled = true;
            this.listBoxShoppingList.Location = new System.Drawing.Point(369, 166);
            this.listBoxShoppingList.Name = "listBoxShoppingList";
            this.listBoxShoppingList.Size = new System.Drawing.Size(245, 290);
            this.listBoxShoppingList.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 532);
            this.Controls.Add(this.listBoxShoppingList);
            this.Controls.Add(this.buttonClearSelectedList);
            this.Controls.Add(this.buttonDeletSelectedFromSelected);
            this.Controls.Add(this.btnTransferMasterItemToSelected);
            this.Controls.Add(this.btnClearMasterList);
            this.Controls.Add(this.btnDeleteMasterItem);
            this.Controls.Add(this.btnAddNewItem);
            this.Controls.Add(this.textBoxNewItem);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBoxMaster);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxMaster;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxNewItem;
        private System.Windows.Forms.Button btnAddNewItem;
        private System.Windows.Forms.Button btnDeleteMasterItem;
        private System.Windows.Forms.Button btnClearMasterList;
        private System.Windows.Forms.Button btnTransferMasterItemToSelected;
        private System.Windows.Forms.Button buttonClearSelectedList;
        private System.Windows.Forms.Button buttonDeletSelectedFromSelected;
        private System.Windows.Forms.ListBox listBoxShoppingList;
    }
}

