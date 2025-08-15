
using System.Drawing;
using System.Windows.Forms;
using System;

namespace InventoryApp.Views.LocationForms
{
    partial class LocationForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dataGridViewLocations;
        private TextBox textBoxLocationName;
        private TextBox textBoxLocationType;
        private TextBox textBoxAddress;
        private NumericUpDown numericUpDownCapacity;
        private CheckBox checkBoxIsActive;
        private ComboBox comboBoxOrganization;
        private ComboBox comboBoxOrganizationFilter;
        private TextBox textBoxSearch;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonSearch;
        private Button buttonClear;
        private Button buttonRefresh;
        private Label labelLocationName;
        private Label labelLocationType;
        private Label labelAddress;
        private Label labelCapacity;
        private Label labelOrganization;
        private Label labelSearch;
        private Label labelFilter;
        private GroupBox groupBoxForm;
        private GroupBox groupBoxData;
        private GroupBox groupBoxSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewLocations = new System.Windows.Forms.DataGridView();
            this.textBoxLocationName = new System.Windows.Forms.TextBox();
            this.textBoxLocationType = new System.Windows.Forms.TextBox();
            this.textBoxAddress = new System.Windows.Forms.TextBox();
            this.numericUpDownCapacity = new System.Windows.Forms.NumericUpDown();
            this.checkBoxIsActive = new System.Windows.Forms.CheckBox();
            this.comboBoxOrganization = new System.Windows.Forms.ComboBox();
            this.comboBoxOrganizationFilter = new System.Windows.Forms.ComboBox();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.labelLocationName = new System.Windows.Forms.Label();
            this.labelLocationType = new System.Windows.Forms.Label();
            this.labelAddress = new System.Windows.Forms.Label();
            this.labelCapacity = new System.Windows.Forms.Label();
            this.labelOrganization = new System.Windows.Forms.Label();
            this.labelSearch = new System.Windows.Forms.Label();
            this.labelFilter = new System.Windows.Forms.Label();
            this.groupBoxForm = new System.Windows.Forms.GroupBox();
            this.groupBoxData = new System.Windows.Forms.GroupBox();
            this.groupBoxSearch = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLocations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCapacity)).BeginInit();
            this.groupBoxForm.SuspendLayout();
            this.groupBoxData.SuspendLayout();
            this.groupBoxSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewLocations
            // 
            this.dataGridViewLocations.AllowUserToAddRows = false;
            this.dataGridViewLocations.AllowUserToDeleteRows = false;
            this.dataGridViewLocations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewLocations.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewLocations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLocations.Location = new System.Drawing.Point(6, 20);
            this.dataGridViewLocations.MultiSelect = false;
            this.dataGridViewLocations.Name = "dataGridViewLocations";
            this.dataGridViewLocations.ReadOnly = true;
            this.dataGridViewLocations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewLocations.Size = new System.Drawing.Size(1164, 358);
            this.dataGridViewLocations.TabIndex = 0;
            this.dataGridViewLocations.SelectionChanged += new System.EventHandler(this.dataGridViewLocations_SelectionChanged);
            // 
            // textBoxLocationName
            // 
            this.textBoxLocationName.Location = new System.Drawing.Point(850, 27);
            this.textBoxLocationName.Name = "textBoxLocationName";
            this.textBoxLocationName.Size = new System.Drawing.Size(240, 21);
            this.textBoxLocationName.TabIndex = 1;
            // 
            // textBoxLocationType
            // 
            this.textBoxLocationType.Location = new System.Drawing.Point(530, 27);
            this.textBoxLocationType.Name = "textBoxLocationType";
            this.textBoxLocationType.Size = new System.Drawing.Size(240, 21);
            this.textBoxLocationType.TabIndex = 3;
            // 
            // textBoxAddress
            // 
            this.textBoxAddress.Location = new System.Drawing.Point(530, 67);
            this.textBoxAddress.Multiline = true;
            this.textBoxAddress.Name = "textBoxAddress";
            this.textBoxAddress.Size = new System.Drawing.Size(560, 60);
            this.textBoxAddress.TabIndex = 5;
            // 
            // numericUpDownCapacity
            // 
            this.numericUpDownCapacity.Location = new System.Drawing.Point(330, 27);
            this.numericUpDownCapacity.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownCapacity.Name = "numericUpDownCapacity";
            this.numericUpDownCapacity.Size = new System.Drawing.Size(120, 21);
            this.numericUpDownCapacity.TabIndex = 7;
            // 
            // checkBoxIsActive
            // 
            this.checkBoxIsActive.AutoSize = true;
            this.checkBoxIsActive.Checked = true;
            this.checkBoxIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxIsActive.Location = new System.Drawing.Point(150, 70);
            this.checkBoxIsActive.Name = "checkBoxIsActive";
            this.checkBoxIsActive.Size = new System.Drawing.Size(47, 17);
            this.checkBoxIsActive.TabIndex = 10;
            this.checkBoxIsActive.Text = "فعال";
            this.checkBoxIsActive.UseVisualStyleBackColor = true;
            // 
            // comboBoxOrganization
            // 
            this.comboBoxOrganization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxOrganization.Location = new System.Drawing.Point(200, 67);
            this.comboBoxOrganization.Name = "comboBoxOrganization";
            this.comboBoxOrganization.Size = new System.Drawing.Size(250, 21);
            this.comboBoxOrganization.TabIndex = 9;
            // 
            // comboBoxOrganizationFilter
            // 
            this.comboBoxOrganizationFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxOrganizationFilter.Location = new System.Drawing.Point(300, 22);
            this.comboBoxOrganizationFilter.Name = "comboBoxOrganizationFilter";
            this.comboBoxOrganizationFilter.Size = new System.Drawing.Size(270, 21);
            this.comboBoxOrganizationFilter.TabIndex = 5;
            this.comboBoxOrganizationFilter.SelectedIndexChanged += new System.EventHandler(this.comboBoxOrganizationFilter_SelectedIndexChanged);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(850, 22);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(250, 21);
            this.textBoxSearch.TabIndex = 1;
            this.textBoxSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxSearch_KeyDown);
            // 
            // buttonAdd
            // 
            this.buttonAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.buttonAdd.ForeColor = System.Drawing.Color.White;
            this.buttonAdd.Location = new System.Drawing.Point(950, 150);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(100, 35);
            this.buttonAdd.TabIndex = 11;
            this.buttonAdd.Text = "افزودن";
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.buttonUpdate.ForeColor = System.Drawing.Color.Black;
            this.buttonUpdate.Location = new System.Drawing.Point(840, 150);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(100, 35);
            this.buttonUpdate.TabIndex = 12;
            this.buttonUpdate.Text = "ویرایش";
            this.buttonUpdate.UseVisualStyleBackColor = false;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.buttonDelete.ForeColor = System.Drawing.Color.White;
            this.buttonDelete.Location = new System.Drawing.Point(730, 150);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(100, 35);
            this.buttonDelete.TabIndex = 13;
            this.buttonDelete.Text = "حذف";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(750, 20);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(90, 25);
            this.buttonSearch.TabIndex = 2;
            this.buttonSearch.Text = "جستجو";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.buttonClear.ForeColor = System.Drawing.Color.White;
            this.buttonClear.Location = new System.Drawing.Point(620, 150);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(100, 35);
            this.buttonClear.TabIndex = 14;
            this.buttonClear.Text = "پاک کردن";
            this.buttonClear.UseVisualStyleBackColor = false;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Location = new System.Drawing.Point(650, 20);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(90, 25);
            this.buttonRefresh.TabIndex = 3;
            this.buttonRefresh.Text = "بازخوانی";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // labelLocationName
            // 
            this.labelLocationName.AutoSize = true;
            this.labelLocationName.Location = new System.Drawing.Point(1100, 30);
            this.labelLocationName.Name = "labelLocationName";
            this.labelLocationName.Size = new System.Drawing.Size(55, 13);
            this.labelLocationName.TabIndex = 0;
            this.labelLocationName.Text = "نام مکان:*";
            // 
            // labelLocationType
            // 
            this.labelLocationType.AutoSize = true;
            this.labelLocationType.Location = new System.Drawing.Point(780, 30);
            this.labelLocationType.Name = "labelLocationType";
            this.labelLocationType.Size = new System.Drawing.Size(57, 13);
            this.labelLocationType.TabIndex = 2;
            this.labelLocationType.Text = "نوع مکان:*";
            // 
            // labelAddress
            // 
            this.labelAddress.AutoSize = true;
            this.labelAddress.Location = new System.Drawing.Point(1130, 70);
            this.labelAddress.Name = "labelAddress";
            this.labelAddress.Size = new System.Drawing.Size(36, 13);
            this.labelAddress.TabIndex = 4;
            this.labelAddress.Text = "آدرس:";
            // 
            // labelCapacity
            // 
            this.labelCapacity.AutoSize = true;
            this.labelCapacity.Location = new System.Drawing.Point(460, 30);
            this.labelCapacity.Name = "labelCapacity";
            this.labelCapacity.Size = new System.Drawing.Size(42, 13);
            this.labelCapacity.TabIndex = 6;
            this.labelCapacity.Text = "ظرفیت:";
            // 
            // labelOrganization
            // 
            this.labelOrganization.AutoSize = true;
            this.labelOrganization.Location = new System.Drawing.Point(460, 70);
            this.labelOrganization.Name = "labelOrganization";
            this.labelOrganization.Size = new System.Drawing.Size(45, 13);
            this.labelOrganization.TabIndex = 8;
            this.labelOrganization.Text = "سازمان:";
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Location = new System.Drawing.Point(1110, 25);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(46, 13);
            this.labelSearch.TabIndex = 0;
            this.labelSearch.Text = "جستجو:";
            // 
            // labelFilter
            // 
            this.labelFilter.AutoSize = true;
            this.labelFilter.Location = new System.Drawing.Point(580, 25);
            this.labelFilter.Name = "labelFilter";
            this.labelFilter.Size = new System.Drawing.Size(45, 13);
            this.labelFilter.TabIndex = 4;
            this.labelFilter.Text = "سازمان:";
            // 
            // groupBoxForm
            // 
            this.groupBoxForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxForm.Controls.Add(this.buttonClear);
            this.groupBoxForm.Controls.Add(this.buttonDelete);
            this.groupBoxForm.Controls.Add(this.buttonUpdate);
            this.groupBoxForm.Controls.Add(this.buttonAdd);
            this.groupBoxForm.Controls.Add(this.checkBoxIsActive);
            this.groupBoxForm.Controls.Add(this.comboBoxOrganization);
            this.groupBoxForm.Controls.Add(this.labelOrganization);
            this.groupBoxForm.Controls.Add(this.numericUpDownCapacity);
            this.groupBoxForm.Controls.Add(this.labelCapacity);
            this.groupBoxForm.Controls.Add(this.textBoxAddress);
            this.groupBoxForm.Controls.Add(this.labelAddress);
            this.groupBoxForm.Controls.Add(this.textBoxLocationType);
            this.groupBoxForm.Controls.Add(this.labelLocationType);
            this.groupBoxForm.Controls.Add(this.textBoxLocationName);
            this.groupBoxForm.Controls.Add(this.labelLocationName);
            this.groupBoxForm.Location = new System.Drawing.Point(12, 98);
            this.groupBoxForm.Name = "groupBoxForm";
            this.groupBoxForm.Size = new System.Drawing.Size(1176, 200);
            this.groupBoxForm.TabIndex = 1;
            this.groupBoxForm.TabStop = false;
            this.groupBoxForm.Text = "اطلاعات مکان";
            // 
            // groupBoxData
            // 
            this.groupBoxData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxData.Controls.Add(this.dataGridViewLocations);
            this.groupBoxData.Location = new System.Drawing.Point(12, 304);
            this.groupBoxData.Name = "groupBoxData";
            this.groupBoxData.Size = new System.Drawing.Size(1176, 384);
            this.groupBoxData.TabIndex = 2;
            this.groupBoxData.TabStop = false;
            this.groupBoxData.Text = "لیست مکان‌ها";
            // 
            // groupBoxSearch
            // 
            this.groupBoxSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSearch.Controls.Add(this.labelFilter);
            this.groupBoxSearch.Controls.Add(this.comboBoxOrganizationFilter);
            this.groupBoxSearch.Controls.Add(this.buttonRefresh);
            this.groupBoxSearch.Controls.Add(this.buttonSearch);
            this.groupBoxSearch.Controls.Add(this.textBoxSearch);
            this.groupBoxSearch.Controls.Add(this.labelSearch);
            this.groupBoxSearch.Location = new System.Drawing.Point(12, 12);
            this.groupBoxSearch.Name = "groupBoxSearch";
            this.groupBoxSearch.Size = new System.Drawing.Size(1176, 80);
            this.groupBoxSearch.TabIndex = 0;
            this.groupBoxSearch.TabStop = false;
            this.groupBoxSearch.Text = "جستجو و فیلتر";
            // 
            // LocationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.groupBoxData);
            this.Controls.Add(this.groupBoxForm);
            this.Controls.Add(this.groupBoxSearch);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Name = "LocationForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مدیریت مکان‌ها";
            this.Load += new System.EventHandler(this.LocationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLocations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCapacity)).EndInit();
            this.groupBoxForm.ResumeLayout(false);
            this.groupBoxForm.PerformLayout();
            this.groupBoxData.ResumeLayout(false);
            this.groupBoxSearch.ResumeLayout(false);
            this.groupBoxSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        
    }
}