using InventoryApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryApp.Views.LocationForms
{
    public partial class LocationForm : Form
    {
        private readonly IExtendedService<Location> _locationService;
        private readonly IExtendedService<Organization> _organizationService;
        private BindingSource locationBindingSource = new BindingSource();


        public LocationForm()
        {
            InitializeComponent();

            var context = new Database1Entities();
            var unitOfWork = new UnitOfWork(context);

            _locationService = new ExtendedService<Location>(unitOfWork);
            _organizationService = new ExtendedService<Organization>(unitOfWork);

            SetupDataGridView();
            _ = LoadDataAsync();
        }

        private void SetupDataGridView()
        {
            dataGridViewLocations.AutoGenerateColumns = false;
            dataGridViewLocations.DataSource = locationBindingSource;

            dataGridViewLocations.Columns.Clear();

            dataGridViewLocations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LocationID",
                HeaderText = "شناسه",
                Name = "LocationID",
                ReadOnly = true,
                Width = 80
            });

            dataGridViewLocations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LocationName",
                HeaderText = "نام مکان",
                Name = "LocationName",
                Width = 200
            });

            dataGridViewLocations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LocationType",
                HeaderText = "نوع مکان",
                Name = "LocationType",
                Width = 150
            });

            dataGridViewLocations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Address",
                HeaderText = "آدرس",
                Name = "Address",
                Width = 300
            });

            dataGridViewLocations.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Capacity",
                HeaderText = "ظرفیت",
                Name = "Capacity",
                Width = 100
            });

            dataGridViewLocations.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsActive",
                HeaderText = "فعال",
                Name = "IsActive",
                Width = 80
            });
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var locations = await _locationService.GetAllAsync();
                locationBindingSource.DataSource = locations.ToList();
                _ = LoadOrganizationsAsync();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری داده‌ها: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrganizationsAsync()
        {
            try
            {
                var organizations = await _organizationService.GetAllAsync();
                var orgList = organizations.ToList();

                comboBoxOrganization.DataSource = orgList;
                comboBoxOrganization.DisplayMember = "OrganizationName";
                comboBoxOrganization.ValueMember = "OrganizationID";
                comboBoxOrganization.SelectedIndex = -1;

                // مقداردهی برای فیلتر سازمان (اگر دارید)
                comboBoxOrganizationFilter.DataSource = new List<Organization>(orgList) { new Organization { OrganizationID = 0, OrganizationName = "همه سازمان‌ها" } };
                comboBoxOrganizationFilter.DisplayMember = "OrganizationName";
                comboBoxOrganizationFilter.ValueMember = "OrganizationID";
                comboBoxOrganizationFilter.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری سازمان‌ها: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            textBoxLocationName.Clear();
            textBoxLocationType.Clear();
            textBoxAddress.Clear();
            numericUpDownCapacity.Value = 0;
            checkBoxIsActive.Checked = true;
            comboBoxOrganization.SelectedIndex = -1;
            textBoxLocationName.Focus();
        }

        private Location GetLocationFromForm()
        {
            return new Location
            {
                LocationName = textBoxLocationName.Text.Trim(),
                LocationType = textBoxLocationType.Text.Trim(),
                Address = textBoxAddress.Text.Trim(),
                Capacity = (int)numericUpDownCapacity.Value,
                IsActive = checkBoxIsActive.Checked,
                ParentOrganizationID = comboBoxOrganization.SelectedValue as int?
            };
        }

        private void SetFormFromLocation(Location location)
        {
            if (location == null) return;

            textBoxLocationName.Text = location.LocationName ?? "";
            textBoxLocationType.Text = location.LocationType ?? "";
            textBoxAddress.Text = location.Address ?? "";
            numericUpDownCapacity.Value = location.Capacity ?? 0;
            checkBoxIsActive.Checked = location.IsActive ?? true;
            comboBoxOrganization.SelectedValue = location.ParentOrganizationID;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(textBoxLocationName.Text))
            {
                MessageBox.Show("نام مکان الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxLocationName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxLocationType.Text))
            {
                MessageBox.Show("نوع مکان الزامی است.", "خطای اعتبارسنجی",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxLocationType.Focus();
                return false;
            }

            return true;
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm()) return;

                var location = GetLocationFromForm();
                await _locationService.AddAsync(location);

                MessageBox.Show("مکان با موفقیت اضافه شد.", "موفقیت",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
                await LoadDataAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در اضافه کردن مکان: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLocations.CurrentRow?.DataBoundItem is Location selectedLocation)
                {
                    if (!ValidateForm()) return;

                    var updatedLocation = GetLocationFromForm();
                    updatedLocation.LocationID = selectedLocation.LocationID;

                    await _locationService.UpdateAsync(updatedLocation);

                    MessageBox.Show("مکان با موفقیت به‌روزرسانی شد.", "موفقیت",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("لطفاً ابتدا یک مکان را انتخاب کنید.", "هشدار",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در به‌روزرسانی مکان: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLocations.CurrentRow?.DataBoundItem is Location selectedLocation)
                {
                    var result = MessageBox.Show($"آیا از حذف مکان '{selectedLocation.LocationName}' اطمینان دارید؟",
                                               "تایید حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        await _locationService.DeleteAsync(selectedLocation.LocationID);

                        MessageBox.Show("مکان با موفقیت حذف شد.", "موفقیت",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearForm();
                        await LoadDataAsync();
                    }
                }
                else
                {
                    MessageBox.Show("لطفاً ابتدا یک مکان را انتخاب کنید.", "هشدار",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در حذف مکان: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var searchTerm = textBoxSearch.Text.Trim().ToLower();

                if (string.IsNullOrEmpty(searchTerm))
                {
                    _ = LoadDataAsync();
                    return;
                }

                var allLocations = locationBindingSource.DataSource as List<Location>;
                if (allLocations != null)
                {
                    var filteredLocations = allLocations.Where(l =>
                        (!string.IsNullOrEmpty(l.LocationName) && l.LocationName.ToLower().Contains(searchTerm)) ||
                        (!string.IsNullOrEmpty(l.LocationType) && l.LocationType.ToLower().Contains(searchTerm)) ||
                        (!string.IsNullOrEmpty(l.Address) && l.Address.ToLower().Contains(searchTerm))
                    ).ToList();

                    locationBindingSource.DataSource = filteredLocations;
                }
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
            _ = LoadDataAsync();
            textBoxSearch.Clear();
        }

        private void dataGridViewLocations_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewLocations.CurrentRow?.DataBoundItem is Location selectedLocation)
            {
                SetFormFromLocation(selectedLocation);
            }
        }

        private void textBoxSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonSearch_Click(sender, e);
            }
        }

        private void comboBoxOrganizationFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var allLocations = locationBindingSource.DataSource as List<Location>;
                if (allLocations != null && comboBoxOrganizationFilter.SelectedValue != null)
                {
                    int orgId = (int)comboBoxOrganizationFilter.SelectedValue;
                    if (orgId == 0) // همه سازمان‌ها
                    {
                        _ = LoadDataAsync();
                        return;
                    }

                    var filteredLocations = allLocations.Where(l => l.ParentOrganizationID == orgId).ToList();
                    locationBindingSource.DataSource = filteredLocations;
                }
                else
                {
                    _ = LoadDataAsync(); // نمایش همه
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در فیلتر: {ex.Message}", "خطا",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LocationForm_Load(object sender, EventArgs e)
        {

        }
    }

}