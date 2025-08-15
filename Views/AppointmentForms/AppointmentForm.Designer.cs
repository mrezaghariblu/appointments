
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryApp.Views.AppointmentForms
{
    partial class AppointmentForm
    {
        private System.ComponentModel.IContainer components = null;

        // Data Controls
        private GroupBox groupBoxData;
        private DataGridView dataGridViewAppointments;

        // Form Controls - Basic Info
        private GroupBox groupBoxBasicInfo;
        private Label labelAppointmentType;
        private ComboBox comboBoxAppointmentType;
        private Label labelParticipantType;
        private ComboBox comboBoxParticipantType;
        private Label labelIndividual;
        private ComboBox comboBoxIndividual;
        private Label labelOrganization;
        private ComboBox comboBoxOrganization;
        private CheckBox checkBoxIsGroupMeeting;
        private Label labelGroupSize;
        private NumericUpDown numericUpDownGroupSize;
        private Label labelGroupDescription;
        private TextBox textBoxGroupDescription;

        // Form Controls - Date & Time
        private GroupBox groupBoxDateTime;
        private Label labelAppointmentDate;
        private DateTimePicker dateTimePickerAppointmentDate;
        private TextBox textBoxShamsiDate;
        private Label labelStartTime;
        private DateTimePicker dateTimePickerStartTime;
        private Label labelEndTime;
        private DateTimePicker dateTimePickerEndTime;
        private CheckBox checkBoxActualStartTime;
        private DateTimePicker dateTimePickerActualStartTime;
        private CheckBox checkBoxActualEndTime;
        private DateTimePicker dateTimePickerActualEndTime;

        // Form Controls - Details
        private GroupBox groupBoxDetails;
        private Label labelLocation;
        private ComboBox comboBoxLocation;
        private Label labelSubject;
        private TextBox textBoxSubject;
        private Label labelDescription;
        private TextBox textBoxDescription;
        private Label labelStatus;
        private ComboBox comboBoxStatus;
        private Label labelPriority;
        private ComboBox comboBoxPriority;
        private Label labelAccompanying;
        private TextBox textBoxAccompanyingPersons;
        private Label labelNotes;
        private TextBox textBoxNotes;

        // Action Buttons
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonClear;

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
            this.groupBoxBasicInfo = new System.Windows.Forms.GroupBox();
            this.labelAppointmentType = new System.Windows.Forms.Label();
            this.comboBoxAppointmentType = new System.Windows.Forms.ComboBox();
            this.labelParticipantType = new System.Windows.Forms.Label();
            this.comboBoxParticipantType = new System.Windows.Forms.ComboBox();
            this.labelIndividual = new System.Windows.Forms.Label();
            this.comboBoxIndividual = new System.Windows.Forms.ComboBox();
            this.labelOrganization = new System.Windows.Forms.Label();
            this.comboBoxOrganization = new System.Windows.Forms.ComboBox();
            this.checkBoxIsGroupMeeting = new System.Windows.Forms.CheckBox();
            this.labelGroupSize = new System.Windows.Forms.Label();
            this.numericUpDownGroupSize = new System.Windows.Forms.NumericUpDown();
            this.labelGroupDescription = new System.Windows.Forms.Label();
            this.textBoxGroupDescription = new System.Windows.Forms.TextBox();
            this.groupBoxDateTime = new System.Windows.Forms.GroupBox();
            this.checkBoxActualEndTime = new System.Windows.Forms.CheckBox();
            this.dateTimePickerActualEndTime = new System.Windows.Forms.DateTimePicker();
            this.checkBoxActualStartTime = new System.Windows.Forms.CheckBox();
            this.dateTimePickerActualStartTime = new System.Windows.Forms.DateTimePicker();
            this.labelEndTime = new System.Windows.Forms.Label();
            this.dateTimePickerEndTime = new System.Windows.Forms.DateTimePicker();
            this.labelStartTime = new System.Windows.Forms.Label();
            this.dateTimePickerStartTime = new System.Windows.Forms.DateTimePicker();
            this.textBoxShamsiDate = new System.Windows.Forms.TextBox();
            this.labelAppointmentDate = new System.Windows.Forms.Label();
            this.dateTimePickerAppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.groupBoxDetails = new System.Windows.Forms.GroupBox();
            this.labelMeetingType = new System.Windows.Forms.Label();
            this.comboBoxMeetingType = new System.Windows.Forms.ComboBox();
            this.labelLocation = new System.Windows.Forms.Label();
            this.comboBoxLocation = new System.Windows.Forms.ComboBox();
            this.labelSubject = new System.Windows.Forms.Label();
            this.textBoxSubject = new System.Windows.Forms.TextBox();
            this.labelDescription = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.labelPriority = new System.Windows.Forms.Label();
            this.comboBoxPriority = new System.Windows.Forms.ComboBox();
            this.labelAccompanying = new System.Windows.Forms.Label();
            this.textBoxAccompanyingPersons = new System.Windows.Forms.TextBox();
            this.labelNotes = new System.Windows.Forms.Label();
            this.textBoxNotes = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.groupBoxData = new System.Windows.Forms.GroupBox();
            this.dataGridViewAppointments = new System.Windows.Forms.DataGridView();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.groupBoxSearch = new System.Windows.Forms.GroupBox();
            this.groupBoxBasicInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGroupSize)).BeginInit();
            this.groupBoxDateTime.SuspendLayout();
            this.groupBoxDetails.SuspendLayout();
            this.groupBoxData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAppointments)).BeginInit();
            this.groupBoxSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxBasicInfo
            // 
            this.groupBoxBasicInfo.Controls.Add(this.labelAppointmentType);
            this.groupBoxBasicInfo.Controls.Add(this.comboBoxAppointmentType);
            this.groupBoxBasicInfo.Controls.Add(this.labelParticipantType);
            this.groupBoxBasicInfo.Controls.Add(this.comboBoxParticipantType);
            this.groupBoxBasicInfo.Controls.Add(this.labelIndividual);
            this.groupBoxBasicInfo.Controls.Add(this.comboBoxIndividual);
            this.groupBoxBasicInfo.Controls.Add(this.labelOrganization);
            this.groupBoxBasicInfo.Controls.Add(this.comboBoxOrganization);
            this.groupBoxBasicInfo.Controls.Add(this.checkBoxIsGroupMeeting);
            this.groupBoxBasicInfo.Controls.Add(this.labelGroupSize);
            this.groupBoxBasicInfo.Controls.Add(this.numericUpDownGroupSize);
            this.groupBoxBasicInfo.Controls.Add(this.labelGroupDescription);
            this.groupBoxBasicInfo.Controls.Add(this.textBoxGroupDescription);
            this.groupBoxBasicInfo.Location = new System.Drawing.Point(10, 1);
            this.groupBoxBasicInfo.Name = "groupBoxBasicInfo";
            this.groupBoxBasicInfo.Size = new System.Drawing.Size(437, 142);
            this.groupBoxBasicInfo.TabIndex = 1;
            this.groupBoxBasicInfo.TabStop = false;
            this.groupBoxBasicInfo.Text = "اطلاعات پایه";
            this.groupBoxBasicInfo.Enter += new System.EventHandler(this.groupBoxBasicInfo_Enter);
            // 
            // labelAppointmentType
            // 
            this.labelAppointmentType.AutoSize = true;
            this.labelAppointmentType.Location = new System.Drawing.Point(379, 30);
            this.labelAppointmentType.Name = "labelAppointmentType";
            this.labelAppointmentType.Size = new System.Drawing.Size(56, 13);
            this.labelAppointmentType.TabIndex = 0;
            this.labelAppointmentType.Text = "نوع ملاقات";
            // 
            // comboBoxAppointmentType
            // 
            this.comboBoxAppointmentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxAppointmentType.Location = new System.Drawing.Point(223, 27);
            this.comboBoxAppointmentType.Name = "comboBoxAppointmentType";
            this.comboBoxAppointmentType.Size = new System.Drawing.Size(150, 21);
            this.comboBoxAppointmentType.TabIndex = 1;
            // 
            // labelParticipantType
            // 
            this.labelParticipantType.AutoSize = true;
            this.labelParticipantType.Location = new System.Drawing.Point(166, 30);
            this.labelParticipantType.Name = "labelParticipantType";
            this.labelParticipantType.Size = new System.Drawing.Size(47, 13);
            this.labelParticipantType.TabIndex = 2;
            this.labelParticipantType.Text = "نوع طرف";
            // 
            // comboBoxParticipantType
            // 
            this.comboBoxParticipantType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxParticipantType.Location = new System.Drawing.Point(11, 26);
            this.comboBoxParticipantType.Name = "comboBoxParticipantType";
            this.comboBoxParticipantType.Size = new System.Drawing.Size(150, 21);
            this.comboBoxParticipantType.TabIndex = 3;
            this.comboBoxParticipantType.SelectedIndexChanged += new System.EventHandler(this.comboBoxParticipantType_SelectedIndexChanged);
            // 
            // labelIndividual
            // 
            this.labelIndividual.AutoSize = true;
            this.labelIndividual.Location = new System.Drawing.Point(382, 66);
            this.labelIndividual.Name = "labelIndividual";
            this.labelIndividual.Size = new System.Drawing.Size(22, 13);
            this.labelIndividual.TabIndex = 4;
            this.labelIndividual.Text = "فرد";
            // 
            // comboBoxIndividual
            // 
            this.comboBoxIndividual.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxIndividual.Enabled = false;
            this.comboBoxIndividual.Location = new System.Drawing.Point(223, 62);
            this.comboBoxIndividual.Name = "comboBoxIndividual";
            this.comboBoxIndividual.Size = new System.Drawing.Size(150, 21);
            this.comboBoxIndividual.TabIndex = 5;
            // 
            // labelOrganization
            // 
            this.labelOrganization.AutoSize = true;
            this.labelOrganization.Location = new System.Drawing.Point(172, 65);
            this.labelOrganization.Name = "labelOrganization";
            this.labelOrganization.Size = new System.Drawing.Size(41, 13);
            this.labelOrganization.TabIndex = 6;
            this.labelOrganization.Text = "سازمان";
            // 
            // comboBoxOrganization
            // 
            this.comboBoxOrganization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxOrganization.Enabled = false;
            this.comboBoxOrganization.Location = new System.Drawing.Point(11, 61);
            this.comboBoxOrganization.Name = "comboBoxOrganization";
            this.comboBoxOrganization.Size = new System.Drawing.Size(150, 21);
            this.comboBoxOrganization.TabIndex = 7;
            // 
            // checkBoxIsGroupMeeting
            // 
            this.checkBoxIsGroupMeeting.AutoSize = true;
            this.checkBoxIsGroupMeeting.Location = new System.Drawing.Point(337, 103);
            this.checkBoxIsGroupMeeting.Name = "checkBoxIsGroupMeeting";
            this.checkBoxIsGroupMeeting.Size = new System.Drawing.Size(94, 17);
            this.checkBoxIsGroupMeeting.TabIndex = 8;
            this.checkBoxIsGroupMeeting.Text = "ملاقات گروهی";
            this.checkBoxIsGroupMeeting.UseVisualStyleBackColor = true;
            this.checkBoxIsGroupMeeting.CheckedChanged += new System.EventHandler(this.checkBoxIsGroupMeeting_CheckedChanged);
            // 
            // labelGroupSize
            // 
            this.labelGroupSize.AutoSize = true;
            this.labelGroupSize.Location = new System.Drawing.Point(299, 106);
            this.labelGroupSize.Name = "labelGroupSize";
            this.labelGroupSize.Size = new System.Drawing.Size(30, 13);
            this.labelGroupSize.TabIndex = 9;
            this.labelGroupSize.Text = "تعداد";
            // 
            // numericUpDownGroupSize
            // 
            this.numericUpDownGroupSize.Enabled = false;
            this.numericUpDownGroupSize.Location = new System.Drawing.Point(223, 102);
            this.numericUpDownGroupSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownGroupSize.Name = "numericUpDownGroupSize";
            this.numericUpDownGroupSize.Size = new System.Drawing.Size(70, 21);
            this.numericUpDownGroupSize.TabIndex = 10;
            this.numericUpDownGroupSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelGroupDescription
            // 
            this.labelGroupDescription.AutoSize = true;
            this.labelGroupDescription.Location = new System.Drawing.Point(166, 105);
            this.labelGroupDescription.Name = "labelGroupDescription";
            this.labelGroupDescription.Size = new System.Drawing.Size(47, 13);
            this.labelGroupDescription.TabIndex = 11;
            this.labelGroupDescription.Text = "توضیحات";
            // 
            // textBoxGroupDescription
            // 
            this.textBoxGroupDescription.Enabled = false;
            this.textBoxGroupDescription.Location = new System.Drawing.Point(11, 97);
            this.textBoxGroupDescription.Multiline = true;
            this.textBoxGroupDescription.Name = "textBoxGroupDescription";
            this.textBoxGroupDescription.Size = new System.Drawing.Size(150, 34);
            this.textBoxGroupDescription.TabIndex = 12;
            this.textBoxGroupDescription.TextChanged += new System.EventHandler(this.textBoxGroupDescription_TextChanged);
            // 
            // groupBoxDateTime
            // 
            this.groupBoxDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxDateTime.Controls.Add(this.checkBoxActualEndTime);
            this.groupBoxDateTime.Controls.Add(this.dateTimePickerActualEndTime);
            this.groupBoxDateTime.Controls.Add(this.checkBoxActualStartTime);
            this.groupBoxDateTime.Controls.Add(this.dateTimePickerActualStartTime);
            this.groupBoxDateTime.Controls.Add(this.labelEndTime);
            this.groupBoxDateTime.Controls.Add(this.dateTimePickerEndTime);
            this.groupBoxDateTime.Controls.Add(this.labelStartTime);
            this.groupBoxDateTime.Controls.Add(this.dateTimePickerStartTime);
            this.groupBoxDateTime.Controls.Add(this.textBoxShamsiDate);
            this.groupBoxDateTime.Controls.Add(this.labelAppointmentDate);
            this.groupBoxDateTime.Controls.Add(this.dateTimePickerAppointmentDate);
            this.groupBoxDateTime.Location = new System.Drawing.Point(454, 1);
            this.groupBoxDateTime.Name = "groupBoxDateTime";
            this.groupBoxDateTime.Size = new System.Drawing.Size(395, 142);
            this.groupBoxDateTime.TabIndex = 2;
            this.groupBoxDateTime.TabStop = false;
            this.groupBoxDateTime.Text = "زمان‌بندی";
            // 
            // checkBoxActualEndTime
            // 
            this.checkBoxActualEndTime.AutoSize = true;
            this.checkBoxActualEndTime.Location = new System.Drawing.Point(110, 96);
            this.checkBoxActualEndTime.Name = "checkBoxActualEndTime";
            this.checkBoxActualEndTime.Size = new System.Drawing.Size(78, 17);
            this.checkBoxActualEndTime.TabIndex = 11;
            this.checkBoxActualEndTime.Text = "پایان واقعی";
            this.checkBoxActualEndTime.UseVisualStyleBackColor = true;
            this.checkBoxActualEndTime.CheckedChanged += new System.EventHandler(this.checkBoxActualEndTime_CheckedChanged);
            // 
            // dateTimePickerActualEndTime
            // 
            this.dateTimePickerActualEndTime.Enabled = false;
            this.dateTimePickerActualEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerActualEndTime.Location = new System.Drawing.Point(5, 94);
            this.dateTimePickerActualEndTime.Name = "dateTimePickerActualEndTime";
            this.dateTimePickerActualEndTime.ShowUpDown = true;
            this.dateTimePickerActualEndTime.Size = new System.Drawing.Size(100, 21);
            this.dateTimePickerActualEndTime.TabIndex = 12;
            // 
            // checkBoxActualStartTime
            // 
            this.checkBoxActualStartTime.AutoSize = true;
            this.checkBoxActualStartTime.Location = new System.Drawing.Point(302, 96);
            this.checkBoxActualStartTime.Name = "checkBoxActualStartTime";
            this.checkBoxActualStartTime.Size = new System.Drawing.Size(87, 17);
            this.checkBoxActualStartTime.TabIndex = 9;
            this.checkBoxActualStartTime.Text = "شروع واقعی";
            this.checkBoxActualStartTime.UseVisualStyleBackColor = true;
            this.checkBoxActualStartTime.CheckedChanged += new System.EventHandler(this.checkBoxActualStartTime_CheckedChanged);
            // 
            // dateTimePickerActualStartTime
            // 
            this.dateTimePickerActualStartTime.Enabled = false;
            this.dateTimePickerActualStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerActualStartTime.Location = new System.Drawing.Point(198, 94);
            this.dateTimePickerActualStartTime.Name = "dateTimePickerActualStartTime";
            this.dateTimePickerActualStartTime.ShowUpDown = true;
            this.dateTimePickerActualStartTime.Size = new System.Drawing.Size(100, 21);
            this.dateTimePickerActualStartTime.TabIndex = 10;
            // 
            // labelEndTime
            // 
            this.labelEndTime.AutoSize = true;
            this.labelEndTime.Location = new System.Drawing.Point(110, 62);
            this.labelEndTime.Name = "labelEndTime";
            this.labelEndTime.Size = new System.Drawing.Size(49, 13);
            this.labelEndTime.TabIndex = 13;
            this.labelEndTime.Text = "زمان پایان";
            // 
            // dateTimePickerEndTime
            // 
            this.dateTimePickerEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerEndTime.Location = new System.Drawing.Point(5, 59);
            this.dateTimePickerEndTime.Name = "dateTimePickerEndTime";
            this.dateTimePickerEndTime.ShowUpDown = true;
            this.dateTimePickerEndTime.Size = new System.Drawing.Size(100, 21);
            this.dateTimePickerEndTime.TabIndex = 7;
            // 
            // labelStartTime
            // 
            this.labelStartTime.AutoSize = true;
            this.labelStartTime.Location = new System.Drawing.Point(304, 61);
            this.labelStartTime.Name = "labelStartTime";
            this.labelStartTime.Size = new System.Drawing.Size(58, 13);
            this.labelStartTime.TabIndex = 14;
            this.labelStartTime.Text = "زمان شروع";
            // 
            // dateTimePickerStartTime
            // 
            this.dateTimePickerStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dateTimePickerStartTime.Location = new System.Drawing.Point(198, 58);
            this.dateTimePickerStartTime.Name = "dateTimePickerStartTime";
            this.dateTimePickerStartTime.ShowUpDown = true;
            this.dateTimePickerStartTime.Size = new System.Drawing.Size(100, 21);
            this.dateTimePickerStartTime.TabIndex = 5;
            // 
            // textBoxShamsiDate
            // 
            this.textBoxShamsiDate.Location = new System.Drawing.Point(5, 23);
            this.textBoxShamsiDate.Name = "textBoxShamsiDate";
            this.textBoxShamsiDate.ReadOnly = true;
            this.textBoxShamsiDate.Size = new System.Drawing.Size(100, 21);
            this.textBoxShamsiDate.TabIndex = 3;
            // 
            // labelAppointmentDate
            // 
            this.labelAppointmentDate.AutoSize = true;
            this.labelAppointmentDate.Location = new System.Drawing.Point(308, 26);
            this.labelAppointmentDate.Name = "labelAppointmentDate";
            this.labelAppointmentDate.Size = new System.Drawing.Size(28, 13);
            this.labelAppointmentDate.TabIndex = 15;
            this.labelAppointmentDate.Text = "تاریخ";
            // 
            // dateTimePickerAppointmentDate
            // 
            this.dateTimePickerAppointmentDate.Location = new System.Drawing.Point(148, 23);
            this.dateTimePickerAppointmentDate.Name = "dateTimePickerAppointmentDate";
            this.dateTimePickerAppointmentDate.Size = new System.Drawing.Size(150, 21);
            this.dateTimePickerAppointmentDate.TabIndex = 1;
            this.dateTimePickerAppointmentDate.ValueChanged += new System.EventHandler(this.dateTimePickerAppointmentDate_ValueChanged);
            // 
            // groupBoxDetails
            // 
            this.groupBoxDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxDetails.Controls.Add(this.labelMeetingType);
            this.groupBoxDetails.Controls.Add(this.comboBoxMeetingType);
            this.groupBoxDetails.Controls.Add(this.labelLocation);
            this.groupBoxDetails.Controls.Add(this.comboBoxLocation);
            this.groupBoxDetails.Controls.Add(this.labelSubject);
            this.groupBoxDetails.Controls.Add(this.textBoxSubject);
            this.groupBoxDetails.Controls.Add(this.labelDescription);
            this.groupBoxDetails.Controls.Add(this.textBoxDescription);
            this.groupBoxDetails.Controls.Add(this.labelStatus);
            this.groupBoxDetails.Controls.Add(this.comboBoxStatus);
            this.groupBoxDetails.Controls.Add(this.labelPriority);
            this.groupBoxDetails.Controls.Add(this.comboBoxPriority);
            this.groupBoxDetails.Controls.Add(this.labelAccompanying);
            this.groupBoxDetails.Controls.Add(this.textBoxAccompanyingPersons);
            this.groupBoxDetails.Controls.Add(this.labelNotes);
            this.groupBoxDetails.Controls.Add(this.textBoxNotes);
            this.groupBoxDetails.Controls.Add(this.buttonAdd);
            this.groupBoxDetails.Controls.Add(this.buttonUpdate);
            this.groupBoxDetails.Controls.Add(this.buttonDelete);
            this.groupBoxDetails.Controls.Add(this.buttonClear);
            this.groupBoxDetails.Location = new System.Drawing.Point(10, 149);
            this.groupBoxDetails.Name = "groupBoxDetails";
            this.groupBoxDetails.Size = new System.Drawing.Size(839, 144);
            this.groupBoxDetails.TabIndex = 3;
            this.groupBoxDetails.TabStop = false;
            this.groupBoxDetails.Text = "جزئیات ملاقات";
            // 
            // labelMeetingType
            // 
            this.labelMeetingType.AutoSize = true;
            this.labelMeetingType.Location = new System.Drawing.Point(783, 64);
            this.labelMeetingType.Name = "labelMeetingType";
            this.labelMeetingType.Size = new System.Drawing.Size(54, 13);
            this.labelMeetingType.TabIndex = 24;
            this.labelMeetingType.Text = "نوع جلسه";
            // 
            // comboBoxMeetingType
            // 
            this.comboBoxMeetingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMeetingType.Location = new System.Drawing.Point(629, 60);
            this.comboBoxMeetingType.Name = "comboBoxMeetingType";
            this.comboBoxMeetingType.Size = new System.Drawing.Size(150, 21);
            this.comboBoxMeetingType.TabIndex = 25;
            this.comboBoxMeetingType.SelectedIndexChanged += new System.EventHandler(this.comboBoxMeetingType_SelectedIndexChanged);
            // 
            // labelLocation
            // 
            this.labelLocation.AutoSize = true;
            this.labelLocation.Location = new System.Drawing.Point(785, 28);
            this.labelLocation.Name = "labelLocation";
            this.labelLocation.Size = new System.Drawing.Size(29, 13);
            this.labelLocation.TabIndex = 0;
            this.labelLocation.Text = "مکان";
            // 
            // comboBoxLocation
            // 
            this.comboBoxLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxLocation.Location = new System.Drawing.Point(629, 24);
            this.comboBoxLocation.Name = "comboBoxLocation";
            this.comboBoxLocation.Size = new System.Drawing.Size(150, 21);
            this.comboBoxLocation.TabIndex = 1;
            // 
            // labelSubject
            // 
            this.labelSubject.AutoSize = true;
            this.labelSubject.Location = new System.Drawing.Point(575, 27);
            this.labelSubject.Name = "labelSubject";
            this.labelSubject.Size = new System.Drawing.Size(39, 13);
            this.labelSubject.TabIndex = 2;
            this.labelSubject.Text = "موضوع";
            // 
            // textBoxSubject
            // 
            this.textBoxSubject.Location = new System.Drawing.Point(483, 24);
            this.textBoxSubject.Name = "textBoxSubject";
            this.textBoxSubject.Size = new System.Drawing.Size(90, 21);
            this.textBoxSubject.TabIndex = 2;
            // 
            // labelDescription
            // 
            this.labelDescription.AutoSize = true;
            this.labelDescription.Location = new System.Drawing.Point(576, 60);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(47, 13);
            this.labelDescription.TabIndex = 3;
            this.labelDescription.Text = "توضیحات";
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(293, 59);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.Size = new System.Drawing.Size(280, 34);
            this.textBoxDescription.TabIndex = 3;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(102, 25);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(41, 13);
            this.labelStatus.TabIndex = 5;
            this.labelStatus.Text = "وضعیت";
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.Location = new System.Drawing.Point(8, 24);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(90, 21);
            this.comboBoxStatus.TabIndex = 5;
            // 
            // labelPriority
            // 
            this.labelPriority.AutoSize = true;
            this.labelPriority.Location = new System.Drawing.Point(244, 27);
            this.labelPriority.Name = "labelPriority";
            this.labelPriority.Size = new System.Drawing.Size(36, 13);
            this.labelPriority.TabIndex = 6;
            this.labelPriority.Text = "اولویت";
            this.labelPriority.Click += new System.EventHandler(this.labelPriority_Click);
            // 
            // comboBoxPriority
            // 
            this.comboBoxPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPriority.Location = new System.Drawing.Point(151, 24);
            this.comboBoxPriority.Name = "comboBoxPriority";
            this.comboBoxPriority.Size = new System.Drawing.Size(90, 21);
            this.comboBoxPriority.TabIndex = 6;
            this.comboBoxPriority.SelectedIndexChanged += new System.EventHandler(this.comboBoxPriority_SelectedIndexChanged);
            // 
            // labelAccompanying
            // 
            this.labelAccompanying.AutoSize = true;
            this.labelAccompanying.Location = new System.Drawing.Point(387, 27);
            this.labelAccompanying.Name = "labelAccompanying";
            this.labelAccompanying.Size = new System.Drawing.Size(88, 13);
            this.labelAccompanying.TabIndex = 7;
            this.labelAccompanying.Text = "همراهان (توضیح)";
            this.labelAccompanying.Click += new System.EventHandler(this.labelAccompanying_Click);
            // 
            // textBoxAccompanyingPersons
            // 
            this.textBoxAccompanyingPersons.Location = new System.Drawing.Point(293, 24);
            this.textBoxAccompanyingPersons.Name = "textBoxAccompanyingPersons";
            this.textBoxAccompanyingPersons.Size = new System.Drawing.Size(90, 21);
            this.textBoxAccompanyingPersons.TabIndex = 7;
            // 
            // labelNotes
            // 
            this.labelNotes.AutoSize = true;
            this.labelNotes.Location = new System.Drawing.Point(244, 60);
            this.labelNotes.Name = "labelNotes";
            this.labelNotes.Size = new System.Drawing.Size(47, 13);
            this.labelNotes.TabIndex = 8;
            this.labelNotes.Text = "یادداشت";
            // 
            // textBoxNotes
            // 
            this.textBoxNotes.Location = new System.Drawing.Point(8, 59);
            this.textBoxNotes.Multiline = true;
            this.textBoxNotes.Name = "textBoxNotes";
            this.textBoxNotes.Size = new System.Drawing.Size(233, 34);
            this.textBoxNotes.TabIndex = 8;
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(368, 104);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(85, 28);
            this.buttonAdd.TabIndex = 20;
            this.buttonAdd.Text = "افزودن";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.Location = new System.Drawing.Point(253, 104);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(100, 28);
            this.buttonUpdate.TabIndex = 21;
            this.buttonUpdate.Text = "ویرایش";
            this.buttonUpdate.UseVisualStyleBackColor = true;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Location = new System.Drawing.Point(128, 104);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(110, 28);
            this.buttonDelete.TabIndex = 22;
            this.buttonDelete.Text = "حذف";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(8, 104);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(110, 28);
            this.buttonClear.TabIndex = 23;
            this.buttonClear.Text = "پاک کردن فرم";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // groupBoxData
            // 
            this.groupBoxData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxData.Controls.Add(this.dataGridViewAppointments);
            this.groupBoxData.Location = new System.Drawing.Point(10, 357);
            this.groupBoxData.Name = "groupBoxData";
            this.groupBoxData.Size = new System.Drawing.Size(839, 270);
            this.groupBoxData.TabIndex = 4;
            this.groupBoxData.TabStop = false;
            this.groupBoxData.Text = "فهرست ملاقات‌ها";
            this.groupBoxData.Enter += new System.EventHandler(this.groupBoxData_Enter);
            // 
            // dataGridViewAppointments
            // 
            this.dataGridViewAppointments.AllowUserToAddRows = false;
            this.dataGridViewAppointments.AllowUserToDeleteRows = false;
            this.dataGridViewAppointments.AllowUserToOrderColumns = true;
            this.dataGridViewAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewAppointments.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridViewAppointments.Location = new System.Drawing.Point(8, 20);
            this.dataGridViewAppointments.Name = "dataGridViewAppointments";
            this.dataGridViewAppointments.ReadOnly = true;
            this.dataGridViewAppointments.RowTemplate.Height = 24;
            this.dataGridViewAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewAppointments.Size = new System.Drawing.Size(822, 243);
            this.dataGridViewAppointments.TabIndex = 0;
            this.dataGridViewAppointments.SelectionChanged += new System.EventHandler(this.dataGridViewAppointments_SelectionChanged);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(430, 21);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(400, 21);
            this.textBoxSearch.TabIndex = 1;
            this.textBoxSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxSearch_KeyDown);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(330, 19);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(90, 25);
            this.buttonSearch.TabIndex = 2;
            this.buttonSearch.Text = "جستجو";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // buttonRefresh
            // 
            this.buttonRefresh.Location = new System.Drawing.Point(230, 19);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(90, 25);
            this.buttonRefresh.TabIndex = 3;
            this.buttonRefresh.Text = "بازخوانی";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            // 
            // groupBoxSearch
            // 
            this.groupBoxSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSearch.Controls.Add(this.buttonRefresh);
            this.groupBoxSearch.Controls.Add(this.buttonSearch);
            this.groupBoxSearch.Controls.Add(this.textBoxSearch);
            this.groupBoxSearch.Location = new System.Drawing.Point(10, 299);
            this.groupBoxSearch.Name = "groupBoxSearch";
            this.groupBoxSearch.Size = new System.Drawing.Size(839, 52);
            this.groupBoxSearch.TabIndex = 0;
            this.groupBoxSearch.TabStop = false;
            this.groupBoxSearch.Text = "جستجوی سریع";
            // 
            // AppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(864, 681);
            this.Controls.Add(this.groupBoxSearch);
            this.Controls.Add(this.groupBoxBasicInfo);
            this.Controls.Add(this.groupBoxDateTime);
            this.Controls.Add(this.groupBoxDetails);
            this.Controls.Add(this.groupBoxData);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.Name = "AppointmentForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.WindowsDefaultBounds;
            this.Text = "مدیریت ملاقات‌ها";
            this.groupBoxBasicInfo.ResumeLayout(false);
            this.groupBoxBasicInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGroupSize)).EndInit();
            this.groupBoxDateTime.ResumeLayout(false);
            this.groupBoxDateTime.PerformLayout();
            this.groupBoxDetails.ResumeLayout(false);
            this.groupBoxDetails.PerformLayout();
            this.groupBoxData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAppointments)).EndInit();
            this.groupBoxSearch.ResumeLayout(false);
            this.groupBoxSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        private Label labelMeetingType;
        private ComboBox comboBoxMeetingType;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonRefresh;
        private GroupBox groupBoxSearch;
    }
}