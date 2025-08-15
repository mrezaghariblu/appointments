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

namespace InventoryApp.Views.IndividualForms
{
    public partial class IndividualsForm : Form
    {
        private readonly IExtendedService<Individual> _individualService;
        private Individual _currentIndividual;
        private bool _isEditing = false;

        public IndividualsForm()
        {
            InitializeComponent();

            var context = new Database1Entities();
            var unitOfWork = new UnitOfWork(context);

            // سرویس‌ها را دستی می‌سازیم.
            // توجه: ExtendedService را باید با نام واقعی پیاده‌ساز IExtendedService در پروژه‌تان جایگزین کنید
            _individualService = new ExtendedService<Individual>(unitOfWork);
            _ = LoadData();
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            try
            {
                var individuals = await _individualService.GetAllAsync();
                dgvIndividuals.DataSource = individuals;

                if (dgvIndividuals.Columns.Count > 0)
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
            dgvIndividuals.Columns["NationalCode"].HeaderText = "کد ملی";
            dgvIndividuals.Columns["NationalCode"].Width = 100;
            dgvIndividuals.Columns["FullName"].HeaderText = "نام و نام خانوادگی";
            dgvIndividuals.Columns["FullName"].Width = 200;
            dgvIndividuals.Columns["OrganizationDept"].HeaderText = "بخش/سازمان";
            dgvIndividuals.Columns["OrganizationDept"].Width = 150;
            dgvIndividuals.Columns["PhoneNumber"].HeaderText = "شماره تلفن";
            dgvIndividuals.Columns["PhoneNumber"].Width = 120;
            dgvIndividuals.Columns["Position"].HeaderText = "سمت";
            dgvIndividuals.Columns["Position"].Width = 120;
            dgvIndividuals.Columns["PersonnelCode"].HeaderText = "کد پرسنلی";
            dgvIndividuals.Columns["PersonnelCode"].Width = 100;
            dgvIndividuals.Columns["CreateDate"].HeaderText = "تاریخ ایجاد";
            dgvIndividuals.Columns["CreateDate"].Width = 100;
            dgvIndividuals.Columns["LastVisitDate"].HeaderText = "آخرین بازدید";
            dgvIndividuals.Columns["LastVisitDate"].Width = 100;
            dgvIndividuals.Columns["VisitCount"].HeaderText = "تعداد بازدید";
            dgvIndividuals.Columns["VisitCount"].Width = 80;
            dgvIndividuals.Columns["IsActive"].HeaderText = "فعال";
            dgvIndividuals.Columns["IsActive"].Width = 60;

            dgvIndividuals.Columns["Notes"].Visible = false;

            dgvIndividuals.Columns["CreateDate"].DefaultCellStyle.Format = "yyyy/MM/dd";
            dgvIndividuals.Columns["LastVisitDate"].DefaultCellStyle.Format = "yyyy/MM/dd";
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            _isEditing = false;
            _currentIndividual = new Individual();
            ClearForm();
            SetControlsEnabled(true);
            txtNationalCode.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvIndividuals.CurrentRow?.DataBoundItem is Individual individual)
            {
                _isEditing = true;
                _currentIndividual = individual;
                PopulateForm(_currentIndividual);
                SetControlsEnabled(true);
                txtNationalCode.Enabled = false;
                txtFullName.Focus();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvIndividuals.CurrentRow?.DataBoundItem is Individual individual)
            {
                var result = MessageBox.Show($"آیا از حذف شخص '{individual.FullName}' اطمینان دارید؟",
                    "تأیید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _individualService.DeleteAsync(individual.NationalCode);
                        _ = LoadData();
                        ClearForm();
                        MessageBox.Show("شخص با موفقیت حذف شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                PopulateIndividual();

                if (_isEditing)
                {
                    _individualService.UpdateAsync(_currentIndividual);
                    MessageBox.Show("اطلاعات با موفقیت بروزرسانی شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _currentIndividual.CreateDate = DateTime.Now;
                    _currentIndividual.VisitCount = 0;
                    _individualService.AddAsync(_currentIndividual);
                    MessageBox.Show("شخص جدید با موفقیت اضافه شد.", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            _ = LoadData();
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

                var results = _individualService.GetAllAsync().Result
                    .Where(i => i.FullName.Contains(searchTerm) ||
                               i.NationalCode.Contains(searchTerm) ||
                               (!string.IsNullOrEmpty(i.PhoneNumber) && i.PhoneNumber.Contains(searchTerm)) ||
                               (!string.IsNullOrEmpty(i.PersonnelCode) && i.PersonnelCode.Contains(searchTerm)))
                    .ToList();

                dgvIndividuals.DataSource = results;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در جستجو: {ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvIndividuals_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvIndividuals.CurrentRow?.DataBoundItem is Individual individual && !_isEditing)
            {
                PopulateForm(individual);
            }
        }

        private void PopulateForm(Individual individual)
        {
            txtNationalCode.Text = individual.NationalCode;
            txtFullName.Text = individual.FullName;
            txtOrganizationDept.Text = individual.OrganizationDept;
            txtPhoneNumber.Text = individual.PhoneNumber;
            txtPosition.Text = individual.Position;
            txtPersonnelCode.Text = individual.PersonnelCode;
            txtNotes.Text = individual.Notes;
            chkIsActive.Checked = (bool)individual.IsActive;
            lblCreateDate.Text = individual.CreateDate?.ToString("yyyy/MM/dd HH:mm") ?? "";

            if (individual.LastVisitDate.HasValue)
            {
                dtpLastVisitDate.Value = individual.LastVisitDate.Value;
                dtpLastVisitDate.Checked = true;
            }
            else
            {
                dtpLastVisitDate.Checked = false;
            }

            numVisitCount.Value = (int)individual.VisitCount;
        }

        private void PopulateIndividual()
        {
            _currentIndividual.NationalCode = txtNationalCode.Text.Trim();
            _currentIndividual.FullName = txtFullName.Text.Trim();
            _currentIndividual.OrganizationDept = string.IsNullOrWhiteSpace(txtOrganizationDept.Text) ? null : txtOrganizationDept.Text.Trim();
            _currentIndividual.PhoneNumber = string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? null : txtPhoneNumber.Text.Trim();
            _currentIndividual.Position = string.IsNullOrWhiteSpace(txtPosition.Text) ? null : txtPosition.Text.Trim();
            _currentIndividual.PersonnelCode = string.IsNullOrWhiteSpace(txtPersonnelCode.Text) ? null : txtPersonnelCode.Text.Trim();
            _currentIndividual.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();
            _currentIndividual.IsActive = chkIsActive.Checked;
            _currentIndividual.LastVisitDate = dtpLastVisitDate.Checked ? dtpLastVisitDate.Value : (DateTime?)null;
            _currentIndividual.VisitCount = (int)numVisitCount.Value;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtNationalCode.Text))
            {
                MessageBox.Show("کد ملی الزامی است.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNationalCode.Focus();
                return false;
            }

            if (txtNationalCode.Text.Length != 10)
            {
                MessageBox.Show("کد ملی باید ۱۰ رقم باشد.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNationalCode.Focus();
                return false;
            }

            //if (!IsValidNationalCode(txtNationalCode.Text))
            //{
            //    MessageBox.Show("کد ملی وارد شده معتبر نیست.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    txtNationalCode.Focus();
            //    return false;
            //}

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("نام و نام خانوادگی الزامی است.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (!_isEditing)
            {
                var existingIndividual = _individualService.GetAllAsync().Result.FirstOrDefault(i => i.NationalCode == txtNationalCode.Text.Trim());
                if (existingIndividual != null)
                {
                    MessageBox.Show("شخصی با این کد ملی قبلاً ثبت شده است.", "خطای اعتبارسنجی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNationalCode.Focus();
                    return false;
                }
            }

            return true;
        }

        private bool IsValidNationalCode(string nationalCode)
        {
            if (string.IsNullOrEmpty(nationalCode) || nationalCode.Length != 10)
                return false;

            if (!nationalCode.All(char.IsDigit))
                return false;

            // بررسی کدهای ملی غیرمعتبر
            string[] invalidCodes = { "0000000000", "1111111111", "2222222222", "3333333333", "4444444444",
                                    "5555555555", "6666666666", "7777777777", "8888888888", "9999999999" };
            if (invalidCodes.Contains(nationalCode))
                return false;

            // محاسبه رقم کنترل
            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                sum += int.Parse(nationalCode[i].ToString()) * (10 - i);
            }

            int remainder = sum % 11;
            int checkDigit = int.Parse(nationalCode[9].ToString());

            return (remainder < 2 && checkDigit == remainder) || (remainder >= 2 && checkDigit == 11 - remainder);
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtNationalCode.Enabled = enabled;
            txtFullName.Enabled = enabled;
            txtOrganizationDept.Enabled = enabled;
            txtPhoneNumber.Enabled = enabled;
            txtPosition.Enabled = enabled;
            txtPersonnelCode.Enabled = enabled;
            txtNotes.Enabled = enabled;
            chkIsActive.Enabled = enabled;
            dtpLastVisitDate.Enabled = enabled;
            numVisitCount.Enabled = enabled;

            btnSave.Enabled = enabled;
            btnCancel.Enabled = enabled;
            btnNew.Enabled = !enabled;
            btnEdit.Enabled = !enabled && dgvIndividuals.CurrentRow != null;
            btnDelete.Enabled = !enabled && dgvIndividuals.CurrentRow != null;
        }

        private void ClearForm()
        {
            txtNationalCode.Clear();
            txtFullName.Clear();
            txtOrganizationDept.Clear();
            txtPhoneNumber.Clear();
            txtPosition.Clear();
            txtPersonnelCode.Clear();
            txtNotes.Clear();
            chkIsActive.Checked = true;
            lblCreateDate.Text = "";
            dtpLastVisitDate.Checked = false;
            numVisitCount.Value = 0;
        }
    }
}
