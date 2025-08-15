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

        public AppointmentForm()
        {
            InitializeComponent();

            // ساخت دستی DbContext و UnitOfWork (مثل LocationForm)
            var context = new Database1Entities();
            var unitOfWork = new UnitOfWork(context);

            // سرویس‌ها را دستی می‌سازیم.
            // توجه: ExtendedService را باید با نام واقعی پیاده‌ساز IExtendedService در پروژه‌تان جایگزین کنید
            _appointmentService = new ExtendedService<Appointment>(unitOfWork);
            _individualService = new ExtendedService<Individual>(unitOfWork);
            _organizationService = new ExtendedService<Organization>(unitOfWork);
            _locationService = new ExtendedService<Location>(unitOfWork);

            // تنظیمات UI و بارگذاری اولیه
            SetupDataGridView();
            SetupDatePickers();

            // بارگذاری داده‌ها (fire-and-forget برای سازگاری با فرم)
            _ = LoadDropdowns();
            _ = LoadData();
        }

        private void SetupDataGridView()
        {
            dataGridViewAppointments.AutoGenerateColumns = false;
            dataGridViewAppointments.DataSource = appointmentBindingSource;
            dataGridViewAppointments.RightToLeft = RightToLeft.Yes;

            dataGridViewAppointments.Columns.Clear();

            // ستون‌های DataGridView بر اساس AppointmentSearchView (در صورت نیاز آنها را تغییر دهید)
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AppointmentID", HeaderText = "شناسه", Name = "AppointmentID", Width = 80, ReadOnly = true });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AppointmentDateShamsi", HeaderText = "تاریخ", Name = "AppointmentDateShamsi", Width = 100 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AppointmentType", HeaderText = "نوع ملاقات", Name = "AppointmentType", Width = 100 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ParticipantName", HeaderText = "طرف ملاقات", Name = "ParticipantName", Width = 150 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NationalCode", HeaderText = "کد ملی", Name = "NationalCode", Width = 100 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Position", HeaderText = "سمت", Name = "Position", Width = 120 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ParticipantType", HeaderText = "نوع حضور", Name = "ParticipantType", Width = 100 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Subject", HeaderText = "موضوع", Name = "Subject", Width = 200 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LocationName", HeaderText = "مکان", Name = "LocationName", Width = 120 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ScheduledStartTime", HeaderText = "شروع", Name = "ScheduledStartTime", Width = 80 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ScheduledEndTime", HeaderText = "پایان", Name = "ScheduledEndTime", Width = 80 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AppointmentStatus", HeaderText = "وضعیت", Name = "AppointmentStatus", Width = 100 });
            dataGridViewAppointments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Priority", HeaderText = "اولویت", Name = "Priority", Width = 80 });
        }

        private void SetupDatePickers()
        {
            // تنظیم DateTimePicker ها برای تاریخ شمسی (نمایش ساده)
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

        private async System.Threading.Tasks.Task LoadDropdowns()
        {
            try
            {
                // بارگذاری Individuals
                var individuals = await _individualService.GetAllAsync();
                comboBoxIndividual.DataSource = individuals.Where(x => x.IsActive == true).ToList();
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
                comboBoxLocation.DataSource = locations.Where(x => x.IsActive == true).ToList();
                comboBoxLocation.DisplayMember = "LocationName";
                comboBoxLocation.ValueMember = "LocationID";
                comboBoxLocation.SelectedIndex = -1;

                // تنظیم Enum ComboBox ها
                SetupEnumComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری اطلاعات: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private async System.Threading.Tasks.Task LoadData()
        {
            try
            {
                var appointmentViews = await _appointmentService.GetViewDataAsync<AppointmentSearchView>();
                appointmentBindingSource.DataSource = appointmentViews.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری داده‌ها: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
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

            textBoxSubject.Focus();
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
                CreatedBy = Environment.UserName ?? "محمدرضا غریبلو"
            };

            return appointment;
        }

        private void SetFormFromAppointment(Appointment appointment)
        {
            if (appointment == null) return;

            comboBoxAppointmentType.SelectedItem = appointment.AppointmentType;
            comboBoxParticipantType.SelectedItem = appointment.ParticipantType;
            comboBoxIndividual.SelectedValue = appointment.IndividualNationalCode;
            comboBoxOrganization.SelectedValue = appointment.OrganizationID;
            checkBoxIsGroupMeeting.Checked = appointment.IsGroupMeeting ?? false;
            numericUpDownGroupSize.Value = appointment.GroupSize ?? 1;
            textBoxGroupDescription.Text = appointment.GroupDescription ?? "";
            dateTimePickerAppointmentDate.Value = appointment.AppointmentDate;
            textBoxShamsiDate.Text = appointment.AppointmentDateShamsi ?? "";
            dateTimePickerStartTime.Value = appointment.ScheduledStartTime;
            dateTimePickerEndTime.Value = appointment.ScheduledEndTime ?? DateTime.Now;
            comboBoxLocation.SelectedValue = appointment.LocationID;
            textBoxSubject.Text = appointment.Subject ?? "";
            textBoxDescription.Text = appointment.Description ?? "";
            comboBoxMeetingType.SelectedItem = appointment.MeetingType;
            comboBoxStatus.SelectedItem = appointment.AppointmentStatus;
            comboBoxPriority.SelectedItem = appointment.Priority;
            textBoxAccompanyingPersons.Text = appointment.AccompanyingPersons ?? "";
            textBoxNotes.Text = appointment.Notes ?? "";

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
                MessageBox.Show("موضوع ملاقات الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxSubject.Focus();
                return false;
            }

            if (comboBoxAppointmentType.SelectedIndex == -1)
            {
                MessageBox.Show("نوع ملاقات الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxAppointmentType.Focus();
                return false;
            }

            if (comboBoxParticipantType.SelectedIndex == -1)
            {
                MessageBox.Show("نوع مشارکت‌کننده الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxParticipantType.Focus();
                return false;
            }

            if (comboBoxParticipantType.SelectedItem?.ToString() == "individual" && comboBoxIndividual.SelectedIndex == -1)
            {
                MessageBox.Show("انتخاب فرد الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxIndividual.Focus();
                return false;
            }

            if (comboBoxParticipantType.SelectedItem?.ToString() == "organization" && comboBoxOrganization.SelectedIndex == -1)
            {
                MessageBox.Show("انتخاب سازمان الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxOrganization.Focus();
                return false;
            }

            if (comboBoxLocation.SelectedIndex == -1)
            {
                MessageBox.Show("انتخاب مکان الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxLocation.Focus();
                return false;
            }

            if (dateTimePickerEndTime.Value <= dateTimePickerStartTime.Value)
            {
                MessageBox.Show("زمان پایان باید بعد از زمان شروع باشد.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePickerEndTime.Focus();
                return false;
            }

            return true;
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm()) return;

                var appointment = GetAppointmentFromForm();
                await _appointmentService.AddAsync(appointment);

                MessageBox.Show("ملاقات با موفقیت اضافه شد.", "موفقیت",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                _ = LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در اضافه کردن ملاقات: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAppointments.CurrentRow?.DataBoundItem is AppointmentSearchView selectedView)
                {
                    if (!ValidateForm()) return;

                    var originalAppointment = await _appointmentService.GetByIdAsync(selectedView.AppointmentID);
                    if (originalAppointment == null)
                    {
                        MessageBox.Show("ملاقات مورد نظر یافت نشد.", "خطا",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var updatedAppointment = GetAppointmentFromForm();
                    updatedAppointment.AppointmentID = originalAppointment.AppointmentID;
                    updatedAppointment.CreateDate = originalAppointment.CreateDate;
                    updatedAppointment.CreatedBy = originalAppointment.CreatedBy;
                    updatedAppointment.ModifyDate = DateTime.Now;

                    await _appointmentService.UpdateAsync(updatedAppointment);

                    MessageBox.Show("ملاقات با موفقیت به‌روزرسانی شد.", "موفقیت",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    _ = LoadData();
                }
                else
                {
                    MessageBox.Show("لطفاً ابتدا یک ملاقات را انتخاب کنید.", "هشدار",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در به‌روزرسانی ملاقات: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAppointments.CurrentRow?.DataBoundItem is AppointmentSearchView selectedView)
                {
                    var result = MessageBox.Show($"آیا از حذف ملاقات '{selectedView.موضوع}' اطمینان دارید؟",
                                               "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        await _appointmentService.DeleteAsync(selectedView.AppointmentID);

                        MessageBox.Show("ملاقات با موفقیت حذف شد.", "موفقیت",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearForm();
                        _ = LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("لطفاً ابتدا یک ملاقات را انتخاب کنید.", "هشدار",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در حذف ملاقات: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                var searchResults = await _appointmentService.ExecuteStoredProcedureAsync<AppointmentSearchView>(
                    "SearchAppointmentsSp", parameters);

                appointmentBindingSource.DataSource = searchResults.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در جستجو: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        }

        private async void dataGridViewAppointments_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewAppointments.CurrentRow?.DataBoundItem is AppointmentSearchView selectedView)
                {
                    var appointment = await _appointmentService.GetByIdAsync(selectedView.AppointmentID);
                    SetFormFromAppointment(appointment);
                }
            }
            catch
            {
                // لاگ کن در صورت نیاز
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

        }

        private void comboBoxMeetingType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void labelPriority_Click(object sender, EventArgs e)
        {

        }
    }
}
