namespace FinalsCode
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            sidebarPanel = new Panel();
            btnBack = new Button();
            btnNavRentals = new Button();
            btnNavFleet = new Button();
            btnNavWalkIn = new Button();
            btnNavBooking = new Button();
            btnNavOverview = new Button();
            brandPanel = new Panel();
            lblBrandSub = new Label();
            lblLogo = new Label();
            topBarPanel = new Panel();
            btnNotifications = new Button();
            lblStatusBadge = new Label();
            lblLiveClock = new Label();
            lblPageSubtitle = new Label();
            lblPageTitle = new Label();
            mainContainerPanel = new Panel();
            panelOverview = new Panel();
            overviewFleetCard = new Panel();
            gridOverviewFleet = new DataGridView();
            lblOverviewFleetTitle = new Label();
            overviewStatsLayout = new TableLayoutPanel();
            cardTotalCars = new Panel();
            lblStatTotalVal = new Label();
            lblStatTotalTitle = new Label();
            cardAvailCars = new Panel();
            lblStatAvailVal = new Label();
            lblStatAvailTitle = new Label();
            cardRentedCars = new Panel();
            lblStatRentedVal = new Label();
            lblStatRentedTitle = new Label();
            cardRevenue = new Panel();
            lblStatRevenueVal = new Label();
            lblStatRevenueTitle = new Label();
            panelReservation = new Panel();
            resSplitLayout = new TableLayoutPanel();
            resSummaryCard = new Panel();
            btnResRemoveCar = new Button();
            gridResCart = new DataGridView();
            lblResCartTitle = new Label();
            resCostBox = new Panel();
            lblResTotalAmount = new Label();
            lblResScheduleSummary = new Label();
            lblResVehicleSummary = new Label();
            lblResSummaryTitle = new Label();
            resFormCard = new Panel();
            lblResFeedback = new Label();
            btnResClear = new Button();
            btnResSubmit = new Button();
            txtResNotes = new TextBox();
            lblResNotes = new Label();
            lblResValidIdFile = new Label();
            btnResUploadValidId = new Button();
            lblResValidIdPhoto = new Label();
            lblResLicenseFile = new Label();
            btnResUploadLicense = new Button();
            lblResDriverLicense = new Label();
            cmbResPaymentMethod = new ComboBox();
            lblResPaymentMethod = new Label();
            cmbResPickupLocation = new ComboBox();
            lblResPickupLocation = new Label();
            btnResAddCar = new Button();
            numResDays = new NumericUpDown();
            lblResDays = new Label();
            dtpResReturnDate = new AvailabilityDatePicker();
            lblResReturnDate = new Label();
            dtpResPickupDate = new AvailabilityDatePicker();
            lblResPickupDate = new Label();
            cmbResCar = new ComboBox();
            btnResViewPhotos = new Button();
            lblResCar = new Label();
            txtResAddress = new TextBox();
            lblResAddress = new Label();
            cmbResIdType = new ComboBox();
            lblResIdType = new Label();
            txtResEmail = new TextBox();
            lblResEmail = new Label();
            txtResPhone = new TextBox();
            lblResPhone = new Label();
            txtResCustName = new TextBox();
            lblResCustName = new Label();
            lblResFormSub = new Label();
            lblResFormTitle = new Label();
            btnResHistory = new Button();
            panelWalkIn = new Panel();
            walkSplitLayout = new TableLayoutPanel();
            walkSummaryCard = new Panel();
            btnWalkRemoveCar = new Button();
            gridWalkCart = new DataGridView();
            lblWalkCartTitle = new Label();
            walkInfoBox = new Panel();
            lblWalkInfoBody = new Label();
            lblWalkInfoTitle = new Label();
            walkCostBox = new Panel();
            lblWalkTotalAmount = new Label();
            lblWalkScheduleSummary = new Label();
            lblWalkVehicleSummary = new Label();
            lblWalkSummaryTitle = new Label();
            walkFormCard = new Panel();
            lblWalkFeedback = new Label();
            btnWalkClear = new Button();
            btnWalkSubmit = new Button();
            txtWalkNotes = new TextBox();
            lblWalkNotes = new Label();
            lblWalkValidIdFile = new Label();
            btnWalkUploadValidId = new Button();
            lblWalkValidIdPhoto = new Label();
            lblWalkLicenseFile = new Label();
            btnWalkUploadLicense = new Button();
            lblWalkDriverLicense = new Label();
            cmbWalkPaymentMethod = new ComboBox();
            lblWalkPaymentMethod = new Label();
            cmbWalkPickupLocation = new ComboBox();
            lblWalkPickupLocation = new Label();
            btnWalkAddCar = new Button();
            numWalkDays = new NumericUpDown();
            lblWalkDays = new Label();
            dtpWalkReturnDate = new AvailabilityDatePicker();
            lblWalkReturnDate = new Label();
            dtpWalkPickupDate = new AvailabilityDatePicker();
            lblWalkPickupDate = new Label();
            cmbWalkCar = new ComboBox();
            btnWalkViewPhotos = new Button();
            lblWalkCar = new Label();
            txtWalkAddress = new TextBox();
            lblWalkAddress = new Label();
            cmbWalkIdType = new ComboBox();
            lblWalkIdType = new Label();
            txtWalkEmail = new TextBox();
            lblWalkEmail = new Label();
            txtWalkPhone = new TextBox();
            lblWalkPhone = new Label();
            txtWalkCustName = new TextBox();
            lblWalkCustName = new Label();
            lblWalkFormSub = new Label();
            lblWalkFormTitle = new Label();
            btnWalkHistory = new Button();
            panelFleet = new Panel();
            gridFleet = new DataGridView();
            fleetHeaderPanel = new Panel();
            cmbFleetFilter = new ComboBox();
            txtFleetSearch = new TextBox();
            lblFleetTitle = new Label();
            addCarBox = new Panel();
            btnAddCar = new Button();
            btnRemoveCar = new Button();
            lblAddRate = new Label();
            numAddRate = new NumericUpDown();
            lblAddSeaters = new Label();
            numAddSeaters = new NumericUpDown();
            txtAddPlate = new TextBox();
            cmbAddCategory = new ComboBox();
            lblAddCustomCategory = new Label();
            txtAddCustomCategory = new TextBox();
            txtAddModel = new TextBox();
            txtAddBrand = new TextBox();
            lblAddCarTitle = new Label();
            panelRentals = new Panel();
            gridRentals = new DataGridView();
            rentalsActionPanel = new Panel();
            btnReschedulePickup = new Button();
            btnChangeReservedCar = new Button();
            btnCancelReservation = new Button();
            btnActivatePickup = new Button();
            btnReturnCar = new Button();
            lblRentalsNotice = new Label();
            rentalsHeaderPanel = new Panel();
            btnApplyPenalty = new Button();
            numPenaltyRate = new NumericUpDown();
            lblPenaltyRate = new Label();
            btnViewRentalIds = new Button();
            lblRentalsTitle = new Label();
            panelDatabase = new Panel();
            dbCard = new Panel();
            dbLogPanel = new Panel();
            txtDbLog = new TextBox();
            lblLogTitle = new Label();
            dbSettingsPanel = new Panel();
            btnGenerateSql = new Button();
            btnTestDbInDash = new Button();
            txtConnString = new TextBox();
            lblDbSub = new Label();
            lblDbTitle = new Label();
            sidebarPanel.SuspendLayout();
            brandPanel.SuspendLayout();
            topBarPanel.SuspendLayout();
            mainContainerPanel.SuspendLayout();
            panelOverview.SuspendLayout();
            overviewFleetCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridOverviewFleet).BeginInit();
            overviewStatsLayout.SuspendLayout();
            cardTotalCars.SuspendLayout();
            cardAvailCars.SuspendLayout();
            cardRentedCars.SuspendLayout();
            cardRevenue.SuspendLayout();
            panelReservation.SuspendLayout();
            resSplitLayout.SuspendLayout();
            resSummaryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridResCart).BeginInit();
            resCostBox.SuspendLayout();
            resFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numResDays).BeginInit();
            panelWalkIn.SuspendLayout();
            walkSplitLayout.SuspendLayout();
            walkSummaryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridWalkCart).BeginInit();
            walkInfoBox.SuspendLayout();
            walkCostBox.SuspendLayout();
            walkFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numWalkDays).BeginInit();
            panelFleet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridFleet).BeginInit();
            fleetHeaderPanel.SuspendLayout();
            addCarBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAddRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAddSeaters).BeginInit();
            panelRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRentals).BeginInit();
            rentalsActionPanel.SuspendLayout();
            rentalsHeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPenaltyRate).BeginInit();
            panelDatabase.SuspendLayout();
            dbCard.SuspendLayout();
            dbLogPanel.SuspendLayout();
            dbSettingsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(18, 22, 28);
            sidebarPanel.Controls.Add(btnBack);
            sidebarPanel.Controls.Add(btnNavRentals);
            sidebarPanel.Controls.Add(btnNavFleet);
            sidebarPanel.Controls.Add(btnNavWalkIn);
            sidebarPanel.Controls.Add(btnNavBooking);
            sidebarPanel.Controls.Add(btnNavOverview);
            sidebarPanel.Controls.Add(brandPanel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(230, 749);
            sidebarPanel.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnBack.BackColor = Color.FromArgb(28, 35, 46);
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F);
            btnBack.ForeColor = Color.FromArgb(160, 174, 192);
            btnBack.Location = new Point(12, 691);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(206, 42);
            btnBack.TabIndex = 6;
            btnBack.Text = "⬅️  Exit to Gateway";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnNavRentals
            // 
            btnNavRentals.BackColor = Color.FromArgb(18, 22, 28);
            btnNavRentals.Cursor = Cursors.Hand;
            btnNavRentals.FlatAppearance.BorderSize = 0;
            btnNavRentals.FlatStyle = FlatStyle.Flat;
            btnNavRentals.Font = new Font("Segoe UI", 9.5F);
            btnNavRentals.ForeColor = Color.FromArgb(175, 185, 200);
            btnNavRentals.Location = new Point(12, 295);
            btnNavRentals.Name = "btnNavRentals";
            btnNavRentals.Padding = new Padding(12, 0, 0, 0);
            btnNavRentals.Size = new Size(206, 44);
            btnNavRentals.TabIndex = 5;
            btnNavRentals.Text = "📋  Active Rentals";
            btnNavRentals.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRentals.UseVisualStyleBackColor = true;
            btnNavRentals.Click += btnNavRentals_Click;
            // 
            // btnNavFleet
            // 
            btnNavFleet.BackColor = Color.FromArgb(18, 22, 28);
            btnNavFleet.Cursor = Cursors.Hand;
            btnNavFleet.FlatAppearance.BorderSize = 0;
            btnNavFleet.FlatStyle = FlatStyle.Flat;
            btnNavFleet.Font = new Font("Segoe UI", 9.5F);
            btnNavFleet.ForeColor = Color.FromArgb(175, 185, 200);
            btnNavFleet.Location = new Point(12, 245);
            btnNavFleet.Name = "btnNavFleet";
            btnNavFleet.Padding = new Padding(12, 0, 0, 0);
            btnNavFleet.Size = new Size(206, 44);
            btnNavFleet.TabIndex = 4;
            btnNavFleet.Text = "🚘  Fleet Inventory";
            btnNavFleet.TextAlign = ContentAlignment.MiddleLeft;
            btnNavFleet.UseVisualStyleBackColor = true;
            btnNavFleet.Click += btnNavFleet_Click;
            // 
            // btnNavWalkIn
            // 
            btnNavWalkIn.BackColor = Color.FromArgb(18, 22, 28);
            btnNavWalkIn.Cursor = Cursors.Hand;
            btnNavWalkIn.FlatAppearance.BorderSize = 0;
            btnNavWalkIn.FlatStyle = FlatStyle.Flat;
            btnNavWalkIn.Font = new Font("Segoe UI", 9.5F);
            btnNavWalkIn.ForeColor = Color.FromArgb(175, 185, 200);
            btnNavWalkIn.Location = new Point(12, 195);
            btnNavWalkIn.Name = "btnNavWalkIn";
            btnNavWalkIn.Padding = new Padding(12, 0, 0, 0);
            btnNavWalkIn.Size = new Size(206, 44);
            btnNavWalkIn.TabIndex = 3;
            btnNavWalkIn.Text = "🚶  Walk-In Form";
            btnNavWalkIn.TextAlign = ContentAlignment.MiddleLeft;
            btnNavWalkIn.UseVisualStyleBackColor = true;
            btnNavWalkIn.Click += btnNavWalkIn_Click;
            // 
            // btnNavBooking
            // 
            btnNavBooking.BackColor = Color.FromArgb(18, 22, 28);
            btnNavBooking.Cursor = Cursors.Hand;
            btnNavBooking.FlatAppearance.BorderSize = 0;
            btnNavBooking.FlatStyle = FlatStyle.Flat;
            btnNavBooking.Font = new Font("Segoe UI", 9.5F);
            btnNavBooking.ForeColor = Color.FromArgb(175, 185, 200);
            btnNavBooking.Location = new Point(12, 145);
            btnNavBooking.Name = "btnNavBooking";
            btnNavBooking.Padding = new Padding(12, 0, 0, 0);
            btnNavBooking.Size = new Size(206, 44);
            btnNavBooking.TabIndex = 2;
            btnNavBooking.Text = "📝  Reservation Form";
            btnNavBooking.TextAlign = ContentAlignment.MiddleLeft;
            btnNavBooking.UseVisualStyleBackColor = true;
            btnNavBooking.Click += btnNavBooking_Click;
            // 
            // btnNavOverview
            // 
            btnNavOverview.BackColor = Color.FromArgb(5, 150, 105);
            btnNavOverview.Cursor = Cursors.Hand;
            btnNavOverview.FlatAppearance.BorderSize = 0;
            btnNavOverview.FlatStyle = FlatStyle.Flat;
            btnNavOverview.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnNavOverview.ForeColor = Color.White;
            btnNavOverview.Location = new Point(12, 95);
            btnNavOverview.Name = "btnNavOverview";
            btnNavOverview.Padding = new Padding(12, 0, 0, 0);
            btnNavOverview.Size = new Size(206, 44);
            btnNavOverview.TabIndex = 1;
            btnNavOverview.Text = "📊  Overview";
            btnNavOverview.TextAlign = ContentAlignment.MiddleLeft;
            btnNavOverview.UseVisualStyleBackColor = false;
            btnNavOverview.Click += btnNavOverview_Click;
            // 
            // brandPanel
            // 
            brandPanel.BackColor = Color.FromArgb(12, 16, 20);
            brandPanel.Controls.Add(lblBrandSub);
            brandPanel.Controls.Add(lblLogo);
            brandPanel.Dock = DockStyle.Top;
            brandPanel.Location = new Point(0, 0);
            brandPanel.Name = "brandPanel";
            brandPanel.Padding = new Padding(18, 16, 18, 16);
            brandPanel.Size = new Size(230, 75);
            brandPanel.TabIndex = 0;
            // 
            // lblBrandSub
            // 
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
            lblBrandSub.ForeColor = Color.FromArgb(110, 231, 183);
            lblBrandSub.Location = new Point(18, 42);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(141, 12);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "ADVANCE BOOKING SYSTEM!";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(14, 14);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(152, 25);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "⚡ CAR RENTAL";
            // 
            // topBarPanel
            // 
            topBarPanel.BackColor = Color.FromArgb(250, 250, 252);
            topBarPanel.Controls.Add(btnNotifications);
            topBarPanel.Controls.Add(lblStatusBadge);
            topBarPanel.Controls.Add(lblLiveClock);
            topBarPanel.Controls.Add(lblPageSubtitle);
            topBarPanel.Controls.Add(lblPageTitle);
            topBarPanel.Dock = DockStyle.Top;
            topBarPanel.Location = new Point(230, 0);
            topBarPanel.Name = "topBarPanel";
            topBarPanel.Padding = new Padding(24, 12, 24, 12);
            topBarPanel.Size = new Size(897, 75);
            topBarPanel.TabIndex = 1;
            // 
            // btnNotifications
            // 
            btnNotifications.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNotifications.BackColor = Color.FromArgb(241, 245, 249);
            btnNotifications.Cursor = Cursors.Hand;
            btnNotifications.FlatAppearance.BorderSize = 0;
            btnNotifications.FlatStyle = FlatStyle.Flat;
            btnNotifications.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnNotifications.ForeColor = Color.FromArgb(71, 85, 105);
            btnNotifications.Location = new Point(565, 39);
            btnNotifications.Name = "btnNotifications";
            btnNotifications.Size = new Size(170, 26);
            btnNotifications.TabIndex = 4;
            btnNotifications.Text = "🔔 Notifications (0)";
            btnNotifications.UseVisualStyleBackColor = false;
            btnNotifications.Click += btnNotifications_Click;
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusBadge.AutoSize = true;
            lblStatusBadge.BackColor = Color.FromArgb(236, 253, 245);
            lblStatusBadge.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.FromArgb(5, 150, 105);
            lblStatusBadge.Location = new Point(745, 42);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Padding = new Padding(6, 3, 6, 3);
            lblStatusBadge.Size = new Size(138, 21);
            lblStatusBadge.TabIndex = 3;
            lblStatusBadge.Text = "\U0001f7e2 Operational & Online";
            // 
            // lblLiveClock
            // 
            lblLiveClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLiveClock.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblLiveClock.ForeColor = Color.FromArgb(71, 85, 105);
            lblLiveClock.Location = new Point(627, 14);
            lblLiveClock.Name = "lblLiveClock";
            lblLiveClock.Size = new Size(246, 22);
            lblLiveClock.TabIndex = 2;
            lblLiveClock.Text = "Live System";
            lblLiveClock.TextAlign = ContentAlignment.MiddleRight;
            lblLiveClock.Click += lblLiveClock_Click;
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F);
            lblPageSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblPageSubtitle.Location = new Point(24, 42);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(299, 15);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Real-time fleet statistics and currently available vehicles";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location = new Point(22, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(197, 25);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Dashboard Overview";
            // 
            // mainContainerPanel
            // 
            mainContainerPanel.AutoSize = true;
            mainContainerPanel.BackColor = Color.FromArgb(241, 245, 249);
            mainContainerPanel.Controls.Add(panelOverview);
            mainContainerPanel.Controls.Add(panelReservation);
            mainContainerPanel.Controls.Add(panelWalkIn);
            mainContainerPanel.Controls.Add(panelFleet);
            mainContainerPanel.Controls.Add(panelRentals);
            mainContainerPanel.Controls.Add(panelDatabase);
            mainContainerPanel.Dock = DockStyle.Fill;
            mainContainerPanel.Location = new Point(230, 75);
            mainContainerPanel.Name = "mainContainerPanel";
            mainContainerPanel.Padding = new Padding(20);
            mainContainerPanel.Size = new Size(897, 674);
            mainContainerPanel.TabIndex = 2;
            // 
            // panelOverview
            // 
            panelOverview.Controls.Add(overviewFleetCard);
            panelOverview.Controls.Add(overviewStatsLayout);
            panelOverview.Dock = DockStyle.Fill;
            panelOverview.Location = new Point(20, 20);
            panelOverview.Name = "panelOverview";
            panelOverview.Size = new Size(857, 634);
            panelOverview.TabIndex = 0;
            // 
            // overviewFleetCard
            // 
            overviewFleetCard.BackColor = Color.White;
            overviewFleetCard.Controls.Add(gridOverviewFleet);
            overviewFleetCard.Controls.Add(lblOverviewFleetTitle);
            overviewFleetCard.Dock = DockStyle.Fill;
            overviewFleetCard.Location = new Point(230, 0);
            overviewFleetCard.Margin = new Padding(14, 0, 0, 0);
            overviewFleetCard.Name = "overviewFleetCard";
            overviewFleetCard.Padding = new Padding(16);
            overviewFleetCard.Size = new Size(627, 634);
            overviewFleetCard.TabIndex = 1;
            // 
            // gridOverviewFleet
            // 
            gridOverviewFleet.AllowUserToAddRows = false;
            gridOverviewFleet.AllowUserToDeleteRows = false;
            gridOverviewFleet.AllowUserToResizeRows = false;
            gridOverviewFleet.BackgroundColor = Color.White;
            gridOverviewFleet.BorderStyle = BorderStyle.None;
            gridOverviewFleet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridOverviewFleet.Dock = DockStyle.Fill;
            gridOverviewFleet.Location = new Point(16, 56);
            gridOverviewFleet.Name = "gridOverviewFleet";
            gridOverviewFleet.ReadOnly = true;
            gridOverviewFleet.RowHeadersVisible = false;
            gridOverviewFleet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridOverviewFleet.Size = new Size(595, 562);
            gridOverviewFleet.TabIndex = 1;
            // 
            // lblOverviewFleetTitle
            // 
            lblOverviewFleetTitle.Dock = DockStyle.Top;
            lblOverviewFleetTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblOverviewFleetTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblOverviewFleetTitle.Location = new Point(16, 16);
            lblOverviewFleetTitle.Name = "lblOverviewFleetTitle";
            lblOverviewFleetTitle.Size = new Size(595, 40);
            lblOverviewFleetTitle.TabIndex = 0;
            lblOverviewFleetTitle.Text = "🚘 Ready Available Fleet";
            // 
            // overviewStatsLayout
            // 
            overviewStatsLayout.ColumnCount = 1;
            overviewStatsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            overviewStatsLayout.Controls.Add(cardTotalCars, 0, 0);
            overviewStatsLayout.Controls.Add(cardAvailCars, 0, 1);
            overviewStatsLayout.Controls.Add(cardRentedCars, 0, 2);
            overviewStatsLayout.Controls.Add(cardRevenue, 0, 3);
            overviewStatsLayout.Dock = DockStyle.Left;
            overviewStatsLayout.Location = new Point(0, 0);
            overviewStatsLayout.Name = "overviewStatsLayout";
            overviewStatsLayout.RowCount = 4;
            overviewStatsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            overviewStatsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            overviewStatsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            overviewStatsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            overviewStatsLayout.Size = new Size(230, 634);
            overviewStatsLayout.TabIndex = 0;
            // 
            // cardTotalCars
            // 
            cardTotalCars.BackColor = Color.White;
            cardTotalCars.Controls.Add(lblStatTotalVal);
            cardTotalCars.Controls.Add(lblStatTotalTitle);
            cardTotalCars.Dock = DockStyle.Fill;
            cardTotalCars.Location = new Point(0, 0);
            cardTotalCars.Margin = new Padding(0, 0, 14, 12);
            cardTotalCars.Name = "cardTotalCars";
            cardTotalCars.Padding = new Padding(14);
            cardTotalCars.Size = new Size(216, 146);
            cardTotalCars.TabIndex = 0;
            // 
            // lblStatTotalVal
            // 
            lblStatTotalVal.AutoSize = true;
            lblStatTotalVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatTotalVal.ForeColor = Color.FromArgb(5, 150, 105);
            lblStatTotalVal.Location = new Point(10, 46);
            lblStatTotalVal.Name = "lblStatTotalVal";
            lblStatTotalVal.Size = new Size(84, 32);
            lblStatTotalVal.TabIndex = 1;
            lblStatTotalVal.Text = "8 Cars";
            // 
            // lblStatTotalTitle
            // 
            lblStatTotalTitle.AutoSize = true;
            lblStatTotalTitle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblStatTotalTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatTotalTitle.Location = new Point(12, 14);
            lblStatTotalTitle.Name = "lblStatTotalTitle";
            lblStatTotalTitle.Size = new Size(76, 15);
            lblStatTotalTitle.TabIndex = 0;
            lblStatTotalTitle.Text = "TOTAL FLEET";
            // 
            // cardAvailCars
            // 
            cardAvailCars.BackColor = Color.White;
            cardAvailCars.Controls.Add(lblStatAvailVal);
            cardAvailCars.Controls.Add(lblStatAvailTitle);
            cardAvailCars.Dock = DockStyle.Fill;
            cardAvailCars.Location = new Point(0, 158);
            cardAvailCars.Margin = new Padding(0, 0, 14, 12);
            cardAvailCars.Name = "cardAvailCars";
            cardAvailCars.Padding = new Padding(14);
            cardAvailCars.Size = new Size(216, 146);
            cardAvailCars.TabIndex = 1;
            // 
            // lblStatAvailVal
            // 
            lblStatAvailVal.AutoSize = true;
            lblStatAvailVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatAvailVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblStatAvailVal.Location = new Point(10, 46);
            lblStatAvailVal.Name = "lblStatAvailVal";
            lblStatAvailVal.Size = new Size(84, 32);
            lblStatAvailVal.TabIndex = 1;
            lblStatAvailVal.Text = "6 Cars";
            // 
            // lblStatAvailTitle
            // 
            lblStatAvailTitle.AutoSize = true;
            lblStatAvailTitle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblStatAvailTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatAvailTitle.Location = new Point(12, 14);
            lblStatAvailTitle.Name = "lblStatAvailTitle";
            lblStatAvailTitle.Size = new Size(99, 15);
            lblStatAvailTitle.TabIndex = 0;
            lblStatAvailTitle.Text = "AVAILABLE NOW";
            // 
            // cardRentedCars
            // 
            cardRentedCars.BackColor = Color.White;
            cardRentedCars.Controls.Add(lblStatRentedVal);
            cardRentedCars.Controls.Add(lblStatRentedTitle);
            cardRentedCars.Dock = DockStyle.Fill;
            cardRentedCars.Location = new Point(0, 316);
            cardRentedCars.Margin = new Padding(0, 0, 14, 12);
            cardRentedCars.Name = "cardRentedCars";
            cardRentedCars.Padding = new Padding(14);
            cardRentedCars.Size = new Size(216, 146);
            cardRentedCars.TabIndex = 2;
            // 
            // lblStatRentedVal
            // 
            lblStatRentedVal.AutoSize = true;
            lblStatRentedVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatRentedVal.ForeColor = Color.FromArgb(234, 88, 12);
            lblStatRentedVal.Location = new Point(10, 46);
            lblStatRentedVal.Name = "lblStatRentedVal";
            lblStatRentedVal.Size = new Size(84, 32);
            lblStatRentedVal.TabIndex = 1;
            lblStatRentedVal.Text = "2 Cars";
            // 
            // lblStatRentedTitle
            // 
            lblStatRentedTitle.AutoSize = true;
            lblStatRentedTitle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblStatRentedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatRentedTitle.Location = new Point(12, 14);
            lblStatRentedTitle.Name = "lblStatRentedTitle";
            lblStatRentedTitle.Size = new Size(86, 15);
            lblStatRentedTitle.TabIndex = 0;
            lblStatRentedTitle.Text = "RENTED / OUT";
            // 
            // cardRevenue
            // 
            cardRevenue.BackColor = Color.White;
            cardRevenue.Controls.Add(lblStatRevenueVal);
            cardRevenue.Controls.Add(lblStatRevenueTitle);
            cardRevenue.Dock = DockStyle.Fill;
            cardRevenue.Location = new Point(0, 474);
            cardRevenue.Margin = new Padding(0, 0, 14, 0);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Padding = new Padding(14);
            cardRevenue.Size = new Size(216, 160);
            cardRevenue.TabIndex = 3;
            // 
            // lblStatRevenueVal
            // 
            lblStatRevenueVal.AutoSize = true;
            lblStatRevenueVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStatRevenueVal.ForeColor = Color.FromArgb(124, 58, 237);
            lblStatRevenueVal.Location = new Point(10, 46);
            lblStatRevenueVal.Name = "lblStatRevenueVal";
            lblStatRevenueVal.Size = new Size(106, 32);
            lblStatRevenueVal.TabIndex = 1;
            lblStatRevenueVal.Text = "₱940.00";
            lblStatRevenueVal.Click += lblStatRevenueVal_Click;
            // 
            // lblStatRevenueTitle
            // 
            lblStatRevenueTitle.AutoSize = true;
            lblStatRevenueTitle.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblStatRevenueTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatRevenueTitle.Location = new Point(12, 14);
            lblStatRevenueTitle.Name = "lblStatRevenueTitle";
            lblStatRevenueTitle.Size = new Size(95, 15);
            lblStatRevenueTitle.TabIndex = 0;
            lblStatRevenueTitle.Text = "TOTAL REVENUE";
            // 
            // panelReservation
            // 
            panelReservation.Controls.Add(resSplitLayout);
            panelReservation.Dock = DockStyle.Fill;
            panelReservation.Location = new Point(20, 20);
            panelReservation.Name = "panelReservation";
            panelReservation.Size = new Size(857, 634);
            panelReservation.TabIndex = 4;
            panelReservation.Visible = false;
            // 
            // resSplitLayout
            // 
            resSplitLayout.ColumnCount = 2;
            resSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            resSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            resSplitLayout.Controls.Add(resSummaryCard, 0, 0);
            resSplitLayout.Controls.Add(resFormCard, 1, 0);
            resSplitLayout.Dock = DockStyle.Fill;
            resSplitLayout.Location = new Point(0, 0);
            resSplitLayout.Name = "resSplitLayout";
            resSplitLayout.RowCount = 1;
            resSplitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            resSplitLayout.Size = new Size(857, 634);
            resSplitLayout.TabIndex = 0;
            // 
            // resSummaryCard
            // 
            resSummaryCard.BackColor = Color.White;
            resSummaryCard.Controls.Add(btnResRemoveCar);
            resSummaryCard.Controls.Add(gridResCart);
            resSummaryCard.Controls.Add(lblResCartTitle);
            resSummaryCard.Controls.Add(resCostBox);
            resSummaryCard.Controls.Add(lblResSummaryTitle);
            resSummaryCard.Dock = DockStyle.Fill;
            resSummaryCard.Location = new Point(0, 0);
            resSummaryCard.Margin = new Padding(0, 0, 14, 0);
            resSummaryCard.Name = "resSummaryCard";
            resSummaryCard.Padding = new Padding(18);
            resSummaryCard.Size = new Size(294, 634);
            resSummaryCard.TabIndex = 1;
            // 
            // btnResRemoveCar
            // 
            btnResRemoveCar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnResRemoveCar.BackColor = Color.FromArgb(254, 226, 226);
            btnResRemoveCar.Cursor = Cursors.Hand;
            btnResRemoveCar.FlatAppearance.BorderSize = 0;
            btnResRemoveCar.FlatStyle = FlatStyle.Flat;
            btnResRemoveCar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnResRemoveCar.ForeColor = Color.FromArgb(185, 28, 28);
            btnResRemoveCar.Location = new Point(18, 580);
            btnResRemoveCar.Name = "btnResRemoveCar";
            btnResRemoveCar.Size = new Size(258, 36);
            btnResRemoveCar.TabIndex = 4;
            btnResRemoveCar.Text = "🗑 Remove Selected Vehicle";
            btnResRemoveCar.UseVisualStyleBackColor = false;
            btnResRemoveCar.Click += btnResRemoveCar_Click;
            // 
            // gridResCart
            // 
            gridResCart.AllowUserToAddRows = false;
            gridResCart.AllowUserToDeleteRows = false;
            gridResCart.AllowUserToResizeRows = false;
            gridResCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridResCart.BackgroundColor = Color.FromArgb(248, 250, 252);
            gridResCart.BorderStyle = BorderStyle.FixedSingle;
            gridResCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridResCart.Location = new Point(18, 212);
            gridResCart.MultiSelect = false;
            gridResCart.Name = "gridResCart";
            gridResCart.ReadOnly = true;
            gridResCart.RowHeadersVisible = false;
            gridResCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridResCart.Size = new Size(258, 358);
            gridResCart.TabIndex = 3;
            // 
            // lblResCartTitle
            // 
            lblResCartTitle.AutoSize = true;
            lblResCartTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblResCartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblResCartTitle.Location = new Point(18, 188);
            lblResCartTitle.Name = "lblResCartTitle";
            lblResCartTitle.Size = new Size(212, 17);
            lblResCartTitle.TabIndex = 2;
            lblResCartTitle.Text = "🚘 Selected Cars & Deadlines (0)";
            // 
            // resCostBox
            // 
            resCostBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            resCostBox.BackColor = Color.FromArgb(248, 250, 252);
            resCostBox.BorderStyle = BorderStyle.FixedSingle;
            resCostBox.Controls.Add(lblResTotalAmount);
            resCostBox.Controls.Add(lblResScheduleSummary);
            resCostBox.Controls.Add(lblResVehicleSummary);
            resCostBox.Location = new Point(18, 48);
            resCostBox.Name = "resCostBox";
            resCostBox.Padding = new Padding(12);
            resCostBox.Size = new Size(258, 128);
            resCostBox.TabIndex = 1;
            // 
            // lblResTotalAmount
            // 
            lblResTotalAmount.AutoSize = true;
            lblResTotalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblResTotalAmount.ForeColor = Color.FromArgb(22, 163, 74);
            lblResTotalAmount.Location = new Point(8, 76);
            lblResTotalAmount.Name = "lblResTotalAmount";
            lblResTotalAmount.Size = new Size(78, 32);
            lblResTotalAmount.TabIndex = 2;
            lblResTotalAmount.Text = "₱0.00";
            // 
            // lblResScheduleSummary
            // 
            lblResScheduleSummary.AutoSize = true;
            lblResScheduleSummary.Font = new Font("Segoe UI", 8.5F);
            lblResScheduleSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblResScheduleSummary.Location = new Point(10, 40);
            lblResScheduleSummary.Name = "lblResScheduleSummary";
            lblResScheduleSummary.Size = new Size(160, 15);
            lblResScheduleSummary.TabIndex = 1;
            lblResScheduleSummary.Text = "Select dates to calculate total";
            // 
            // lblResVehicleSummary
            // 
            lblResVehicleSummary.AutoSize = true;
            lblResVehicleSummary.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblResVehicleSummary.ForeColor = Color.FromArgb(30, 41, 59);
            lblResVehicleSummary.Location = new Point(10, 12);
            lblResVehicleSummary.Name = "lblResVehicleSummary";
            lblResVehicleSummary.Size = new Size(128, 15);
            lblResVehicleSummary.TabIndex = 0;
            lblResVehicleSummary.Text = "No vehicle selected yet";
            // 
            // lblResSummaryTitle
            // 
            lblResSummaryTitle.AutoSize = true;
            lblResSummaryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblResSummaryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblResSummaryTitle.Location = new Point(16, 14);
            lblResSummaryTitle.Name = "lblResSummaryTitle";
            lblResSummaryTitle.Size = new Size(206, 21);
            lblResSummaryTitle.TabIndex = 0;
            lblResSummaryTitle.Text = "📋 Reservation Summary";
            // 
            // resFormCard
            // 
            resFormCard.AutoScroll = true;
            resFormCard.BackColor = Color.White;
            resFormCard.Controls.Add(lblResFeedback);
            resFormCard.Controls.Add(btnResClear);
            resFormCard.Controls.Add(btnResSubmit);
            resFormCard.Controls.Add(txtResNotes);
            resFormCard.Controls.Add(lblResNotes);
            resFormCard.Controls.Add(lblResValidIdFile);
            resFormCard.Controls.Add(btnResUploadValidId);
            resFormCard.Controls.Add(lblResValidIdPhoto);
            resFormCard.Controls.Add(lblResLicenseFile);
            resFormCard.Controls.Add(btnResUploadLicense);
            resFormCard.Controls.Add(lblResDriverLicense);
            resFormCard.Controls.Add(cmbResPaymentMethod);
            resFormCard.Controls.Add(lblResPaymentMethod);
            resFormCard.Controls.Add(cmbResPickupLocation);
            resFormCard.Controls.Add(lblResPickupLocation);
            resFormCard.Controls.Add(btnResAddCar);
            resFormCard.Controls.Add(numResDays);
            resFormCard.Controls.Add(lblResDays);
            resFormCard.Controls.Add(dtpResReturnDate);
            resFormCard.Controls.Add(lblResReturnDate);
            resFormCard.Controls.Add(dtpResPickupDate);
            resFormCard.Controls.Add(lblResPickupDate);
            resFormCard.Controls.Add(cmbResCar);
            resFormCard.Controls.Add(btnResViewPhotos);
            resFormCard.Controls.Add(lblResCar);
            resFormCard.Controls.Add(txtResAddress);
            resFormCard.Controls.Add(lblResAddress);
            resFormCard.Controls.Add(cmbResIdType);
            resFormCard.Controls.Add(lblResIdType);
            resFormCard.Controls.Add(txtResEmail);
            resFormCard.Controls.Add(lblResEmail);
            resFormCard.Controls.Add(txtResPhone);
            resFormCard.Controls.Add(lblResPhone);
            resFormCard.Controls.Add(txtResCustName);
            resFormCard.Controls.Add(lblResCustName);
            resFormCard.Controls.Add(lblResFormSub);
            resFormCard.Controls.Add(lblResFormTitle);
            resFormCard.Controls.Add(btnResHistory);
            resFormCard.Dock = DockStyle.Fill;
            resFormCard.Location = new Point(308, 0);
            resFormCard.Margin = new Padding(0);
            resFormCard.Name = "resFormCard";
            resFormCard.Padding = new Padding(18);
            resFormCard.Size = new Size(549, 634);
            resFormCard.TabIndex = 0;
            // 
            // lblResFeedback
            // 
            lblResFeedback.Font = new Font("Segoe UI", 8.5F);
            lblResFeedback.ForeColor = Color.FromArgb(100, 116, 139);
            lblResFeedback.Location = new Point(18, 598);
            lblResFeedback.Name = "lblResFeedback";
            lblResFeedback.Size = new Size(478, 32);
            lblResFeedback.TabIndex = 29;
            lblResFeedback.Text = "Complete the fill-up form and click Confirm & Save Reservation.";
            // 
            // btnResClear
            // 
            btnResClear.BackColor = Color.FromArgb(226, 232, 240);
            btnResClear.Cursor = Cursors.Hand;
            btnResClear.FlatAppearance.BorderSize = 0;
            btnResClear.FlatStyle = FlatStyle.Flat;
            btnResClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnResClear.ForeColor = Color.FromArgb(51, 65, 85);
            btnResClear.Location = new Point(350, 550);
            btnResClear.Name = "btnResClear";
            btnResClear.Size = new Size(146, 40);
            btnResClear.TabIndex = 28;
            btnResClear.Text = "Clear Form";
            btnResClear.UseVisualStyleBackColor = false;
            btnResClear.Click += btnResClear_Click;
            // 
            // btnResSubmit
            // 
            btnResSubmit.BackColor = Color.FromArgb(5, 150, 105);
            btnResSubmit.Cursor = Cursors.Hand;
            btnResSubmit.FlatAppearance.BorderSize = 0;
            btnResSubmit.FlatStyle = FlatStyle.Flat;
            btnResSubmit.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnResSubmit.ForeColor = Color.White;
            btnResSubmit.Location = new Point(18, 550);
            btnResSubmit.Name = "btnResSubmit";
            btnResSubmit.Size = new Size(320, 40);
            btnResSubmit.TabIndex = 27;
            btnResSubmit.Text = "✔ Confirm & Save Reservation";
            btnResSubmit.UseVisualStyleBackColor = false;
            btnResSubmit.Click += btnResSubmit_Click;
            // 
            // txtResNotes
            // 
            txtResNotes.Font = new Font("Segoe UI", 9.5F);
            txtResNotes.Location = new Point(18, 496);
            txtResNotes.Multiline = true;
            txtResNotes.Name = "txtResNotes";
            txtResNotes.PlaceholderText = "Optional: child seat, delivery instructions, preferred pick-up time...";
            txtResNotes.Size = new Size(478, 44);
            txtResNotes.TabIndex = 25;
            // 
            // lblResNotes
            // 
            lblResNotes.AutoSize = true;
            lblResNotes.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResNotes.ForeColor = Color.FromArgb(51, 65, 85);
            lblResNotes.Location = new Point(18, 478);
            lblResNotes.Name = "lblResNotes";
            lblResNotes.Size = new Size(189, 15);
            lblResNotes.TabIndex = 24;
            lblResNotes.Text = "Special Request / Notes (Optional)";
            // 
            // lblResValidIdFile
            // 
            lblResValidIdFile.AutoEllipsis = true;
            lblResValidIdFile.Font = new Font("Segoe UI", 8.5F);
            lblResValidIdFile.ForeColor = Color.FromArgb(100, 116, 139);
            lblResValidIdFile.Location = new Point(388, 446);
            lblResValidIdFile.Name = "lblResValidIdFile";
            lblResValidIdFile.Size = new Size(108, 18);
            lblResValidIdFile.TabIndex = 35;
            lblResValidIdFile.Text = "No file chosen";
            // 
            // btnResUploadValidId
            // 
            btnResUploadValidId.BackColor = Color.FromArgb(241, 245, 249);
            btnResUploadValidId.Cursor = Cursors.Hand;
            btnResUploadValidId.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResUploadValidId.FlatStyle = FlatStyle.Flat;
            btnResUploadValidId.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnResUploadValidId.ForeColor = Color.FromArgb(30, 41, 59);
            btnResUploadValidId.Location = new Point(264, 440);
            btnResUploadValidId.Name = "btnResUploadValidId";
            btnResUploadValidId.Size = new Size(118, 28);
            btnResUploadValidId.TabIndex = 34;
            btnResUploadValidId.Text = "🪪 Upload ID";
            btnResUploadValidId.UseVisualStyleBackColor = false;
            btnResUploadValidId.Click += btnResUploadValidId_Click;
            // 
            // lblResValidIdPhoto
            // 
            lblResValidIdPhoto.AutoSize = true;
            lblResValidIdPhoto.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResValidIdPhoto.ForeColor = Color.FromArgb(51, 65, 85);
            lblResValidIdPhoto.Location = new Point(264, 422);
            lblResValidIdPhoto.Name = "lblResValidIdPhoto";
            lblResValidIdPhoto.Size = new Size(118, 15);
            lblResValidIdPhoto.TabIndex = 33;
            lblResValidIdPhoto.Text = "Any Valid ID Photo *";
            // 
            // lblResLicenseFile
            // 
            lblResLicenseFile.AutoEllipsis = true;
            lblResLicenseFile.Font = new Font("Segoe UI", 8.5F);
            lblResLicenseFile.ForeColor = Color.FromArgb(100, 116, 139);
            lblResLicenseFile.Location = new Point(142, 446);
            lblResLicenseFile.Name = "lblResLicenseFile";
            lblResLicenseFile.Size = new Size(108, 18);
            lblResLicenseFile.TabIndex = 32;
            lblResLicenseFile.Text = "No file chosen";
            // 
            // btnResUploadLicense
            // 
            btnResUploadLicense.BackColor = Color.FromArgb(241, 245, 249);
            btnResUploadLicense.Cursor = Cursors.Hand;
            btnResUploadLicense.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResUploadLicense.FlatStyle = FlatStyle.Flat;
            btnResUploadLicense.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnResUploadLicense.ForeColor = Color.FromArgb(30, 41, 59);
            btnResUploadLicense.Location = new Point(18, 440);
            btnResUploadLicense.Name = "btnResUploadLicense";
            btnResUploadLicense.Size = new Size(118, 28);
            btnResUploadLicense.TabIndex = 31;
            btnResUploadLicense.Text = "🪪 Upload License";
            btnResUploadLicense.UseVisualStyleBackColor = false;
            btnResUploadLicense.Click += btnResUploadLicense_Click;
            // 
            // lblResDriverLicense
            // 
            lblResDriverLicense.AutoSize = true;
            lblResDriverLicense.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResDriverLicense.ForeColor = Color.FromArgb(51, 65, 85);
            lblResDriverLicense.Location = new Point(18, 422);
            lblResDriverLicense.Name = "lblResDriverLicense";
            lblResDriverLicense.Size = new Size(134, 15);
            lblResDriverLicense.TabIndex = 30;
            lblResDriverLicense.Text = "Driver's License Photo *";
            // 
            // cmbResPaymentMethod
            // 
            cmbResPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cmbResPaymentMethod.FormattingEnabled = true;
            cmbResPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Credit / Debit Card", "Bank Transfer" });
            cmbResPaymentMethod.Location = new Point(264, 389);
            cmbResPaymentMethod.Name = "cmbResPaymentMethod";
            cmbResPaymentMethod.Size = new Size(232, 25);
            cmbResPaymentMethod.TabIndex = 23;
            // 
            // lblResPaymentMethod
            // 
            lblResPaymentMethod.AutoSize = true;
            lblResPaymentMethod.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResPaymentMethod.ForeColor = Color.FromArgb(51, 65, 85);
            lblResPaymentMethod.Location = new Point(264, 371);
            lblResPaymentMethod.Name = "lblResPaymentMethod";
            lblResPaymentMethod.Size = new Size(107, 15);
            lblResPaymentMethod.TabIndex = 22;
            lblResPaymentMethod.Text = "Payment Method *";
            // 
            // cmbResPickupLocation
            // 
            cmbResPickupLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResPickupLocation.Font = new Font("Segoe UI", 9.5F);
            cmbResPickupLocation.FormattingEnabled = true;
            cmbResPickupLocation.Items.AddRange(new object[] { "Main Office (Showroom)", "Airport Terminal (Clark Pampanga)", "Airport Terminal (NAIA)", "Hotel / Home Delivery" });
            cmbResPickupLocation.Location = new Point(18, 389);
            cmbResPickupLocation.Name = "cmbResPickupLocation";
            cmbResPickupLocation.Size = new Size(232, 25);
            cmbResPickupLocation.TabIndex = 21;
            // 
            // lblResPickupLocation
            // 
            lblResPickupLocation.AutoSize = true;
            lblResPickupLocation.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResPickupLocation.ForeColor = Color.FromArgb(51, 65, 85);
            lblResPickupLocation.Location = new Point(18, 371);
            lblResPickupLocation.Name = "lblResPickupLocation";
            lblResPickupLocation.Size = new Size(104, 15);
            lblResPickupLocation.TabIndex = 20;
            lblResPickupLocation.Text = "Pick-up Location *";
            // 
            // btnResAddCar
            // 
            btnResAddCar.BackColor = Color.FromArgb(37, 99, 235);
            btnResAddCar.Cursor = Cursors.Hand;
            btnResAddCar.FlatAppearance.BorderSize = 0;
            btnResAddCar.FlatStyle = FlatStyle.Flat;
            btnResAddCar.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnResAddCar.ForeColor = Color.White;
            btnResAddCar.Location = new Point(18, 326);
            btnResAddCar.Name = "btnResAddCar";
            btnResAddCar.Size = new Size(478, 34);
            btnResAddCar.TabIndex = 20;
            btnResAddCar.Text = "➕ Add Vehicle & Dates to Reservation List";
            btnResAddCar.UseVisualStyleBackColor = false;
            btnResAddCar.Click += btnResAddCar_Click;
            // 
            // numResDays
            // 
            numResDays.Font = new Font("Segoe UI", 9.5F);
            numResDays.Location = new Point(390, 293);
            numResDays.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numResDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numResDays.Name = "numResDays";
            numResDays.Size = new Size(106, 24);
            numResDays.TabIndex = 19;
            numResDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numResDays.ValueChanged += numResDays_ValueChanged;
            // 
            // lblResDays
            // 
            lblResDays.AutoSize = true;
            lblResDays.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResDays.ForeColor = Color.FromArgb(51, 65, 85);
            lblResDays.Location = new Point(390, 275);
            lblResDays.Name = "lblResDays";
            lblResDays.Size = new Size(41, 15);
            lblResDays.TabIndex = 18;
            lblResDays.Text = "Days *";
            // 
            // dtpResReturnDate
            // 
            dtpResReturnDate.Font = new Font("Segoe UI", 9.5F);
            dtpResReturnDate.Format = DateTimePickerFormat.Short;
            dtpResReturnDate.Location = new Point(204, 293);
            dtpResReturnDate.Name = "dtpResReturnDate";
            dtpResReturnDate.Size = new Size(172, 24);
            dtpResReturnDate.TabIndex = 17;
            dtpResReturnDate.ValueChanged += dtpResReturnDate_ValueChanged;
            // 
            // lblResReturnDate
            // 
            lblResReturnDate.AutoSize = true;
            lblResReturnDate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResReturnDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblResReturnDate.Location = new Point(204, 275);
            lblResReturnDate.Name = "lblResReturnDate";
            lblResReturnDate.Size = new Size(78, 15);
            lblResReturnDate.TabIndex = 16;
            lblResReturnDate.Text = "Return Date *";
            // 
            // dtpResPickupDate
            // 
            dtpResPickupDate.Font = new Font("Segoe UI", 9.5F);
            dtpResPickupDate.Format = DateTimePickerFormat.Short;
            dtpResPickupDate.Location = new Point(18, 293);
            dtpResPickupDate.Name = "dtpResPickupDate";
            dtpResPickupDate.Size = new Size(172, 24);
            dtpResPickupDate.TabIndex = 15;
            dtpResPickupDate.ValueChanged += dtpResPickupDate_ValueChanged;
            // 
            // lblResPickupDate
            // 
            lblResPickupDate.AutoSize = true;
            lblResPickupDate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResPickupDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblResPickupDate.Location = new Point(18, 275);
            lblResPickupDate.Name = "lblResPickupDate";
            lblResPickupDate.Size = new Size(83, 15);
            lblResPickupDate.TabIndex = 14;
            lblResPickupDate.Text = "Pick-up Date *";
            // 
            // cmbResCar
            // 
            cmbResCar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResCar.Font = new Font("Segoe UI", 9.5F);
            cmbResCar.FormattingEnabled = true;
            cmbResCar.Location = new Point(18, 240);
            cmbResCar.Name = "cmbResCar";
            cmbResCar.Size = new Size(346, 25);
            cmbResCar.TabIndex = 13;
            cmbResCar.SelectedIndexChanged += cmbResCar_SelectedIndexChanged;
            // 
            // btnResViewPhotos
            // 
            btnResViewPhotos.BackColor = Color.FromArgb(5, 150, 105);
            btnResViewPhotos.Cursor = Cursors.Hand;
            btnResViewPhotos.FlatAppearance.BorderSize = 0;
            btnResViewPhotos.FlatStyle = FlatStyle.Flat;
            btnResViewPhotos.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnResViewPhotos.ForeColor = Color.White;
            btnResViewPhotos.Location = new Point(372, 239);
            btnResViewPhotos.Name = "btnResViewPhotos";
            btnResViewPhotos.Size = new Size(124, 26);
            btnResViewPhotos.TabIndex = 35;
            btnResViewPhotos.Text = "📷 View Photos";
            btnResViewPhotos.UseVisualStyleBackColor = false;
            btnResViewPhotos.Click += btnResViewPhotos_Click;
            // 
            // lblResCar
            // 
            lblResCar.AutoSize = true;
            lblResCar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResCar.ForeColor = Color.FromArgb(51, 65, 85);
            lblResCar.Location = new Point(18, 222);
            lblResCar.Name = "lblResCar";
            lblResCar.Size = new Size(139, 15);
            lblResCar.TabIndex = 12;
            lblResCar.Text = "Select Available Vehicle *";
            // 
            // txtResAddress
            // 
            txtResAddress.Font = new Font("Segoe UI", 9.5F);
            txtResAddress.Location = new Point(18, 188);
            txtResAddress.Name = "txtResAddress";
            txtResAddress.PlaceholderText = "Street, Barangay, City / Province";
            txtResAddress.Size = new Size(478, 24);
            txtResAddress.TabIndex = 11;
            // 
            // lblResAddress
            // 
            lblResAddress.AutoSize = true;
            lblResAddress.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResAddress.ForeColor = Color.FromArgb(51, 65, 85);
            lblResAddress.Location = new Point(18, 170);
            lblResAddress.Name = "lblResAddress";
            lblResAddress.Size = new Size(103, 15);
            lblResAddress.TabIndex = 10;
            lblResAddress.Text = "Complete Address";
            // 
            // cmbResIdType
            // 
            cmbResIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResIdType.Font = new Font("Segoe UI", 9.5F);
            cmbResIdType.FormattingEnabled = true;
            cmbResIdType.Items.AddRange(new object[] { "Driver's License", "Passport", "National ID (PhilSys)", "UMID / SSS ID", "Postal ID", "Voter's ID", "PRC ID", "Senior Citizen / PWD ID" });
            cmbResIdType.Location = new Point(264, 136);
            cmbResIdType.Name = "cmbResIdType";
            cmbResIdType.Size = new Size(232, 25);
            cmbResIdType.TabIndex = 9;
            // 
            // lblResIdType
            // 
            lblResIdType.AutoSize = true;
            lblResIdType.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResIdType.ForeColor = Color.FromArgb(51, 65, 85);
            lblResIdType.Location = new Point(264, 118);
            lblResIdType.Name = "lblResIdType";
            lblResIdType.Size = new Size(85, 15);
            lblResIdType.TabIndex = 8;
            lblResIdType.Text = "Valid ID Type *";
            // 
            // txtResEmail
            // 
            txtResEmail.Font = new Font("Segoe UI", 9.5F);
            txtResEmail.Location = new Point(18, 136);
            txtResEmail.Name = "txtResEmail";
            txtResEmail.PlaceholderText = "e.g. juan@email.com";
            txtResEmail.Size = new Size(232, 24);
            txtResEmail.TabIndex = 7;
            // 
            // lblResEmail
            // 
            lblResEmail.AutoSize = true;
            lblResEmail.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResEmail.ForeColor = Color.FromArgb(51, 65, 85);
            lblResEmail.Location = new Point(18, 118);
            lblResEmail.Name = "lblResEmail";
            lblResEmail.Size = new Size(81, 15);
            lblResEmail.TabIndex = 6;
            lblResEmail.Text = "Email Address";
            // 
            // txtResPhone
            // 
            txtResPhone.Font = new Font("Segoe UI", 9.5F);
            txtResPhone.Location = new Point(264, 84);
            txtResPhone.Name = "txtResPhone";
            txtResPhone.PlaceholderText = "e.g. 0917-123-4567";
            txtResPhone.Size = new Size(232, 24);
            txtResPhone.TabIndex = 5;
            // 
            // lblResPhone
            // 
            lblResPhone.AutoSize = true;
            lblResPhone.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblResPhone.Location = new Point(264, 66);
            lblResPhone.Name = "lblResPhone";
            lblResPhone.Size = new Size(103, 15);
            lblResPhone.TabIndex = 4;
            lblResPhone.Text = "Contact Number *";
            // 
            // txtResCustName
            // 
            txtResCustName.Font = new Font("Segoe UI", 9.5F);
            txtResCustName.Location = new Point(18, 84);
            txtResCustName.Name = "txtResCustName";
            txtResCustName.PlaceholderText = "e.g. Juan Dela Cruz";
            txtResCustName.Size = new Size(232, 24);
            txtResCustName.TabIndex = 3;
            // 
            // lblResCustName
            // 
            lblResCustName.AutoSize = true;
            lblResCustName.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblResCustName.ForeColor = Color.FromArgb(51, 65, 85);
            lblResCustName.Location = new Point(18, 66);
            lblResCustName.Name = "lblResCustName";
            lblResCustName.Size = new Size(69, 15);
            lblResCustName.TabIndex = 2;
            lblResCustName.Text = "Full Name *";
            // 
            // lblResFormSub
            // 
            lblResFormSub.AutoSize = true;
            lblResFormSub.Font = new Font("Segoe UI", 8.5F);
            lblResFormSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblResFormSub.Location = new Point(18, 39);
            lblResFormSub.Name = "lblResFormSub";
            lblResFormSub.Size = new Size(282, 15);
            lblResFormSub.TabIndex = 1;
            lblResFormSub.Text = "Fill in all required (*) fields to create a car reservation";
            // 
            // lblResFormTitle
            // 
            lblResFormTitle.AutoSize = true;
            lblResFormTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblResFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblResFormTitle.Location = new Point(16, 14);
            lblResFormTitle.Name = "lblResFormTitle";
            lblResFormTitle.Size = new Size(321, 23);
            lblResFormTitle.TabIndex = 0;
            lblResFormTitle.Text = "📝 Customer Reservation Fill-Up Form";
            // 
            // btnResHistory
            // 
            btnResHistory.BackColor = Color.FromArgb(236, 253, 245);
            btnResHistory.Cursor = Cursors.Hand;
            btnResHistory.FlatAppearance.BorderColor = Color.FromArgb(16, 185, 129);
            btnResHistory.FlatStyle = FlatStyle.Flat;
            btnResHistory.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnResHistory.ForeColor = Color.FromArgb(5, 150, 105);
            btnResHistory.Location = new Point(350, 12);
            btnResHistory.Name = "btnResHistory";
            btnResHistory.Size = new Size(146, 30);
            btnResHistory.TabIndex = 34;
            btnResHistory.Text = "🕒 Fill from History";
            btnResHistory.UseVisualStyleBackColor = false;
            btnResHistory.Click += btnResHistory_Click;
            // 
            // panelWalkIn
            // 
            panelWalkIn.Controls.Add(walkSplitLayout);
            panelWalkIn.Dock = DockStyle.Fill;
            panelWalkIn.Location = new Point(20, 20);
            panelWalkIn.Name = "panelWalkIn";
            panelWalkIn.Size = new Size(857, 634);
            panelWalkIn.TabIndex = 5;
            panelWalkIn.Visible = false;
            // 
            // walkSplitLayout
            // 
            walkSplitLayout.ColumnCount = 2;
            walkSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            walkSplitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            walkSplitLayout.Controls.Add(walkSummaryCard, 0, 0);
            walkSplitLayout.Controls.Add(walkFormCard, 1, 0);
            walkSplitLayout.Dock = DockStyle.Fill;
            walkSplitLayout.Location = new Point(0, 0);
            walkSplitLayout.Name = "walkSplitLayout";
            walkSplitLayout.RowCount = 1;
            walkSplitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            walkSplitLayout.Size = new Size(857, 634);
            walkSplitLayout.TabIndex = 0;
            // 
            // walkSummaryCard
            // 
            walkSummaryCard.BackColor = Color.White;
            walkSummaryCard.Controls.Add(btnWalkRemoveCar);
            walkSummaryCard.Controls.Add(gridWalkCart);
            walkSummaryCard.Controls.Add(lblWalkCartTitle);
            walkSummaryCard.Controls.Add(walkInfoBox);
            walkSummaryCard.Controls.Add(walkCostBox);
            walkSummaryCard.Controls.Add(lblWalkSummaryTitle);
            walkSummaryCard.Dock = DockStyle.Fill;
            walkSummaryCard.Location = new Point(0, 0);
            walkSummaryCard.Margin = new Padding(0, 0, 14, 0);
            walkSummaryCard.Name = "walkSummaryCard";
            walkSummaryCard.Padding = new Padding(18);
            walkSummaryCard.Size = new Size(294, 634);
            walkSummaryCard.TabIndex = 1;
            // 
            // btnWalkRemoveCar
            // 
            btnWalkRemoveCar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnWalkRemoveCar.BackColor = Color.FromArgb(254, 226, 226);
            btnWalkRemoveCar.Cursor = Cursors.Hand;
            btnWalkRemoveCar.FlatAppearance.BorderSize = 0;
            btnWalkRemoveCar.FlatStyle = FlatStyle.Flat;
            btnWalkRemoveCar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnWalkRemoveCar.ForeColor = Color.FromArgb(185, 28, 28);
            btnWalkRemoveCar.Location = new Point(18, 580);
            btnWalkRemoveCar.Name = "btnWalkRemoveCar";
            btnWalkRemoveCar.Size = new Size(258, 36);
            btnWalkRemoveCar.TabIndex = 5;
            btnWalkRemoveCar.Text = "🗑 Remove Selected Vehicle";
            btnWalkRemoveCar.UseVisualStyleBackColor = false;
            btnWalkRemoveCar.Click += btnWalkRemoveCar_Click;
            // 
            // gridWalkCart
            // 
            gridWalkCart.AllowUserToAddRows = false;
            gridWalkCart.AllowUserToDeleteRows = false;
            gridWalkCart.AllowUserToResizeRows = false;
            gridWalkCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridWalkCart.BackgroundColor = Color.FromArgb(248, 250, 252);
            gridWalkCart.BorderStyle = BorderStyle.FixedSingle;
            gridWalkCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridWalkCart.Location = new Point(18, 320);
            gridWalkCart.MultiSelect = false;
            gridWalkCart.Name = "gridWalkCart";
            gridWalkCart.ReadOnly = true;
            gridWalkCart.RowHeadersVisible = false;
            gridWalkCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridWalkCart.Size = new Size(258, 250);
            gridWalkCart.TabIndex = 4;
            // 
            // lblWalkCartTitle
            // 
            lblWalkCartTitle.AutoSize = true;
            lblWalkCartTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblWalkCartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblWalkCartTitle.Location = new Point(18, 298);
            lblWalkCartTitle.Name = "lblWalkCartTitle";
            lblWalkCartTitle.Size = new Size(212, 17);
            lblWalkCartTitle.TabIndex = 3;
            lblWalkCartTitle.Text = "🚘 Selected Cars & Deadlines (0)";
            // 
            // walkInfoBox
            // 
            walkInfoBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            walkInfoBox.BackColor = Color.FromArgb(236, 253, 245);
            walkInfoBox.BorderStyle = BorderStyle.FixedSingle;
            walkInfoBox.Controls.Add(lblWalkInfoBody);
            walkInfoBox.Controls.Add(lblWalkInfoTitle);
            walkInfoBox.Location = new Point(18, 186);
            walkInfoBox.Name = "walkInfoBox";
            walkInfoBox.Padding = new Padding(12);
            walkInfoBox.Size = new Size(258, 102);
            walkInfoBox.TabIndex = 2;
            // 
            // lblWalkInfoBody
            // 
            lblWalkInfoBody.Font = new Font("Segoe UI", 8.5F);
            lblWalkInfoBody.ForeColor = Color.FromArgb(6, 95, 70);
            lblWalkInfoBody.Location = new Point(10, 32);
            lblWalkInfoBody.Name = "lblWalkInfoBody";
            lblWalkInfoBody.Size = new Size(236, 62);
            lblWalkInfoBody.TabIndex = 1;
            lblWalkInfoBody.Text = "• Shows currently Available vehicles.\r\n• Each car can have its own return date.\r\n• Checks for upcoming booking conflicts.";
            // 
            // lblWalkInfoTitle
            // 
            lblWalkInfoTitle.AutoSize = true;
            lblWalkInfoTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblWalkInfoTitle.ForeColor = Color.FromArgb(5, 150, 105);
            lblWalkInfoTitle.Location = new Point(10, 10);
            lblWalkInfoTitle.Name = "lblWalkInfoTitle";
            lblWalkInfoTitle.Size = new Size(182, 15);
            lblWalkInfoTitle.TabIndex = 0;
            lblWalkInfoTitle.Text = "⚡ Immediate Same-Day Release";
            // 
            // walkCostBox
            // 
            walkCostBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            walkCostBox.BackColor = Color.FromArgb(248, 250, 252);
            walkCostBox.BorderStyle = BorderStyle.FixedSingle;
            walkCostBox.Controls.Add(lblWalkTotalAmount);
            walkCostBox.Controls.Add(lblWalkScheduleSummary);
            walkCostBox.Controls.Add(lblWalkVehicleSummary);
            walkCostBox.Location = new Point(18, 48);
            walkCostBox.Name = "walkCostBox";
            walkCostBox.Padding = new Padding(12);
            walkCostBox.Size = new Size(258, 128);
            walkCostBox.TabIndex = 1;
            // 
            // lblWalkTotalAmount
            // 
            lblWalkTotalAmount.AutoSize = true;
            lblWalkTotalAmount.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWalkTotalAmount.ForeColor = Color.FromArgb(22, 163, 74);
            lblWalkTotalAmount.Location = new Point(8, 76);
            lblWalkTotalAmount.Name = "lblWalkTotalAmount";
            lblWalkTotalAmount.Size = new Size(78, 32);
            lblWalkTotalAmount.TabIndex = 2;
            lblWalkTotalAmount.Text = "₱0.00";
            // 
            // lblWalkScheduleSummary
            // 
            lblWalkScheduleSummary.AutoSize = true;
            lblWalkScheduleSummary.Font = new Font("Segoe UI", 8.5F);
            lblWalkScheduleSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblWalkScheduleSummary.Location = new Point(10, 40);
            lblWalkScheduleSummary.Name = "lblWalkScheduleSummary";
            lblWalkScheduleSummary.Size = new Size(160, 15);
            lblWalkScheduleSummary.TabIndex = 1;
            lblWalkScheduleSummary.Text = "Select dates to calculate total";
            // 
            // lblWalkVehicleSummary
            // 
            lblWalkVehicleSummary.AutoSize = true;
            lblWalkVehicleSummary.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblWalkVehicleSummary.ForeColor = Color.FromArgb(30, 41, 59);
            lblWalkVehicleSummary.Location = new Point(10, 12);
            lblWalkVehicleSummary.Name = "lblWalkVehicleSummary";
            lblWalkVehicleSummary.Size = new Size(128, 15);
            lblWalkVehicleSummary.TabIndex = 0;
            lblWalkVehicleSummary.Text = "No vehicle selected yet";
            // 
            // lblWalkSummaryTitle
            // 
            lblWalkSummaryTitle.AutoSize = true;
            lblWalkSummaryTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblWalkSummaryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblWalkSummaryTitle.Location = new Point(16, 14);
            lblWalkSummaryTitle.Name = "lblWalkSummaryTitle";
            lblWalkSummaryTitle.Size = new Size(173, 21);
            lblWalkSummaryTitle.TabIndex = 0;
            lblWalkSummaryTitle.Text = "🚶 Walk-In Summary";
            // 
            // walkFormCard
            // 
            walkFormCard.AutoScroll = true;
            walkFormCard.BackColor = Color.White;
            walkFormCard.Controls.Add(lblWalkFeedback);
            walkFormCard.Controls.Add(btnWalkClear);
            walkFormCard.Controls.Add(btnWalkSubmit);
            walkFormCard.Controls.Add(txtWalkNotes);
            walkFormCard.Controls.Add(lblWalkNotes);
            walkFormCard.Controls.Add(lblWalkValidIdFile);
            walkFormCard.Controls.Add(btnWalkUploadValidId);
            walkFormCard.Controls.Add(lblWalkValidIdPhoto);
            walkFormCard.Controls.Add(lblWalkLicenseFile);
            walkFormCard.Controls.Add(btnWalkUploadLicense);
            walkFormCard.Controls.Add(lblWalkDriverLicense);
            walkFormCard.Controls.Add(cmbWalkPaymentMethod);
            walkFormCard.Controls.Add(lblWalkPaymentMethod);
            walkFormCard.Controls.Add(cmbWalkPickupLocation);
            walkFormCard.Controls.Add(lblWalkPickupLocation);
            walkFormCard.Controls.Add(btnWalkAddCar);
            walkFormCard.Controls.Add(numWalkDays);
            walkFormCard.Controls.Add(lblWalkDays);
            walkFormCard.Controls.Add(dtpWalkReturnDate);
            walkFormCard.Controls.Add(lblWalkReturnDate);
            walkFormCard.Controls.Add(dtpWalkPickupDate);
            walkFormCard.Controls.Add(lblWalkPickupDate);
            walkFormCard.Controls.Add(cmbWalkCar);
            walkFormCard.Controls.Add(btnWalkViewPhotos);
            walkFormCard.Controls.Add(lblWalkCar);
            walkFormCard.Controls.Add(txtWalkAddress);
            walkFormCard.Controls.Add(lblWalkAddress);
            walkFormCard.Controls.Add(cmbWalkIdType);
            walkFormCard.Controls.Add(lblWalkIdType);
            walkFormCard.Controls.Add(txtWalkEmail);
            walkFormCard.Controls.Add(lblWalkEmail);
            walkFormCard.Controls.Add(txtWalkPhone);
            walkFormCard.Controls.Add(lblWalkPhone);
            walkFormCard.Controls.Add(txtWalkCustName);
            walkFormCard.Controls.Add(lblWalkCustName);
            walkFormCard.Controls.Add(lblWalkFormSub);
            walkFormCard.Controls.Add(lblWalkFormTitle);
            walkFormCard.Controls.Add(btnWalkHistory);
            walkFormCard.Dock = DockStyle.Fill;
            walkFormCard.Location = new Point(308, 0);
            walkFormCard.Margin = new Padding(0);
            walkFormCard.Name = "walkFormCard";
            walkFormCard.Padding = new Padding(18);
            walkFormCard.Size = new Size(549, 634);
            walkFormCard.TabIndex = 0;
            // 
            // lblWalkFeedback
            // 
            lblWalkFeedback.Font = new Font("Segoe UI", 8.5F);
            lblWalkFeedback.ForeColor = Color.FromArgb(100, 116, 139);
            lblWalkFeedback.Location = new Point(18, 598);
            lblWalkFeedback.Name = "lblWalkFeedback";
            lblWalkFeedback.Size = new Size(478, 32);
            lblWalkFeedback.TabIndex = 29;
            lblWalkFeedback.Text = "Fill out the walk-in form and click Confirm & Release Vehicle.";
            // 
            // btnWalkClear
            // 
            btnWalkClear.BackColor = Color.FromArgb(226, 232, 240);
            btnWalkClear.Cursor = Cursors.Hand;
            btnWalkClear.FlatAppearance.BorderSize = 0;
            btnWalkClear.FlatStyle = FlatStyle.Flat;
            btnWalkClear.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnWalkClear.ForeColor = Color.FromArgb(51, 65, 85);
            btnWalkClear.Location = new Point(350, 550);
            btnWalkClear.Name = "btnWalkClear";
            btnWalkClear.Size = new Size(146, 40);
            btnWalkClear.TabIndex = 28;
            btnWalkClear.Text = "Clear Form";
            btnWalkClear.UseVisualStyleBackColor = false;
            btnWalkClear.Click += btnWalkClear_Click;
            // 
            // btnWalkSubmit
            // 
            btnWalkSubmit.BackColor = Color.FromArgb(5, 150, 105);
            btnWalkSubmit.Cursor = Cursors.Hand;
            btnWalkSubmit.FlatAppearance.BorderSize = 0;
            btnWalkSubmit.FlatStyle = FlatStyle.Flat;
            btnWalkSubmit.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnWalkSubmit.ForeColor = Color.White;
            btnWalkSubmit.Location = new Point(18, 550);
            btnWalkSubmit.Name = "btnWalkSubmit";
            btnWalkSubmit.Size = new Size(320, 40);
            btnWalkSubmit.TabIndex = 27;
            btnWalkSubmit.Text = "✔ Confirm & Release Vehicle";
            btnWalkSubmit.UseVisualStyleBackColor = false;
            btnWalkSubmit.Click += btnWalkSubmit_Click;
            // 
            // txtWalkNotes
            // 
            txtWalkNotes.Font = new Font("Segoe UI", 9.5F);
            txtWalkNotes.Location = new Point(18, 496);
            txtWalkNotes.Multiline = true;
            txtWalkNotes.Name = "txtWalkNotes";
            txtWalkNotes.PlaceholderText = "Optional: fuel level note, child seat, additional driver...";
            txtWalkNotes.Size = new Size(478, 44);
            txtWalkNotes.TabIndex = 25;
            // 
            // lblWalkNotes
            // 
            lblWalkNotes.AutoSize = true;
            lblWalkNotes.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkNotes.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkNotes.Location = new Point(18, 478);
            lblWalkNotes.Name = "lblWalkNotes";
            lblWalkNotes.Size = new Size(189, 15);
            lblWalkNotes.TabIndex = 24;
            lblWalkNotes.Text = "Special Request / Notes (Optional)";
            // 
            // lblWalkValidIdFile
            // 
            lblWalkValidIdFile.AutoEllipsis = true;
            lblWalkValidIdFile.Font = new Font("Segoe UI", 8.5F);
            lblWalkValidIdFile.ForeColor = Color.FromArgb(100, 116, 139);
            lblWalkValidIdFile.Location = new Point(388, 446);
            lblWalkValidIdFile.Name = "lblWalkValidIdFile";
            lblWalkValidIdFile.Size = new Size(108, 18);
            lblWalkValidIdFile.TabIndex = 35;
            lblWalkValidIdFile.Text = "No file chosen";
            // 
            // btnWalkUploadValidId
            // 
            btnWalkUploadValidId.BackColor = Color.FromArgb(241, 245, 249);
            btnWalkUploadValidId.Cursor = Cursors.Hand;
            btnWalkUploadValidId.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnWalkUploadValidId.FlatStyle = FlatStyle.Flat;
            btnWalkUploadValidId.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnWalkUploadValidId.ForeColor = Color.FromArgb(30, 41, 59);
            btnWalkUploadValidId.Location = new Point(264, 440);
            btnWalkUploadValidId.Name = "btnWalkUploadValidId";
            btnWalkUploadValidId.Size = new Size(118, 28);
            btnWalkUploadValidId.TabIndex = 34;
            btnWalkUploadValidId.Text = "🪪 Upload ID";
            btnWalkUploadValidId.UseVisualStyleBackColor = false;
            btnWalkUploadValidId.Click += btnWalkUploadValidId_Click;
            // 
            // lblWalkValidIdPhoto
            // 
            lblWalkValidIdPhoto.AutoSize = true;
            lblWalkValidIdPhoto.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkValidIdPhoto.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkValidIdPhoto.Location = new Point(264, 422);
            lblWalkValidIdPhoto.Name = "lblWalkValidIdPhoto";
            lblWalkValidIdPhoto.Size = new Size(118, 15);
            lblWalkValidIdPhoto.TabIndex = 33;
            lblWalkValidIdPhoto.Text = "Any Valid ID Photo *";
            // 
            // lblWalkLicenseFile
            // 
            lblWalkLicenseFile.AutoEllipsis = true;
            lblWalkLicenseFile.Font = new Font("Segoe UI", 8.5F);
            lblWalkLicenseFile.ForeColor = Color.FromArgb(100, 116, 139);
            lblWalkLicenseFile.Location = new Point(142, 446);
            lblWalkLicenseFile.Name = "lblWalkLicenseFile";
            lblWalkLicenseFile.Size = new Size(108, 18);
            lblWalkLicenseFile.TabIndex = 32;
            lblWalkLicenseFile.Text = "No file chosen";
            // 
            // btnWalkUploadLicense
            // 
            btnWalkUploadLicense.BackColor = Color.FromArgb(241, 245, 249);
            btnWalkUploadLicense.Cursor = Cursors.Hand;
            btnWalkUploadLicense.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnWalkUploadLicense.FlatStyle = FlatStyle.Flat;
            btnWalkUploadLicense.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnWalkUploadLicense.ForeColor = Color.FromArgb(30, 41, 59);
            btnWalkUploadLicense.Location = new Point(18, 440);
            btnWalkUploadLicense.Name = "btnWalkUploadLicense";
            btnWalkUploadLicense.Size = new Size(118, 28);
            btnWalkUploadLicense.TabIndex = 31;
            btnWalkUploadLicense.Text = "🪪 Upload License";
            btnWalkUploadLicense.UseVisualStyleBackColor = false;
            btnWalkUploadLicense.Click += btnWalkUploadLicense_Click;
            // 
            // lblWalkDriverLicense
            // 
            lblWalkDriverLicense.AutoSize = true;
            lblWalkDriverLicense.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkDriverLicense.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkDriverLicense.Location = new Point(18, 422);
            lblWalkDriverLicense.Name = "lblWalkDriverLicense";
            lblWalkDriverLicense.Size = new Size(134, 15);
            lblWalkDriverLicense.TabIndex = 30;
            lblWalkDriverLicense.Text = "Driver's License Photo *";
            // 
            // cmbWalkPaymentMethod
            // 
            cmbWalkPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWalkPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cmbWalkPaymentMethod.FormattingEnabled = true;
            cmbWalkPaymentMethod.Items.AddRange(new object[] { "Cash", "GCash", "Credit / Debit Card", "Bank Transfer" });
            cmbWalkPaymentMethod.Location = new Point(264, 389);
            cmbWalkPaymentMethod.Name = "cmbWalkPaymentMethod";
            cmbWalkPaymentMethod.Size = new Size(232, 25);
            cmbWalkPaymentMethod.TabIndex = 23;
            // 
            // lblWalkPaymentMethod
            // 
            lblWalkPaymentMethod.AutoSize = true;
            lblWalkPaymentMethod.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkPaymentMethod.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkPaymentMethod.Location = new Point(264, 371);
            lblWalkPaymentMethod.Name = "lblWalkPaymentMethod";
            lblWalkPaymentMethod.Size = new Size(107, 15);
            lblWalkPaymentMethod.TabIndex = 22;
            lblWalkPaymentMethod.Text = "Payment Method *";
            // 
            // cmbWalkPickupLocation
            // 
            cmbWalkPickupLocation.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWalkPickupLocation.Font = new Font("Segoe UI", 9.5F);
            cmbWalkPickupLocation.FormattingEnabled = true;
            cmbWalkPickupLocation.Items.AddRange(new object[] { "Walk-In (Main Office)", "Walk-In (Downtown Branch)", "Walk-In (Airport Counter)" });
            cmbWalkPickupLocation.Location = new Point(18, 389);
            cmbWalkPickupLocation.Name = "cmbWalkPickupLocation";
            cmbWalkPickupLocation.Size = new Size(232, 25);
            cmbWalkPickupLocation.TabIndex = 21;
            // 
            // lblWalkPickupLocation
            // 
            lblWalkPickupLocation.AutoSize = true;
            lblWalkPickupLocation.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkPickupLocation.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkPickupLocation.Location = new Point(18, 371);
            lblWalkPickupLocation.Name = "lblWalkPickupLocation";
            lblWalkPickupLocation.Size = new Size(97, 15);
            lblWalkPickupLocation.TabIndex = 20;
            lblWalkPickupLocation.Text = "Walk-In Branch *";
            // 
            // btnWalkAddCar
            // 
            btnWalkAddCar.BackColor = Color.FromArgb(37, 99, 235);
            btnWalkAddCar.Cursor = Cursors.Hand;
            btnWalkAddCar.FlatAppearance.BorderSize = 0;
            btnWalkAddCar.FlatStyle = FlatStyle.Flat;
            btnWalkAddCar.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnWalkAddCar.ForeColor = Color.White;
            btnWalkAddCar.Location = new Point(18, 326);
            btnWalkAddCar.Name = "btnWalkAddCar";
            btnWalkAddCar.Size = new Size(478, 34);
            btnWalkAddCar.TabIndex = 20;
            btnWalkAddCar.Text = "➕ Add Vehicle & Return Date to Walk-In List";
            btnWalkAddCar.UseVisualStyleBackColor = false;
            btnWalkAddCar.Click += btnWalkAddCar_Click;
            // 
            // numWalkDays
            // 
            numWalkDays.Font = new Font("Segoe UI", 9.5F);
            numWalkDays.Location = new Point(390, 293);
            numWalkDays.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numWalkDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numWalkDays.Name = "numWalkDays";
            numWalkDays.Size = new Size(106, 24);
            numWalkDays.TabIndex = 19;
            numWalkDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numWalkDays.ValueChanged += numWalkDays_ValueChanged;
            // 
            // lblWalkDays
            // 
            lblWalkDays.AutoSize = true;
            lblWalkDays.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkDays.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkDays.Location = new Point(390, 275);
            lblWalkDays.Name = "lblWalkDays";
            lblWalkDays.Size = new Size(41, 15);
            lblWalkDays.TabIndex = 18;
            lblWalkDays.Text = "Days *";
            // 
            // dtpWalkReturnDate
            // 
            dtpWalkReturnDate.Font = new Font("Segoe UI", 9.5F);
            dtpWalkReturnDate.Format = DateTimePickerFormat.Short;
            dtpWalkReturnDate.Location = new Point(204, 293);
            dtpWalkReturnDate.Name = "dtpWalkReturnDate";
            dtpWalkReturnDate.Size = new Size(172, 24);
            dtpWalkReturnDate.TabIndex = 17;
            dtpWalkReturnDate.ValueChanged += dtpWalkReturnDate_ValueChanged;
            // 
            // lblWalkReturnDate
            // 
            lblWalkReturnDate.AutoSize = true;
            lblWalkReturnDate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkReturnDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkReturnDate.Location = new Point(204, 275);
            lblWalkReturnDate.Name = "lblWalkReturnDate";
            lblWalkReturnDate.Size = new Size(78, 15);
            lblWalkReturnDate.TabIndex = 16;
            lblWalkReturnDate.Text = "Return Date *";
            // 
            // dtpWalkPickupDate
            // 
            dtpWalkPickupDate.Enabled = false;
            dtpWalkPickupDate.Font = new Font("Segoe UI", 9.5F);
            dtpWalkPickupDate.Format = DateTimePickerFormat.Short;
            dtpWalkPickupDate.Location = new Point(18, 293);
            dtpWalkPickupDate.Name = "dtpWalkPickupDate";
            dtpWalkPickupDate.Size = new Size(172, 24);
            dtpWalkPickupDate.TabIndex = 15;
            // 
            // lblWalkPickupDate
            // 
            lblWalkPickupDate.AutoSize = true;
            lblWalkPickupDate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkPickupDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkPickupDate.Location = new Point(18, 275);
            lblWalkPickupDate.Name = "lblWalkPickupDate";
            lblWalkPickupDate.Size = new Size(103, 15);
            lblWalkPickupDate.TabIndex = 14;
            lblWalkPickupDate.Text = "Start Date (Today)";
            // 
            // cmbWalkCar
            // 
            cmbWalkCar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWalkCar.Font = new Font("Segoe UI", 9.5F);
            cmbWalkCar.FormattingEnabled = true;
            cmbWalkCar.Location = new Point(18, 240);
            cmbWalkCar.Name = "cmbWalkCar";
            cmbWalkCar.Size = new Size(346, 25);
            cmbWalkCar.TabIndex = 13;
            cmbWalkCar.SelectedIndexChanged += cmbWalkCar_SelectedIndexChanged;
            // 
            // btnWalkViewPhotos
            // 
            btnWalkViewPhotos.BackColor = Color.FromArgb(5, 150, 105);
            btnWalkViewPhotos.Cursor = Cursors.Hand;
            btnWalkViewPhotos.FlatAppearance.BorderSize = 0;
            btnWalkViewPhotos.FlatStyle = FlatStyle.Flat;
            btnWalkViewPhotos.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnWalkViewPhotos.ForeColor = Color.White;
            btnWalkViewPhotos.Location = new Point(372, 239);
            btnWalkViewPhotos.Name = "btnWalkViewPhotos";
            btnWalkViewPhotos.Size = new Size(124, 26);
            btnWalkViewPhotos.TabIndex = 35;
            btnWalkViewPhotos.Text = "📷 View Photos";
            btnWalkViewPhotos.UseVisualStyleBackColor = false;
            btnWalkViewPhotos.Click += btnWalkViewPhotos_Click;
            // 
            // lblWalkCar
            // 
            lblWalkCar.AutoSize = true;
            lblWalkCar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkCar.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkCar.Location = new Point(18, 222);
            lblWalkCar.Name = "lblWalkCar";
            lblWalkCar.Size = new Size(174, 15);
            lblWalkCar.TabIndex = 12;
            lblWalkCar.Text = "Select Ready Available Vehicle *";
            // 
            // txtWalkAddress
            // 
            txtWalkAddress.Font = new Font("Segoe UI", 9.5F);
            txtWalkAddress.Location = new Point(18, 188);
            txtWalkAddress.Name = "txtWalkAddress";
            txtWalkAddress.PlaceholderText = "Street, Barangay, City / Province";
            txtWalkAddress.Size = new Size(478, 24);
            txtWalkAddress.TabIndex = 11;
            // 
            // lblWalkAddress
            // 
            lblWalkAddress.AutoSize = true;
            lblWalkAddress.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkAddress.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkAddress.Location = new Point(18, 170);
            lblWalkAddress.Name = "lblWalkAddress";
            lblWalkAddress.Size = new Size(103, 15);
            lblWalkAddress.TabIndex = 10;
            lblWalkAddress.Text = "Complete Address";
            // 
            // cmbWalkIdType
            // 
            cmbWalkIdType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWalkIdType.Font = new Font("Segoe UI", 9.5F);
            cmbWalkIdType.FormattingEnabled = true;
            cmbWalkIdType.Items.AddRange(new object[] { "Driver's License", "Passport", "National ID (PhilSys)", "UMID / SSS ID", "Postal ID", "Voter's ID", "PRC ID", "Senior Citizen / PWD ID" });
            cmbWalkIdType.Location = new Point(264, 136);
            cmbWalkIdType.Name = "cmbWalkIdType";
            cmbWalkIdType.Size = new Size(232, 25);
            cmbWalkIdType.TabIndex = 9;
            // 
            // lblWalkIdType
            // 
            lblWalkIdType.AutoSize = true;
            lblWalkIdType.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkIdType.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkIdType.Location = new Point(264, 118);
            lblWalkIdType.Name = "lblWalkIdType";
            lblWalkIdType.Size = new Size(85, 15);
            lblWalkIdType.TabIndex = 8;
            lblWalkIdType.Text = "Valid ID Type *";
            // 
            // txtWalkEmail
            // 
            txtWalkEmail.Font = new Font("Segoe UI", 9.5F);
            txtWalkEmail.Location = new Point(18, 136);
            txtWalkEmail.Name = "txtWalkEmail";
            txtWalkEmail.PlaceholderText = "e.g. juan@email.com";
            txtWalkEmail.Size = new Size(232, 24);
            txtWalkEmail.TabIndex = 7;
            // 
            // lblWalkEmail
            // 
            lblWalkEmail.AutoSize = true;
            lblWalkEmail.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkEmail.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkEmail.Location = new Point(18, 118);
            lblWalkEmail.Name = "lblWalkEmail";
            lblWalkEmail.Size = new Size(81, 15);
            lblWalkEmail.TabIndex = 6;
            lblWalkEmail.Text = "Email Address";
            // 
            // txtWalkPhone
            // 
            txtWalkPhone.Font = new Font("Segoe UI", 9.5F);
            txtWalkPhone.Location = new Point(264, 84);
            txtWalkPhone.Name = "txtWalkPhone";
            txtWalkPhone.PlaceholderText = "e.g. 0917-123-4567";
            txtWalkPhone.Size = new Size(232, 24);
            txtWalkPhone.TabIndex = 5;
            // 
            // lblWalkPhone
            // 
            lblWalkPhone.AutoSize = true;
            lblWalkPhone.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkPhone.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkPhone.Location = new Point(264, 66);
            lblWalkPhone.Name = "lblWalkPhone";
            lblWalkPhone.Size = new Size(103, 15);
            lblWalkPhone.TabIndex = 4;
            lblWalkPhone.Text = "Contact Number *";
            // 
            // txtWalkCustName
            // 
            txtWalkCustName.Font = new Font("Segoe UI", 9.5F);
            txtWalkCustName.Location = new Point(18, 84);
            txtWalkCustName.Name = "txtWalkCustName";
            txtWalkCustName.PlaceholderText = "e.g. Juan Dela Cruz";
            txtWalkCustName.Size = new Size(232, 24);
            txtWalkCustName.TabIndex = 3;
            // 
            // lblWalkCustName
            // 
            lblWalkCustName.AutoSize = true;
            lblWalkCustName.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblWalkCustName.ForeColor = Color.FromArgb(51, 65, 85);
            lblWalkCustName.Location = new Point(18, 66);
            lblWalkCustName.Name = "lblWalkCustName";
            lblWalkCustName.Size = new Size(69, 15);
            lblWalkCustName.TabIndex = 2;
            lblWalkCustName.Text = "Full Name *";
            // 
            // lblWalkFormSub
            // 
            lblWalkFormSub.AutoSize = true;
            lblWalkFormSub.Font = new Font("Segoe UI", 8.5F);
            lblWalkFormSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblWalkFormSub.Location = new Point(18, 39);
            lblWalkFormSub.Name = "lblWalkFormSub";
            lblWalkFormSub.Size = new Size(335, 15);
            lblWalkFormSub.TabIndex = 1;
            lblWalkFormSub.Text = "Fill in required (*) fields for immediate same-day vehicle rental";
            // 
            // lblWalkFormTitle
            // 
            lblWalkFormTitle.AutoSize = true;
            lblWalkFormTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblWalkFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblWalkFormTitle.Location = new Point(16, 14);
            lblWalkFormTitle.Name = "lblWalkFormTitle";
            lblWalkFormTitle.Size = new Size(288, 23);
            lblWalkFormTitle.TabIndex = 0;
            lblWalkFormTitle.Text = "🚶 Customer Walk-In Fill-Up Form";
            // 
            // btnWalkHistory
            // 
            btnWalkHistory.BackColor = Color.FromArgb(236, 253, 245);
            btnWalkHistory.Cursor = Cursors.Hand;
            btnWalkHistory.FlatAppearance.BorderColor = Color.FromArgb(16, 185, 129);
            btnWalkHistory.FlatStyle = FlatStyle.Flat;
            btnWalkHistory.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnWalkHistory.ForeColor = Color.FromArgb(5, 150, 105);
            btnWalkHistory.Location = new Point(350, 12);
            btnWalkHistory.Name = "btnWalkHistory";
            btnWalkHistory.Size = new Size(146, 30);
            btnWalkHistory.TabIndex = 34;
            btnWalkHistory.Text = "🕒 Fill from History";
            btnWalkHistory.UseVisualStyleBackColor = false;
            btnWalkHistory.Click += btnWalkHistory_Click;
            // 
            // panelFleet
            // 
            panelFleet.Controls.Add(gridFleet);
            panelFleet.Controls.Add(fleetHeaderPanel);
            panelFleet.Controls.Add(addCarBox);
            panelFleet.Dock = DockStyle.Fill;
            panelFleet.Location = new Point(20, 20);
            panelFleet.Name = "panelFleet";
            panelFleet.Size = new Size(857, 634);
            panelFleet.TabIndex = 1;
            panelFleet.Visible = false;
            // 
            // gridFleet
            // 
            gridFleet.AllowUserToAddRows = false;
            gridFleet.AllowUserToDeleteRows = false;
            gridFleet.AllowUserToResizeRows = false;
            gridFleet.BackgroundColor = Color.White;
            gridFleet.BorderStyle = BorderStyle.None;
            gridFleet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridFleet.Dock = DockStyle.Fill;
            gridFleet.Location = new Point(0, 60);
            gridFleet.Name = "gridFleet";
            gridFleet.ReadOnly = true;
            gridFleet.RowHeadersVisible = false;
            gridFleet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFleet.Size = new Size(547, 574);
            gridFleet.TabIndex = 1;
            // 
            // fleetHeaderPanel
            // 
            fleetHeaderPanel.BackColor = Color.White;
            fleetHeaderPanel.Controls.Add(cmbFleetFilter);
            fleetHeaderPanel.Controls.Add(txtFleetSearch);
            fleetHeaderPanel.Controls.Add(lblFleetTitle);
            fleetHeaderPanel.Dock = DockStyle.Top;
            fleetHeaderPanel.Location = new Point(0, 0);
            fleetHeaderPanel.Name = "fleetHeaderPanel";
            fleetHeaderPanel.Padding = new Padding(14);
            fleetHeaderPanel.Size = new Size(547, 60);
            fleetHeaderPanel.TabIndex = 0;
            // 
            // cmbFleetFilter
            // 
            cmbFleetFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbFleetFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFleetFilter.Font = new Font("Segoe UI", 9.5F);
            cmbFleetFilter.FormattingEnabled = true;
            cmbFleetFilter.Items.AddRange(new object[] { "All Categories", "Sedan", "SUV", "Luxury", "Sports", "Electric" });
            cmbFleetFilter.Location = new Point(377, 16);
            cmbFleetFilter.Name = "cmbFleetFilter";
            cmbFleetFilter.Size = new Size(150, 25);
            cmbFleetFilter.TabIndex = 2;
            cmbFleetFilter.SelectedIndexChanged += cmbFleetFilter_SelectedIndexChanged;
            // 
            // txtFleetSearch
            // 
            txtFleetSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtFleetSearch.Font = new Font("Segoe UI", 9.5F);
            txtFleetSearch.Location = new Point(177, 16);
            txtFleetSearch.Name = "txtFleetSearch";
            txtFleetSearch.PlaceholderText = "🔍 Search brand or model...";
            txtFleetSearch.Size = new Size(190, 24);
            txtFleetSearch.TabIndex = 1;
            txtFleetSearch.TextChanged += txtFleetSearch_TextChanged;
            // 
            // lblFleetTitle
            // 
            lblFleetTitle.AutoSize = true;
            lblFleetTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFleetTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblFleetTitle.Location = new Point(14, 18);
            lblFleetTitle.Name = "lblFleetTitle";
            lblFleetTitle.Size = new Size(153, 21);
            lblFleetTitle.TabIndex = 0;
            lblFleetTitle.Text = "🚘 Fleet Inventory";
            // 
            // addCarBox
            // 
            addCarBox.BackColor = Color.White;
            addCarBox.Controls.Add(btnRemoveCar);
            addCarBox.Controls.Add(btnAddCar);
            addCarBox.Controls.Add(lblAddRate);
            addCarBox.Controls.Add(numAddRate);
            addCarBox.Controls.Add(lblAddSeaters);
            addCarBox.Controls.Add(numAddSeaters);
            addCarBox.Controls.Add(txtAddPlate);
            addCarBox.Controls.Add(cmbAddCategory);
            addCarBox.Controls.Add(lblAddCustomCategory);
            addCarBox.Controls.Add(txtAddCustomCategory);
            addCarBox.Controls.Add(txtAddModel);
            addCarBox.Controls.Add(txtAddBrand);
            addCarBox.Controls.Add(lblAddCarTitle);
            addCarBox.Dock = DockStyle.Right;
            addCarBox.Location = new Point(547, 0);
            addCarBox.Margin = new Padding(12, 0, 0, 0);
            addCarBox.Name = "addCarBox";
            addCarBox.Padding = new Padding(16);
            addCarBox.Size = new Size(310, 634);
            addCarBox.TabIndex = 2;
            // 
            // btnAddCar
            // 
            btnAddCar.BackColor = Color.FromArgb(5, 150, 105);
            btnAddCar.Cursor = Cursors.Hand;
            btnAddCar.FlatAppearance.BorderSize = 0;
            btnAddCar.FlatStyle = FlatStyle.Flat;
            btnAddCar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnAddCar.ForeColor = Color.White;
            btnAddCar.Location = new Point(16, 468);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(275, 42);
            btnAddCar.TabIndex = 7;
            btnAddCar.Text = "➕ Register Vehicle";
            btnAddCar.UseVisualStyleBackColor = false;
            btnAddCar.Click += btnAddCar_Click;
            //
            // btnRemoveCar
            //
            btnRemoveCar.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoveCar.Cursor = Cursors.Hand;
            btnRemoveCar.FlatAppearance.BorderSize = 0;
            btnRemoveCar.FlatStyle = FlatStyle.Flat;
            btnRemoveCar.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnRemoveCar.ForeColor = Color.White;
            btnRemoveCar.Location = new Point(16, 562);
            btnRemoveCar.Name = "btnRemoveCar";
            btnRemoveCar.Size = new Size(275, 42);
            btnRemoveCar.TabIndex = 9;
            btnRemoveCar.Text = "Remove Selected Vehicle";
            btnRemoveCar.UseVisualStyleBackColor = false;
            btnRemoveCar.Click += btnRemoveCar_Click;
            //
            // lblAddRate
            // 
            lblAddRate.AutoSize = true;
            lblAddRate.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblAddRate.ForeColor = Color.FromArgb(51, 65, 85);
            lblAddRate.Location = new Point(155, 196);
            lblAddRate.Name = "lblAddRate";
            lblAddRate.Size = new Size(62, 15);
            lblAddRate.TabIndex = 8;
            lblAddRate.Text = "Rate / Day";
            // 
            // numAddRate
            // 
            numAddRate.DecimalPlaces = 2;
            numAddRate.Font = new Font("Segoe UI", 9.5F);
            numAddRate.Location = new Point(155, 214);
            numAddRate.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numAddRate.Name = "numAddRate";
            numAddRate.Size = new Size(136, 24);
            numAddRate.TabIndex = 6;
            numAddRate.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // lblAddSeaters
            // 
            lblAddSeaters.AutoSize = true;
            lblAddSeaters.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblAddSeaters.ForeColor = Color.FromArgb(51, 65, 85);
            lblAddSeaters.Location = new Point(16, 196);
            lblAddSeaters.Name = "lblAddSeaters";
            lblAddSeaters.Size = new Size(45, 15);
            lblAddSeaters.TabIndex = 9;
            lblAddSeaters.Text = "Seaters";
            // 
            // numAddSeaters
            // 
            numAddSeaters.Font = new Font("Segoe UI", 9.5F);
            numAddSeaters.Location = new Point(16, 214);
            numAddSeaters.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numAddSeaters.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAddSeaters.Name = "numAddSeaters";
            numAddSeaters.Size = new Size(125, 24);
            numAddSeaters.TabIndex = 5;
            numAddSeaters.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // txtAddPlate
            // 
            txtAddPlate.Font = new Font("Segoe UI", 9.5F);
            txtAddPlate.Location = new Point(16, 250);
            txtAddPlate.Name = "txtAddPlate";
            txtAddPlate.PlaceholderText = "Plate Number (e.g. XYZ-9988)";
            txtAddPlate.Size = new Size(275, 24);
            txtAddPlate.TabIndex = 4;
            // 
            // cmbAddCategory
            // 
            cmbAddCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAddCategory.Font = new Font("Segoe UI", 9.5F);
            cmbAddCategory.FormattingEnabled = true;
            cmbAddCategory.Items.AddRange(new object[] { "Sedan", "SUV", "Luxury", "Sports", "Electric", "Other" });
            cmbAddCategory.Location = new Point(16, 112);
            cmbAddCategory.Name = "cmbAddCategory";
            cmbAddCategory.Size = new Size(275, 25);
            cmbAddCategory.TabIndex = 3;
            cmbAddCategory.SelectedIndexChanged += cmbAddCategory_SelectedIndexChanged;
            // 
            // lblAddCustomCategory
            // 
            lblAddCustomCategory.AutoSize = true;
            lblAddCustomCategory.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            lblAddCustomCategory.ForeColor = Color.FromArgb(51, 65, 85);
            lblAddCustomCategory.Location = new Point(16, 144);
            lblAddCustomCategory.Name = "lblAddCustomCategory";
            lblAddCustomCategory.Size = new Size(106, 15);
            lblAddCustomCategory.TabIndex = 10;
            lblAddCustomCategory.Text = "Custom Category *";
            lblAddCustomCategory.Visible = false;
            // 
            // txtAddCustomCategory
            // 
            txtAddCustomCategory.Font = new Font("Segoe UI", 9.5F);
            txtAddCustomCategory.Location = new Point(16, 162);
            txtAddCustomCategory.Name = "txtAddCustomCategory";
            txtAddCustomCategory.PlaceholderText = "Enter new category...";
            txtAddCustomCategory.Size = new Size(275, 24);
            txtAddCustomCategory.TabIndex = 8;
            txtAddCustomCategory.Visible = false;
            // 
            // txtAddModel
            // 
            txtAddModel.Font = new Font("Segoe UI", 9.5F);
            txtAddModel.Location = new Point(16, 78);
            txtAddModel.Name = "txtAddModel";
            txtAddModel.PlaceholderText = "Model (e.g. RAV4)";
            txtAddModel.Size = new Size(275, 24);
            txtAddModel.TabIndex = 2;
            // 
            // txtAddBrand
            // 
            txtAddBrand.Font = new Font("Segoe UI", 9.5F);
            txtAddBrand.Location = new Point(16, 44);
            txtAddBrand.Name = "txtAddBrand";
            txtAddBrand.PlaceholderText = "Brand (e.g. Toyota)";
            txtAddBrand.Size = new Size(275, 24);
            txtAddBrand.TabIndex = 1;
            // 
            // lblAddCarTitle
            // 
            lblAddCarTitle.AutoSize = true;
            lblAddCarTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAddCarTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblAddCarTitle.Location = new Point(14, 14);
            lblAddCarTitle.Name = "lblAddCarTitle";
            lblAddCarTitle.Size = new Size(182, 20);
            lblAddCarTitle.TabIndex = 0;
            lblAddCarTitle.Text = "➕ Register New Vehicle";
            // 
            // panelRentals
            // 
            panelRentals.Controls.Add(gridRentals);
            panelRentals.Controls.Add(rentalsActionPanel);
            panelRentals.Controls.Add(rentalsHeaderPanel);
            panelRentals.Dock = DockStyle.Fill;
            panelRentals.Location = new Point(20, 20);
            panelRentals.Name = "panelRentals";
            panelRentals.Size = new Size(857, 634);
            panelRentals.TabIndex = 2;
            panelRentals.Visible = false;
            // 
            // gridRentals
            // 
            gridRentals.AllowUserToAddRows = false;
            gridRentals.AllowUserToDeleteRows = false;
            gridRentals.AllowUserToResizeRows = false;
            gridRentals.BackgroundColor = Color.White;
            gridRentals.BorderStyle = BorderStyle.None;
            gridRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRentals.Dock = DockStyle.Fill;
            gridRentals.Location = new Point(0, 56);
            gridRentals.MultiSelect = true;
            gridRentals.Name = "gridRentals";
            gridRentals.ReadOnly = false;
            gridRentals.RowHeadersVisible = false;
            gridRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRentals.Size = new Size(857, 514);
            gridRentals.TabIndex = 1;
            gridRentals.CellDoubleClick += gridRentals_CellDoubleClick;
            // 
            // rentalsActionPanel
            // 
            rentalsActionPanel.BackColor = Color.White;
            rentalsActionPanel.Controls.Add(btnReschedulePickup);
            rentalsActionPanel.Controls.Add(btnChangeReservedCar);
            rentalsActionPanel.Controls.Add(btnCancelReservation);
            rentalsActionPanel.Controls.Add(btnActivatePickup);
            rentalsActionPanel.Controls.Add(btnReturnCar);
            rentalsActionPanel.Controls.Add(lblRentalsNotice);
            rentalsActionPanel.Dock = DockStyle.Bottom;
            rentalsActionPanel.Location = new Point(0, 494);
            rentalsActionPanel.Name = "rentalsActionPanel";
            rentalsActionPanel.Padding = new Padding(14);
            rentalsActionPanel.Size = new Size(857, 140);
            rentalsActionPanel.TabIndex = 2;
            // 
            // btnReschedulePickup
            // 
            btnReschedulePickup.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnReschedulePickup.BackColor = Color.FromArgb(13, 148, 136);
            btnReschedulePickup.Cursor = Cursors.Hand;
            btnReschedulePickup.FlatAppearance.BorderSize = 0;
            btnReschedulePickup.FlatStyle = FlatStyle.Flat;
            btnReschedulePickup.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnReschedulePickup.ForeColor = Color.White;
            btnReschedulePickup.Location = new Point(14, 50);
            btnReschedulePickup.Name = "btnReschedulePickup";
            btnReschedulePickup.Size = new Size(168, 40);
            btnReschedulePickup.TabIndex = 3;
            btnReschedulePickup.Text = "📅 Reschedule Pick-up";
            btnReschedulePickup.UseVisualStyleBackColor = false;
            btnReschedulePickup.Click += btnReschedulePickup_Click;
            //
            // btnChangeReservedCar
            //
            btnChangeReservedCar.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnChangeReservedCar.BackColor = Color.FromArgb(37, 99, 235);
            btnChangeReservedCar.Cursor = Cursors.Hand;
            btnChangeReservedCar.FlatAppearance.BorderSize = 0;
            btnChangeReservedCar.FlatStyle = FlatStyle.Flat;
            btnChangeReservedCar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnChangeReservedCar.ForeColor = Color.White;
            btnChangeReservedCar.Location = new Point(190, 50);
            btnChangeReservedCar.Name = "btnChangeReservedCar";
            btnChangeReservedCar.Size = new Size(176, 40);
            btnChangeReservedCar.TabIndex = 4;
            btnChangeReservedCar.Text = "🚘 Change Reserved Car";
            btnChangeReservedCar.UseVisualStyleBackColor = false;
            btnChangeReservedCar.Click += btnChangeReservedCar_Click;
            //
            // btnCancelReservation
            //
            btnCancelReservation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnCancelReservation.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelReservation.Cursor = Cursors.Hand;
            btnCancelReservation.FlatAppearance.BorderSize = 0;
            btnCancelReservation.FlatStyle = FlatStyle.Flat;
            btnCancelReservation.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnCancelReservation.ForeColor = Color.White;
            btnCancelReservation.Location = new Point(14, 96);
            btnCancelReservation.Name = "btnCancelReservation";
            btnCancelReservation.Size = new Size(190, 34);
            btnCancelReservation.TabIndex = 5;
            btnCancelReservation.Text = "Cancel Reservation";
            btnCancelReservation.UseVisualStyleBackColor = false;
            btnCancelReservation.Click += btnCancelReservation_Click;
            //
            // btnActivatePickup
            // 
            btnActivatePickup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnActivatePickup.BackColor = Color.FromArgb(37, 99, 235);
            btnActivatePickup.Cursor = Cursors.Hand;
            btnActivatePickup.FlatAppearance.BorderSize = 0;
            btnActivatePickup.FlatStyle = FlatStyle.Flat;
            btnActivatePickup.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnActivatePickup.ForeColor = Color.White;
            btnActivatePickup.Location = new Point(374, 50);
            btnActivatePickup.Name = "btnActivatePickup";
            btnActivatePickup.Size = new Size(248, 40);
            btnActivatePickup.TabIndex = 2;
            btnActivatePickup.Text = "✅ Confirm Pickup / Activate";
            btnActivatePickup.UseVisualStyleBackColor = false;
            btnActivatePickup.Click += btnActivatePickup_Click;
            // 
            // btnReturnCar
            // 
            btnReturnCar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReturnCar.BackColor = Color.FromArgb(217, 119, 6);
            btnReturnCar.Cursor = Cursors.Hand;
            btnReturnCar.FlatAppearance.BorderSize = 0;
            btnReturnCar.FlatStyle = FlatStyle.Flat;
            btnReturnCar.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnReturnCar.ForeColor = Color.White;
            btnReturnCar.Location = new Point(630, 50);
            btnReturnCar.Name = "btnReturnCar";
            btnReturnCar.Size = new Size(210, 40);
            btnReturnCar.TabIndex = 1;
            btnReturnCar.Text = "🔑 Process Return / Check-In";
            btnReturnCar.UseVisualStyleBackColor = false;
            btnReturnCar.Click += btnReturnCar_Click;
            // 
            // lblRentalsNotice
            // 
            lblRentalsNotice.AutoSize = true;
            lblRentalsNotice.Font = new Font("Segoe UI", 9F);
            lblRentalsNotice.ForeColor = Color.FromArgb(100, 116, 139);
            lblRentalsNotice.Location = new Point(14, 16);
            lblRentalsNotice.MaximumSize = new Size(820, 0);
            lblRentalsNotice.Name = "lblRentalsNotice";
            lblRentalsNotice.Size = new Size(700, 15);
            lblRentalsNotice.TabIndex = 0;
            lblRentalsNotice.Text = "💡 Check rows to select. Pick-up reschedule is blocked if the same car already has another client's overlapping dates.";
            // 
            // rentalsHeaderPanel
            // 
            rentalsHeaderPanel.BackColor = Color.White;
            rentalsHeaderPanel.Controls.Add(btnApplyPenalty);
            rentalsHeaderPanel.Controls.Add(numPenaltyRate);
            rentalsHeaderPanel.Controls.Add(lblPenaltyRate);
            rentalsHeaderPanel.Controls.Add(btnViewRentalIds);
            rentalsHeaderPanel.Controls.Add(lblRentalsTitle);
            rentalsHeaderPanel.Dock = DockStyle.Top;
            rentalsHeaderPanel.Location = new Point(0, 0);
            rentalsHeaderPanel.Name = "rentalsHeaderPanel";
            rentalsHeaderPanel.Padding = new Padding(14);
            rentalsHeaderPanel.Size = new Size(857, 56);
            rentalsHeaderPanel.TabIndex = 0;
            // 
            // btnApplyPenalty
            // 
            btnApplyPenalty.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnApplyPenalty.BackColor = Color.FromArgb(220, 38, 38);
            btnApplyPenalty.Cursor = Cursors.Hand;
            btnApplyPenalty.FlatAppearance.BorderSize = 0;
            btnApplyPenalty.FlatStyle = FlatStyle.Flat;
            btnApplyPenalty.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnApplyPenalty.ForeColor = Color.White;
            btnApplyPenalty.Location = new Point(502, 10);
            btnApplyPenalty.Name = "btnApplyPenalty";
            btnApplyPenalty.Size = new Size(156, 36);
            btnApplyPenalty.TabIndex = 4;
            btnApplyPenalty.Text = "⏱ Apply Hourly Rate";
            btnApplyPenalty.UseVisualStyleBackColor = false;
            btnApplyPenalty.Click += btnApplyPenalty_Click;
            // 
            // numPenaltyRate
            // 
            numPenaltyRate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numPenaltyRate.DecimalPlaces = 2;
            numPenaltyRate.Font = new Font("Segoe UI", 9.5F);
            numPenaltyRate.Increment = new decimal(new int[] { 25, 0, 0, 0 });
            numPenaltyRate.Location = new Point(400, 15);
            numPenaltyRate.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            numPenaltyRate.Name = "numPenaltyRate";
            numPenaltyRate.Size = new Size(94, 24);
            numPenaltyRate.TabIndex = 3;
            numPenaltyRate.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblPenaltyRate
            // 
            lblPenaltyRate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPenaltyRate.AutoSize = true;
            lblPenaltyRate.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPenaltyRate.ForeColor = Color.FromArgb(51, 65, 85);
            lblPenaltyRate.Location = new Point(294, 19);
            lblPenaltyRate.Name = "lblPenaltyRate";
            lblPenaltyRate.Size = new Size(100, 15);
            lblPenaltyRate.TabIndex = 2;
            lblPenaltyRate.Text = "Penalty/Hr (₱):";
            // 
            // btnViewRentalIds
            // 
            btnViewRentalIds.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewRentalIds.BackColor = Color.FromArgb(24, 30, 38);
            btnViewRentalIds.Cursor = Cursors.Hand;
            btnViewRentalIds.FlatAppearance.BorderSize = 0;
            btnViewRentalIds.FlatStyle = FlatStyle.Flat;
            btnViewRentalIds.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnViewRentalIds.ForeColor = Color.FromArgb(167, 243, 208);
            btnViewRentalIds.Location = new Point(668, 10);
            btnViewRentalIds.Name = "btnViewRentalIds";
            btnViewRentalIds.Size = new Size(172, 36);
            btnViewRentalIds.TabIndex = 1;
            btnViewRentalIds.Text = "🪪 View Customer IDs";
            btnViewRentalIds.UseVisualStyleBackColor = false;
            btnViewRentalIds.Click += btnViewRentalIds_Click;
            // 
            // lblRentalsTitle
            // 
            lblRentalsTitle.AutoSize = true;
            lblRentalsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRentalsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRentalsTitle.Location = new Point(14, 16);
            lblRentalsTitle.Name = "lblRentalsTitle";
            lblRentalsTitle.Size = new Size(261, 21);
            lblRentalsTitle.TabIndex = 0;
            lblRentalsTitle.Text = "📋 Active & Recent Rentals Ledger";
            // 
            // panelDatabase
            // 
            panelDatabase.Controls.Add(dbCard);
            panelDatabase.Dock = DockStyle.Fill;
            panelDatabase.Location = new Point(20, 20);
            panelDatabase.Name = "panelDatabase";
            panelDatabase.Size = new Size(857, 634);
            panelDatabase.TabIndex = 3;
            panelDatabase.Visible = false;
            // 
            // dbCard
            // 
            dbCard.BackColor = Color.Transparent;
            dbCard.Controls.Add(dbLogPanel);
            dbCard.Controls.Add(dbSettingsPanel);
            dbCard.Dock = DockStyle.Fill;
            dbCard.Location = new Point(0, 0);
            dbCard.Name = "dbCard";
            dbCard.Size = new Size(857, 634);
            dbCard.TabIndex = 0;
            // 
            // dbLogPanel
            // 
            dbLogPanel.BackColor = Color.FromArgb(18, 22, 28);
            dbLogPanel.Controls.Add(txtDbLog);
            dbLogPanel.Controls.Add(lblLogTitle);
            dbLogPanel.Dock = DockStyle.Fill;
            dbLogPanel.Location = new Point(360, 0);
            dbLogPanel.Margin = new Padding(14, 0, 0, 0);
            dbLogPanel.Name = "dbLogPanel";
            dbLogPanel.Padding = new Padding(16);
            dbLogPanel.Size = new Size(497, 634);
            dbLogPanel.TabIndex = 1;
            // 
            // txtDbLog
            // 
            txtDbLog.BackColor = Color.FromArgb(14, 18, 24);
            txtDbLog.BorderStyle = BorderStyle.None;
            txtDbLog.Dock = DockStyle.Fill;
            txtDbLog.Font = new Font("Consolas", 9.5F);
            txtDbLog.ForeColor = Color.FromArgb(226, 232, 240);
            txtDbLog.Location = new Point(16, 48);
            txtDbLog.Multiline = true;
            txtDbLog.Name = "txtDbLog";
            txtDbLog.ReadOnly = true;
            txtDbLog.ScrollBars = ScrollBars.Vertical;
            txtDbLog.Size = new Size(465, 570);
            txtDbLog.TabIndex = 5;
            // 
            // lblLogTitle
            // 
            lblLogTitle.Dock = DockStyle.Top;
            lblLogTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblLogTitle.ForeColor = Color.FromArgb(110, 231, 183);
            lblLogTitle.Location = new Point(16, 16);
            lblLogTitle.Name = "lblLogTitle";
            lblLogTitle.Size = new Size(465, 32);
            lblLogTitle.TabIndex = 0;
            lblLogTitle.Text = "🖥️ Live SQL Diagnostic Console & Output";
            // 
            // dbSettingsPanel
            // 
            dbSettingsPanel.BackColor = Color.White;
            dbSettingsPanel.Controls.Add(btnGenerateSql);
            dbSettingsPanel.Controls.Add(btnTestDbInDash);
            dbSettingsPanel.Controls.Add(txtConnString);
            dbSettingsPanel.Controls.Add(lblDbSub);
            dbSettingsPanel.Controls.Add(lblDbTitle);
            dbSettingsPanel.Dock = DockStyle.Left;
            dbSettingsPanel.Location = new Point(0, 0);
            dbSettingsPanel.Name = "dbSettingsPanel";
            dbSettingsPanel.Padding = new Padding(20);
            dbSettingsPanel.Size = new Size(360, 634);
            dbSettingsPanel.TabIndex = 0;
            // 
            // btnGenerateSql
            // 
            btnGenerateSql.BackColor = Color.FromArgb(28, 35, 46);
            btnGenerateSql.Cursor = Cursors.Hand;
            btnGenerateSql.FlatAppearance.BorderSize = 0;
            btnGenerateSql.FlatStyle = FlatStyle.Flat;
            btnGenerateSql.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnGenerateSql.ForeColor = Color.White;
            btnGenerateSql.Location = new Point(18, 176);
            btnGenerateSql.Name = "btnGenerateSql";
            btnGenerateSql.Size = new Size(320, 38);
            btnGenerateSql.TabIndex = 4;
            btnGenerateSql.Text = "📋 Recommended Setup Script";
            btnGenerateSql.UseVisualStyleBackColor = false;
            btnGenerateSql.Click += btnGenerateSql_Click;
            // 
            // btnTestDbInDash
            // 
            btnTestDbInDash.BackColor = Color.FromArgb(5, 150, 105);
            btnTestDbInDash.Cursor = Cursors.Hand;
            btnTestDbInDash.FlatAppearance.BorderSize = 0;
            btnTestDbInDash.FlatStyle = FlatStyle.Flat;
            btnTestDbInDash.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnTestDbInDash.ForeColor = Color.White;
            btnTestDbInDash.Location = new Point(18, 128);
            btnTestDbInDash.Name = "btnTestDbInDash";
            btnTestDbInDash.Size = new Size(320, 38);
            btnTestDbInDash.TabIndex = 3;
            btnTestDbInDash.Text = "🔌 Test SQL Connection";
            btnTestDbInDash.UseVisualStyleBackColor = false;
            btnTestDbInDash.Click += btnTestDbInDash_Click;
            // 
            // txtConnString
            // 
            txtConnString.Font = new Font("Consolas", 9.5F);
            txtConnString.Location = new Point(18, 92);
            txtConnString.Name = "txtConnString";
            txtConnString.Size = new Size(320, 22);
            txtConnString.TabIndex = 2;
            // 
            // lblDbSub
            // 
            lblDbSub.Font = new Font("Segoe UI", 9F);
            lblDbSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblDbSub.Location = new Point(18, 48);
            lblDbSub.Name = "lblDbSub";
            lblDbSub.Size = new Size(320, 36);
            lblDbSub.TabIndex = 1;
            lblDbSub.Text = "Configure connection to your SQL Server instance (e.g. RIAMU\\SQLEXPRESS - CarRentalDB)";
            // 
            // lblDbTitle
            // 
            lblDbTitle.AutoSize = true;
            lblDbTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDbTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblDbTitle.Location = new Point(16, 18);
            lblDbTitle.Name = "lblDbTitle";
            lblDbTitle.Size = new Size(294, 25);
            lblDbTitle.TabIndex = 0;
            lblDbTitle.Text = "⚙️ SQL Server Database Settings";
            // 
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1127, 749);
            Controls.Add(mainContainerPanel);
            Controls.Add(topBarPanel);
            Controls.Add(sidebarPanel);
            MinimumSize = new Size(1000, 650);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "APEX MOTORS — Enterprise Fleet & Rental Management";
            sidebarPanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            brandPanel.PerformLayout();
            topBarPanel.ResumeLayout(false);
            topBarPanel.PerformLayout();
            mainContainerPanel.ResumeLayout(false);
            panelOverview.ResumeLayout(false);
            overviewFleetCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridOverviewFleet).EndInit();
            overviewStatsLayout.ResumeLayout(false);
            cardTotalCars.ResumeLayout(false);
            cardTotalCars.PerformLayout();
            cardAvailCars.ResumeLayout(false);
            cardAvailCars.PerformLayout();
            cardRentedCars.ResumeLayout(false);
            cardRentedCars.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            panelReservation.ResumeLayout(false);
            resSplitLayout.ResumeLayout(false);
            resSummaryCard.ResumeLayout(false);
            resSummaryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridResCart).EndInit();
            resCostBox.ResumeLayout(false);
            resCostBox.PerformLayout();
            resFormCard.ResumeLayout(false);
            resFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numResDays).EndInit();
            panelWalkIn.ResumeLayout(false);
            walkSplitLayout.ResumeLayout(false);
            walkSummaryCard.ResumeLayout(false);
            walkSummaryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridWalkCart).EndInit();
            walkInfoBox.ResumeLayout(false);
            walkInfoBox.PerformLayout();
            walkCostBox.ResumeLayout(false);
            walkCostBox.PerformLayout();
            walkFormCard.ResumeLayout(false);
            walkFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numWalkDays).EndInit();
            panelFleet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridFleet).EndInit();
            fleetHeaderPanel.ResumeLayout(false);
            fleetHeaderPanel.PerformLayout();
            addCarBox.ResumeLayout(false);
            addCarBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAddRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAddSeaters).EndInit();
            panelRentals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRentals).EndInit();
            rentalsActionPanel.ResumeLayout(false);
            rentalsActionPanel.PerformLayout();
            rentalsHeaderPanel.ResumeLayout(false);
            rentalsHeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPenaltyRate).EndInit();
            panelDatabase.ResumeLayout(false);
            dbCard.ResumeLayout(false);
            dbLogPanel.ResumeLayout(false);
            dbLogPanel.PerformLayout();
            dbSettingsPanel.ResumeLayout(false);
            dbSettingsPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel sidebarPanel;
        private Panel brandPanel;
        private Label lblLogo;
        private Label lblBrandSub;
        private Button btnNavOverview;
        private Button btnNavBooking;
        private Button btnNavWalkIn;
        private Button btnNavFleet;
        private Button btnNavRentals;
        private Button btnBack;
        private Panel topBarPanel;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblLiveClock;
        private Label lblStatusBadge;
        private Button btnNotifications;
        private Panel mainContainerPanel;
        private Panel panelOverview;
        private TableLayoutPanel overviewStatsLayout;
        private Panel cardTotalCars;
        private Label lblStatTotalTitle;
        private Label lblStatTotalVal;
        private Panel cardAvailCars;
        private Label lblStatAvailTitle;
        private Label lblStatAvailVal;
        private Panel cardRentedCars;
        private Label lblStatRentedTitle;
        private Label lblStatRentedVal;
        private Panel cardRevenue;
        private Label lblStatRevenueTitle;
        private Label lblStatRevenueVal;
        private Panel overviewFleetCard;
        private Label lblOverviewFleetTitle;
        private DataGridView gridOverviewFleet;
        private Panel panelFleet;
        private Panel fleetHeaderPanel;
        private Label lblFleetTitle;
        private TextBox txtFleetSearch;
        private ComboBox cmbFleetFilter;
        private DataGridView gridFleet;
        private Panel addCarBox;
        private Label lblAddCarTitle;
        private TextBox txtAddBrand;
        private TextBox txtAddModel;
        private ComboBox cmbAddCategory;
        private Label lblAddCustomCategory;
        private TextBox txtAddCustomCategory;
        private TextBox txtAddPlate;
        private NumericUpDown numAddRate;
        private Label lblAddRate;
        private NumericUpDown numAddSeaters;
        private Label lblAddSeaters;
        private Button btnAddCar;
        private Button btnRemoveCar;
        private Panel panelRentals;
        private Panel rentalsHeaderPanel;
        private Button btnApplyPenalty;
        private NumericUpDown numPenaltyRate;
        private Label lblPenaltyRate;
        private Button btnViewRentalIds;
        private Label lblRentalsTitle;
        private Button btnReschedulePickup;
        private Button btnChangeReservedCar;
        private Button btnCancelReservation;
        private Button btnActivatePickup;
        private Button btnReturnCar;
        private Panel rentalsActionPanel;
        private Label lblRentalsNotice;
        private DataGridView gridRentals;
        private Panel panelDatabase;
        private Panel dbCard;
        private Panel dbSettingsPanel;
        private Panel dbLogPanel;
        private Label lblLogTitle;
        private Label lblDbTitle;
        private Label lblDbSub;
        private TextBox txtConnString;
        private Button btnTestDbInDash;
        private Button btnGenerateSql;
        private TextBox txtDbLog;
        private Panel panelReservation;
        private TableLayoutPanel resSplitLayout;
        private Panel resFormCard;
        private Label lblResFormTitle;
        private Button btnResHistory;
        private Label lblResFormSub;
        private Label lblResCustName;
        private TextBox txtResCustName;
        private Label lblResPhone;
        private TextBox txtResPhone;
        private Label lblResEmail;
        private TextBox txtResEmail;
        private Label lblResIdType;
        private ComboBox cmbResIdType;
        private Label lblResAddress;
        private TextBox txtResAddress;
        private Label lblResCar;
        private ComboBox cmbResCar;
        private Button btnResViewPhotos;
        private Label lblResPickupDate;
        private AvailabilityDatePicker dtpResPickupDate;
        private Label lblResReturnDate;
        private AvailabilityDatePicker dtpResReturnDate;
        private Label lblResDays;
        private NumericUpDown numResDays;
        private Label lblResPickupLocation;
        private ComboBox cmbResPickupLocation;
        private Label lblResPaymentMethod;
        private ComboBox cmbResPaymentMethod;
        private Label lblResNotes;
        private TextBox txtResNotes;
        private Button btnResSubmit;
        private Button btnResClear;
        private Label lblResFeedback;
        private Panel resSummaryCard;
        private Label lblResSummaryTitle;
        private Panel resCostBox;
        private Label lblResVehicleSummary;
        private Label lblResScheduleSummary;
        private Label lblResTotalAmount;
        private Label lblResCartTitle;
        private DataGridView gridResCart;
        private Button btnResRemoveCar;
        private Button btnResAddCar;
        private Label lblResDriverLicense;
        private Button btnResUploadLicense;
        private Label lblResLicenseFile;
        private Label lblResValidIdPhoto;
        private Button btnResUploadValidId;
        private Label lblResValidIdFile;
        private Panel panelWalkIn;
        private TableLayoutPanel walkSplitLayout;
        private Panel walkFormCard;
        private Label lblWalkFormTitle;
        private Button btnWalkHistory;
        private Label lblWalkFormSub;
        private Label lblWalkCustName;
        private TextBox txtWalkCustName;
        private Label lblWalkPhone;
        private TextBox txtWalkPhone;
        private Label lblWalkEmail;
        private TextBox txtWalkEmail;
        private Label lblWalkIdType;
        private ComboBox cmbWalkIdType;
        private Label lblWalkAddress;
        private TextBox txtWalkAddress;
        private Label lblWalkCar;
        private ComboBox cmbWalkCar;
        private Button btnWalkViewPhotos;
        private Label lblWalkPickupDate;
        private AvailabilityDatePicker dtpWalkPickupDate;
        private Label lblWalkReturnDate;
        private AvailabilityDatePicker dtpWalkReturnDate;
        private Label lblWalkDays;
        private NumericUpDown numWalkDays;
        private Label lblWalkPickupLocation;
        private ComboBox cmbWalkPickupLocation;
        private Label lblWalkPaymentMethod;
        private ComboBox cmbWalkPaymentMethod;
        private Label lblWalkNotes;
        private TextBox txtWalkNotes;
        private Button btnWalkSubmit;
        private Button btnWalkClear;
        private Label lblWalkFeedback;
        private Panel walkSummaryCard;
        private Label lblWalkSummaryTitle;
        private Panel walkCostBox;
        private Label lblWalkVehicleSummary;
        private Label lblWalkScheduleSummary;
        private Label lblWalkTotalAmount;
        private Panel walkInfoBox;
        private Label lblWalkInfoTitle;
        private Label lblWalkInfoBody;
        private Label lblWalkCartTitle;
        private DataGridView gridWalkCart;
        private Button btnWalkRemoveCar;
        private Button btnWalkAddCar;
        private Label lblWalkDriverLicense;
        private Button btnWalkUploadLicense;
        private Label lblWalkLicenseFile;
        private Label lblWalkValidIdPhoto;
        private Button btnWalkUploadValidId;
        private Label lblWalkValidIdFile;
    }
}
