
namespace InventoryApp.Views.IndividualForms
{
    partial class IndividualsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
        private System.Windows.Forms.DataGridView dgvIndividuals;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.FlowLayoutPanel formFlowPanel;
        private System.Windows.Forms.GroupBox grpPersonalInfo;
        private System.Windows.Forms.Label lblNationalCode;
        private System.Windows.Forms.TextBox txtNationalCode;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.GroupBox grpWorkInfo;
        private System.Windows.Forms.Label lblOrganizationDept;
        private System.Windows.Forms.TextBox txtOrganizationDept;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblPersonnelCode;
        private System.Windows.Forms.TextBox txtPersonnelCode;
        private System.Windows.Forms.GroupBox grpAdditionalInfo;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblCreateDateLabel;
        private System.Windows.Forms.Label lblLastVisitDateLabel;
        private System.Windows.Forms.DateTimePicker dtpLastVisitDate;
        private System.Windows.Forms.Label lblVisitCountLabel;
        private System.Windows.Forms.NumericUpDown numVisitCount;
        private System.Windows.Forms.CheckBox chkIsActive;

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
            this.dgvIndividuals = new System.Windows.Forms.DataGridView();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.formFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.grpPersonalInfo = new System.Windows.Forms.GroupBox();
            this.lblNationalCode = new System.Windows.Forms.Label();
            this.txtNationalCode = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPhoneNumber = new System.Windows.Forms.Label();
            this.txtPhoneNumber = new System.Windows.Forms.TextBox();
            this.grpWorkInfo = new System.Windows.Forms.GroupBox();
            this.lblOrganizationDept = new System.Windows.Forms.Label();
            this.txtOrganizationDept = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblPersonnelCode = new System.Windows.Forms.Label();
            this.txtPersonnelCode = new System.Windows.Forms.TextBox();
            this.grpAdditionalInfo = new System.Windows.Forms.GroupBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblCreateDateLabel = new System.Windows.Forms.Label();
            this.lblCreateDate = new System.Windows.Forms.Label();
            this.lblLastVisitDateLabel = new System.Windows.Forms.Label();
            this.dtpLastVisitDate = new System.Windows.Forms.DateTimePicker();
            this.lblVisitCountLabel = new System.Windows.Forms.Label();
            this.numVisitCount = new System.Windows.Forms.NumericUpDown();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.topPanel.SuspendLayout();
            this.topFlowPanel.SuspendLayout();
            this.centerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIndividuals)).BeginInit();
            this.bottomPanel.SuspendLayout();
            this.formFlowPanel.SuspendLayout();
            this.grpPersonalInfo.SuspendLayout();
            this.grpWorkInfo.SuspendLayout();
            this.grpAdditionalInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVisitCount)).BeginInit();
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
            this.centerPanel.Controls.Add(this.dgvIndividuals);
            this.centerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.centerPanel.Location = new System.Drawing.Point(0, 50);
            this.centerPanel.Name = "centerPanel";
            this.centerPanel.Padding = new System.Windows.Forms.Padding(10);
            this.centerPanel.Size = new System.Drawing.Size(1200, 380);
            this.centerPanel.TabIndex = 1;
            // 
            // dgvIndividuals
            // 
            this.dgvIndividuals.AllowUserToAddRows = false;
            this.dgvIndividuals.BackgroundColor = System.Drawing.Color.White;
            this.dgvIndividuals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIndividuals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIndividuals.Location = new System.Drawing.Point(10, 10);
            this.dgvIndividuals.MultiSelect = false;
            this.dgvIndividuals.Name = "dgvIndividuals";
            this.dgvIndividuals.ReadOnly = true;
            this.dgvIndividuals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIndividuals.Size = new System.Drawing.Size(1180, 360);
            this.dgvIndividuals.TabIndex = 0;
            this.dgvIndividuals.SelectionChanged += new System.EventHandler(this.DgvIndividuals_SelectionChanged);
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
            this.formFlowPanel.Controls.Add(this.grpPersonalInfo);
            this.formFlowPanel.Controls.Add(this.grpWorkInfo);
            this.formFlowPanel.Controls.Add(this.grpAdditionalInfo);
            this.formFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.formFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.formFlowPanel.Name = "formFlowPanel";
            this.formFlowPanel.Padding = new System.Windows.Forms.Padding(10);
            this.formFlowPanel.Size = new System.Drawing.Size(1200, 270);
            this.formFlowPanel.TabIndex = 0;
            // 
            // grpPersonalInfo
            // 
            this.grpPersonalInfo.Controls.Add(this.lblNationalCode);
            this.grpPersonalInfo.Controls.Add(this.txtNationalCode);
            this.grpPersonalInfo.Controls.Add(this.lblFullName);
            this.grpPersonalInfo.Controls.Add(this.txtFullName);
            this.grpPersonalInfo.Controls.Add(this.lblPhoneNumber);
            this.grpPersonalInfo.Controls.Add(this.txtPhoneNumber);
            this.grpPersonalInfo.Location = new System.Drawing.Point(597, 13);
            this.grpPersonalInfo.Name = "grpPersonalInfo";
            this.grpPersonalInfo.Size = new System.Drawing.Size(580, 80);
            this.grpPersonalInfo.TabIndex = 0;
            this.grpPersonalInfo.TabStop = false;
            this.grpPersonalInfo.Text = "اطلاعات شخصی";
            // 
            // lblNationalCode
            // 
            this.lblNationalCode.AutoSize = true;
            this.lblNationalCode.Location = new System.Drawing.Point(520, 25);
            this.lblNationalCode.Name = "lblNationalCode";
            this.lblNationalCode.Size = new System.Drawing.Size(50, 14);
            this.lblNationalCode.TabIndex = 0;
            this.lblNationalCode.Text = "کد ملی:";
            // 
            // txtNationalCode
            // 
            this.txtNationalCode.Enabled = false;
            this.txtNationalCode.Location = new System.Drawing.Point(350, 22);
            this.txtNationalCode.MaxLength = 10;
            this.txtNationalCode.Name = "txtNationalCode";
            this.txtNationalCode.Size = new System.Drawing.Size(150, 22);
            this.txtNationalCode.TabIndex = 1;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(480, 55);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(103, 14);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "نام و نام خانوادگی:";
            // 
            // txtFullName
            // 
            this.txtFullName.Enabled = false;
            this.txtFullName.Location = new System.Drawing.Point(176, 52);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(300, 22);
            this.txtFullName.TabIndex = 3;
            // 
            // lblPhoneNumber
            // 
            this.lblPhoneNumber.AutoSize = true;
            this.lblPhoneNumber.Location = new System.Drawing.Point(280, 25);
            this.lblPhoneNumber.Name = "lblPhoneNumber";
            this.lblPhoneNumber.Size = new System.Drawing.Size(70, 14);
            this.lblPhoneNumber.TabIndex = 4;
            this.lblPhoneNumber.Text = "شماره تلفن:";
            // 
            // txtPhoneNumber
            // 
            this.txtPhoneNumber.Enabled = false;
            this.txtPhoneNumber.Location = new System.Drawing.Point(120, 22);
            this.txtPhoneNumber.MaxLength = 15;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Size = new System.Drawing.Size(150, 22);
            this.txtPhoneNumber.TabIndex = 5;
            // 
            // grpWorkInfo
            // 
            this.grpWorkInfo.Controls.Add(this.lblOrganizationDept);
            this.grpWorkInfo.Controls.Add(this.txtOrganizationDept);
            this.grpWorkInfo.Controls.Add(this.lblPosition);
            this.grpWorkInfo.Controls.Add(this.txtPosition);
            this.grpWorkInfo.Controls.Add(this.lblPersonnelCode);
            this.grpWorkInfo.Controls.Add(this.txtPersonnelCode);
            this.grpWorkInfo.Location = new System.Drawing.Point(597, 99);
            this.grpWorkInfo.Name = "grpWorkInfo";
            this.grpWorkInfo.Size = new System.Drawing.Size(580, 100);
            this.grpWorkInfo.TabIndex = 1;
            this.grpWorkInfo.TabStop = false;
            this.grpWorkInfo.Text = "اطلاعات شغلی";
            // 
            // lblOrganizationDept
            // 
            this.lblOrganizationDept.AutoSize = true;
            this.lblOrganizationDept.Location = new System.Drawing.Point(500, 25);
            this.lblOrganizationDept.Name = "lblOrganizationDept";
            this.lblOrganizationDept.Size = new System.Drawing.Size(81, 14);
            this.lblOrganizationDept.TabIndex = 0;
            this.lblOrganizationDept.Text = "بخش/سازمان:";
            // 
            // txtOrganizationDept
            // 
            this.txtOrganizationDept.Enabled = false;
            this.txtOrganizationDept.Location = new System.Drawing.Point(300, 22);
            this.txtOrganizationDept.MaxLength = 100;
            this.txtOrganizationDept.Name = "txtOrganizationDept";
            this.txtOrganizationDept.Size = new System.Drawing.Size(200, 22);
            this.txtOrganizationDept.TabIndex = 1;
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(250, 25);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(41, 14);
            this.lblPosition.TabIndex = 2;
            this.lblPosition.Text = "سمت:";
            // 
            // txtPosition
            // 
            this.txtPosition.Enabled = false;
            this.txtPosition.Location = new System.Drawing.Point(94, 21);
            this.txtPosition.MaxLength = 50;
            this.txtPosition.Name = "txtPosition";
            this.txtPosition.Size = new System.Drawing.Size(150, 22);
            this.txtPosition.TabIndex = 3;
            // 
            // lblPersonnelCode
            // 
            this.lblPersonnelCode.AutoSize = true;
            this.lblPersonnelCode.Location = new System.Drawing.Point(510, 55);
            this.lblPersonnelCode.Name = "lblPersonnelCode";
            this.lblPersonnelCode.Size = new System.Drawing.Size(68, 14);
            this.lblPersonnelCode.TabIndex = 4;
            this.lblPersonnelCode.Text = "کد پرسنلی:";
            // 
            // txtPersonnelCode
            // 
            this.txtPersonnelCode.Enabled = false;
            this.txtPersonnelCode.Location = new System.Drawing.Point(350, 52);
            this.txtPersonnelCode.MaxLength = 20;
            this.txtPersonnelCode.Name = "txtPersonnelCode";
            this.txtPersonnelCode.Size = new System.Drawing.Size(150, 22);
            this.txtPersonnelCode.TabIndex = 5;
            // 
            // grpAdditionalInfo
            // 
            this.grpAdditionalInfo.Controls.Add(this.lblNotes);
            this.grpAdditionalInfo.Controls.Add(this.txtNotes);
            this.grpAdditionalInfo.Controls.Add(this.lblCreateDateLabel);
            this.grpAdditionalInfo.Controls.Add(this.lblCreateDate);
            this.grpAdditionalInfo.Controls.Add(this.lblLastVisitDateLabel);
            this.grpAdditionalInfo.Controls.Add(this.dtpLastVisitDate);
            this.grpAdditionalInfo.Controls.Add(this.lblVisitCountLabel);
            this.grpAdditionalInfo.Controls.Add(this.numVisitCount);
            this.grpAdditionalInfo.Controls.Add(this.chkIsActive);
            this.grpAdditionalInfo.Location = new System.Drawing.Point(11, 13);
            this.grpAdditionalInfo.Name = "grpAdditionalInfo";
            this.grpAdditionalInfo.Size = new System.Drawing.Size(580, 166);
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
            this.txtNotes.Location = new System.Drawing.Point(27, 20);
            this.txtNotes.MaxLength = 1000;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(485, 60);
            this.txtNotes.TabIndex = 1;
            // 
            // lblCreateDateLabel
            // 
            this.lblCreateDateLabel.AutoSize = true;
            this.lblCreateDateLabel.Location = new System.Drawing.Point(517, 123);
            this.lblCreateDateLabel.Name = "lblCreateDateLabel";
            this.lblCreateDateLabel.Size = new System.Drawing.Size(61, 14);
            this.lblCreateDateLabel.TabIndex = 2;
            this.lblCreateDateLabel.Text = "تاریخ ایجاد:";
            // 
            // lblCreateDate
            // 
            this.lblCreateDate.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblCreateDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCreateDate.Location = new System.Drawing.Point(347, 120);
            this.lblCreateDate.Name = "lblCreateDate";
            this.lblCreateDate.Size = new System.Drawing.Size(150, 23);
            this.lblCreateDate.TabIndex = 3;
            this.lblCreateDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLastVisitDateLabel
            // 
            this.lblLastVisitDateLabel.AutoSize = true;
            this.lblLastVisitDateLabel.Location = new System.Drawing.Point(277, 123);
            this.lblLastVisitDateLabel.Name = "lblLastVisitDateLabel";
            this.lblLastVisitDateLabel.Size = new System.Drawing.Size(70, 14);
            this.lblLastVisitDateLabel.TabIndex = 4;
            this.lblLastVisitDateLabel.Text = "آخرین بازدید:";
            // 
            // dtpLastVisitDate
            // 
            this.dtpLastVisitDate.Checked = false;
            this.dtpLastVisitDate.Enabled = false;
            this.dtpLastVisitDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLastVisitDate.Location = new System.Drawing.Point(117, 120);
            this.dtpLastVisitDate.Name = "dtpLastVisitDate";
            this.dtpLastVisitDate.ShowCheckBox = true;
            this.dtpLastVisitDate.Size = new System.Drawing.Size(150, 22);
            this.dtpLastVisitDate.TabIndex = 5;
            // 
            // lblVisitCountLabel
            // 
            this.lblVisitCountLabel.AutoSize = true;
            this.lblVisitCountLabel.Location = new System.Drawing.Point(509, 96);
            this.lblVisitCountLabel.Name = "lblVisitCountLabel";
            this.lblVisitCountLabel.Size = new System.Drawing.Size(67, 14);
            this.lblVisitCountLabel.TabIndex = 6;
            this.lblVisitCountLabel.Text = "تعداد بازدید:";
            // 
            // numVisitCount
            // 
            this.numVisitCount.Enabled = false;
            this.numVisitCount.Location = new System.Drawing.Point(417, 88);
            this.numVisitCount.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numVisitCount.Name = "numVisitCount";
            this.numVisitCount.Size = new System.Drawing.Size(80, 22);
            this.numVisitCount.TabIndex = 7;
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Enabled = false;
            this.chkIsActive.Location = new System.Drawing.Point(27, 120);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(49, 18);
            this.chkIsActive.TabIndex = 8;
            this.chkIsActive.Text = "فعال";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // IndividualsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.centerPanel);
            this.Controls.Add(this.bottomPanel);
            this.Controls.Add(this.topPanel);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.Name = "IndividualsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مدیریت اشخاص";
            this.topPanel.ResumeLayout(false);
            this.topFlowPanel.ResumeLayout(false);
            this.topFlowPanel.PerformLayout();
            this.centerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIndividuals)).EndInit();
            this.bottomPanel.ResumeLayout(false);
            this.formFlowPanel.ResumeLayout(false);
            this.grpPersonalInfo.ResumeLayout(false);
            this.grpPersonalInfo.PerformLayout();
            this.grpWorkInfo.ResumeLayout(false);
            this.grpWorkInfo.PerformLayout();
            this.grpAdditionalInfo.ResumeLayout(false);
            this.grpAdditionalInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numVisitCount)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblCreateDate;
    }

    #endregion
}
