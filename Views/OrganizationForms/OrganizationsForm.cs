using InventoryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryApp.Views.OrganizationForms
{
    public partial class OrganizationsForm : Form
    {
        private readonly IExtendedService<Organization> _organizationService;
        private Organization _currentOrganization;
        private bool _isEditing = false;

        public OrganizationsForm()
        {
            InitializeComponent();

            var context = new Database1Entities();
            var unitOfWork = new UnitOfWork(context);

            // سرویس‌ها را دستی می‌سازیم.
            // توجه: ExtendedService را باید با نام واقعی پیاده‌ساز IExtendedService در پروژه‌تان جایگزین کنید
            _organizationService = new ExtendedService<Organization>(unitOfWork);
            _ = LoadData();
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            try
            {
                var organizations = await _organizationService.GetAllAsync();
                dgvOrganizations.DataSource = organizations;

                if (dgvOrganizations.Columns.Count > 0)
                {
                    ConfigureGridColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری داده‌ها: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridColumns()
        {
            dgvOrganizations.Columns["OrganizationID"].HeaderText = "کد سازمان";
            dgvOrganizations.Columns["OrganizationID"].Width = 80;
            dgvOrganizations.Columns["OrganizationName"].HeaderText = "نام سازمان";
            dgvOrganizations.Columns["OrganizationName"].Width = 180;
            dgvOrganizations.Columns["OrganizationType"].HeaderText = "نوع سازمان";
            dgvOrganizations.Columns["OrganizationType"].Width = 120;
            dgvOrganizations.Columns["Address"].HeaderText = "آدرس";
            dgvOrganizations.Columns["Address"].Width = 200;
            dgvOrganizations.Columns["PhoneNumber"].HeaderText = "شماره تلفن";
            dgvOrganizations.Columns["PhoneNumber"].Width = 120;
            dgvOrganizations.Columns["ContactPerson"].HeaderText = "شخص تماس";
            dgvOrganizations.Columns["ContactPerson"].Width = 150;
            dgvOrganizations.Columns["ContactPersonPhone"].HeaderText = "تلفن شخص تماس";
            dgvOrganizations.Columns["ContactPersonPhone"].Width = 120;
            dgvOrganizations.Columns["Website"].HeaderText = "وب‌سایت";
            dgvOrganizations.Columns["Website"].Width = 150;
            dgvOrganizations.Columns["CreateDate"].HeaderText = "تاریخ ایجاد";
            dgvOrganizations.Columns["CreateDate"].Width = 100;
            dgvOrganizations.Columns["LastMeetingDate"].HeaderText = "آخرین جلسه";
            dgvOrganizations.Columns["LastMeetingDate"].Width = 100;
            dgvOrganizations.Columns["MeetingCount"].HeaderText = "تعداد جلسات";
            dgvOrganizations.Columns["MeetingCount"].Width = 80;
            dgvOrganizations.Columns["IsActive"].HeaderText = "فعال";
            dgvOrganizations.Columns["IsActive"].Width = 60;

            dgvOrganizations.Columns["Notes"].Visible = false;

            dgvOrganizations.Columns["CreateDate"].DefaultCellStyle.Format = "yyyy/MM/dd";
            dgvOrganizations.Columns["LastMeetingDate"].DefaultCellStyle.Format = "yyyy/MM/dd";
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            _isEditing = false;
            _currentOrganization = new Organization();
            ClearForm();
            SetControlsEnabled(true);
            txtOrganizationName.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrganizations.CurrentRow?.DataBoundItem is Organization organization)
            {
                _isEditing = true;
                _currentOrganization = organization;
                PopulateForm(_currentOrganization);
                SetControlsEnabled(true);
                txtOrganizationName.Focus();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrganizations.CurrentRow?.DataBoundItem is Organization organization)
            {
                var result = MessageBox.Show($"آیا از حذف سازمان '{organization.OrganizationName}' اطمینان دارید؟",
                    "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _organizationService.DeleteAsync(organization.OrganizationID);
                        LoadData();
                        ClearForm();
                        MessageBox.Show("سازمان با موفقیت حذف شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در حذف: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                PopulateOrganization();

                if (_isEditing)
                {
                    _organizationService.UpdateAsync(_currentOrganization);
                    MessageBox.Show("اطلاعات با موفقیت بروزرسانی شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _currentOrganization.CreateDate = DateTime.Now;
                    _currentOrganization.MeetingCount = 0;
                    _organizationService.AddAsync(_currentOrganization);
                    MessageBox.Show("سازمان جدید با موفقیت اضافه شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                _ = LoadData();
                SetControlsEnabled(false);
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ذخیره: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            SetControlsEnabled(false);
            ClearForm();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void TxtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                PerformSearch();
            }
        }

        private void PerformSearch()
        {
            try
            {
                var searchTerm = txtSearch.Text.Trim();
                if (string.IsNullOrEmpty(searchTerm))
                {
                    _ = LoadData();
                    return;
                }

                var results = _organizationService.GetAllAsync().Result
                    .Where(o => o.OrganizationName.Contains(searchTerm) ||
                               (!string.IsNullOrEmpty(o.OrganizationType) && o.OrganizationType.Contains(searchTerm)) ||
                               (!string.IsNullOrEmpty(o.Address) && o.Address.Contains(searchTerm)) ||
                               (!string.IsNullOrEmpty(o.ContactPerson) && o.ContactPerson.Contains(searchTerm)) ||
                               (!string.IsNullOrEmpty(o.PhoneNumber) && o.PhoneNumber.Contains(searchTerm)))
                    .ToList();

                dgvOrganizations.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در جستجو: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvOrganizations_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrganizations.CurrentRow?.DataBoundItem is Organization organization && !_isEditing)
            {
                PopulateForm(organization);
            }
        }

        private void PopulateForm(Organization organization)
        {
            txtOrganizationName.Text = organization.OrganizationName;
            cmbOrganizationType.Text = organization.OrganizationType;
            txtAddress.Text = organization.Address;
            txtPhoneNumber.Text = organization.PhoneNumber;
            txtContactPerson.Text = organization.ContactPerson;
            txtContactPersonPhone.Text = organization.ContactPersonPhone;
            txtWebsite.Text = organization.Website;
            txtNotes.Text = organization.Notes;
            chkIsActive.Checked = (bool)organization.IsActive;
            lblCreateDate.Text = organization.CreateDate?.ToString("yyyy/MM/dd HH:mm") ?? "";

            if (organization.LastMeetingDate.HasValue)
            {
                dtpLastMeetingDate.Value = organization.LastMeetingDate.Value;
                dtpLastMeetingDate.Checked = true;
            }
            else
            {
                dtpLastMeetingDate.Checked = false;
            }

            numMeetingCount.Value = (decimal)organization.MeetingCount;
        }

        private void PopulateOrganization()
        {
            _currentOrganization.OrganizationName = txtOrganizationName.Text.Trim();
            _currentOrganization.OrganizationType = string.IsNullOrWhiteSpace(cmbOrganizationType.Text) ? null : cmbOrganizationType.Text.Trim();
            _currentOrganization.Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim();
            _currentOrganization.PhoneNumber = string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? null : txtPhoneNumber.Text.Trim();
            _currentOrganization.ContactPerson = string.IsNullOrWhiteSpace(txtContactPerson.Text) ? null : txtContactPerson.Text.Trim();
            _currentOrganization.ContactPersonPhone = string.IsNullOrWhiteSpace(txtContactPersonPhone.Text) ? null : txtContactPersonPhone.Text.Trim();
            _currentOrganization.Website = string.IsNullOrWhiteSpace(txtWebsite.Text) ? null : txtWebsite.Text.Trim();
            _currentOrganization.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();
            _currentOrganization.IsActive = chkIsActive.Checked;
            _currentOrganization.LastMeetingDate = dtpLastMeetingDate.Checked ? dtpLastMeetingDate.Value : (DateTime?)null;
            _currentOrganization.MeetingCount = (int)numMeetingCount.Value;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtOrganizationName.Text))
            {
                MessageBox.Show("نام سازمان الزامی است.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOrganizationName.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtWebsite.Text) && !IsValidUrl(txtWebsite.Text))
            {
                MessageBox.Show("آدرس وب‌سایت معتبر نیست.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtWebsite.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidUrl(string url)
        {
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
            {
                url = "http://" + url;
            }

            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtOrganizationName.Enabled = enabled;
            cmbOrganizationType.Enabled = enabled;
            txtAddress.Enabled = enabled;
            txtPhoneNumber.Enabled = enabled;
            txtContactPerson.Enabled = enabled;
            txtContactPersonPhone.Enabled = enabled;
            txtWebsite.Enabled = enabled;
            txtNotes.Enabled = enabled;
            chkIsActive.Enabled = enabled;
            dtpLastMeetingDate.Enabled = enabled;
            numMeetingCount.Enabled = enabled;

            btnSave.Enabled = enabled;
            btnCancel.Enabled = enabled;
            btnNew.Enabled = !enabled;
            btnEdit.Enabled = !enabled && dgvOrganizations.CurrentRow != null;
            btnDelete.Enabled = !enabled && dgvOrganizations.CurrentRow != null;
        }

        private void ClearForm()
        {
            txtOrganizationName.Clear();
            cmbOrganizationType.SelectedIndex = -1;
            txtAddress.Clear();
            txtPhoneNumber.Clear();
            txtContactPerson.Clear();
            txtContactPersonPhone.Clear();
            txtWebsite.Clear();
            txtNotes.Clear();
            chkIsActive.Checked = true;
            lblCreateDate.Text = "";
            dtpLastMeetingDate.Checked = false;
            numMeetingCount.Value = 0;
        }

        private void OrganizationsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
