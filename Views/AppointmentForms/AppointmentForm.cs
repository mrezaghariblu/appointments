using InventoryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryApp.Views.AppointmentForms
{
    public partial class AppointmentForm : Form
    {
        private readonly IExtendedService<Appointment> _appointmentService;
        private readonly IExtendedService<Individual> _individualService;
        private readonly IExtendedService<Organization> _organizationService;
        private readonly IExtendedService<Location> _locationService;
        private BindingSource appointmentBindingSource = new BindingSource();
        private bool isEditMode = false;
        private int currentAppointmentId = 0;

        public AppointmentForm()
        {
            InitializeComponent();

            // ساخت دستی DbContext و UnitOfWork
            var context = new Database1Entities();
            var unitOfWork = new UnitOfWork(context);

            // ایجاد سرویس‌ها
            _appointmentService = new ExtendedService<Appointment>(unitOfWork);
            _individualService = new ExtendedService<Individual>(unitOfWork);
            _organizationService = new ExtendedService<Organization>(unitOfWork);
            _locationService = new ExtendedService<Location>(unitOfWork);

            // تنظیمات UI و بارگذاری اولیه
            SetupDataGridView();
            SetupDatePickers();
            SetupResponsiveLayout();

            // بارگذاری داده‌ها
            _ = LoadDropdowns();
            _ = LoadData();
        }

        #region UI Setup Methods

        private void SetupDataGridView()
        {
            dataGridViewAppointments.AutoGenerateColumns = false;
            dataGridViewAppointments.DataSource = appointmentBindingSource;
            dataGridViewAppointments.RightToLeft = RightToLeft.Yes;

            dataGridViewAppointments.Columns.Clear();

            // ستون‌های DataGridView بر اساس AppointmentSearchView
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "AppointmentID",
                HeaderText = "شناسه",
                Name = "AppointmentID",
                Width = 80,
                ReadOnly = true,
                Visible = false // مخفی کردن شناسه
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "تاریخ_شمسی",
                HeaderText = "تاریخ",
                Name = "ShamsiDate",
                Width = 100
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "نوع_ملاقات",
                HeaderText = "نوع ملاقات",
                Name = "AppointmentType",
                Width = 100
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "نام_طرف_ملاقات",
                HeaderText = "طرف ملاقات",
                Name = "ParticipantName",
                MinimumWidth = 150,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 20
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "کد_ملی_شناسه",
                HeaderText = "کد ملی/شناسه",
                Name = "NationalCode",
                Width = 120
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "موضوع",
                HeaderText = "موضوع",
                Name = "Subject",
                MinimumWidth = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 30
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "مکان",
                HeaderText = "مکان",
                Name = "LocationName",
                Width = 120
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "زمان_شروع",
                HeaderText = "شروع",
                Name = "StartTime",
                Width = 80
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "زمان_پایان",
                HeaderText = "پایان",
                Name = "EndTime",
                Width = 80
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "وضعیت",
                HeaderText = "وضعیت",
                Name = "Status",
                Width = 100
            });

            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "اولویت",
                HeaderText = "اولویت",
                Name = "Priority",
                Width = 80
            });
        }

        private void SetupDatePickers()
        {
            // تنظیم DateTimePicker ها
            dateTimePickerAppointmentDate.Format = DateTimePickerFormat.Custom;
            dateTimePickerAppointmentDate.CustomFormat = "yyyy/MM/dd";

            // تنظیم Time Picker ها
            dateTimePickerStartTime.Format = DateTimePickerFormat.Time;
            dateTimePickerStartTime.ShowUpDown = true;

            dateTimePickerEndTime.Format = DateTimePickerFormat.Time;
            dateTimePickerEndTime.ShowUpDown = true;

            dateTimePickerActualStartTime.Format = DateTimePickerFormat.Time;
            dateTimePickerActualStartTime.ShowUpDown = true;

            dateTimePickerActualEndTime.Format = DateTimePickerFormat.Time;
            dateTimePickerActualEndTime.ShowUpDown = true;
        }

        private void SetupResponsiveLayout()
        {
            // تنظیمات ریسپانسیو برای فرم
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1200, 700);

            // تنظیم Anchor برای کنترل‌ها
            SetupAnchors();
        }

        private void SetupAnchors()
        {
            // Search GroupBox
            groupBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Basic Info GroupBox
            groupBoxBasicInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // DateTime GroupBox
            groupBoxDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Details GroupBox
            groupBoxDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Data GroupBox
            groupBoxData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // DataGridView
            dataGridViewAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        #endregion

        #region Data Loading Methods

        private async Task LoadDropdowns()
        {
            try
            {
                // بارگذاری Individuals
                var individuals = await _individualService.GetAllAsync();
                var activeIndividuals = individuals.Where(x => x.IsActive == true).ToList();

                comboBoxIndividual.DataSource = activeIndividuals;
                comboBoxIndividual.DisplayMember = "FullName";
                comboBoxIndividual.ValueMember = "NationalCode";
                comboBoxIndividual.SelectedIndex = -1;

                // بارگذاری Organizations
                var organizations = await _organizationService.GetAllAsync();
                comboBoxOrganization.DataSource = organizations.ToList();
                comboBoxOrganization.DisplayMember = "OrganizationName";
                comboBoxOrganization.ValueMember = "OrganizationID";
                comboBoxOrganization.SelectedIndex = -1;

                // بارگذاری Locations
                var locations = await _locationService.GetAllAsync();
                var activeLocations = locations.Where(x => x.IsActive == true).ToList();

                comboBoxLocation.DataSource = activeLocations;
                comboBoxLocation.DisplayMember = "LocationName";
                comboBoxLocation.ValueMember = "LocationID";
                comboBoxLocation.SelectedIndex = -1;

                // تنظیم Enum ComboBox ها
                SetupEnumComboBoxes();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطا در بارگذاری اطلاعات: {ex.Message}");
            }
        }

        private void SetupEnumComboBoxes()
        {
            // نوع ملاقات
            comboBoxAppointmentType.Items.Clear();
            comboBoxAppointmentType.Items.Add("incoming");
            comboBoxAppointmentType.Items.Add("outgoing");

            // نوع مشارکت‌کننده
            comboBoxParticipantType.Items.Clear();
            comboBoxParticipantType.Items.Add("individual");
            comboBoxParticipantType.Items.Add("organization");

            // وضعیت ملاقات
            comboBoxStatus.Items.Clear();
            comboBoxStatus.Items.AddRange(new[] { "در انتظار تایید", "تایید شده", "انجام شده", "لغو شده", "به تعویق افتاده" });

            // اولویت
            comboBoxPriority.Items.Clear();
            comboBoxPriority.Items.AddRange(new[] { "عادی", "مهم", "فوری" });

            // نوع جلسه
            comboBoxMeetingType.Items.Clear();
            comboBoxMeetingType.Items.AddRange(new[] { "رسمی", "غیررسمی", "مشاوره", "گزارش", "هماهنگی" });
        }

        // بارگذاری داده‌ها از AppointmentSearchView
        private async Task LoadData()
        {
            try
            {
                var appointmentViews = await _appointmentService.GetViewDataAsync<AppointmentSearchView>();
                appointmentBindingSource.DataSource = appointmentViews.ToList();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطا در بارگذاری داده‌ها: {ex.Message}");
            }
        }

        #endregion

        #region Form Management Methods

        private void ClearForm()
        {
            isEditMode = false;
            currentAppointmentId = 0;

            comboBoxAppointmentType.SelectedIndex = -1;
            comboBoxParticipantType.SelectedIndex = -1;
            comboBoxIndividual.SelectedIndex = -1;
            comboBoxOrganization.SelectedIndex = -1;
            checkBoxIsGroupMeeting.Checked = false;
            numericUpDownGroupSize.Value = 1;
            textBoxGroupDescription.Clear();
            dateTimePickerAppointmentDate.Value = DateTime.Now;
            textBoxShamsiDate.Clear();
            dateTimePickerStartTime.Value = DateTime.Now;
            dateTimePickerEndTime.Value = DateTime.Now.AddHours(1);
            comboBoxLocation.SelectedIndex = -1;
            textBoxSubject.Clear();
            textBoxDescription.Clear();
            comboBoxMeetingType.SelectedIndex = -1;
            comboBoxStatus.SelectedIndex = 0; // پیش‌فرض
            comboBoxPriority.SelectedIndex = 0; // پیش‌فرض
            textBoxAccompanyingPersons.Clear();
            textBoxNotes.Clear();
            dateTimePickerActualStartTime.Value = DateTime.Now;
            dateTimePickerActualEndTime.Value = DateTime.Now;
            checkBoxActualStartTime.Checked = false;
            checkBoxActualEndTime.Checked = false;

            // تغییر عنوان دکمه‌ها
            UpdateButtonTexts();

            textBoxSubject.Focus();
        }

        private void UpdateButtonTexts()
        {
            if (isEditMode)
            {
                buttonAdd.Text = "ذخیره تغییرات";
                buttonUpdate.Enabled = false;
                buttonDelete.Enabled = true;
            }
            else
            {
                buttonAdd.Text = "افزودن";
                buttonUpdate.Enabled = false;
                buttonDelete.Enabled = false;
            }
        }

        private Appointment GetAppointmentFromForm()
        {
            var appointment = new Appointment
            {
                AppointmentType = comboBoxAppointmentType.SelectedItem?.ToString(),
                ParticipantType = comboBoxParticipantType.SelectedItem?.ToString(),
                IndividualNationalCode = comboBoxParticipantType.SelectedItem?.ToString() == "individual" ?
                                       comboBoxIndividual.SelectedValue?.ToString() : null,
                OrganizationID = comboBoxParticipantType.SelectedItem?.ToString() == "organization" ?
                                (int?)comboBoxOrganization.SelectedValue : null,
                IsGroupMeeting = checkBoxIsGroupMeeting.Checked,
                GroupSize = checkBoxIsGroupMeeting.Checked ? (int)numericUpDownGroupSize.Value : 1,
                GroupDescription = textBoxGroupDescription.Text.Trim(),
                AppointmentDate = dateTimePickerAppointmentDate.Value.Date,
                AppointmentDateShamsi = textBoxShamsiDate.Text.Trim(),
                ScheduledStartTime = dateTimePickerAppointmentDate.Value.Date.Add(dateTimePickerStartTime.Value.TimeOfDay),
                ScheduledEndTime = dateTimePickerAppointmentDate.Value.Date.Add(dateTimePickerEndTime.Value.TimeOfDay),
                ActualStartTime = checkBoxActualStartTime.Checked ?
                                 dateTimePickerAppointmentDate.Value.Date.Add(dateTimePickerActualStartTime.Value.TimeOfDay) : (DateTime?)null,
                ActualEndTime = checkBoxActualEndTime.Checked ?
                               dateTimePickerAppointmentDate.Value.Date.Add(dateTimePickerActualEndTime.Value.TimeOfDay) : (DateTime?)null,
                LocationID = comboBoxLocation.SelectedValue != null ? (int)comboBoxLocation.SelectedValue : 0,
                Subject = textBoxSubject.Text.Trim(),
                Description = textBoxDescription.Text.Trim(),
                MeetingType = comboBoxMeetingType.SelectedItem?.ToString(),
                AppointmentStatus = comboBoxStatus.SelectedItem?.ToString(),
                Priority = comboBoxPriority.SelectedItem?.ToString(),
                AccompanyingPersons = textBoxAccompanyingPersons.Text.Trim(),
                Notes = textBoxNotes.Text.Trim(),
                CreateDate = DateTime.Now,
                CreatedBy = Environment.UserName ?? "System"
            };

            // اگر در حالت ویرایش هستیم، ID را تنظیم کن
            if (isEditMode)
            {
                appointment.AppointmentID = currentAppointmentId;
            }

            return appointment;
        }

        // تنظیم فرم از روی AppointmentSearchView و بازیابی Appointment اصلی
        private async Task SetFormFromSearchView(AppointmentSearchView searchView)
        {
            if (searchView == null) return;

            try
            {
                // بازیابی Appointment اصلی از دیتابیس
                var appointment = await _appointmentService.GetByIdAsync(searchView.AppointmentID);
                if (appointment == null)
                {
                    ShowErrorMessage("اطلاعات ملاقات یافت نشد.");
                    return;
                }

                // تنظیم حالت ویرایش
                isEditMode = true;
                currentAppointmentId = appointment.AppointmentID;

                // تنظیم فرم از روی Appointment اصلی
                SetFormFromAppointment(appointment);

                UpdateButtonTexts();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطا در بازیابی اطلاعات ملاقات: {ex.Message}");
            }
        }

        private void SetFormFromAppointment(Appointment appointment)
        {
            if (appointment == null) return;

            comboBoxAppointmentType.SelectedItem = appointment.AppointmentType;
            comboBoxParticipantType.SelectedItem = appointment.ParticipantType;

            // تنظیم Individual یا Organization بر اساس نوع
            if (appointment.ParticipantType == "individual")
            {
                comboBoxIndividual.SelectedValue = appointment.IndividualNationalCode;
            }
            else if (appointment.ParticipantType == "organization")
            {
                comboBoxOrganization.SelectedValue = appointment.OrganizationID;
            }

            checkBoxIsGroupMeeting.Checked = appointment.IsGroupMeeting ?? false;
            numericUpDownGroupSize.Value = appointment.GroupSize ?? 1;
            textBoxGroupDescription.Text = appointment.GroupDescription ?? "";
            dateTimePickerAppointmentDate.Value = appointment.AppointmentDate;
            textBoxShamsiDate.Text = appointment.AppointmentDateShamsi ?? "";
            dateTimePickerStartTime.Value = appointment.ScheduledStartTime;
            if (appointment.ScheduledEndTime.HasValue)
                dateTimePickerEndTime.Value = appointment.ScheduledEndTime.Value;

            comboBoxLocation.SelectedValue = appointment.LocationID;
            textBoxSubject.Text = appointment.Subject ?? "";
            textBoxDescription.Text = appointment.Description ?? "";
            comboBoxMeetingType.SelectedItem = appointment.MeetingType;
            comboBoxStatus.SelectedItem = appointment.AppointmentStatus;
            comboBoxPriority.SelectedItem = appointment.Priority;
            textBoxAccompanyingPersons.Text = appointment.AccompanyingPersons ?? "";
            textBoxNotes.Text = appointment.Notes ?? "";

            // تنظیم زمان‌های واقعی
            if (appointment.ActualStartTime.HasValue)
            {
                checkBoxActualStartTime.Checked = true;
                dateTimePickerActualStartTime.Value = appointment.ActualStartTime.Value;
            }
            else
            {
                checkBoxActualStartTime.Checked = false;
            }

            if (appointment.ActualEndTime.HasValue)
            {
                checkBoxActualEndTime.Checked = true;
                dateTimePickerActualEndTime.Value = appointment.ActualEndTime.Value;
            }
            else
            {
                checkBoxActualEndTime.Checked = false;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxSubject.Text))
            {
                ShowWarningMessage("موضوع ملاقات الزامی است.");
                textBoxSubject.Focus();
                return false;
            }

            if (comboBoxAppointmentType.SelectedIndex == -1)
            {
                ShowWarningMessage("نوع ملاقات الزامی است.");
                comboBoxAppointmentType.Focus();
                return false;
            }

            if (comboBoxParticipantType.SelectedIndex == -1)
            {
                ShowWarningMessage("نوع مشارکت‌کننده الزامی است.");
                comboBoxParticipantType.Focus();
                return false;
            }

            if (comboBoxParticipantType.SelectedItem?.ToString() == "individual" && comboBoxIndividual.SelectedIndex == -1)
            {
                ShowWarningMessage("انتخاب فرد الزامی است.");
                comboBoxIndividual.Focus();
                return false;
            }

            if (comboBoxParticipantType.SelectedItem?.ToString() == "organization" && comboBoxOrganization.SelectedIndex == -1)
            {
                ShowWarningMessage("انتخاب سازمان الزامی است.");
                comboBoxOrganization.Focus();
                return false;
            }

            if (comboBoxLocation.SelectedIndex == -1)
            {
                ShowWarningMessage("انتخاب مکان الزامی است.");
                comboBoxLocation.Focus();
                return false;
            }

            if (dateTimePickerEndTime.Value <= dateTimePickerStartTime.Value)
            {
                ShowWarningMessage("زمان پایان باید بعد از زمان شروع باشد.");
                dateTimePickerEndTime.Focus();
                return false;
            }

            // بررسی دسترسی بودن کد ملی در حالت ایجاد (نه ویرایش)
            if (!isEditMode && comboBoxParticipantType.SelectedItem?.ToString() == "individual")
            {
                var selectedNationalCode = comboBoxIndividual.SelectedValue?.ToString();
                if (!string.IsNullOrEmpty(selectedNationalCode))
                {
                    // اینجا می‌توانید چک کنید که کد ملی در دسترس باشد
                    // مثلاً با چک کردن appointment های موجود در همان زمان
                }
            }

            return true;
        }

        #endregion

        #region Message Helper Methods

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool ShowConfirmMessage(string message)
        {
            return MessageBox.Show(message, "تایید", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        #endregion

        #region Event Handlers

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm()) return;

                var appointment = GetAppointmentFromForm();

                if (isEditMode)
                {
                    // ویرایش موجود
                    var originalAppointment = await _appointmentService.GetByIdAsync(currentAppointmentId);
                    if (originalAppointment != null)
                    {
                        appointment.CreateDate = originalAppointment.CreateDate;
                        appointment.CreatedBy = originalAppointment.CreatedBy;
                        appointment.ModifyDate = DateTime.Now;
                    }

                    await _appointmentService.UpdateAsync(appointment);
                    ShowSuccessMessage("ملاقات با موفقیت به‌روزرسانی شد.");
                }
                else
                {
                    // ایجاد جدید
                    await _appointmentService.AddAsync(appointment);
                    ShowSuccessMessage("ملاقات با موفقیت اضافه شد.");
                }

                ClearForm();
                _ = LoadData();
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطا در ذخیره ملاقات: {ex.Message}");
            }
        }

        private async void buttonUpdate_Click(object sender, EventArgs e)
        {
            // این دکمه در این پیاده‌سازی استفاده نمی‌شود زیرا Add/Update ترکیب شده‌اند
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isEditMode || currentAppointmentId == 0)
                {
                    ShowWarningMessage("لطفاً ابتدا یک ملاقات را انتخاب کنید.");
                    return;
                }

                if (ShowConfirmMessage($"آیا از حذف ملاقات '{textBoxSubject.Text}' اطمینان دارید؟"))
                {
                    await _appointmentService.DeleteAsync(currentAppointmentId);
                    ShowSuccessMessage("ملاقات با موفقیت حذف شد.");

                    ClearForm();
                    _ = LoadData();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطا در حذف ملاقات: {ex.Message}");
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var searchTerm = textBoxSearch.Text.Trim();

                if (string.IsNullOrEmpty(searchTerm))
                {
                    _ = LoadData();
                    return;
                }

                var parameters = new[]
                {
                    new SqlParameter("@SearchTerm", searchTerm)
                };

                var searchResults = await _appointmentService.ExecuteStoredProcedureAsync<SearchAppointmentsSp_Result>(
                    "SearchAppointmentsSp", parameters);

                // تبدیل نتایج SP به AppointmentSearchView
                var viewResults = searchResults.Select(r => new AppointmentSearchView
                {
                    AppointmentID = r.AppointmentID,
                    تاریخ_شمسی = r.تاریخ_شمسی,
                    نوع_ملاقات = r.نوع_ملاقات,
                    نام_طرف_ملاقات = r.نام_طرف_ملاقات,
                    کد_ملی_شناسه = r.کد_ملی_شناسه,
                    سمت_نماینده = r.سمت_نماینده,
                    نوع_حضور = r.نوع_حضور,
                    توضیح_گروه = r.توضیح_گروه,
                    موضوع = r.موضوع,
                    نوع_جلسه = r.نوع_جلسه,
                    مکان = r.مکان,
                    نوع_مکان = r.نوع_مکان,
                    زمان_شروع = r.زمان_شروع,
                    زمان_پایان = r.زمان_پایان,
                    مدت_برنامه_ریزی__دقیقه_ = r.مدت_برنامه‌ریزی__دقیقه_,
                    وضعیت = r.وضعیت,
                    اولویت = r.اولویت,
                    زمان_واقعی_شروع = r.زمان_واقعی_شروع,
                    زمان_واقعی_پایان = r.زمان_واقعی_پایان,
                    مدت_زمان_واقعی = r.مدت_زمان_واقعی,
                    تاریخ_ثبت = r.تاریخ_ثبت,
                    یادداشت_ها = r.یادداشت‌ها
                }).ToList();

                appointmentBindingSource.DataSource = viewResults;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"خطا در جستجو: {ex.Message}");
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            _ = LoadData();
            textBoxSearch.Clear();
            ClearForm();
        }

        private async void dataGridViewAppointments_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAppointments.CurrentRow?.DataBoundItem is AppointmentSearchView selectedView)
                {
                    await SetFormFromSearchView(selectedView);
                }
            }
            catch (Exception ex)
            {
                // لاگ کردن خطا در صورت نیاز
                System.Diagnostics.Debug.WriteLine($"Error in selection changed: {ex.Message}");
            }
        }

        private void textBoxSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonSearch_Click(sender, e);
            }
        }

        private void comboBoxParticipantType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxParticipantType.SelectedItem?.ToString() == "individual")
            {
                comboBoxIndividual.Enabled = true;
                comboBoxOrganization.Enabled = false;
                comboBoxOrganization.SelectedIndex = -1;
            }
            else if (comboBoxParticipantType.SelectedItem?.ToString() == "organization")
            {
                comboBoxIndividual.Enabled = false;
                comboBoxIndividual.SelectedIndex = -1;
                comboBoxOrganization.Enabled = true;
            }
            else
            {
                comboBoxIndividual.Enabled = false;
                comboBoxOrganization.Enabled = false;
            }
        }

        private void checkBoxIsGroupMeeting_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDownGroupSize.Enabled = checkBoxIsGroupMeeting.Checked;
            textBoxGroupDescription.Enabled = checkBoxIsGroupMeeting.Checked;

            if (!checkBoxIsGroupMeeting.Checked)
            {
                numericUpDownGroupSize.Value = 1;
                textBoxGroupDescription.Clear();
            }
        }

        private void checkBoxActualStartTime_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePickerActualStartTime.Enabled = checkBoxActualStartTime.Checked;
        }

        private void checkBoxActualEndTime_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePickerActualEndTime.Enabled = checkBoxActualEndTime.Checked;
        }

        private void dateTimePickerAppointmentDate_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                var persianCalendar = new System.Globalization.PersianCalendar();
                var selectedDate = dateTimePickerAppointmentDate.Value;
                var shamsiDate = $"{persianCalendar.GetYear(selectedDate)}/{persianCalendar.GetMonth(selectedDate):00}/{persianCalendar.GetDayOfMonth(selectedDate):00}";
                textBoxShamsiDate.Text = shamsiDate;
            }
            catch
            {
                textBoxShamsiDate.Text = "";
            }
        }

        private void labelAccompanying_Click(object sender, EventArgs e)
        {
            // Empty event handler
        }

        private void comboBoxMeetingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Empty event handler
        }

        private void comboBoxPriority_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Empty event handler
        }

        private void labelPriority_Click(object sender, EventArgs e)
        {
            // Empty event handler
        }

        #endregion

        #region Additional Helper Methods

        // متد برای بررسی تداخل زمانی ملاقات‌ها (اختیاری)
        private async Task<bool> CheckTimeConflict()
        {
            try
            {
                if (comboBoxParticipantType.SelectedItem?.ToString() == "individual")
                {
                    var nationalCode = comboBoxIndividual.SelectedValue?.ToString();
                    if (!string.IsNullOrEmpty(nationalCode))
                    {
                        var startTime = dateTimePickerAppointmentDate.Value.Date.Add(dateTimePickerStartTime.Value.TimeOfDay);
                        var endTime = dateTimePickerAppointmentDate.Value.Date.Add(dateTimePickerEndTime.Value.TimeOfDay);

                        // جستجوی ملاقات‌های همپوشان
                        var existingAppointments = await _appointmentService.FindAsync(a =>
                            a.IndividualNationalCode == nationalCode &&
                            a.AppointmentDate.Date == dateTimePickerAppointmentDate.Value.Date &&
                            ((a.ScheduledStartTime < endTime && a.ScheduledEndTime > startTime)) &&
                            (isEditMode ? a.AppointmentID != currentAppointmentId : true)
                        );

                        if (existingAppointments.Any())
                        {
                            ShowWarningMessage("این فرد در زمان انتخابی ملاقات دیگری دارد.");
                            return true;
                        }
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // متد برای بررسی ظرفیت مکان (اختیاری)
        private async Task<bool> CheckLocationCapacity()
        {
            try
            {
                if (checkBoxIsGroupMeeting.Checked && comboBoxLocation.SelectedValue != null)
                {
                    var locationId = (int)comboBoxLocation.SelectedValue;
                    var groupSize = (int)numericUpDownGroupSize.Value;

                    // اینجا می‌توانید ظرفیت مکان را از دیتابیس بگیرید و بررسی کنید
                    // var location = await _locationService.GetByIdAsync(locationId);
                    // if (location != null && location.Capacity < groupSize)
                    // {
                    //     ShowWarningMessage($"ظرفیت مکان انتخابی ({location.Capacity} نفر) کمتر از تعداد شرکت‌کنندگان ({groupSize} نفر) است.");
                    //     return true;
                    // }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // متد برای تنظیم حالت فرم بر اساس وضعیت ملاقات
        private void SetFormStateBasedOnStatus()
        {
            var status = comboBoxStatus.SelectedItem?.ToString();

            // اگر ملاقات انجام شده، زمان‌های واقعی را فعال کن
            if (status == "انجام شده")
            {
                checkBoxActualStartTime.Enabled = true;
                checkBoxActualEndTime.Enabled = true;

                if (!checkBoxActualStartTime.Checked)
                {
                    checkBoxActualStartTime.Checked = true;
                    dateTimePickerActualStartTime.Value = dateTimePickerStartTime.Value;
                }

                if (!checkBoxActualEndTime.Checked)
                {
                    checkBoxActualEndTime.Checked = true;
                    dateTimePickerActualEndTime.Value = dateTimePickerEndTime.Value;
                }
            }
            else if (status == "لغو شده")
            {
                // در صورت لغو، زمان‌های واقعی را غیرفعال کن
                checkBoxActualStartTime.Checked = false;
                checkBoxActualEndTime.Checked = false;
                checkBoxActualStartTime.Enabled = false;
                checkBoxActualEndTime.Enabled = false;
            }
        }

        // متد برای محاسبه مدت زمان ملاقات
        private void CalculateAppointmentDuration()
        {
            try
            {
                var duration = dateTimePickerEndTime.Value - dateTimePickerStartTime.Value;
                if (duration.TotalMinutes > 0)
                {
                    // می‌توانید مدت زمان را در یک Label نمایش دهید
                    // labelDuration.Text = $"مدت: {(int)duration.TotalMinutes} دقیقه";
                }
            }
            catch
            {
                // Handle error
            }
        }

        #endregion

        #region Override Methods

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // تنظیمات اضافی بعد از بارگذاری فرم
            this.Text = "مدیریت ملاقات‌ها - " + Application.ProductName;

            // تنظیم TabIndex برای کنترل‌ها
            SetTabIndexes();
        }

        private void SetTabIndexes()
        {
            int tabIndex = 0;

            // Search controls
            textBoxSearch.TabIndex = tabIndex++;
            buttonSearch.TabIndex = tabIndex++;
            buttonRefresh.TabIndex = tabIndex++;

            // Basic info controls
            comboBoxAppointmentType.TabIndex = tabIndex++;
            comboBoxParticipantType.TabIndex = tabIndex++;
            comboBoxIndividual.TabIndex = tabIndex++;
            comboBoxOrganization.TabIndex = tabIndex++;
            checkBoxIsGroupMeeting.TabIndex = tabIndex++;
            numericUpDownGroupSize.TabIndex = tabIndex++;
            textBoxGroupDescription.TabIndex = tabIndex++;

            // DateTime controls
            dateTimePickerAppointmentDate.TabIndex = tabIndex++;
            dateTimePickerStartTime.TabIndex = tabIndex++;
            dateTimePickerEndTime.TabIndex = tabIndex++;
            checkBoxActualStartTime.TabIndex = tabIndex++;
            dateTimePickerActualStartTime.TabIndex = tabIndex++;
            checkBoxActualEndTime.TabIndex = tabIndex++;
            dateTimePickerActualEndTime.TabIndex = tabIndex++;

            // Details controls
            comboBoxLocation.TabIndex = tabIndex++;
            textBoxSubject.TabIndex = tabIndex++;
            textBoxAccompanyingPersons.TabIndex = tabIndex++;
            comboBoxStatus.TabIndex = tabIndex++;
            comboBoxPriority.TabIndex = tabIndex++;
            comboBoxMeetingType.TabIndex = tabIndex++;
            textBoxDescription.TabIndex = tabIndex++;
            textBoxNotes.TabIndex = tabIndex++;

            // Action buttons
            buttonAdd.TabIndex = tabIndex++;
            buttonUpdate.TabIndex = tabIndex++;
            buttonDelete.TabIndex = tabIndex++;
            buttonClear.TabIndex = tabIndex++;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // تنظیمات اضافی هنگام تغییر اندازه فرم
            AdjustControlSizes();
        }

        private void AdjustControlSizes()
        {
            // تنظیم اندازه کنترل‌ها بر اساس اندازه فرم
            if (this.Width < 1400)
            {
                // در صفحات کوچک، DateTime GroupBox را به پایین منتقل کن
                groupBoxDateTime.Location = new Point(groupBoxBasicInfo.Location.X,
                    groupBoxBasicInfo.Location.Y + groupBoxBasicInfo.Height + 10);

                groupBoxDetails.Location = new Point(groupBoxDetails.Location.X,
                    groupBoxDateTime.Location.Y + groupBoxDateTime.Height + 10);

                groupBoxData.Location = new Point(groupBoxData.Location.X,
                    groupBoxDetails.Location.Y + groupBoxDetails.Height + 10);
            }
            else
            {
                // در صفحات بزرگ، layout اصلی را حفظ کن
                groupBoxDateTime.Location = new Point(708, 78);
                groupBoxDetails.Location = new Point(12, 244);
                groupBoxData.Location = new Point(12, 433);
            }
        }

        #endregion

        private void textBoxGroupDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBoxData_Enter(object sender, EventArgs e)
        {

        }

        private void groupBoxBasicInfo_Enter(object sender, EventArgs e)
        {

        }
    }
}