
namespace InventoryApp.Views.OrganizationForms
{
    partial class OrganizationsForm
    {
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.FlowLayoutPanel topFlowPanel;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.DataGridView dgvOrganizations;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.FlowLayoutPanel formFlowPanel;
        private System.Windows.Forms.GroupBox grpBasicInfo;
        private System.Windows.Forms.Label lblOrganizationName;
        private System.Windows.Forms.TextBox txtOrganizationName;
        private System.Windows.Forms.Label lblOrganizationType;
        private System.Windows.Forms.ComboBox cmbOrganizationType;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.GroupBox grpContactInfo;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label lblContactPersonPhone;
        private System.Windows.Forms.TextBox txtContactPersonPhone;
        private System.Windows.Forms.Label lblWebsite;
        private System.Windows.Forms.TextBox txtWebsite;
        private System.Windows.Forms.GroupBox grpAdditionalInfo;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblCreateDateLabel;
        private System.Windows.Forms.Label lblCreateDate;
        private System.Windows.Forms.Label lblLastMeetingDateLabel;
        private System.Windows.Forms.DateTimePicker dtpLastMeetingDate;
        private System.Windows.Forms.Label lblMeetingCountLabel;
        private System.Windows.Forms.NumericUpDown numMeetingCount;
        private System.Windows.Forms.CheckBox chkIsActive;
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
            this.topPanel = new System.Windows.Forms.Panel();
            this.topFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.centerPanel = new System.Windows.Forms.Panel();
            this.dgvOrganizations = new System.Windows.Forms.DataGridView();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.formFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.grpBasicInfo = new System.Windows.Forms.GroupBox();
            this.lblOrganizationName = new System.Windows.Forms.Label();
            this.txtOrganizationName = new System.Windows.Forms.TextBox();
            this.lblOrganizationType = new System.Windows.Forms.Label();
            this.cmbOrganizationType = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.grpContactInfo = new System.Windows.Forms.GroupBox();
            this.lblContactPerson = new System.Windows.Forms.Label();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.lblContactPersonPhone = new System.Windows.Forms.Label();
            this.txtContactPersonPhone = new System.Windows.Forms.TextBox();
            this.lblWebsite = new System.Windows.Forms.Label();
            this.txtWebsite = new System.Windows.Forms.TextBox();
            this.grpAdditionalInfo = new System.Windows.Forms.GroupBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblCreateDateLabel = new System.Windows.Forms.Label();
            this.lblCreateDate = new System.Windows.Forms.Label();
            this.lblLastMeetingDateLabel = new System.Windows.Forms.Label();
            this.dtpLastMeetingDate = new System.Windows.Forms.DateTimePicker();
            this.lblMeetingCountLabel = new System.Windows.Forms.Label();
            this.numMeetingCount = new System.Windows.Forms.NumericUpDown();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.topPanel.SuspendLayout();
            this.topFlowPanel.SuspendLayout();
            this.centerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrganizations)).BeginInit();
            this.bottomPanel.SuspendLayout();
            this.formFlowPanel.SuspendLayout();
            this.grpBasicInfo.SuspendLayout();
            this.grpContactInfo.SuspendLayout();
            this.grpAdditionalInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMeetingCount)).BeginInit();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.topPanel.Controls.Add(this.topFlowPanel);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1200, 50);
            this.topPanel.TabIndex = 0;
            // 
            // topFlowPanel
            // 
            this.topFlowPanel.Controls.Add(this.btnNew);
            this.topFlowPanel.Controls.Add(this.btnEdit);
            this.topFlowPanel.Controls.Add(this.btnDelete);
            this.topFlowPanel.Controls.Add(this.btnSave);
            this.topFlowPanel.Controls.Add(this.btnCancel);
            this.topFlowPanel.Controls.Add(this.btnRefresh);
            this.topFlowPanel.Controls.Add(this.btnSearch);
            this.topFlowPanel.Controls.Add(this.txtSearch);
            this.topFlowPanel.Controls.Add(this.lblSearch);
            this.topFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.topFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.topFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.topFlowPanel.Name = "topFlowPanel";
            this.topFlowPanel.Padding = new System.Windows.Forms.Padding(10);
            this.topFlowPanel.Size = new System.Drawing.Size(1200, 50);
            this.topFlowPanel.TabIndex = 0;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(13, 13);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(80, 30);
            this.btnNew.TabIndex = 0;
            this.btnNew.Text = "جدید";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.BtnNew_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(99, 13);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(80, 30);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "ویرایش";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.BtnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(185, 13);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSave.Enabled = false;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(271, 13);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnCancel.Enabled = false;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(357, 13);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "انصراف";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(443, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(80, 30);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "بروزرسانی";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(529, 13);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 30);
            this.btnSearch.TabIndex = 8;
            this.btnSearch.Text = "جستجو";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(615, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 22);
            this.txtSearch.TabIndex = 7;
            this.txtSearch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtSearch_KeyPress);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(823, 17);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(20, 7, 5, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(49, 14);
            this.lblSearch.TabIndex = 6;
            this.lblSearch.Text = "جستجو:";
            // 
            // centerPanel
            // 
            this.centerPanel.Controls.Add(this.dgvOrganizations);
            this.centerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.centerPanel.Location = new System.Drawing.Point(0, 50);
            this.centerPanel.Name = "centerPanel";
            this.centerPanel.Padding = new System.Windows.Forms.Padding(10);
            this.centerPanel.Size = new System.Drawing.Size(1200, 380);
            this.centerPanel.TabIndex = 1;
            // 
            // dgvOrganizations
            // 
            this.dgvOrganizations.AllowUserToAddRows = false;
            this.dgvOrganizations.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrganizations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrganizations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrganizations.Location = new System.Drawing.Point(10, 10);
            this.dgvOrganizations.MultiSelect = false;
            this.dgvOrganizations.Name = "dgvOrganizations";
            this.dgvOrganizations.ReadOnly = true;
            this.dgvOrganizations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrganizations.Size = new System.Drawing.Size(1180, 360);
            this.dgvOrganizations.TabIndex = 0;
            this.dgvOrganizations.SelectionChanged += new System.EventHandler(this.DgvOrganizations_SelectionChanged);
            // 
            // bottomPanel
            // 
            this.bottomPanel.Controls.Add(this.formFlowPanel);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(0, 430);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Size = new System.Drawing.Size(1200, 270);
            this.bottomPanel.TabIndex = 2;
            // 
            // formFlowPanel
            // 
            this.formFlowPanel.Controls.Add(this.grpBasicInfo);
            this.formFlowPanel.Controls.Add(this.grpContactInfo);
            this.formFlowPanel.Controls.Add(this.grpAdditionalInfo);
            this.formFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.formFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.formFlowPanel.Name = "formFlowPanel";
            this.formFlowPanel.Padding = new System.Windows.Forms.Padding(10);
            this.formFlowPanel.Size = new System.Drawing.Size(1200, 270);
            this.formFlowPanel.TabIndex = 0;
            // 
            // grpBasicInfo
            // 
            this.grpBasicInfo.Controls.Add(this.lblOrganizationName);
            this.grpBasicInfo.Controls.Add(this.txtOrganizationName);
            this.grpBasicInfo.Controls.Add(this.lblOrganizationType);
            this.grpBasicInfo.Controls.Add(this.cmbOrganizationType);
            this.grpBasicInfo.Controls.Add(this.lblAddress);
            this.grpBasicInfo.Controls.Add(this.txtAddress);
            this.grpBasicInfo.Controls.Add(this.lblPhoneNumber);
            this.grpBasicInfo.Controls.Add(this.txtPhoneNumber);
            this.grpBasicInfo.Location = new System.Drawing.Point(597, 13);
            this.grpBasicInfo.Name = "grpBasicInfo";
            this.grpBasicInfo.Size = new System.Drawing.Size(580, 110);
            this.grpBasicInfo.TabIndex = 0;
            this.grpBasicInfo.TabStop = false;
            this.grpBasicInfo.Text = "اطلاعات پایه";
            // 
            // lblOrganizationName
            // 
            this.lblOrganizationName.AutoSize = true;
            this.lblOrganizationName.Location = new System.Drawing.Point(510, 25);
            this.lblOrganizationName.Name = "lblOrganizationName";
            this.lblOrganizationName.Size = new System.Drawing.Size(67, 14);
            this.lblOrganizationName.TabIndex = 0;
            this.lblOrganizationName.Text = "نام سازمان:";
            // 
            // txtOrganizationName
            // 
            this.txtOrganizationName.Enabled = false;
            this.txtOrganizationName.Location = new System.Drawing.Point(200, 22);
            this.txtOrganizationName.MaxLength = 100;
            this.txtOrganizationName.Name = "txtOrganizationName";
            this.txtOrganizationName.Size = new System.Drawing.Size(300, 22);
            this.txtOrganizationName.TabIndex = 1;
            // 
            // lblOrganizationType
            // 
            this.lblOrganizationType.AutoSize = true;
            this.lblOrganizationType.Location = new System.Drawing.Point(120, 25);
            this.lblOrganizationType.Name = "lblOrganizationType";
            this.lblOrganizationType.Size = new System.Drawing.Size(68, 14);
            this.lblOrganizationType.TabIndex = 2;
            this.lblOrganizationType.Text = "نوع سازمان:";
            // 
            // cmbOrganizationType
            // 
            this.cmbOrganizationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOrganizationType.Enabled = false;
            this.cmbOrganizationType.FormattingEnabled = true;
            this.cmbOrganizationType.Items.AddRange(new object[] {
            "دولتی",
            "خصوصی",
            "نیمه دولتی",
            "غیرانتفاعی",
            "NGO",
            "دانشگاه",
            "موسسه تحقیقاتی",
            "شرکت",
            "سازمان",
            "اداره"});
            this.cmbOrganizationType.Location = new System.Drawing.Point(20, 22);
            this.cmbOrganizationType.Name = "cmbOrganizationType";
            this.cmbOrganizationType.Size = new System.Drawing.Size(90, 22);
            this.cmbOrganizationType.TabIndex = 3;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(530, 55);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(39, 14);
            this.lblAddress.TabIndex = 4;
            this.lblAddress.Text = "آدرس:";
            // 
            // txtAddress
            // 
            this.txtAddress.Enabled = false;
            this.txtAddress.Location = new System.Drawing.Point(120, 52);
            this.txtAddress.MaxLength = 200;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(380, 22);
            this.txtAddress.TabIndex = 5;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(520, 82);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(33, 14);
            this.lblPhoneNumber.TabIndex = 6;
            this.lblPhoneNumber.Text = "تلفن:";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Enabled = false;
            this.txtPhoneNumber.Location = new System.Drawing.Point(350, 79);
            this.txtPhoneNumber.MaxLength = 15;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(150, 22);
            this.txtPhoneNumber.TabIndex = 7;
            // 
            // grpContactInfo
            // 
            this.grpContactInfo.Controls.Add(this.lblContactPerson);
            this.grpContactInfo.Controls.Add(this.txtContactPerson);
            this.grpContactInfo.Controls.Add(this.lblContactPersonPhone);
            this.grpContactInfo.Controls.Add(this.txtContactPersonPhone);
            this.grpContactInfo.Controls.Add(this.lblWebsite);
            this.grpContactInfo.Controls.Add(this.txtWebsite);
            this.grpContactInfo.Location = new System.Drawing.Point(597, 129);
            this.grpContactInfo.Name = "grpContactInfo";
            this.grpContactInfo.Size = new System.Drawing.Size(580, 80);
            this.grpContactInfo.TabIndex = 1;
            this.grpContactInfo.TabStop = false;
            this.grpContactInfo.Text = "اطلاعات تماس";
            // 
            // lblContactPerson
            // 
            this.lblContactPerson.AutoSize = true;
            this.lblContactPerson.Location = new System.Drawing.Point(510, 25);
            this.lblContactPerson.Name = "lblContactPerson";
            this.lblContactPerson.Size = new System.Drawing.Size(78, 14);
            this.lblContactPerson.TabIndex = 0;
            this.lblContactPerson.Text = "شخص تماس:";
            // 
            // txtContactPerson
            // 
            this.txtContactPerson.Enabled = false;
            this.txtContactPerson.Location = new System.Drawing.Point(300, 22);
            this.txtContactPerson.MaxLength = 100;
            this.txtContactPerson.Name = "txtContactPerson";
            this.txtContactPerson.Size = new System.Drawing.Size(200, 22);
            this.txtContactPerson.TabIndex = 1;
            // 
            // lblContactPersonPhone
            // 
            this.lblContactPersonPhone.AutoSize = true;
            this.lblContactPersonPhone.Location = new System.Drawing.Point(200, 25);
            this.lblContactPersonPhone.Name = "lblContactPersonPhone";
            this.lblContactPersonPhone.Size = new System.Drawing.Size(104, 14);
            this.lblContactPersonPhone.TabIndex = 2;
            this.lblContactPersonPhone.Text = "تلفن شخص تماس:";
            // 
            // txtContactPersonPhone
            // 
            this.txtContactPersonPhone.Enabled = false;
            this.txtContactPersonPhone.Location = new System.Drawing.Point(80, 22);
            this.txtContactPersonPhone.MaxLength = 15;
            this.txtContactPersonPhone.Name = "txtContactPersonPhone";
            this.txtContactPersonPhone.Size = new System.Drawing.Size(110, 22);
            this.txtContactPersonPhone.TabIndex = 3;
            // 
            // lblWebsite
            // 
            this.lblWebsite.AutoSize = true;
            this.lblWebsite.Location = new System.Drawing.Point(520, 55);
            this.lblWebsite.Name = "lblWebsite";
            this.lblWebsite.Size = new System.Drawing.Size(56, 14);
            this.lblWebsite.TabIndex = 4;
            this.lblWebsite.Text = "وب‌سایت:";
            // 
            // txtWebsite
            // 
            this.txtWebsite.Enabled = false;
            this.txtWebsite.Location = new System.Drawing.Point(200, 52);
            this.txtWebsite.MaxLength = 100;
            this.txtWebsite.Name = "txtWebsite";
            this.txtWebsite.Size = new System.Drawing.Size(300, 22);
            this.txtWebsite.TabIndex = 5;
            // 
            // grpAdditionalInfo
            // 
            this.grpAdditionalInfo.Controls.Add(this.lblNotes);
            this.grpAdditionalInfo.Controls.Add(this.txtNotes);
            this.grpAdditionalInfo.Controls.Add(this.lblCreateDateLabel);
            this.grpAdditionalInfo.Controls.Add(this.lblCreateDate);
            this.grpAdditionalInfo.Controls.Add(this.lblLastMeetingDateLabel);
            this.grpAdditionalInfo.Controls.Add(this.dtpLastMeetingDate);
            this.grpAdditionalInfo.Controls.Add(this.lblMeetingCountLabel);
            this.grpAdditionalInfo.Controls.Add(this.numMeetingCount);
            this.grpAdditionalInfo.Controls.Add(this.chkIsActive);
            this.grpAdditionalInfo.Location = new System.Drawing.Point(11, 13);
            this.grpAdditionalInfo.Name = "grpAdditionalInfo";
            this.grpAdditionalInfo.Size = new System.Drawing.Size(580, 196);
            this.grpAdditionalInfo.TabIndex = 2;
            this.grpAdditionalInfo.TabStop = false;
            this.grpAdditionalInfo.Text = "اطلاعات تکمیلی";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(520, 25);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(56, 14);
            this.lblNotes.TabIndex = 0;
            this.lblNotes.Text = "یادداشت:";
            // 
            // txtNotes
            // 
            this.txtNotes.Enabled = false;
            this.txtNotes.Location = new System.Drawing.Point(100, 22);
            this.txtNotes.MaxLength = 1000;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(400, 80);
            this.txtNotes.TabIndex = 1;
            // 
            // lblCreateDateLabel
            // 
            this.lblCreateDateLabel.AutoSize = true;
            this.lblCreateDateLabel.Location = new System.Drawing.Point(520, 115);
            this.lblCreateDateLabel.Name = "lblCreateDateLabel";
            this.lblCreateDateLabel.Size = new System.Drawing.Size(61, 14);
            this.lblCreateDateLabel.TabIndex = 2;
            this.lblCreateDateLabel.Text = "تاریخ ایجاد:";
            // 
            // lblCreateDate
            // 
            this.lblCreateDate.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblCreateDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCreateDate.Location = new System.Drawing.Point(350, 112);
            this.lblCreateDate.Name = "lblCreateDate";
            this.lblCreateDate.Size = new System.Drawing.Size(150, 23);
            this.lblCreateDate.TabIndex = 3;
            this.lblCreateDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLastMeetingDateLabel
            // 
            this.lblLastMeetingDateLabel.AutoSize = true;
            this.lblLastMeetingDateLabel.Location = new System.Drawing.Point(260, 115);
            this.lblLastMeetingDateLabel.Name = "lblLastMeetingDateLabel";
            this.lblLastMeetingDateLabel.Size = new System.Drawing.Size(75, 14);
            this.lblLastMeetingDateLabel.TabIndex = 4;
            this.lblLastMeetingDateLabel.Text = "آخرین جلسه:";
            // 
            // dtpLastMeetingDate
            // 
            this.dtpLastMeetingDate.Checked = false;
            this.dtpLastMeetingDate.Enabled = false;
            this.dtpLastMeetingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLastMeetingDate.Location = new System.Drawing.Point(100, 112);
            this.dtpLastMeetingDate.Name = "dtpLastMeetingDate";
            this.dtpLastMeetingDate.ShowCheckBox = true;
            this.dtpLastMeetingDate.Size = new System.Drawing.Size(150, 22);
            this.dtpLastMeetingDate.TabIndex = 5;
            // 
            // lblMeetingCountLabel
            // 
            this.lblMeetingCountLabel.AutoSize = true;
            this.lblMeetingCountLabel.Location = new System.Drawing.Point(440, 145);
            this.lblMeetingCountLabel.Name = "lblMeetingCountLabel";
            this.lblMeetingCountLabel.Size = new System.Drawing.Size(79, 14);
            this.lblMeetingCountLabel.TabIndex = 6;
            this.lblMeetingCountLabel.Text = "تعداد جلسات:";
            // 
            // numMeetingCount
            // 
            this.numMeetingCount.Enabled = false;
            this.numMeetingCount.Location = new System.Drawing.Point(350, 142);
            this.numMeetingCount.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numMeetingCount.Name = "numMeetingCount";
            this.numMeetingCount.Size = new System.Drawing.Size(80, 22);
            this.numMeetingCount.TabIndex = 7;
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Enabled = false;
            this.chkIsActive.Location = new System.Drawing.Point(260, 145);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(49, 18);
            this.chkIsActive.TabIndex = 8;
            this.chkIsActive.Text = "فعال";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // OrganizationsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.centerPanel);
            this.Controls.Add(this.bottomPanel);
            this.Controls.Add(this.topPanel);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "OrganizationsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مدیریت سازمان‌ها";
            this.Load += new System.EventHandler(this.OrganizationsForm_Load);
            this.topPanel.ResumeLayout(false);
            this.topFlowPanel.ResumeLayout(false);
            this.topFlowPanel.PerformLayout();
            this.centerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrganizations)).EndInit();
            this.bottomPanel.ResumeLayout(false);
            this.formFlowPanel.ResumeLayout(false);
            this.grpBasicInfo.ResumeLayout(false);
            this.grpBasicInfo.PerformLayout();
            this.grpContactInfo.ResumeLayout(false);
            this.grpContactInfo.PerformLayout();
            this.grpAdditionalInfo.ResumeLayout(false);
            this.grpAdditionalInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMeetingCount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}