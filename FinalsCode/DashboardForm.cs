using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FinalsCode
{
    public partial class DashboardForm : Form
    {
        private readonly System.Windows.Forms.Timer _clockTimer;
        private bool _isUpdatingDates;
        private readonly List<BookingCartItem> _resCart = new List<BookingCartItem>();
        private readonly List<BookingCartItem> _walkCart = new List<BookingCartItem>();
        private string _resLicenseSourcePath = "";
        private string _resValidIdSourcePath = "";
        private string _walkLicenseSourcePath = "";
        private string _walkValidIdSourcePath = "";
        private List<CustomerProfile> _customerHistory = new List<CustomerProfile>();
        private string _addExteriorPhoto = "";
        private string _addInteriorPhoto = "";
        private Label? _lblAddExteriorFile;
        private Label? _lblAddInteriorFile;
        private int _editingCarId = 0;
        private Label? _lblEditStatus;
        private ComboBox? _cmbEditStatus;
        private Button? _btnEditSelectedCar;
        private Button? _btnCancelEditCar;

        public DashboardForm()
        {
            InitializeComponent();
            SetupAddCarPhotoPickers();
            _clockTimer = new System.Windows.Forms.Timer();
            this.Load += DashboardForm_Load;
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            _clockTimer.Interval = 1000;
            _clockTimer.Tick += (s, ev) => UpdateClock();
            _clockTimer.Start();

            InitializeReservationForm();
            InitializeWalkInForm();
            SetupGrids();
            gridFleet.CellDoubleClick += gridFleet_CellDoubleClick;
            CarRentalService.EnsureDatabaseTables(out _);
            LoadAllData();
            UpdateClock();

            txtResCustName.Leave += (s, ev) => TryAutoFillCustomerFromName(
                txtResCustName, txtResPhone, txtResEmail, cmbResIdType, txtResAddress,
                ref _resLicenseSourcePath, ref _resValidIdSourcePath,
                lblResLicenseFile, lblResValidIdFile, lblResFeedback);
            txtWalkCustName.Leave += (s, ev) => TryAutoFillCustomerFromName(
                txtWalkCustName, txtWalkPhone, txtWalkEmail, cmbWalkIdType, txtWalkAddress,
                ref _walkLicenseSourcePath, ref _walkValidIdSourcePath,
                lblWalkLicenseFile, lblWalkValidIdFile, lblWalkFeedback);

            txtConnString.Text = CarRentalService.ConnectionString;
            if (cmbAddCategory.Items.Count > 0) cmbAddCategory.SelectedIndex = 0;
            if (cmbFleetFilter.Items.Count > 0) cmbFleetFilter.SelectedIndex = 0;
        }

        private void InitializeReservationForm()
        {
            ResetBookingDropdowns(cmbResIdType, cmbResPaymentMethod);
            ResetDates(dtpResPickupDate, dtpResReturnDate, numResDays);
        }

        private void InitializeWalkInForm()
        {
            ResetBookingDropdowns(cmbWalkIdType, cmbWalkPaymentMethod);
            ResetDates(dtpWalkPickupDate, dtpWalkReturnDate, numWalkDays);
        }

        private void ResetBookingDropdowns(ComboBox idTypeCombo, ComboBox paymentCombo)
        {
            if (idTypeCombo.Items.Count > 0) idTypeCombo.SelectedIndex = 0;
            if (paymentCombo.Items.Count > 0) paymentCombo.SelectedIndex = 0;
        }

        private void ResetDates(AvailabilityDatePicker pickupPicker, AvailabilityDatePicker returnPicker, NumericUpDown daysInput)
        {
            _isUpdatingDates = true;
            try
            {
                DateTime today = DateTime.Today;
                pickupPicker.MinDate = today;
                pickupPicker.Value = today;
                daysInput.Value = 1;
                returnPicker.MinDate = today.AddDays(1);
                returnPicker.Value = today.AddDays((int)daysInput.Value);
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void UpdateClock()
        {
            lblLiveClock.Text = DateTime.Now.ToString("dddd, MMM dd, yyyy  hh:mm:ss tt");
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 30, 38);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(167, 243, 208);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(18, 22, 28);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(209, 250, 229);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(6, 78, 59);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            grid.RowTemplate.Height = 32;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupGrids()
        {
            StyleGrid(gridOverviewFleet);
            gridOverviewFleet.Columns.Clear();
            gridOverviewFleet.Columns.Add("Model", "Model");
            gridOverviewFleet.Columns.Add("Category", "Category");
            gridOverviewFleet.Columns.Add("Seaters", "Seaters");
            gridOverviewFleet.Columns.Add("Plate", "Plate Number");
            gridOverviewFleet.Columns.Add("Rate", "Daily Rate");
            gridOverviewFleet.Columns.Add("Status", "Status");

            StyleGrid(gridFleet);
            gridFleet.Columns.Clear();
            gridFleet.Columns.Add("Id", "ID");
            gridFleet.Columns.Add("Brand", "Brand");
            gridFleet.Columns.Add("Model", "Model");
            gridFleet.Columns.Add("Category", "Category");
            gridFleet.Columns.Add("Seaters", "Seaters");
            gridFleet.Columns.Add("Plate", "Plate No.");
            gridFleet.Columns.Add("Rate", "Daily Rate");
            gridFleet.Columns.Add("Status", "Status");

            StyleGrid(gridRentals);
            gridRentals.Columns.Clear();
            gridRentals.ReadOnly = false;
            gridRentals.MultiSelect = true;
            var selectCol = new DataGridViewCheckBoxColumn
            {
                Name = "Select",
                HeaderText = "✔",
                Width = 36,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Frozen = true,
                TrueValue = true,
                FalseValue = false,
                ThreeState = false
            };
            gridRentals.Columns.Add(selectCol);
            gridRentals.Columns.Add("RentalId", "Rental #");
            gridRentals.Columns.Add("Customer", "Customer Name");
            gridRentals.Columns.Add("Phone", "Phone");
            gridRentals.Columns.Add("IdType", "Valid ID");
            gridRentals.Columns.Add("Car", "Rented Vehicle");
            gridRentals.Columns.Add("RentDate", "Pick-up Date");
            gridRentals.Columns.Add("ReturnDate", "Return Date");
            gridRentals.Columns.Add("Days", "Days");
            gridRentals.Columns.Add("Cost", "Total Cost");
            gridRentals.Columns.Add("Penalty", "Penalty (Hourly)");
            gridRentals.Columns.Add("PaymentMethod", "Payment");
            gridRentals.Columns.Add("IdPhotos", "ID Photos");
            gridRentals.Columns.Add("Status", "Status");
            foreach (DataGridViewColumn col in gridRentals.Columns)
            {
                col.ReadOnly = col.Name != "Select";
            }
            gridRentals.CurrentCellDirtyStateChanged += gridRentals_CurrentCellDirtyStateChanged;
            gridRentals.ColumnHeaderMouseClick += gridRentals_ColumnHeaderMouseClick;

            SetupCartGrid(gridResCart);
            SetupCartGrid(gridWalkCart);
        }

        private void SetupCartGrid(DataGridView grid)
        {
            StyleGrid(grid);
            grid.RowTemplate.Height = 28;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 8F);
            grid.Columns.Clear();
            int colVehicle = grid.Columns.Add("Vehicle", "Vehicle");
            int colPickup = grid.Columns.Add("Pickup", "Pick-up");
            int colReturn = grid.Columns.Add("Return", "Return");
            int colSubtotal = grid.Columns.Add("Subtotal", "Subtotal");
            grid.Columns[colVehicle].FillWeight = 38;
            grid.Columns[colPickup].FillWeight = 20;
            grid.Columns[colReturn].FillWeight = 20;
            grid.Columns[colSubtotal].FillWeight = 22;
        }

        public void LoadAllData()
        {
            CarRentalService.SyncOverdueRentals();
            UpdateStats();
            LoadOverviewFleet();
            RefreshCategoryDropdowns();
            LoadFleetGrid();
            LoadRentalsGrid();
            PopulateCarComboBox();
            PopulateWalkInCarComboBox();
            RecalculateReservationCost();
            RecalculateWalkInCost();
            UpdateNotificationBadge();
            RefreshCustomerHistoryAutocomplete();
        }

        private void RefreshCustomerHistoryAutocomplete()
        {
            _customerHistory = CarRentalService.GetCustomerHistory();

            var source = new AutoCompleteStringCollection();
            foreach (var profile in _customerHistory)
            {
                source.Add(profile.CustomerName);
            }

            foreach (TextBox nameBox in new[] { txtResCustName, txtWalkCustName })
            {
                nameBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                nameBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                nameBox.AutoCompleteCustomSource = source;
            }
        }

        private void TryAutoFillCustomerFromName(
            TextBox nameBox,
            TextBox phoneBox,
            TextBox emailBox,
            ComboBox idTypeCombo,
            TextBox addressBox,
            ref string licenseSourcePath,
            ref string validIdSourcePath,
            Label licenseFileLabel,
            Label validIdFileLabel,
            Label feedbackLabel)
        {
            string typedName = nameBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(typedName) || !string.IsNullOrWhiteSpace(phoneBox.Text))
            {
                return;
            }

            CustomerProfile? match = _customerHistory.Find(
                c => string.Equals(c.CustomerName.Trim(), typedName, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                ApplyCustomerProfile(
                    match, nameBox, phoneBox, emailBox, idTypeCombo, addressBox,
                    ref licenseSourcePath, ref validIdSourcePath,
                    licenseFileLabel, validIdFileLabel, feedbackLabel);
            }
        }

        private void ApplyCustomerProfile(
            CustomerProfile profile,
            TextBox nameBox,
            TextBox phoneBox,
            TextBox emailBox,
            ComboBox idTypeCombo,
            TextBox addressBox,
            ref string licenseSourcePath,
            ref string validIdSourcePath,
            Label licenseFileLabel,
            Label validIdFileLabel,
            Label feedbackLabel)
        {
            nameBox.Text = profile.CustomerName;
            phoneBox.Text = profile.CustomerPhone;
            emailBox.Text = profile.CustomerEmail;
            addressBox.Text = profile.CustomerAddress;

            if (!string.IsNullOrWhiteSpace(profile.IdType))
            {
                int idx = idTypeCombo.Items.IndexOf(profile.IdType);
                if (idx >= 0) idTypeCombo.SelectedIndex = idx;
            }

            string resolvedLicense = CarRentalService.ResolveAssetPath(profile.DriverLicensePath);
            if (!string.IsNullOrWhiteSpace(resolvedLicense) && File.Exists(resolvedLicense))
            {
                licenseSourcePath = resolvedLicense;
                licenseFileLabel.Text = "✔ History: " + Path.GetFileName(resolvedLicense);
                licenseFileLabel.ForeColor = Color.FromArgb(5, 150, 105);
            }
            else
            {
                licenseSourcePath = "";
                licenseFileLabel.Text = "No file chosen";
                licenseFileLabel.ForeColor = Color.FromArgb(100, 116, 139);
            }

            string resolvedValidId = CarRentalService.ResolveAssetPath(profile.ValidIdPath);
            if (!string.IsNullOrWhiteSpace(resolvedValidId) && File.Exists(resolvedValidId))
            {
                validIdSourcePath = resolvedValidId;
                validIdFileLabel.Text = "✔ History: " + Path.GetFileName(resolvedValidId);
                validIdFileLabel.ForeColor = Color.FromArgb(5, 150, 105);
            }
            else
            {
                validIdSourcePath = "";
                validIdFileLabel.Text = "No file chosen";
                validIdFileLabel.ForeColor = Color.FromArgb(100, 116, 139);
            }

            feedbackLabel.ForeColor = Color.FromArgb(5, 150, 105);
            feedbackLabel.Text = "✔ Auto-filled returning customer '" + profile.CustomerName + "' (" + profile.TotalBookings + " previous booking/s).";
        }

        private CustomerProfile? ShowCustomerHistoryPicker()
        {
            _customerHistory = CarRentalService.GetCustomerHistory();
            if (_customerHistory.Count == 0)
            {
                MessageBox.Show("No previous customer records found yet.", "Customer History Empty",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            CustomerProfile? chosen = null;

            using (Form dialog = new Form())
            {
                dialog.Text = "🕒 Returning Customer History — Select to Auto-Fill";
                dialog.Size = new Size(780, 480);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = Color.FromArgb(241, 245, 249);
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;

                Panel topPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 56,
                    BackColor = Color.White,
                    Padding = new Padding(14, 12, 14, 10)
                };

                TextBox txtSearch = new TextBox
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 10F),
                    PlaceholderText = "🔍 Search by customer name, phone, email, or address..."
                };
                topPanel.Controls.Add(txtSearch);

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    MultiSelect = false,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };
                StyleGrid(grid);
                int cName = grid.Columns.Add("Name", "Customer Name");
                int cPhone = grid.Columns.Add("Phone", "Phone");
                int cEmail = grid.Columns.Add("Email", "Email");
                int cId = grid.Columns.Add("IdType", "Valid ID");
                int cCount = grid.Columns.Add("Bookings", "Bookings");
                int cLast = grid.Columns.Add("LastDate", "Last Booking");
                grid.Columns[cName].FillWeight = 24;
                grid.Columns[cPhone].FillWeight = 16;
                grid.Columns[cEmail].FillWeight = 22;
                grid.Columns[cId].FillWeight = 16;
                grid.Columns[cCount].FillWeight = 10;
                grid.Columns[cLast].FillWeight = 12;

                void PopulateGrid(string filter)
                {
                    grid.Rows.Clear();
                    string q = filter.Trim().ToLower();
                    foreach (var p in _customerHistory)
                    {
                        if (!string.IsNullOrEmpty(q))
                        {
                            bool match = p.CustomerName.ToLower().Contains(q) ||
                                         p.CustomerPhone.ToLower().Contains(q) ||
                                         p.CustomerEmail.ToLower().Contains(q) ||
                                         p.CustomerAddress.ToLower().Contains(q);
                            if (!match) continue;
                        }

                        int rowIdx = grid.Rows.Add(
                            p.CustomerName,
                            p.CustomerPhone,
                            p.CustomerEmail,
                            p.IdType,
                            p.TotalBookings,
                            p.LastBookingDate.ToString("yyyy-MM-dd"));
                        grid.Rows[rowIdx].Tag = p;
                    }
                }

                PopulateGrid("");
                txtSearch.TextChanged += (s, ev) => PopulateGrid(txtSearch.Text);

                void SelectCurrentAndClose()
                {
                    if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].Tag is CustomerProfile p)
                    {
                        chosen = p;
                        dialog.DialogResult = DialogResult.OK;
                        dialog.Close();
                    }
                }

                grid.CellDoubleClick += (s, ev) =>
                {
                    if (ev.RowIndex >= 0) SelectCurrentAndClose();
                };

                Panel bottomPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 56,
                    BackColor = Color.White,
                    Padding = new Padding(14, 10, 14, 10)
                };

                Button btnSelect = new Button
                {
                    Text = "✔ Fill Form with Selected Customer",
                    BackColor = Color.FromArgb(5, 150, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Size = new Size(250, 36),
                    Location = new Point(14, 10),
                    Cursor = Cursors.Hand
                };
                btnSelect.FlatAppearance.BorderSize = 0;
                btnSelect.Click += (s, ev) => SelectCurrentAndClose();

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    BackColor = Color.FromArgb(226, 232, 240),
                    ForeColor = Color.FromArgb(51, 65, 85),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Size = new Size(100, 36),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(dialog.ClientSize.Width - 114, 10),
                    Cursor = Cursors.Hand
                };
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.Click += (s, ev) => dialog.Close();

                bottomPanel.Controls.Add(btnSelect);
                bottomPanel.Controls.Add(btnCancel);

                dialog.Controls.Add(grid);
                dialog.Controls.Add(topPanel);
                dialog.Controls.Add(bottomPanel);
                dialog.ShowDialog(this);
            }

            return chosen;
        }

        private void UpdateNotificationBadge()
        {
            int unread = CarRentalService.GetUnreadNotificationCount();
            if (unread > 0)
            {
                btnNotifications.BackColor = Color.FromArgb(254, 243, 199);
                btnNotifications.ForeColor = Color.FromArgb(146, 64, 14);
                btnNotifications.Text = "🔔 Pickup Alerts (" + unread + ")";
            }
            else
            {
                btnNotifications.BackColor = Color.FromArgb(241, 245, 249);
                btnNotifications.ForeColor = Color.FromArgb(71, 85, 105);
                btnNotifications.Text = "🔔 Notifications (0)";
            }
        }

        private void btnNotifications_Click(object? sender, EventArgs e)
        {
            var notifications = CarRentalService.GetNotifications();

            using (Form dialog = new Form())
            {
                dialog.Text = "🔔 Pickup & Return Notifications";
                dialog.Size = new Size(780, 460);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.BackColor = Color.FromArgb(241, 245, 249);
                dialog.MinimizeBox = false;
                dialog.MaximizeBox = false;

                DataGridView grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect
                };
                StyleGrid(grid);
                int colStatus = grid.Columns.Add("Status", "Status");
                int colTitle = grid.Columns.Add("Title", "Notification");
                int colMessage = grid.Columns.Add("Message", "Details");
                int colTime = grid.Columns.Add("Time", "Date / Time");
                grid.Columns[colStatus].FillWeight = 12;
                grid.Columns[colTitle].FillWeight = 28;
                grid.Columns[colMessage].FillWeight = 44;
                grid.Columns[colTime].FillWeight = 16;

                foreach (var n in notifications)
                {
                    int rowIdx = grid.Rows.Add(
                        n.IsRead ? "Read" : "NEW",
                        n.Title,
                        n.Message,
                        n.CreatedAt.ToString("MMM dd, hh:mm tt"));

                    if (!n.IsRead)
                    {
                        grid.Rows[rowIdx].DefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                        grid.Rows[rowIdx].Cells["Status"].Style.ForeColor = Color.FromArgb(217, 119, 6);
                    }
                    else
                    {
                        grid.Rows[rowIdx].Cells["Status"].Style.ForeColor = Color.Gray;
                    }
                }

                Panel bottomBar = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 56,
                    BackColor = Color.White,
                    Padding = new Padding(14, 10, 14, 10)
                };

                Button btnMarkRead = new Button
                {
                    Text = "✔ Mark All as Read",
                    BackColor = Color.FromArgb(5, 150, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Size = new Size(165, 36),
                    Location = new Point(14, 10),
                    Cursor = Cursors.Hand
                };
                btnMarkRead.FlatAppearance.BorderSize = 0;
                btnMarkRead.Click += (s, ev) =>
                {
                    CarRentalService.MarkAllNotificationsRead();
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        row.Cells["Status"].Value = "Read";
                        row.Cells["Status"].Style.ForeColor = Color.Gray;
                        row.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                    }
                    UpdateNotificationBadge();
                };

                Button btnClose = new Button
                {
                    Text = "Close",
                    BackColor = Color.FromArgb(226, 232, 240),
                    ForeColor = Color.FromArgb(51, 65, 85),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Size = new Size(100, 36),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(dialog.ClientSize.Width - 114, 10),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, ev) => dialog.Close();

                bottomBar.Controls.Add(btnMarkRead);
                bottomBar.Controls.Add(btnClose);

                dialog.Controls.Add(grid);
                dialog.Controls.Add(bottomBar);
                dialog.ShowDialog(this);
            }
        }

        private void RefreshCategoryDropdowns()
        {
            var cars = CarRentalService.GetCars();
            foreach (var c in cars)
            {
                if (!string.IsNullOrWhiteSpace(c.Category))
                {
                    if (!cmbFleetFilter.Items.Contains(c.Category))
                    {
                        cmbFleetFilter.Items.Add(c.Category);
                    }

                    if (!cmbAddCategory.Items.Contains(c.Category))
                    {
                        int otherIdx = cmbAddCategory.Items.IndexOf("Other");
                        if (otherIdx >= 0)
                            cmbAddCategory.Items.Insert(otherIdx, c.Category);
                        else
                            cmbAddCategory.Items.Add(c.Category);
                    }
                }
            }
        }

        private void UpdateStats()
        {
            var stats = CarRentalService.GetDashboardStats();
            lblStatTotalVal.Text = stats.TotalCars + " Cars";
            lblStatAvailVal.Text = stats.AvailableCars + " Cars";
            lblStatRentedVal.Text = stats.RentedCars + " Cars";
            lblStatRevenueVal.Text = "₱" + stats.TotalRevenue.ToString("N2");
        }

        private void LoadOverviewFleet()
        {
            gridOverviewFleet.Rows.Clear();
            var availCars = CarRentalService.GetAvailableCars();

            foreach (var c in availCars)
            {
                int idx = gridOverviewFleet.Rows.Add(
                    c.Brand + " " + c.Model,
                    c.Category,
                    c.Seaters + " Seaters",
                    c.PlateNumber,
                    "₱" + c.DailyRate.ToString("F2"),
                    c.Status
                );
                gridOverviewFleet.Rows[idx].Cells["Status"].Style.ForeColor = Color.Green;
            }
        }

        private void LoadFleetGrid()
        {
            gridFleet.Rows.Clear();
            string search = txtFleetSearch.Text.Trim().ToLower();
            string categoryFilter = cmbFleetFilter.SelectedItem != null ? cmbFleetFilter.SelectedItem.ToString()! : "All Categories";

            var cars = CarRentalService.GetCars();
            foreach (var c in cars)
            {
                if (categoryFilter != "All Categories" && c.Category != categoryFilter)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(search))
                {
                    bool match = c.Brand.ToLower().Contains(search) ||
                                 c.Model.ToLower().Contains(search) ||
                                 c.PlateNumber.ToLower().Contains(search);
                    if (!match) continue;
                }

                int idx = gridFleet.Rows.Add(
                    c.Id,
                    c.Brand,
                    c.Model,
                    c.Category,
                    c.Seaters + " Seaters",
                    c.PlateNumber,
                    "₱" + c.DailyRate.ToString("F2"),
                    c.Status
                );
                gridFleet.Rows[idx].Tag = c;

                if (c.Status == "Available")
                {
                    gridFleet.Rows[idx].Cells["Status"].Style.ForeColor = Color.Green;
                }
                else
                {
                    gridFleet.Rows[idx].Cells["Status"].Style.ForeColor = Color.OrangeRed;
                }
            }
        }

        private void LoadRentalsGrid()
        {
            gridRentals.Rows.Clear();
            var rentals = CarRentalService.GetRentals();

            foreach (var r in rentals)
            {
                string idPhotoStatus = (!string.IsNullOrWhiteSpace(r.DriverLicensePath) && !string.IsNullOrWhiteSpace(r.ValidIdPath))
                    ? "✔ 2 IDs"
                    : "—";

                string penaltyText;
                if (r.PenaltyAmount > 0)
                {
                    penaltyText = "₱" + r.PenaltyAmount.ToString("N2") + " (" + r.OverdueHours + "h @ ₱" + r.PenaltyPerHour.ToString("N0") + "/hr)";
                }
                else if (r.Status == "Active" || r.Status == "Overdue")
                {
                    penaltyText = "₱0.00 (₱" + r.PenaltyPerHour.ToString("N0") + "/hr)";
                }
                else
                {
                    penaltyText = "—";
                }

                int idx = gridRentals.Rows.Add(
                    false,
                    "#" + r.RentalId,
                    r.CustomerName,
                    r.CustomerPhone,
                    r.IdType,
                    r.CarName,
                    r.RentDate.ToString("yyyy-MM-dd"),
                    r.ReturnDate.ToString("yyyy-MM-dd"),
                    r.TotalDays + " days",
                    "₱" + r.TotalCost.ToString("F2"),
                    penaltyText,
                    r.PaymentMethod,
                    idPhotoStatus,
                    r.Status
                );
                gridRentals.Rows[idx].Tag = r;
                if (r.RescheduleFee > 0)
                {
                    gridRentals.Rows[idx].Cells["Cost"].ToolTipText =
                        "Total includes ₱" + r.RescheduleFee.ToString("F2") + " in reschedule fees.";
                }

                if (r.Status == "Overdue")
                {
                    gridRentals.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    gridRentals.Rows[idx].Cells["Status"].Style.ForeColor = Color.Crimson;
                    gridRentals.Rows[idx].Cells["Status"].Style.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                    gridRentals.Rows[idx].Cells["Penalty"].Style.ForeColor = Color.Crimson;
                    gridRentals.Rows[idx].Cells["Penalty"].Style.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
                }
                else if (r.Status == "Active")
                {
                    gridRentals.Rows[idx].Cells["Status"].Style.ForeColor = Color.OrangeRed;
                }
                else if (r.Status == "Reserved")
                {
                    gridRentals.Rows[idx].Cells["Status"].Style.ForeColor = Color.FromArgb(37, 99, 235); // blue for advance booking
                }
                else if (r.Status == "Cancelled")
                {
                    gridRentals.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                    gridRentals.Rows[idx].Cells["Status"].Style.ForeColor = Color.FromArgb(100, 116, 139);
                }
                else
                {
                    gridRentals.Rows[idx].Cells["Status"].Style.ForeColor = Color.Green;
                }
            }
        }

        private void BindCarComboBoxPreserveSelection(ComboBox combo, List<Car> cars)
        {
            int? previousCarId = (combo.SelectedItem as Car)?.Id;

            combo.DataSource = null;
            combo.DisplayMember = "DisplayName";
            combo.ValueMember = "Id";
            combo.DataSource = cars;

            if (previousCarId.HasValue)
            {
                for (int i = 0; i < cars.Count; i++)
                {
                    if (cars[i].Id == previousCarId.Value)
                    {
                        combo.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private bool IsScheduleRangeOccupied(
            DateTime pickup,
            DateTime due,
            List<RentalDateRange> ranges,
            List<BookingCartItem> cart,
            int carId)
        {
            foreach (RentalDateRange range in ranges)
            {
                if (range.StartDate.Date <= due.Date && range.EndDate.Date >= pickup.Date)
                    return true;
            }

            foreach (BookingCartItem item in cart)
            {
                if (item.CarId == carId &&
                    item.PickupDate.Date <= due.Date &&
                    item.ReturnDate.Date >= pickup.Date)
                    return true;
            }
            return false;
        }

        private bool RefreshBookingCalendarAvailability(
            ComboBox carCombo,
            AvailabilityDatePicker pickupPicker,
            AvailabilityDatePicker returnPicker,
            List<BookingCartItem> cart,
            Label feedbackLabel)
        {
            Car? car = carCombo.SelectedItem as Car;
            if (car == null)
            {
                pickupPicker.IsDateUnavailable = null;
                returnPicker.IsDateUnavailable = null;
                return true;
            }

            if (!CarRentalService.TryGetOccupiedDateRanges(car.Id, new List<int>(), out List<RentalDateRange> ranges, out string error))
            {
                pickupPicker.IsDateUnavailable = date => true;
                returnPicker.IsDateUnavailable = date => true;
                feedbackLabel.ForeColor = Color.OrangeRed;
                feedbackLabel.Text = "Could not load occupied dates: " + error;
                return false;
            }

            int currentDuration = Math.Max(1, (returnPicker.Value.Date - pickupPicker.Value.Date).Days);
            pickupPicker.IsDateUnavailable = date =>
            {
                DateTime candidateReturn = returnPicker.Value.Date > date.Date
                    ? returnPicker.Value.Date
                    : date.Date.AddDays(currentDuration);
                return IsScheduleRangeOccupied(date, candidateReturn, ranges, cart, car.Id);
            };
            returnPicker.IsDateUnavailable = date =>
                IsScheduleRangeOccupied(pickupPicker.Value, date, ranges, cart, car.Id);
            return true;
        }

        private void PopulateCarComboBox()
        {
            DateTime pickup = dtpResPickupDate.Value.Date;
            DateTime returnDate = dtpResReturnDate.Value.Date;
            var availCars = CarRentalService.GetAvailableCarsForDates(pickup, returnDate, requireCurrentlyAvailable: false);

            BindCarComboBoxPreserveSelection(cmbResCar, availCars);
            if (!RefreshBookingCalendarAvailability(cmbResCar, dtpResPickupDate, dtpResReturnDate, _resCart, lblResFeedback))
                return;

            string dateRange = pickup.ToString("MMM dd") + " – " + returnDate.ToString("MMM dd, yyyy");
            if (availCars.Count == 0)
            {
                btnResSubmit.Enabled = _resCart.Count > 0;
                lblResFeedback.ForeColor = Color.OrangeRed;
                lblResFeedback.Text = "No vehicles available for " + dateRange + ". Please choose different dates.";
            }
            else
            {
                btnResSubmit.Enabled = true;
                lblResFeedback.ForeColor = Color.Gray;
                lblResFeedback.Text = availCars.Count + " vehicle(s) available for " + dateRange + ".";
            }
        }

        private void PopulateWalkInCarComboBox()
        {
            DateTime pickup = DateTime.Today;
            DateTime returnDate = dtpWalkReturnDate.Value.Date;
            var availCars = CarRentalService.GetAvailableCarsForDates(pickup, returnDate, requireCurrentlyAvailable: true);

            BindCarComboBoxPreserveSelection(cmbWalkCar, availCars);
            if (!RefreshBookingCalendarAvailability(cmbWalkCar, dtpWalkPickupDate, dtpWalkReturnDate, _walkCart, lblWalkFeedback))
                return;

            string dateRange = pickup.ToString("MMM dd") + " – " + returnDate.ToString("MMM dd, yyyy");
            if (availCars.Count == 0)
            {
                btnWalkSubmit.Enabled = _walkCart.Count > 0;
                lblWalkFeedback.ForeColor = Color.OrangeRed;
                lblWalkFeedback.Text = "No vehicles available for immediate walk-in (" + dateRange + "). Try a shorter duration.";
            }
            else
            {
                btnWalkSubmit.Enabled = true;
                lblWalkFeedback.ForeColor = Color.Gray;
                lblWalkFeedback.Text = availCars.Count + " vehicle(s) available for walk-in (" + dateRange + ").";
            }
        }

        private void RecalculateBookingCost(
            ComboBox carCombo,
            NumericUpDown daysInput,
            AvailabilityDatePicker pickupPicker,
            AvailabilityDatePicker returnPicker,
            Label vehicleLabel,
            Label scheduleLabel,
            Label totalLabel,
            List<BookingCartItem> cart)
        {
            if (cart.Count > 0)
            {
                decimal grandTotal = 0;
                int totalDays = 0;
                foreach (var item in cart)
                {
                    grandTotal += item.Subtotal;
                    totalDays += item.TotalDays;
                }

                vehicleLabel.Text = "🚘 " + cart.Count + " vehicle(s) in list (each with own deadline)";
                scheduleLabel.Text = "Total combined rental days: " + totalDays + " day/s across " + cart.Count + " booking(s)";
                totalLabel.Text = "₱" + grandTotal.ToString("N2");
                return;
            }

            Car? selectedCar = carCombo.SelectedItem as Car;
            if (selectedCar != null)
            {
                int days = (int)daysInput.Value;
                decimal total = selectedCar.DailyRate * days;

                if (selectedCar.Status == "Rented")
                {
                    vehicleLabel.Text = "⚠️ ADVANCE BOOKING — " + selectedCar.Brand + " " + selectedCar.Model + " (currently rented, pick non-conflicting dates)";
                }
                else
                {
                    vehicleLabel.Text = selectedCar.Brand + " " + selectedCar.Model + " (" + selectedCar.Seaters + "-Seater)";
                }

                scheduleLabel.Text = pickupPicker.Value.ToString("MMM dd, yyyy") + " → " +
                    returnPicker.Value.ToString("MMM dd, yyyy") + " (" + days + " day/s @ ₱" + selectedCar.DailyRate.ToString("F2") + "/day)";
                totalLabel.Text = "₱" + total.ToString("F2");
            }
            else
            {
                vehicleLabel.Text = "No available vehicle selected";
                scheduleLabel.Text = "Select dates to calculate total";
                totalLabel.Text = "₱0.00";
            }
        }

        private void RecalculateReservationCost()
        {
            RecalculateBookingCost(
                cmbResCar, numResDays, dtpResPickupDate, dtpResReturnDate,
                lblResVehicleSummary, lblResScheduleSummary, lblResTotalAmount, _resCart);
        }

        private void RecalculateWalkInCost()
        {
            RecalculateBookingCost(
                cmbWalkCar, numWalkDays, dtpWalkPickupDate, dtpWalkReturnDate,
                lblWalkVehicleSummary, lblWalkScheduleSummary, lblWalkTotalAmount, _walkCart);
        }

        private void RefreshCartGrid(List<BookingCartItem> cart, DataGridView grid, Label titleLabel)
        {
            grid.Rows.Clear();
            foreach (var item in cart)
            {
                grid.Rows.Add(
                    item.CarName,
                    item.PickupDate.ToString("MMM dd"),
                    item.ReturnDate.ToString("MMM dd"),
                    "₱" + item.Subtotal.ToString("N0")
                );
            }
            titleLabel.Text = "🚘 Selected Cars & Deadlines (" + cart.Count + ")";
        }

        private void AddCarToCart(
            ComboBox carCombo,
            DateTime pickupDate,
            DateTime returnDate,
            List<BookingCartItem> cart,
            DataGridView cartGrid,
            Label cartTitleLabel,
            Label feedbackLabel,
            bool allowSameCarDifferentDates)
        {
            Car? selectedCar = carCombo.SelectedItem as Car;
            if (selectedCar == null)
            {
                MessageBox.Show("Please select a vehicle first.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime pickup = pickupDate.Date;
            DateTime due = returnDate.Date;
            if ((due - pickup).Days < 1)
            {
                MessageBox.Show("Return date must be at least 1 day after the pick-up date.", "Invalid Dates",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check conflicts with vehicles already added to this booking list
            foreach (var existing in cart)
            {
                if (existing.CarId == selectedCar.Id)
                {
                    if (!allowSameCarDifferentDates)
                    {
                        MessageBox.Show("'" + selectedCar.Brand + " " + selectedCar.Model + "' is already in your walk-in list for today.",
                            "Already Added", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool overlaps = existing.PickupDate <= due && existing.ReturnDate >= pickup;
                    if (overlaps)
                    {
                        MessageBox.Show(
                            "'" + selectedCar.Brand + " " + selectedCar.Model + "' is already in your selected list for overlapping dates (" +
                            existing.PickupDate.ToString("MMM dd") + " → " + existing.ReturnDate.ToString("MMM dd") + ").\n\n" +
                            "Pick non-overlapping dates to add another reservation for this same car.",
                            "Schedule Overlap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            // Check conflicts in SQL Server before adding to the list
            string conflictMsg;
            if (!CarRentalService.IsCarFreeForDates(selectedCar.Id, pickup, due, out conflictMsg))
            {
                MessageBox.Show(conflictMsg, "Date Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookingCartItem newItem = new BookingCartItem
            {
                CarId = selectedCar.Id,
                CarName = selectedCar.Brand + " " + selectedCar.Model,
                DailyRate = selectedCar.DailyRate,
                PickupDate = pickup,
                ReturnDate = due
            };
            cart.Add(newItem);

            RefreshCartGrid(cart, cartGrid, cartTitleLabel);
            feedbackLabel.ForeColor = Color.FromArgb(37, 99, 235);
            feedbackLabel.Text = "✔ Added " + newItem.CarName + " (" + pickup.ToString("MMM dd") + " → " + due.ToString("MMM dd") + "). Add another car/deadline or Confirm.";
        }

        private void RemoveSelectedCartItem(List<BookingCartItem> cart, DataGridView grid, Label titleLabel, Label feedbackLabel)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle row in the list to remove.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = grid.SelectedRows[0].Index;
            if (idx >= 0 && idx < cart.Count)
            {
                string removedName = cart[idx].CarName;
                cart.RemoveAt(idx);
                RefreshCartGrid(cart, grid, titleLabel);
                feedbackLabel.ForeColor = Color.Gray;
                feedbackLabel.Text = "Removed " + removedName + " from the selected list.";
            }
        }

        private void btnResAddCar_Click(object sender, EventArgs e)
        {
            AddCarToCart(cmbResCar, dtpResPickupDate.Value, dtpResReturnDate.Value,
                _resCart, gridResCart, lblResCartTitle, lblResFeedback, true);
            RefreshBookingCalendarAvailability(cmbResCar, dtpResPickupDate, dtpResReturnDate, _resCart, lblResFeedback);
            RecalculateReservationCost();
        }

        private void btnResRemoveCar_Click(object sender, EventArgs e)
        {
            RemoveSelectedCartItem(_resCart, gridResCart, lblResCartTitle, lblResFeedback);
            RefreshBookingCalendarAvailability(cmbResCar, dtpResPickupDate, dtpResReturnDate, _resCart, lblResFeedback);
            RecalculateReservationCost();
        }

        private void btnWalkAddCar_Click(object sender, EventArgs e)
        {
            AddCarToCart(cmbWalkCar, DateTime.Today, dtpWalkReturnDate.Value,
                _walkCart, gridWalkCart, lblWalkCartTitle, lblWalkFeedback, false);
            RefreshBookingCalendarAvailability(cmbWalkCar, dtpWalkPickupDate, dtpWalkReturnDate, _walkCart, lblWalkFeedback);
            RecalculateWalkInCost();
        }

        private void btnWalkRemoveCar_Click(object sender, EventArgs e)
        {
            RemoveSelectedCartItem(_walkCart, gridWalkCart, lblWalkCartTitle, lblWalkFeedback);
            RefreshBookingCalendarAvailability(cmbWalkCar, dtpWalkPickupDate, dtpWalkReturnDate, _walkCart, lblWalkFeedback);
            RecalculateWalkInCost();
        }

        private void SyncDatesFromPickup(AvailabilityDatePicker pickupPicker, AvailabilityDatePicker returnPicker, NumericUpDown daysInput)
        {
            if (_isUpdatingDates) return;

            _isUpdatingDates = true;
            try
            {
                DateTime pickup = pickupPicker.Value.Date;
                returnPicker.MinDate = pickup.AddDays(1);

                int days = (returnPicker.Value.Date - pickup).Days;
                if (days < 1)
                {
                    days = (int)daysInput.Value;
                    returnPicker.Value = pickup.AddDays(days);
                }
                else if (days > (int)daysInput.Maximum)
                {
                    days = (int)daysInput.Maximum;
                    returnPicker.Value = pickup.AddDays(days);
                }

                daysInput.Value = days;
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void SyncDatesFromReturn(AvailabilityDatePicker pickupPicker, AvailabilityDatePicker returnPicker, NumericUpDown daysInput)
        {
            if (_isUpdatingDates) return;

            _isUpdatingDates = true;
            try
            {
                DateTime pickup = pickupPicker.Value.Date;
                int days = (returnPicker.Value.Date - pickup).Days;

                if (days < 1)
                {
                    days = 1;
                    returnPicker.Value = pickup.AddDays(1);
                }
                else if (days > (int)daysInput.Maximum)
                {
                    days = (int)daysInput.Maximum;
                    returnPicker.Value = pickup.AddDays(days);
                }

                daysInput.Value = days;
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void SyncDatesFromDays(AvailabilityDatePicker pickupPicker, AvailabilityDatePicker returnPicker, NumericUpDown daysInput)
        {
            if (_isUpdatingDates) return;

            _isUpdatingDates = true;
            try
            {
                DateTime pickup = pickupPicker.Value.Date;
                returnPicker.MinDate = pickup.AddDays(1);
                returnPicker.Value = pickup.AddDays((int)daysInput.Value);
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void cmbResCar_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshBookingCalendarAvailability(cmbResCar, dtpResPickupDate, dtpResReturnDate, _resCart, lblResFeedback);
            RecalculateReservationCost();
        }

        private void btnResViewPhotos_Click(object sender, EventArgs e)
        {
            ShowSelectedCarPhotos(cmbResCar);
        }

        private void btnWalkViewPhotos_Click(object sender, EventArgs e)
        {
            ShowSelectedCarPhotos(cmbWalkCar);
        }

        private void gridFleet_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridFleet.Rows[e.RowIndex].Tag is Car car)
            {
                using CarPhotosForm viewer = new CarPhotosForm(car);
                viewer.ShowDialog(this);
            }
        }

        private void ShowSelectedCarPhotos(ComboBox carCombo)
        {
            if (carCombo.SelectedItem is not Car car)
            {
                MessageBox.Show("Select a vehicle first, then open its photos.",
                    "No Vehicle Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using CarPhotosForm viewer = new CarPhotosForm(car);
            viewer.ShowDialog(this);
        }

        private void dtpResPickupDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;
            SyncDatesFromPickup(dtpResPickupDate, dtpResReturnDate, numResDays);
            PopulateCarComboBox();
            RecalculateReservationCost();
        }

        private void dtpResReturnDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;
            SyncDatesFromReturn(dtpResPickupDate, dtpResReturnDate, numResDays);
            PopulateCarComboBox();
            RecalculateReservationCost();
        }

        private void numResDays_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;
            SyncDatesFromDays(dtpResPickupDate, dtpResReturnDate, numResDays);
            PopulateCarComboBox();
            RecalculateReservationCost();
        }

        private void cmbWalkCar_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshBookingCalendarAvailability(cmbWalkCar, dtpWalkPickupDate, dtpWalkReturnDate, _walkCart, lblWalkFeedback);
            RecalculateWalkInCost();
        }

        private void dtpWalkReturnDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;
            SyncDatesFromReturn(dtpWalkPickupDate, dtpWalkReturnDate, numWalkDays);
            PopulateWalkInCarComboBox();
            RecalculateWalkInCost();
        }

        private void numWalkDays_ValueChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;
            SyncDatesFromDays(dtpWalkPickupDate, dtpWalkReturnDate, numWalkDays);
            PopulateWalkInCarComboBox();
            RecalculateWalkInCost();
        }

        private void ClearBookingInputs(
            TextBox nameBox,
            TextBox phoneBox,
            TextBox emailBox,
            ComboBox idTypeCombo,
            TextBox addressBox,
            TextBox notesBox,
            ComboBox paymentCombo,
            AvailabilityDatePicker pickupPicker,
            AvailabilityDatePicker returnPicker,
            NumericUpDown daysInput)
        {
            nameBox.Clear();
            phoneBox.Clear();
            emailBox.Clear();
            addressBox.Clear();
            notesBox.Clear();
            ResetBookingDropdowns(idTypeCombo, paymentCombo);
            ResetDates(pickupPicker, returnPicker, daysInput);
        }

        private void ResetIdUploadLabels(Label licenseFileLabel, Label validIdFileLabel)
        {
            licenseFileLabel.Text = "No file chosen";
            licenseFileLabel.ForeColor = Color.FromArgb(100, 116, 139);
            validIdFileLabel.Text = "No file chosen";
            validIdFileLabel.ForeColor = Color.FromArgb(100, 116, 139);
        }

        private void ClearReservationForm()
        {
            _resCart.Clear();
            _resLicenseSourcePath = "";
            _resValidIdSourcePath = "";
            ResetIdUploadLabels(lblResLicenseFile, lblResValidIdFile);
            RefreshCartGrid(_resCart, gridResCart, lblResCartTitle);
            ClearBookingInputs(
                txtResCustName, txtResPhone, txtResEmail, cmbResIdType,
                txtResAddress, txtResNotes, cmbResPaymentMethod,
                dtpResPickupDate, dtpResReturnDate, numResDays);
            PopulateCarComboBox();
            RecalculateReservationCost();
        }

        private void ClearWalkInForm()
        {
            _walkCart.Clear();
            _walkLicenseSourcePath = "";
            _walkValidIdSourcePath = "";
            ResetIdUploadLabels(lblWalkLicenseFile, lblWalkValidIdFile);
            RefreshCartGrid(_walkCart, gridWalkCart, lblWalkCartTitle);
            ClearBookingInputs(
                txtWalkCustName, txtWalkPhone, txtWalkEmail, cmbWalkIdType,
                txtWalkAddress, txtWalkNotes, cmbWalkPaymentMethod,
                dtpWalkPickupDate, dtpWalkReturnDate, numWalkDays);
            PopulateWalkInCarComboBox();
            RecalculateWalkInCost();
        }

        private void PickIdPhoto(ref string sourcePath, Label fileLabel, string dialogTitle)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = dialogTitle;
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    sourcePath = ofd.FileName;
                    fileLabel.Text = Path.GetFileName(ofd.FileName);
                    fileLabel.ForeColor = Color.FromArgb(5, 150, 105);
                }
            }
        }

        private void btnResUploadLicense_Click(object sender, EventArgs e)
        {
            PickIdPhoto(ref _resLicenseSourcePath, lblResLicenseFile, "Select Driver's License Photo");
        }

        private void btnResUploadValidId_Click(object sender, EventArgs e)
        {
            PickIdPhoto(ref _resValidIdSourcePath, lblResValidIdFile, "Select Valid ID Photo");
        }

        private void btnWalkUploadLicense_Click(object sender, EventArgs e)
        {
            PickIdPhoto(ref _walkLicenseSourcePath, lblWalkLicenseFile, "Select Driver's License Photo");
        }

        private void btnWalkUploadValidId_Click(object sender, EventArgs e)
        {
            PickIdPhoto(ref _walkValidIdSourcePath, lblWalkValidIdFile, "Select Valid ID Photo");
        }

        private void btnResHistory_Click(object sender, EventArgs e)
        {
            CustomerProfile? profile = ShowCustomerHistoryPicker();
            if (profile != null)
            {
                ApplyCustomerProfile(
                    profile, txtResCustName, txtResPhone, txtResEmail, cmbResIdType, txtResAddress,
                    ref _resLicenseSourcePath, ref _resValidIdSourcePath,
                    lblResLicenseFile, lblResValidIdFile, lblResFeedback);
            }
        }

        private void btnWalkHistory_Click(object sender, EventArgs e)
        {
            CustomerProfile? profile = ShowCustomerHistoryPicker();
            if (profile != null)
            {
                ApplyCustomerProfile(
                    profile, txtWalkCustName, txtWalkPhone, txtWalkEmail, cmbWalkIdType, txtWalkAddress,
                    ref _walkLicenseSourcePath, ref _walkValidIdSourcePath,
                    lblWalkLicenseFile, lblWalkValidIdFile, lblWalkFeedback);
            }
        }

        private void btnResClear_Click(object sender, EventArgs e)
        {
            ClearReservationForm();
            lblResFeedback.ForeColor = Color.Gray;
            lblResFeedback.Text = "Form cleared. Ready for a new reservation.";
            txtResCustName.Focus();
        }

        private void btnWalkClear_Click(object sender, EventArgs e)
        {
            ClearWalkInForm();
            lblWalkFeedback.ForeColor = Color.Gray;
            lblWalkFeedback.Text = "Form cleared. Ready for a new walk-in client.";
            txtWalkCustName.Focus();
        }

        private bool ValidateCustomerFields(
            TextBox nameBox,
            TextBox phoneBox,
            ComboBox idCombo,
            out string name,
            out string phone,
            out string idType)
        {
            name = nameBox.Text.Trim();
            phone = phoneBox.Text.Trim();
            idType = idCombo.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter the customer's full name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Please enter the customer's contact number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                phoneBox.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(idType))
            {
                MessageBox.Show("Please select a valid ID type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                idCombo.Focus();
                return false;
            }

            return true;
        }

        private bool ValidateIdPhotos(string licensePath, string validIdPath, Button licenseButton, Button validIdButton)
        {
            if (string.IsNullOrWhiteSpace(licensePath) || !File.Exists(licensePath))
            {
                MessageBox.Show("Please upload a photo of the customer's Driver's License before saving.",
                    "Driver's License Photo Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                licenseButton.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(validIdPath) || !File.Exists(validIdPath))
            {
                MessageBox.Show("Please upload a photo of any secondary Valid ID before saving.",
                    "Valid ID Photo Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                validIdButton.Focus();
                return false;
            }
            return true;
        }

        private void btnResSubmit_Click(object sender, EventArgs e)
        {
            var itemsToBook = new List<BookingCartItem>(_resCart);

            // If user didn't click Add Vehicle first, use the currently selected car & dates
            if (itemsToBook.Count == 0)
            {
                Car? selectedCar = cmbResCar.SelectedItem as Car;
                if (selectedCar == null)
                {
                    MessageBox.Show("Please select an available vehicle first.", "Selection Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                itemsToBook.Add(new BookingCartItem
                {
                    CarId = selectedCar.Id,
                    CarName = selectedCar.Brand + " " + selectedCar.Model,
                    DailyRate = selectedCar.DailyRate,
                    PickupDate = dtpResPickupDate.Value.Date,
                    ReturnDate = dtpResReturnDate.Value.Date
                });
            }

            if (!ValidateCustomerFields(txtResCustName, txtResPhone, cmbResIdType, out string name, out string phone, out string idType))
            {
                return;
            }

            if (!ValidateIdPhotos(_resLicenseSourcePath, _resValidIdSourcePath, btnResUploadLicense, btnResUploadValidId))
            {
                return;
            }

            if (!CarRentalService.SaveCustomerIdPhotos(
                name, _resLicenseSourcePath, _resValidIdSourcePath, idType,
                out string savedLicensePath, out string savedValidIdPath, out bool reusedFolder, out string idSaveError))
            {
                MessageBox.Show(idSaveError, "ID Photo Storage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string email = txtResEmail.Text.Trim();
            string address = txtResAddress.Text.Trim();
            string pickupLocation = "Main Office (Showroom)";
            string paymentMethod = cmbResPaymentMethod.SelectedItem?.ToString() ?? "Cash";
            string notes = txtResNotes.Text.Trim();

            List<Rental> rentals;
            string error;
            bool success = CarRentalService.BookMultipleCars(
                name, phone, email, idType, address,
                itemsToBook, pickupLocation, paymentMethod, notes,
                out rentals, out error,
                savedLicensePath, savedValidIdPath,
                numPenaltyRate.Value);

            if (success && rentals.Count > 0)
            {
                decimal grandTotal = 0;
                string details = "";
                bool hasActiveToday = false;
                bool hasFutureAvailable = false;
                bool hasPendingReturn = false;

                foreach (var r in rentals)
                {
                    grandTotal += r.TotalCost;
                    string tag;
                    if (r.Status == "Active")
                    {
                        hasActiveToday = true;
                        tag = "Active — Ready for Pickup Today";
                    }
                    else if (r.IsCarCurrentlyRented)
                    {
                        hasPendingReturn = true;
                        tag = "Reserved — Currently Rented (Ready After Return)";
                    }
                    else
                    {
                        hasFutureAvailable = true;
                        tag = "Reserved — Scheduled for " + r.RentDate.ToString("MMM dd, yyyy");
                    }

                    details += "• #" + r.RentalId + " — " + r.CarName + " (" + r.RentDate.ToString("MMM dd") + " → " + r.ReturnDate.ToString("MMM dd") + ", " + tag + ") = ₱" + r.TotalCost.ToString("N2") + "\n";
                }

                string folderNote = reusedFolder ? "Stored in existing customer folder" : "Created new customer folder";
                string folderPath = Path.GetDirectoryName(savedLicensePath) ?? "Assets\\Ids";

                string dialogTitle;
                string notificationNote;
                if (hasActiveToday && !hasPendingReturn && !hasFutureAvailable)
                {
                    dialogTitle = "Booking Confirmed — Ready for Pickup";
                    notificationNote = "🔔 Notification: Your vehicle(s) are confirmed & READY FOR PICKUP today at " + pickupLocation + ".";
                }
                else if (hasPendingReturn && !hasActiveToday)
                {
                    dialogTitle = "Advance Reservation Confirmed (Pending Return)";
                    notificationNote = "🔔 Notification: Your advance reservation is confirmed at " + pickupLocation + ".\nNote: The vehicle is currently rented by another customer — you will receive a 'Ready for Pickup' notification once it is returned.";
                }
                else if (!hasActiveToday && hasFutureAvailable)
                {
                    dialogTitle = "Reservation Confirmed (Scheduled Pickup)";
                    notificationNote = "🔔 Notification: Your reservation is confirmed! Your vehicle will be ready for pickup on your scheduled pick-up date at " + pickupLocation + ".";
                }
                else
                {
                    dialogTitle = "Bookings Confirmed";
                    notificationNote = "🔔 Notification: Your booking(s) are confirmed at " + pickupLocation + ". Vehicles starting today are ready for pickup; future/rented vehicles will be ready on their scheduled date once returned.";
                }

                lblResFeedback.ForeColor = Color.Green;
                lblResFeedback.Text = "✔ " + rentals.Count + " reservation(s) saved & notification recorded!";

                MessageBox.Show(
                    rentals.Count + " Reservation(s) Saved!\n\n" +
                    notificationNote + "\n\n" +
                    "Customer: " + name + " (" + idType + ")\n" +
                    "ID Storage: " + folderNote + " (" + folderPath + ")\n" +
                    "Location: " + pickupLocation + " · Payment: " + paymentMethod + "\n\n" +
                    details + "\n" +
                    "Grand Total: ₱" + grandTotal.ToString("N2"),
                    dialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearReservationForm();
                LoadAllData();
            }
            else
            {
                lblResFeedback.ForeColor = Color.Red;
                lblResFeedback.Text = "⚠️ Failed to save reservation: " + error;
                MessageBox.Show("Failed to save reservation:\n" + error, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnWalkSubmit_Click(object sender, EventArgs e)
        {
            var itemsToBook = new List<BookingCartItem>(_walkCart);

            // If user didn't click Add Vehicle first, use the currently selected car & return deadline
            if (itemsToBook.Count == 0)
            {
                Car? selectedCar = cmbWalkCar.SelectedItem as Car;
                if (selectedCar == null)
                {
                    MessageBox.Show("No ready available vehicle is selected for walk-in release.", "Selection Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                itemsToBook.Add(new BookingCartItem
                {
                    CarId = selectedCar.Id,
                    CarName = selectedCar.Brand + " " + selectedCar.Model,
                    DailyRate = selectedCar.DailyRate,
                    PickupDate = DateTime.Today,
                    ReturnDate = dtpWalkReturnDate.Value.Date
                });
            }

            if (!ValidateCustomerFields(txtWalkCustName, txtWalkPhone, cmbWalkIdType, out string name, out string phone, out string idType))
            {
                return;
            }

            if (!ValidateIdPhotos(_walkLicenseSourcePath, _walkValidIdSourcePath, btnWalkUploadLicense, btnWalkUploadValidId))
            {
                return;
            }

            if (!CarRentalService.SaveCustomerIdPhotos(
                name, _walkLicenseSourcePath, _walkValidIdSourcePath, idType,
                out string savedLicensePath, out string savedValidIdPath, out bool reusedFolder, out string idSaveError))
            {
                MessageBox.Show(idSaveError, "ID Photo Storage Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string email = txtWalkEmail.Text.Trim();
            string address = txtWalkAddress.Text.Trim();
            string pickupLocation = "Walk-In (Main Office)";
            string paymentMethod = cmbWalkPaymentMethod.SelectedItem?.ToString() ?? "Cash";
            string notes = txtWalkNotes.Text.Trim();

            List<Rental> rentals;
            string error;
            bool success = CarRentalService.BookMultipleCars(
                name, phone, email, idType, address,
                itemsToBook, pickupLocation, paymentMethod, notes,
                out rentals, out error,
                savedLicensePath, savedValidIdPath,
                numPenaltyRate.Value);

            if (success && rentals.Count > 0)
            {
                decimal grandTotal = 0;
                string details = "";
                foreach (var r in rentals)
                {
                    grandTotal += r.TotalCost;
                    details += "• #" + r.RentalId + " — " + r.CarName + " (Return: " + r.ReturnDate.ToString("MMM dd") + ", " + r.TotalDays + "d) = ₱" + r.TotalCost.ToString("N2") + "\n";
                }

                string folderNote = reusedFolder ? "Stored in existing customer folder" : "Created new customer folder";
                string folderPath = Path.GetDirectoryName(savedLicensePath) ?? "Assets\\Ids";

                lblWalkFeedback.ForeColor = Color.Green;
                lblWalkFeedback.Text = "✔ " + rentals.Count + " walk-in rental(s) active & Ready for Pickup notification created!";

                MessageBox.Show(
                    rentals.Count + " Walk-In Rental(s) Saved & Released!\n\n" +
                    "🔔 Notification: Vehicle(s) are READY FOR PICKUP now at " + pickupLocation + ".\n\n" +
                    "Customer: " + name + " (" + idType + ")\n" +
                    "ID Storage: " + folderNote + " (" + folderPath + ")\n" +
                    "Branch: " + pickupLocation + " · Payment: " + paymentMethod + "\n\n" +
                    details + "\n" +
                    "Grand Total: ₱" + grandTotal.ToString("N2"),
                    "Walk-In Ready for Pickup", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearWalkInForm();
                LoadAllData();
            }
            else
            {
                lblWalkFeedback.ForeColor = Color.Red;
                lblWalkFeedback.Text = "⚠️ Failed to save walk-in rental: " + error;
                MessageBox.Show("Failed to save walk-in rental:\n" + error, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbAddCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOther = cmbAddCategory.SelectedItem != null && cmbAddCategory.SelectedItem.ToString() == "Other";
            lblAddCustomCategory.Visible = isOther;
            txtAddCustomCategory.Visible = isOther;
            if (isOther)
            {
                txtAddCustomCategory.Focus();
            }
            else
            {
                txtAddCustomCategory.Clear();
            }
        }

        private void SetupAddCarPhotoPickers()
        {
            Label lblExterior = CreateAddPhotoLabel("Exterior Photo", 280);
            Button btnExterior = CreateAddPhotoButton("Select Exterior", 298);
            _lblAddExteriorFile = CreateAddPhotoFileLabel(328);
            btnExterior.Click += (s, e) => PickAddCarPhoto(true);

            Label lblInterior = CreateAddPhotoLabel("Interior Photo", 350);
            Button btnInterior = CreateAddPhotoButton("Select Interior", 368);
            _lblAddInteriorFile = CreateAddPhotoFileLabel(398);
            btnInterior.Click += (s, e) => PickAddCarPhoto(false);

            _lblEditStatus = CreateAddPhotoLabel("Vehicle Status (Edit Mode)", 420);
            _lblEditStatus.Visible = false;

            _cmbEditStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(16, 438),
                Size = new Size(275, 25),
                Visible = false
            };
            _cmbEditStatus.Items.AddRange(new object[] { "Available", "Rented", "Maintenance" });
            _cmbEditStatus.SelectedIndex = 0;

            btnAddCar.Location = new Point(16, 472);
            btnAddCar.Size = new Size(275, 40);

            _btnEditSelectedCar = new Button
            {
                Text = "✏️ Edit Selected Vehicle",
                Location = new Point(16, 520),
                Size = new Size(275, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnEditSelectedCar.FlatAppearance.BorderSize = 0;
            _btnEditSelectedCar.Click += (s, e) => LoadSelectedCarForEdit();

            _btnCancelEditCar = new Button
            {
                Text = "✖ Cancel Edit",
                Location = new Point(16, 604),
                Size = new Size(275, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(51, 65, 85),
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _btnCancelEditCar.FlatAppearance.BorderSize = 0;
            _btnCancelEditCar.Click += (s, e) => ResetFleetFormToAddMode();

            addCarBox.Controls.Add(lblExterior);
            addCarBox.Controls.Add(btnExterior);
            addCarBox.Controls.Add(_lblAddExteriorFile);
            addCarBox.Controls.Add(lblInterior);
            addCarBox.Controls.Add(btnInterior);
            addCarBox.Controls.Add(_lblAddInteriorFile);
            addCarBox.Controls.Add(_lblEditStatus);
            addCarBox.Controls.Add(_cmbEditStatus);
            addCarBox.Controls.Add(_btnEditSelectedCar);
            addCarBox.Controls.Add(_btnCancelEditCar);
        }

        private static Label CreateAddPhotoLabel(string text, int y)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(16, y)
            };
        }

        private static Button CreateAddPhotoButton(string text, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(16, y),
                Size = new Size(275, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            return button;
        }

        private static Label CreateAddPhotoFileLabel(int y)
        {
            return new Label
            {
                Text = "No photo selected",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(16, y),
                Size = new Size(275, 18),
                AutoEllipsis = true
            };
        }

        private void PickAddCarPhoto(bool exterior)
        {
            using CarPhotoPickerForm picker = new CarPhotoPickerForm(exterior ? "Select Exterior Photo" : "Select Interior Photo");
            if (picker.ShowDialog(this) != DialogResult.OK) return;

            if (exterior)
            {
                _addExteriorPhoto = picker.SelectedFileName;
                SetAddPhotoLabel(_lblAddExteriorFile, _addExteriorPhoto);
            }
            else
            {
                _addInteriorPhoto = picker.SelectedFileName;
                SetAddPhotoLabel(_lblAddInteriorFile, _addInteriorPhoto);
            }
        }

        private static void SetAddPhotoLabel(Label? label, string fileName)
        {
            if (label == null) return;
            bool chosen = !string.IsNullOrWhiteSpace(fileName);
            label.Text = chosen ? fileName : "No photo selected";
            label.ForeColor = chosen ? Color.FromArgb(5, 150, 105) : Color.FromArgb(100, 116, 139);
        }

        private void ClearAddCarPhotos()
        {
            _addExteriorPhoto = "";
            _addInteriorPhoto = "";
            SetAddPhotoLabel(_lblAddExteriorFile, "");
            SetAddPhotoLabel(_lblAddInteriorFile, "");
        }

        private void LoadSelectedCarForEdit()
        {
            if (gridFleet.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle row in the Fleet Inventory table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (gridFleet.SelectedRows[0].Tag is not Car car)
            {
                MessageBox.Show("Could not read selected vehicle details.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _editingCarId = car.Id;
            lblAddCarTitle.Text = "✏️ Edit Vehicle (#" + car.Id + ")";
            btnAddCar.Text = "💾 Save Vehicle Changes";
            btnAddCar.BackColor = Color.FromArgb(37, 99, 235);

            txtAddBrand.Text = car.Brand;
            txtAddModel.Text = car.Model;
            txtAddPlate.Text = car.PlateNumber;
            numAddSeaters.Value = Math.Clamp(car.Seaters, (int)numAddSeaters.Minimum, (int)numAddSeaters.Maximum);
            numAddRate.Value = Math.Clamp(car.DailyRate, numAddRate.Minimum, numAddRate.Maximum);

            if (!string.IsNullOrWhiteSpace(car.Category))
            {
                if (!cmbAddCategory.Items.Contains(car.Category))
                {
                    int otherIdx = cmbAddCategory.Items.IndexOf("Other");
                    if (otherIdx >= 0) cmbAddCategory.Items.Insert(otherIdx, car.Category);
                    else cmbAddCategory.Items.Add(car.Category);
                }
                cmbAddCategory.SelectedItem = car.Category;
            }
            txtAddCustomCategory.Clear();
            txtAddCustomCategory.Visible = false;
            lblAddCustomCategory.Visible = false;

            _addExteriorPhoto = car.ExteriorPhoto;
            _addInteriorPhoto = car.InteriorPhoto;
            SetAddPhotoLabel(_lblAddExteriorFile, _addExteriorPhoto);
            SetAddPhotoLabel(_lblAddInteriorFile, _addInteriorPhoto);

            if (_lblEditStatus != null) _lblEditStatus.Visible = true;
            if (_cmbEditStatus != null)
            {
                _cmbEditStatus.Visible = true;
                int statusIdx = _cmbEditStatus.Items.IndexOf(car.Status);
                _cmbEditStatus.SelectedIndex = statusIdx >= 0 ? statusIdx : 0;
            }
            if (_btnCancelEditCar != null) _btnCancelEditCar.Visible = true;

            txtAddBrand.Focus();
        }

        private void ResetFleetFormToAddMode()
        {
            _editingCarId = 0;
            lblAddCarTitle.Text = "➕ Register New Vehicle";
            btnAddCar.Text = "➕ Register Vehicle";
            btnAddCar.BackColor = Color.FromArgb(5, 150, 105);

            txtAddBrand.Clear();
            txtAddModel.Clear();
            txtAddPlate.Clear();
            txtAddCustomCategory.Clear();
            txtAddCustomCategory.Visible = false;
            lblAddCustomCategory.Visible = false;
            numAddSeaters.Value = 5;
            numAddRate.Value = 60;
            ClearAddCarPhotos();

            if (_lblEditStatus != null) _lblEditStatus.Visible = false;
            if (_cmbEditStatus != null)
            {
                _cmbEditStatus.Visible = false;
                _cmbEditStatus.SelectedIndex = 0;
            }
            if (_btnCancelEditCar != null) _btnCancelEditCar.Visible = false;
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            string brand = txtAddBrand.Text.Trim();
            string model = txtAddModel.Text.Trim();
            string cat = cmbAddCategory.SelectedItem != null ? cmbAddCategory.SelectedItem.ToString()! : "Sedan";
            if (cat == "Other")
            {
                cat = txtAddCustomCategory.Text.Trim();
                if (string.IsNullOrWhiteSpace(cat))
                {
                    MessageBox.Show("Please enter the new custom category name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAddCustomCategory.Focus();
                    return;
                }
            }

            string plate = txtAddPlate.Text.Trim();
            int seaters = (int)numAddSeaters.Value;
            decimal rate = numAddRate.Value;

            bool ok;
            string err;
            bool wasEditing = _editingCarId > 0;

            if (wasEditing)
            {
                string status = _cmbEditStatus?.SelectedItem?.ToString() ?? "Available";
                ok = CarRentalService.UpdateCar(_editingCarId, brand, model, cat, plate, seaters, rate, status, out err, _addExteriorPhoto, _addInteriorPhoto);
            }
            else
            {
                ok = CarRentalService.AddCar(brand, model, cat, plate, seaters, rate, out err, _addExteriorPhoto, _addInteriorPhoto);
            }

            if (ok)
            {
                MessageBox.Show(
                    wasEditing
                        ? "Vehicle #" + _editingCarId + " ('" + brand + " " + model + "') changes saved to inventory!"
                        : "Vehicle '" + brand + " " + model + "' successfully Added!",
                    wasEditing ? "Inventory Updated" : "Saved to Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetFleetFormToAddMode();

                if (!cmbAddCategory.Items.Contains(cat))
                {
                    int otherIdx = cmbAddCategory.Items.IndexOf("Other");
                    if (otherIdx >= 0)
                        cmbAddCategory.Items.Insert(otherIdx, cat);
                    else
                        cmbAddCategory.Items.Add(cat);
                }

                if (!cmbFleetFilter.Items.Contains(cat))
                {
                    cmbFleetFilter.Items.Add(cat);
                }

                cmbAddCategory.SelectedItem = cat;

                LoadAllData();
            }
            else
            {
                MessageBox.Show("Could not save to database:\n" + err, "Validation/Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRemoveCar_Click(object sender, EventArgs e)
        {
            if (gridFleet.SelectedRows.Count == 0 || gridFleet.SelectedRows[0].Tag is not Car car)
            {
                MessageBox.Show("Select a vehicle in the Fleet Inventory table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Remove " + car.Brand + " " + car.Model + " (" + car.PlateNumber + ") from the active inventory?\n\n" +
                "Vehicles with an active, overdue, or reserved rental cannot be removed. Past rental records will be preserved.",
                "Confirm Vehicle Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
                return;

            if (!CarRentalService.RemoveCarFromInventory(car.Id, out string error))
            {
                MessageBox.Show(error, "Vehicle Not Removed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editingCarId == car.Id)
                ResetFleetFormToAddMode();

            MessageBox.Show(car.Brand + " " + car.Model + " was removed from the active inventory. Rental history was preserved.",
                "Vehicle Removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAllData();
        }

        private static bool IsRentalRowChecked(DataGridViewRow row)
        {
            if (row.Cells["Select"].Value is bool flag)
                return flag;
            object? value = row.Cells["Select"].Value;
            if (value == null || value == DBNull.Value)
                return false;
            return Convert.ToBoolean(value);
        }

        private List<DataGridViewRow> GetCheckedRentalRows(bool fallbackToSelected = true)
        {
            var rows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in gridRentals.Rows)
            {
                if (!row.IsNewRow && IsRentalRowChecked(row))
                    rows.Add(row);
            }

            if (rows.Count == 0 && fallbackToSelected)
            {
                foreach (DataGridViewRow row in gridRentals.SelectedRows)
                    rows.Add(row);
            }

            return rows;
        }

        private void gridRentals_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (gridRentals.IsCurrentCellDirty && gridRentals.CurrentCell is DataGridViewCheckBoxCell)
            {
                gridRentals.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gridRentals_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || gridRentals.Columns[e.ColumnIndex].Name != "Select")
                return;

            bool anyUnchecked = false;
            foreach (DataGridViewRow row in gridRentals.Rows)
            {
                if (!row.IsNewRow && !IsRentalRowChecked(row))
                {
                    anyUnchecked = true;
                    break;
                }
            }

            foreach (DataGridViewRow row in gridRentals.Rows)
            {
                if (!row.IsNewRow)
                    row.Cells["Select"].Value = anyUnchecked;
            }
        }

        private void btnApplyPenalty_Click(object sender, EventArgs e)
        {
            decimal hourlyRate = numPenaltyRate.Value;
            var targetIds = new List<int>();
            var checkedRows = GetCheckedRentalRows(fallbackToSelected: true);

            if (checkedRows.Count > 0)
            {
                foreach (DataGridViewRow row in checkedRows)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "";
                    if (status != "Active" && status != "Overdue") continue;

                    string rawId = row.Cells["RentalId"].Value?.ToString() ?? "";
                    if (int.TryParse(rawId.Replace("#", "").Trim(), out int rentalId))
                    {
                        targetIds.Add(rentalId);
                    }
                }

                if (targetIds.Count == 0)
                {
                    MessageBox.Show(
                        "Hourly penalty rates apply to unreturned (Active or Overdue) rentals only.",
                        "No Unreturned Rental Selected",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else
            {
                foreach (DataGridViewRow row in gridRentals.Rows)
                {
                    string status = row.Cells["Status"].Value?.ToString() ?? "";
                    if (status != "Active" && status != "Overdue") continue;

                    string rawId = row.Cells["RentalId"].Value?.ToString() ?? "";
                    if (int.TryParse(rawId.Replace("#", "").Trim(), out int rentalId))
                    {
                        targetIds.Add(rentalId);
                    }
                }

                if (targetIds.Count == 0)
                {
                    MessageBox.Show("There are currently no Active or Overdue rentals to update.",
                        "No Unreturned Rentals", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            int updated = 0;
            string summary = "";
            foreach (int id in targetIds)
            {
                string msg;
                if (CarRentalService.UpdateRentalPenaltyRate(id, hourlyRate, out msg))
                {
                    updated++;
                    summary += "✔ " + msg + "\n";
                }
                else
                {
                    summary += "⚠ #" + id + ": " + msg + "\n";
                }
            }

            MessageBox.Show(summary.TrimEnd(),
                "Hourly Penalty Rate Applied (₱" + hourlyRate.ToString("N2") + "/hr)",
                MessageBoxButtons.OK,
                updated > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (updated > 0)
            {
                LoadAllData();
            }
        }

        private void btnReturnCar_Click(object sender, EventArgs e)
        {
            var selectedRows = GetCheckedRentalRows();
            if (selectedRows.Count == 0)
            {
                MessageBox.Show("Please check one or more Active or Overdue rental rows to process the return.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Collect all selected unreturned (Active or Overdue) rental IDs
            var activeIds = new List<int>();
            foreach (DataGridViewRow row in selectedRows)
            {
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                if (status != "Active" && status != "Overdue") continue;

                string rawId = row.Cells["RentalId"].Value?.ToString() ?? "";
                if (int.TryParse(rawId.Replace("#", "").Trim(), out int rentalId))
                {
                    activeIds.Add(rentalId);
                }
            }

            if (activeIds.Count == 0)
            {
                string firstStatus = selectedRows[0].Cells["Status"].Value?.ToString() ?? "";
                MessageBox.Show(
                    "Process Return is for Active or Overdue rentals only.\n\n" +
                    "Selected row status: " + firstStatus + "\n\n" +
                    "• To confirm pickup and make Reserved booking(s) Active, use '✅ Confirm Pickup / Activate'.",
                    "Wrong Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int successCount = 0;
            string summary = "";
            var pickupAlerts = new List<string>();
            foreach (int rentalId in activeIds)
            {
                string msg;
                string pickupAlert;
                if (CarRentalService.ReturnCar(rentalId, out msg, out pickupAlert))
                {
                    successCount++;
                    summary += "✔ " + msg + "\n";
                    if (!string.IsNullOrWhiteSpace(pickupAlert))
                    {
                        pickupAlerts.Add("• " + pickupAlert);
                    }
                }
                else
                {
                    summary += "⚠ #" + rentalId + ": " + msg + "\n";
                }
            }

            MessageBox.Show(summary.TrimEnd(), "Return Processed (" + successCount + "/" + activeIds.Count + ")",
                MessageBoxButtons.OK, successCount > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (pickupAlerts.Count > 0)
            {
                MessageBox.Show(
                    "🔔 RESERVED CUSTOMER PICKUP NOTIFICATION\n\n" +
                    "The following returned vehicle(s) now have a reserved customer ready for pickup:\n\n" +
                    string.Join("\n\n", pickupAlerts),
                    "Ready for Pickup — Notify Reserved Customer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            if (successCount > 0)
            {
                LoadAllData();
            }
        }

        // Staff activates one or more selected Reserved bookings (picked up), or assigns Returned cars to next Reserved client
        private void btnActivatePickup_Click(object sender, EventArgs e)
        {
            var selectedRows = GetCheckedRentalRows();
            if (selectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please check one or more Reserved bookings (to mark picked up / Active), or Returned rentals (to assign to the next Reserved client).",
                    "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var reservedIds = new List<int>();
            var returnedIds = new List<int>();
            int activeSelectedCount = 0;

            foreach (DataGridViewRow row in selectedRows)
            {
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                string rawId = row.Cells["RentalId"].Value?.ToString() ?? "";
                if (!int.TryParse(rawId.Replace("#", "").Trim(), out int rentalId))
                    continue;

                if (status == "Reserved")
                    reservedIds.Add(rentalId);
                else if (status == "Returned")
                    returnedIds.Add(rentalId);
                else if (status == "Active" || status == "Overdue")
                    activeSelectedCount++;
            }

            if (reservedIds.Count == 0 && returnedIds.Count == 0)
            {
                if (activeSelectedCount > 0)
                {
                    MessageBox.Show(
                        "The selected rental(s) are already Active (picked up).\n\n" +
                        "Use the orange '🔑 Process Return / Check-In' button when the vehicle(s) are returned.",
                        "Already Active", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Please select at least one Reserved booking to activate pickup, or a Returned rental to assign to the next Reserved client.",
                        "Wrong Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            int totalToProcess = reservedIds.Count + returnedIds.Count;
            string confirmPrompt = reservedIds.Count > 0 && returnedIds.Count == 0
                ? "Confirm pickup and activate " + reservedIds.Count + " selected Reserved booking(s)?\n\nThey will be marked as ACTIVE and their vehicles as RENTED."
                : "Process " + totalToProcess + " selected row(s) (" + reservedIds.Count + " Reserved pickup, " + returnedIds.Count + " Returned next-assign)?";

            DialogResult confirm = MessageBox.Show(
                confirmPrompt,
                "Confirm Pickup / Activation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            int successCount = 0;
            string summary = "";

            foreach (int rentalId in reservedIds)
            {
                string msg;
                if (CarRentalService.ActivateReservation(rentalId, out msg))
                {
                    successCount++;
                    summary += "✔ " + msg + "\n";
                }
                else
                {
                    summary += "⚠ #" + rentalId + ": " + msg + "\n";
                }
            }

            foreach (int rentalId in returnedIds)
            {
                string msg;
                if (CarRentalService.AssignReturnedCarToNextReservation(rentalId, out msg))
                {
                    successCount++;
                    summary += "✔ " + msg + "\n";
                }
                else
                {
                    summary += "⚠ #" + rentalId + ": " + msg + "\n";
                }
            }

            MessageBox.Show(summary.TrimEnd(),
                "Pickup Activation Result (" + successCount + "/" + totalToProcess + ")",
                MessageBoxButtons.OK,
                successCount > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (successCount > 0)
            {
                LoadAllData();
            }
        }

        private void btnViewRentalIds_Click(object sender, EventArgs e)
        {
            ShowSelectedRentalIdPhotos();
        }

        private void btnChangeReservedCar_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> selectedRows = GetCheckedRentalRows();
            if (selectedRows.Count != 1 || selectedRows[0].Tag is not Rental rental)
            {
                MessageBox.Show("Select exactly one Reserved rental to change its vehicle.",
                    "Single Reservation Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (rental.Status != "Reserved" || rental.RentDate.Date < DateTime.Today)
            {
                MessageBox.Show("Only reservations that have not reached their pick-up date can change vehicles.",
                    "Reservation Not Editable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Car> availableCars = CarRentalService.GetAvailableCarsForDates(
                rental.RentDate,
                rental.ReturnDate,
                excludeRentalId: rental.RentalId);
            availableCars.RemoveAll(car => car.Id == rental.CarId);
            if (availableCars.Count == 0)
            {
                MessageBox.Show("No other vehicles are available for the full reservation period.",
                    "No Available Vehicles", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (Form dialog = new Form())
            {
                dialog.Text = "Change Reserved Vehicle";
                dialog.Size = new Size(500, 300);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = Color.White;

                Label lblInfo = new Label
                {
                    Text = "Reservation #" + rental.RentalId + " for " + rental.CustomerName +
                           "\nCurrent vehicle: " + rental.CarName +
                           "\nPick-up: " + rental.RentDate.ToString("yyyy-MM-dd") +
                           "   Return: " + rental.ReturnDate.ToString("yyyy-MM-dd"),
                    Location = new Point(18, 16),
                    Size = new Size(440, 68),
                    Font = new Font("Segoe UI", 9F)
                };
                Label lblVehicle = new Label
                {
                    Text = "Choose an available replacement vehicle",
                    Location = new Point(18, 94),
                    AutoSize = true
                };
                ComboBox cmbVehicle = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DisplayMember = nameof(Car.DisplayName),
                    DataSource = availableCars,
                    Location = new Point(18, 116),
                    Size = new Size(440, 26),
                    Font = new Font("Segoe UI", 9.5F)
                };
                Label lblTotal = new Label
                {
                    Location = new Point(18, 153),
                    Size = new Size(440, 32),
                    ForeColor = Color.FromArgb(51, 65, 85)
                };

                void UpdatePricePreview()
                {
                    if (cmbVehicle.SelectedItem is Car selectedCar)
                    {
                        decimal updatedTotal = selectedCar.DailyRate * rental.TotalDays + rental.RescheduleFee;
                        lblTotal.Text = "Updated total: ₱" + updatedTotal.ToString("F2") +
                                        " (current total: ₱" + rental.TotalCost.ToString("F2") + ")";
                    }
                }

                cmbVehicle.SelectedIndexChanged += (s, ev) => UpdatePricePreview();
                UpdatePricePreview();

                Button btnChange = new Button
                {
                    Text = "Change Vehicle",
                    DialogResult = DialogResult.OK,
                    Location = new Point(278, 202),
                    Size = new Size(180, 38),
                    BackColor = Color.FromArgb(37, 99, 235),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnChange.FlatAppearance.BorderSize = 0;
                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(18, 202),
                    Size = new Size(120, 38)
                };

                dialog.Controls.Add(lblInfo);
                dialog.Controls.Add(lblVehicle);
                dialog.Controls.Add(cmbVehicle);
                dialog.Controls.Add(lblTotal);
                dialog.Controls.Add(btnChange);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnChange;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog(this) != DialogResult.OK || cmbVehicle.SelectedItem is not Car newCar)
                    return;

                if (!CarRentalService.ChangeReservedRentalCar(rental.RentalId, newCar.Id, out string message))
                {
                    MessageBox.Show(message, "Vehicle Change Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadAllData();
                MessageBox.Show(message, "Reservation Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCancelReservation_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> selectedRows = GetCheckedRentalRows();
            if (selectedRows.Count != 1 || selectedRows[0].Tag is not Rental rental)
            {
                MessageBox.Show("Select exactly one Reserved rental to cancel.",
                    "Single Reservation Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (rental.Status != "Reserved" || rental.RentDate.Date < DateTime.Today)
            {
                MessageBox.Show("Only Reserved rentals that have not reached their pick-up date can be cancelled.",
                    "Reservation Not Cancellable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Cancel reservation #" + rental.RentalId + " for " + rental.CustomerName + "?\n\n" +
                rental.CarName + " (" + rental.RentDate.ToString("yyyy-MM-dd") + " to " +
                rental.ReturnDate.ToString("yyyy-MM-dd") + ")\n\n" +
                "The reservation will be marked Cancelled and removed from total revenue. Its record will be kept.",
                "Confirm Reservation Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
                return;

            if (!CarRentalService.CancelReservedRental(rental.RentalId, out string message))
            {
                MessageBox.Show(message, "Cancellation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadAllData();
            MessageBox.Show(message, "Reservation Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void gridRentals_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && (e.ColumnIndex < 0 || gridRentals.Columns[e.ColumnIndex].Name != "Select"))
            {
                ShowSelectedRentalIdPhotos();
            }
        }

        private List<Rental> GetRescheduleTargets(string actionLabel)
        {
            var selectedRows = GetCheckedRentalRows();
            var targets = new List<Rental>();
            var activeTargets = new List<Rental>();
            foreach (DataGridViewRow row in selectedRows)
            {
                Rental? rental = row.Tag as Rental;
                if (rental == null) continue;
                if (string.Equals(rental.Status, "Active", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(rental.Status, "Overdue", StringComparison.OrdinalIgnoreCase))
                {
                    activeTargets.Add(rental);
                    continue;
                }
                if (!string.Equals(rental.Status, "Reserved", StringComparison.OrdinalIgnoreCase)) continue;
                targets.Add(rental);
            }

            if (activeTargets.Count > 0)
            {
                MessageBox.Show(
                    "Active or overdue rentals cannot be rescheduled because the vehicle has already been picked up.\n\n" +
                    "Process a vehicle return/check-in before changing or closing the contract.",
                    "Picked-Up Rental Cannot Be Rescheduled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return new List<Rental>();
            }

            if (targets.Count == 0)
            {
                MessageBox.Show(
                    "Check one or more Reserved rentals to " + actionLabel + ".\nActive, overdue, and returned contracts cannot be moved.",
                    "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return targets;
        }

        private void btnReschedulePickup_Click(object sender, EventArgs e)
        {
            var targets = GetRescheduleTargets("reschedule pick-up");
            if (targets.Count == 0) return;

            DateTime currentPickup = targets[0].RentDate.Date;
            DateTime currentReturn = targets[0].ReturnDate.Date;
            if (!ShowRescheduleDialog(targets, currentPickup, currentReturn, out DateTime newPickup, out DateTime newReturn, out bool keepDuration))
                return;

            var plans = new List<(Rental Rental, DateTime Pickup, DateTime Return)>();
            foreach (Rental rental in targets)
            {
                DateTime pickup = newPickup;
                DateTime due = keepDuration
                    ? pickup.AddDays(Math.Max(1, rental.TotalDays))
                    : newReturn;
                plans.Add((rental, pickup, due));
            }

            ApplyReschedulePlans(plans);
        }

        private void ApplyReschedulePlans(List<(Rental Rental, DateTime Pickup, DateTime Return)> plans)
        {
            for (int i = 0; i < plans.Count; i++)
            {
                for (int j = i + 1; j < plans.Count; j++)
                {
                    if (plans[i].Rental.CarId != plans[j].Rental.CarId)
                        continue;
                    if (plans[i].Pickup <= plans[j].Return && plans[i].Return >= plans[j].Pickup)
                    {
                        MessageBox.Show(
                            "Cannot apply overlapping dates to two clients of the same car.\n\n" +
                            plans[i].Rental.CustomerName + " and " + plans[j].Rental.CustomerName +
                            " are both on '" + plans[i].Rental.CarName + "'.\n\n" +
                            "Reschedule them one at a time, or pick non-overlapping dates.",
                            "Same-Car Schedule Conflict",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            int successCount = 0;
            string summary = "";
            foreach (var plan in plans)
            {
                string msg;
                if (CarRentalService.RescheduleRental(plan.Rental.RentalId, plan.Pickup, plan.Return, out msg))
                {
                    successCount++;
                    summary += "✔ " + msg + "\n";
                }
                else
                {
                    summary += "⚠ #" + plan.Rental.RentalId + ": " + msg + "\n";
                }
            }

            MessageBox.Show(summary.TrimEnd(),
                "Reschedule Result (" + successCount + "/" + plans.Count + ")",
                MessageBoxButtons.OK,
                successCount > 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (successCount > 0)
                LoadAllData();
        }

        private bool TryGetRescheduleOccupiedRanges(
            List<Rental> targets,
            out List<(int CarId, RentalDateRange Range)> occupiedRanges)
        {
            occupiedRanges = new List<(int CarId, RentalDateRange Range)>();
            var excludedRentalIds = new List<int>();
            var carIds = new List<int>();
            foreach (Rental rental in targets)
            {
                excludedRentalIds.Add(rental.RentalId);
                if (!carIds.Contains(rental.CarId))
                    carIds.Add(rental.CarId);
            }

            foreach (int carId in carIds)
            {
                if (!CarRentalService.TryGetOccupiedDateRanges(
                    carId, excludedRentalIds, out List<RentalDateRange> ranges, out string error))
                {
                    MessageBox.Show(
                        "Could not load occupied dates for rescheduling:\n" + error,
                        "Availability Check Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                foreach (RentalDateRange range in ranges)
                    occupiedRanges.Add((carId, range));
            }

            return true;
        }

        private bool IsRescheduleRangeOccupied(
            int carId,
            DateTime pickup,
            DateTime due,
            List<(int CarId, RentalDateRange Range)> occupiedRanges)
        {
            foreach (var occupied in occupiedRanges)
            {
                if (occupied.CarId == carId &&
                    occupied.Range.StartDate.Date <= due.Date &&
                    occupied.Range.EndDate.Date >= pickup.Date)
                    return true;
            }
            return false;
        }

        private bool ShowRescheduleDialog(
            List<Rental> targets,
            DateTime currentPickup,
            DateTime currentReturn,
            out DateTime newPickup,
            out DateTime newReturn,
            out bool keepDuration)
        {
            newPickup = currentPickup;
            newReturn = currentReturn;
            keepDuration = true;

            using (Form dialog = new Form())
            {
                dialog.Text = "Reschedule Pick-up";
                dialog.Size = new Size(430, 400);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.BackColor = Color.White;

                string names = "";
                foreach (Rental r in targets)
                {
                    if (names.Length > 0) names += "\n";
                    names += "• #" + r.RentalId + " " + r.CustomerName + " — " + r.CarName +
                             " (" + r.RentDate.ToString("yyyy-MM-dd") + " → " + r.ReturnDate.ToString("yyyy-MM-dd") + ")";
                }

                Label lblInfo = new Label
                {
                    Text = "Moving pick-up for " + targets.Count + " booking(s). Same-car dates cannot overlap another client.\n" + names,
                    Location = new Point(18, 16),
                    Size = new Size(380, 90),
                    Font = new Font("Segoe UI", 8.5F)
                };

                Label lblPickup = new Label { Text = "New pick-up date", Location = new Point(18, 116), AutoSize = true };
                DateTime minPickup = currentPickup < DateTime.Today ? currentPickup : DateTime.Today;
                AvailabilityDatePicker dtpPickup = new AvailabilityDatePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Location = new Point(18, 136),
                    Size = new Size(160, 24),
                    MinDate = minPickup,
                    Value = currentPickup
                };

                Label lblReturn = new Label { Text = "New return date", Location = new Point(210, 116), AutoSize = true };
                AvailabilityDatePicker dtpReturn = new AvailabilityDatePicker
                {
                    Format = DateTimePickerFormat.Short,
                    Location = new Point(210, 136),
                    Size = new Size(160, 24),
                    MinDate = dtpPickup.Value.Date.AddDays(1),
                    Value = currentReturn <= dtpPickup.Value.Date ? dtpPickup.Value.Date.AddDays(1) : currentReturn
                };

                CheckBox chkKeepDays = new CheckBox
                {
                    Text = "Keep each booking's original duration (shift return with pick-up)",
                    Location = new Point(18, 176),
                    Size = new Size(380, 40),
                    Checked = true
                };

                if (!TryGetRescheduleOccupiedRanges(targets, out List<(int CarId, RentalDateRange Range)> occupiedRanges))
                    return false;

                dtpPickup.IsDateUnavailable = date =>
                {
                    foreach (Rental rental in targets)
                    {
                        DateTime due = chkKeepDays.Checked
                            ? date.Date.AddDays(Math.Max(1, rental.TotalDays))
                            : dtpReturn.Value.Date;
                        if (due <= date.Date) due = date.Date.AddDays(1);
                        if (IsRescheduleRangeOccupied(rental.CarId, date, due, occupiedRanges))
                            return true;
                    }
                    return false;
                };
                dtpReturn.IsDateUnavailable = date =>
                {
                    foreach (Rental rental in targets)
                    {
                        DateTime due = chkKeepDays.Checked
                            ? dtpPickup.Value.Date.AddDays(Math.Max(1, rental.TotalDays))
                            : date.Date;
                        if (IsRescheduleRangeOccupied(rental.CarId, dtpPickup.Value, due, occupiedRanges))
                            return true;
                    }
                    return false;
                };

                Label lblHint = new Label
                {
                    Text = "If two checked rows share the same car, they must not land on overlapping dates.",
                    Location = new Point(18, 220),
                    Size = new Size(380, 20),
                    ForeColor = Color.FromArgb(100, 116, 139)
                };

                Label lblFee = new Label
                {
                    Location = new Point(18, 242),
                    Size = new Size(380, 48),
                    ForeColor = Color.FromArgb(100, 116, 139)
                };

                void UpdateRescheduleFeeHint()
                {
                    int feeCount = 0;
                    foreach (Rental rental in targets)
                    {
                        if (Math.Abs((dtpPickup.Value.Date - rental.RentDate.Date).Days) > 1)
                            feeCount++;
                    }

                    decimal totalFee = feeCount * CarRentalService.RescheduleFeeAmount;
                    lblFee.Text = feeCount == 0
                        ? "No reschedule fee: all pickup changes are 1 day or less."
                        : feeCount + " booking(s) incur a total fee of ₱" + totalFee.ToString("F2") +
                          " (₱" + CarRentalService.RescheduleFeeAmount.ToString("F2") + " each).";
                }

                bool syncing = false;
                void SyncReturnFromPickup()
                {
                    if (syncing) return;
                    syncing = true;
                    try
                    {
                        DateTime pickup = dtpPickup.Value.Date;
                        dtpReturn.MinDate = pickup.AddDays(1);
                        if (chkKeepDays.Checked)
                        {
                            int days = Math.Max(1, (currentReturn.Date - currentPickup.Date).Days);
                            dtpReturn.Value = pickup.AddDays(days);
                        }
                        else if (dtpReturn.Value.Date <= pickup)
                        {
                            dtpReturn.Value = pickup.AddDays(1);
                        }
                    }
                    finally
                    {
                        syncing = false;
                    }
                }

                dtpPickup.ValueChanged += (s, ev) => SyncReturnFromPickup();
                dtpPickup.ValueChanged += (s, ev) => UpdateRescheduleFeeHint();
                chkKeepDays.CheckedChanged += (s, ev) => SyncReturnFromPickup();
                SyncReturnFromPickup();
                UpdateRescheduleFeeHint();

                Button btnOk = new Button
                {
                    Text = "Save Schedule",
                    DialogResult = DialogResult.OK,
                    Location = new Point(210, 300),
                    Size = new Size(160, 36),
                    BackColor = Color.FromArgb(13, 148, 136),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnOk.FlatAppearance.BorderSize = 0;
                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(18, 300),
                    Size = new Size(120, 36)
                };

                dialog.Controls.Add(lblInfo);
                dialog.Controls.Add(lblPickup);
                dialog.Controls.Add(dtpPickup);
                dialog.Controls.Add(lblReturn);
                dialog.Controls.Add(dtpReturn);
                dialog.Controls.Add(chkKeepDays);
                dialog.Controls.Add(lblHint);
                dialog.Controls.Add(lblFee);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return false;

                newPickup = dtpPickup.Value.Date;
                newReturn = dtpReturn.Value.Date;
                keepDuration = chkKeepDays.Checked;
                return true;
            }
        }

        private void ShowSelectedRentalIdPhotos()
        {
            var selectedRows = GetCheckedRentalRows();
            if (selectedRows.Count == 0)
            {
                MessageBox.Show("Please check a rental row first to view the customer's ID pictures.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Rental? selectedRental = selectedRows[0].Tag as Rental;
            if (selectedRental == null)
            {
                MessageBox.Show("Could not load details for the selected rental.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string licenseFullPath = CarRentalService.ResolveAssetPath(selectedRental.DriverLicensePath);
            string validIdFullPath = CarRentalService.ResolveAssetPath(selectedRental.ValidIdPath);

            using (Form viewer = new Form())
            {
                viewer.Text = "Customer ID Photos — Rental #" + selectedRental.RentalId + " (" + selectedRental.CustomerName + ")";
                viewer.Size = new Size(860, 540);
                viewer.StartPosition = FormStartPosition.CenterParent;
                viewer.BackColor = Color.FromArgb(241, 245, 249);
                viewer.FormBorderStyle = FormBorderStyle.FixedDialog;
                viewer.MaximizeBox = false;
                viewer.MinimizeBox = false;

                Label header = new Label
                {
                    Text = "👤 " + selectedRental.CustomerName + "   |   Rental #" + selectedRental.RentalId +
                           "   |   Valid ID: " + (string.IsNullOrWhiteSpace(selectedRental.IdType) ? "N/A" : selectedRental.IdType),
                    Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(15, 23, 42),
                    BackColor = Color.White,
                    Dock = DockStyle.Top,
                    Height = 46,
                    Padding = new Padding(16, 12, 16, 0)
                };

                TableLayoutPanel split = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 1,
                    Padding = new Padding(16)
                };
                split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                Panel leftCard = CreateIdPhotoCard("🪪 Driver's License", licenseFullPath);
                Panel rightCard = CreateIdPhotoCard("🪪 Valid ID (" + (string.IsNullOrWhiteSpace(selectedRental.IdType) ? "Secondary ID" : selectedRental.IdType) + ")", validIdFullPath);
                split.Controls.Add(leftCard, 0, 0);
                split.Controls.Add(rightCard, 1, 0);

                Panel footer = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 56,
                    BackColor = Color.White,
                    Padding = new Padding(16, 10, 16, 10)
                };

                Button btnOpenFolder = new Button
                {
                    Text = "📂 Open Customer ID Folder",
                    BackColor = Color.FromArgb(37, 99, 235),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Size = new Size(210, 36),
                    Location = new Point(16, 10),
                    Cursor = Cursors.Hand
                };
                btnOpenFolder.FlatAppearance.BorderSize = 0;
                btnOpenFolder.Click += (s, ev) =>
                {
                    string folder = Path.GetDirectoryName(licenseFullPath) ?? "";
                    if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                    {
                        folder = Path.GetDirectoryName(validIdFullPath) ?? "";
                    }
                    if (!string.IsNullOrWhiteSpace(folder) && Directory.Exists(folder))
                    {
                        Process.Start("explorer.exe", folder);
                    }
                    else
                    {
                        MessageBox.Show("No saved ID folder was found for this rental.",
                            "Folder Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                };

                Button btnClose = new Button
                {
                    Text = "Close",
                    BackColor = Color.FromArgb(226, 232, 240),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Size = new Size(110, 36),
                    Location = new Point(718, 10),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, ev) => viewer.Close();

                footer.Controls.Add(btnOpenFolder);
                footer.Controls.Add(btnClose);

                viewer.Controls.Add(split);
                viewer.Controls.Add(footer);
                viewer.Controls.Add(header);
                viewer.ShowDialog(this);
            }
        }

        private Panel CreateIdPhotoCard(string title, string imagePath)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(8),
                Padding = new Padding(12)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Dock = DockStyle.Top,
                Height = 26
            };

            PictureBox pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPath = new Label
            {
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Bottom,
                Height = 32,
                AutoEllipsis = true,
                Padding = new Padding(0, 6, 0, 0)
            };

            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    // Load bytes into memory so the image file on disk isn't locked
                    byte[] bytes = File.ReadAllBytes(imagePath);
                    using (MemoryStream ms = new MemoryStream(bytes))
                    using (Image img = Image.FromStream(ms))
                    {
                        pic.Image = new Bitmap(img);
                    }
                    lblPath.Text = "File: " + Path.GetFileName(imagePath);
                }
                catch
                {
                    lblPath.Text = "Could not load image: " + Path.GetFileName(imagePath);
                }
            }
            else
            {
                lblPath.ForeColor = Color.OrangeRed;
                lblPath.Text = "No photo attached or file not found on disk.";
            }

            card.Controls.Add(pic);
            card.Controls.Add(lblPath);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void ShowView(Panel targetPanel, string title, string subtitle, Button activeButton)
        {
            panelOverview.Visible = false;
            panelReservation.Visible = false;
            panelWalkIn.Visible = false;
            panelFleet.Visible = false;
            panelRentals.Visible = false;
            panelDatabase.Visible = false;

            targetPanel.Visible = true;
            targetPanel.BringToFront();

            lblPageTitle.Text = title;
            lblPageSubtitle.Text = subtitle;

            Button[] navButtons = { btnNavOverview, btnNavBooking, btnNavWalkIn, btnNavFleet, btnNavRentals,};
            foreach (Button btn in navButtons)
            {
                btn.BackColor = Color.FromArgb(18, 22, 28);
                btn.ForeColor = Color.FromArgb(175, 185, 200);
                btn.Font = new Font("Segoe UI", 9.5F);
            }

            activeButton.BackColor = Color.FromArgb(5, 150, 105);
            activeButton.ForeColor = Color.White;
            activeButton.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        private void btnNavOverview_Click(object sender, EventArgs e)
        {
            ShowView(panelOverview, "Command Center & Live Overview", "Real-time fleet readiness, revenue metrics, and unit inventory", btnNavOverview);
            LoadAllData();
        }

        private void btnNavBooking_Click(object sender, EventArgs e)
        {
            ShowView(panelReservation, "Client Reservation Gateway", "Schedule client rentals, verify IDs, and execute lease agreements", btnNavBooking);
            LoadAllData();
            txtResCustName.Focus();
        }

        private void btnNavWalkIn_Click(object sender, EventArgs e)
        {
            ShowView(panelWalkIn, "Walk-In Rental Counter", "Process immediate same-day vehicle rentals for walk-in clients", btnNavWalkIn);
            LoadAllData();
            txtWalkCustName.Focus();
        }

        private void btnNavFleet_Click(object sender, EventArgs e)
        {
            ShowView(panelFleet, "Fleet Inventory Directory", "Manage vehicle specifications, custom categories, rates, and fleet entries", btnNavFleet);
            LoadFleetGrid();
        }

        private void btnNavRentals_Click(object sender, EventArgs e)
        {
            ShowView(panelRentals, "Contract Registry & Active Rentals", "Review active client contracts, return states, and leasing history", btnNavRentals);
            LoadRentalsGrid();
        }

        private void btnNavDatabase_Click(object sender, EventArgs e)
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFleetSearch_TextChanged(object sender, EventArgs e)
        {
            LoadFleetGrid();
        }

        private void cmbFleetFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFleetGrid();
        }

        private void btnTestDbInDash_Click(object sender, EventArgs e)
        {
            CarRentalService.ConnectionString = txtConnString.Text.Trim();
            txtDbLog.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] Connecting to SQL Server: " + CarRentalService.ConnectionString + "...\r\n");

            string msg;
            bool ok = CarRentalService.EnsureDatabaseTables(out msg);
            if (ok)
            {
                txtConnString.Text = CarRentalService.ConnectionString;
                txtDbLog.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] SUCCESS (" + CarRentalService.ConnectionString + "): " + msg + "\r\n\r\n");
                MessageBox.Show("Connected to SQL Server and verified Cars & Rentals tables successfully!",
                    "Connection & Tables Verified", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData();
            }
            else
            {
                txtDbLog.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] ERROR: " + msg + "\r\n\r\n");
                MessageBox.Show("Failed to connect:\n" + msg, "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGenerateSql_Click(object sender, EventArgs e)
        {
            string script = @"USE CarRentalDB;
GO

-- 1. Create Cars table if it does not exist
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Cars')
BEGIN
    CREATE TABLE Cars (
        CarId INT IDENTITY(1,1) PRIMARY KEY,
        Brand NVARCHAR(50) NOT NULL,
        Model NVARCHAR(50) NOT NULL,
        Category NVARCHAR(50) NOT NULL,
        PlateNumber NVARCHAR(20) UNIQUE NOT NULL,
        Seaters INT NOT NULL DEFAULT 5,
        DailyRate DECIMAL(18,2) NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Available',
        IsArchived BIT NOT NULL DEFAULT 0
    );

    EXEC(N'
        INSERT INTO Cars (Brand, Model, Category, PlateNumber, Seaters, DailyRate, Status) VALUES
        (''Toyota'', ''Camry SE'', ''Sedan'', ''ABC-1234'', 5, 45.00, ''Available''),
        (''Honda'', ''CR-V Hybrid'', ''SUV'', ''CRV-5678'', 5, 65.00, ''Available''),
        (''Tesla'', ''Model 3 Long Range'', ''Electric'', ''TSL-9988'', 5, 85.00, ''Available''),
        (''Ford'', ''Mustang GT'', ''Sports'', ''MST-4040'', 4, 95.00, ''Available''),
        (''BMW'', ''330i M Sport'', ''Luxury'', ''BMW-3301'', 5, 110.00, ''Available''),
        (''Hyundai'', ''Tucson Ultimate'', ''SUV'', ''TUC-7721'', 5, 55.00, ''Available''),
        (''Nissan'', ''Altima SV'', ''Sedan'', ''NSN-3344'', 5, 42.00, ''Available''),
        (''Mercedes-Benz'', ''C300 Sedan'', ''Luxury'', ''MBZ-8899'', 5, 125.00, ''Available'');
    ');
END
ELSE IF COL_LENGTH('Cars', 'Seaters') IS NULL
BEGIN
    ALTER TABLE Cars ADD Seaters INT NOT NULL DEFAULT 5;
    EXEC(N'UPDATE Cars SET Seaters = 4 WHERE PlateNumber = ''MST-4040'';');
END
IF COL_LENGTH('Cars', 'IsArchived') IS NULL ALTER TABLE Cars ADD IsArchived BIT NOT NULL DEFAULT 0;
GO

-- 2. Create Rentals table if it does not exist
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Rentals')
BEGIN
    CREATE TABLE Rentals (
        RentalId INT IDENTITY(1001,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        CustomerPhone NVARCHAR(50) NOT NULL,
        CustomerEmail NVARCHAR(100) NULL,
        IdType NVARCHAR(50) NULL,
        CustomerAddress NVARCHAR(200) NULL,
        CarId INT NOT NULL,
        RentDate DATETIME NOT NULL DEFAULT GETDATE(),
        ReturnDate DATETIME NOT NULL,
        TotalDays INT NOT NULL,
        TotalCost DECIMAL(18,2) NOT NULL,
        RescheduleFee DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        PickupLocation NVARCHAR(100) NULL,
        PaymentMethod NVARCHAR(50) NULL,
        SpecialRequest NVARCHAR(300) NULL,
        DriverLicensePath NVARCHAR(300) NULL,
        ValidIdPath NVARCHAR(300) NULL,
        PenaltyPerHour DECIMAL(18,2) NOT NULL DEFAULT 100.00,
        OverdueHours INT NOT NULL DEFAULT 0,
        PenaltyAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
        CONSTRAINT FK_Rentals_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId)
    );
END
ELSE
BEGIN
    IF COL_LENGTH('Rentals', 'CustomerEmail') IS NULL ALTER TABLE Rentals ADD CustomerEmail NVARCHAR(100) NULL;
    IF COL_LENGTH('Rentals', 'IdType') IS NULL ALTER TABLE Rentals ADD IdType NVARCHAR(50) NULL;
    IF COL_LENGTH('Rentals', 'CustomerAddress') IS NULL ALTER TABLE Rentals ADD CustomerAddress NVARCHAR(200) NULL;
    IF COL_LENGTH('Rentals', 'PickupLocation') IS NULL ALTER TABLE Rentals ADD PickupLocation NVARCHAR(100) NULL;
    IF COL_LENGTH('Rentals', 'PaymentMethod') IS NULL ALTER TABLE Rentals ADD PaymentMethod NVARCHAR(50) NULL;
    IF COL_LENGTH('Rentals', 'SpecialRequest') IS NULL ALTER TABLE Rentals ADD SpecialRequest NVARCHAR(300) NULL;
    IF COL_LENGTH('Rentals', 'DriverLicensePath') IS NULL ALTER TABLE Rentals ADD DriverLicensePath NVARCHAR(300) NULL;
    IF COL_LENGTH('Rentals', 'ValidIdPath') IS NULL ALTER TABLE Rentals ADD ValidIdPath NVARCHAR(300) NULL;
    IF COL_LENGTH('Rentals', 'PenaltyPerHour') IS NULL ALTER TABLE Rentals ADD PenaltyPerHour DECIMAL(18,2) NOT NULL DEFAULT 100.00;
    IF COL_LENGTH('Rentals', 'OverdueHours') IS NULL ALTER TABLE Rentals ADD OverdueHours INT NOT NULL DEFAULT 0;
    IF COL_LENGTH('Rentals', 'PenaltyAmount') IS NULL ALTER TABLE Rentals ADD PenaltyAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00;
    IF COL_LENGTH('Rentals', 'RescheduleFee') IS NULL ALTER TABLE Rentals ADD RescheduleFee DECIMAL(18,2) NOT NULL DEFAULT 0.00;
END
GO

-- 3. Verification query
SELECT * FROM Cars;
SELECT * FROM Rentals;
GO";
            txtDbLog.Text = script;
            MessageBox.Show("SQL script loaded into the console below! You can copy and execute it directly in SQL Server Management Studio (SSMS).", "SQL Script", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblStatRevenueVal_Click(object sender, EventArgs e) { }

        private void lblLiveClock_Click(object sender, EventArgs e)
        {

        }
    }
}
