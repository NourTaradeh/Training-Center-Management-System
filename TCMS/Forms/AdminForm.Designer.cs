namespace TCMS.Forms
{
    partial class AdminForm
    {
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblCenterName = new Label();
            lblRole = new Label();
            btnLogout = new Button();
            tabAdmin = new TabControl();
            tabSecretaries = new TabPage();
            dgvSecretaries = new DataGridView();
            btnUpdateSecretary = new Button();
            btnAddSecretary = new Button();
            txtSecPassword = new TextBox();
            txtSecUsername = new TextBox();
            txtSecAddress = new TextBox();
            txtSecName = new TextBox();
            lblSecPassword = new Label();
            lblSecUsername = new Label();
            lblSecAddress = new Label();
            lblSecName = new Label();
            tabTrainers = new TabPage();
            dgvTrainerCourses = new DataGridView();
            dgvTrainers = new DataGridView();
            btnSearchTrainer = new Button();
            btnDeleteTrainer = new Button();
            btnUpdateTrainer = new Button();
            btnAddTrainer = new Button();
            txtTrainerSearch = new TextBox();
            txtTrSalary = new TextBox();
            txtTrAddress = new TextBox();
            txtTrName = new TextBox();
            lblTrainerCourses = new Label();
            lblTrainerSearch = new Label();
            lblTrSalary = new Label();
            lblTrAddress = new Label();
            lblTrName = new Label();
            tabCourses = new TabPage();
            dgvCourses = new DataGridView();
            btnSearchCourse = new Button();
            btnDeleteCourse = new Button();
            btnUpdateCourse = new Button();
            btnAddCourse = new Button();
            cmbCrsTrainer = new ComboBox();
            txtCourseSearch = new TextBox();
            txtCrsFee = new TextBox();
            txtCrsDescription = new TextBox();
            txtCrsTitle = new TextBox();
            lblCourseSearch = new Label();
            lblCrsTrainer = new Label();
            lblCrsFee = new Label();
            lblCrsDescription = new Label();
            lblCrsTitle = new Label();
            tabReports = new TabPage();
            dgvReports = new DataGridView();
            lblReportTitle = new Label();
            btnTopCourse = new Button();
            btnPayPerCourse = new Button();
            btnRegPerCourse = new Button();
            pnlHeader.SuspendLayout();
            tabAdmin.SuspendLayout();
            tabSecretaries.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSecretaries).BeginInit();
            tabTrainers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrainerCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrainers).BeginInit();
            tabCourses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).BeginInit();
            tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(lblCenterName);
            pnlHeader.Controls.Add(lblRole);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(882, 70);
            pnlHeader.TabIndex = 3;
            // 
            // lblCenterName
            // 
            lblCenterName.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblCenterName.ForeColor = Color.White;
            lblCenterName.Location = new Point(10, 10);
            lblCenterName.Name = "lblCenterName";
            lblCenterName.Size = new Size(270, 50);
            lblCenterName.TabIndex = 0;
            lblCenterName.Text = "Training Center";
            lblCenterName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 11F);
            lblRole.ForeColor = Color.FromArgb(200, 213, 230);
            lblRole.Location = new Point(285, 13);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(200, 50);
            lblRole.TabIndex = 1;
            lblRole.Text = "Admin Panel";
            lblRole.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.FromArgb(31, 58, 95);
            btnLogout.Location = new Point(757, 17);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(110, 36);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tabSecretaries);
            tabAdmin.Controls.Add(tabTrainers);
            tabAdmin.Controls.Add(tabCourses);
            tabAdmin.Controls.Add(tabReports);
            tabAdmin.Location = new Point(10, 80);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(860, 540);
            tabAdmin.TabIndex = 0;
            // 
            // tabSecretaries
            // 
            tabSecretaries.BackColor = Color.White;
            tabSecretaries.Controls.Add(dgvSecretaries);
            tabSecretaries.Controls.Add(btnUpdateSecretary);
            tabSecretaries.Controls.Add(btnAddSecretary);
            tabSecretaries.Controls.Add(txtSecPassword);
            tabSecretaries.Controls.Add(txtSecUsername);
            tabSecretaries.Controls.Add(txtSecAddress);
            tabSecretaries.Controls.Add(txtSecName);
            tabSecretaries.Controls.Add(lblSecPassword);
            tabSecretaries.Controls.Add(lblSecUsername);
            tabSecretaries.Controls.Add(lblSecAddress);
            tabSecretaries.Controls.Add(lblSecName);
            tabSecretaries.Location = new Point(4, 29);
            tabSecretaries.Name = "tabSecretaries";
            tabSecretaries.Padding = new Padding(3);
            tabSecretaries.Size = new Size(852, 507);
            tabSecretaries.TabIndex = 0;
            tabSecretaries.Text = "Secretaries";
            // 
            // dgvSecretaries
            // 
            dgvSecretaries.AllowUserToAddRows = false;
            dgvSecretaries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSecretaries.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvSecretaries.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSecretaries.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSecretaries.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSecretaries.EnableHeadersVisualStyles = false;
            dgvSecretaries.Location = new Point(310, 17);
            dgvSecretaries.MultiSelect = false;
            dgvSecretaries.Name = "dgvSecretaries";
            dgvSecretaries.ReadOnly = true;
            dgvSecretaries.RowHeadersVisible = false;
            dgvSecretaries.RowHeadersWidth = 51;
            dgvSecretaries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSecretaries.Size = new Size(530, 460);
            dgvSecretaries.TabIndex = 10;
            dgvSecretaries.CellClick += dgvSecretaries_CellClick;
            // 
            // btnUpdateSecretary
            // 
            btnUpdateSecretary.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdateSecretary.FlatAppearance.BorderSize = 0;
            btnUpdateSecretary.FlatStyle = FlatStyle.Flat;
            btnUpdateSecretary.ForeColor = Color.White;
            btnUpdateSecretary.Location = new Point(160, 205);
            btnUpdateSecretary.Name = "btnUpdateSecretary";
            btnUpdateSecretary.Size = new Size(130, 35);
            btnUpdateSecretary.TabIndex = 9;
            btnUpdateSecretary.Text = "Update";
            btnUpdateSecretary.UseVisualStyleBackColor = false;
            btnUpdateSecretary.Click += btnUpdateSecretary_Click;
            // 
            // btnAddSecretary
            // 
            btnAddSecretary.BackColor = Color.FromArgb(31, 58, 95);
            btnAddSecretary.FlatAppearance.BorderSize = 0;
            btnAddSecretary.FlatStyle = FlatStyle.Flat;
            btnAddSecretary.ForeColor = Color.White;
            btnAddSecretary.Location = new Point(15, 205);
            btnAddSecretary.Name = "btnAddSecretary";
            btnAddSecretary.Size = new Size(130, 35);
            btnAddSecretary.TabIndex = 8;
            btnAddSecretary.Text = "Add";
            btnAddSecretary.UseVisualStyleBackColor = false;
            btnAddSecretary.Click += btnAddSecretary_Click;
            // 
            // txtSecPassword
            // 
            txtSecPassword.Location = new Point(110, 152);
            txtSecPassword.Name = "txtSecPassword";
            txtSecPassword.Size = new Size(180, 27);
            txtSecPassword.TabIndex = 7;
            // 
            // txtSecUsername
            // 
            txtSecUsername.Location = new Point(110, 107);
            txtSecUsername.Name = "txtSecUsername";
            txtSecUsername.Size = new Size(180, 27);
            txtSecUsername.TabIndex = 6;
            // 
            // txtSecAddress
            // 
            txtSecAddress.Location = new Point(110, 62);
            txtSecAddress.Name = "txtSecAddress";
            txtSecAddress.Size = new Size(180, 27);
            txtSecAddress.TabIndex = 5;
            // 
            // txtSecName
            // 
            txtSecName.Location = new Point(110, 17);
            txtSecName.Name = "txtSecName";
            txtSecName.Size = new Size(180, 27);
            txtSecName.TabIndex = 4;
            // 
            // lblSecPassword
            // 
            lblSecPassword.AutoSize = true;
            lblSecPassword.Location = new Point(15, 155);
            lblSecPassword.Name = "lblSecPassword";
            lblSecPassword.Size = new Size(70, 20);
            lblSecPassword.TabIndex = 3;
            lblSecPassword.Text = "Password";
            // 
            // lblSecUsername
            // 
            lblSecUsername.AutoSize = true;
            lblSecUsername.Location = new Point(15, 110);
            lblSecUsername.Name = "lblSecUsername";
            lblSecUsername.Size = new Size(75, 20);
            lblSecUsername.TabIndex = 2;
            lblSecUsername.Text = "Username";
            // 
            // lblSecAddress
            // 
            lblSecAddress.AutoSize = true;
            lblSecAddress.Location = new Point(15, 65);
            lblSecAddress.Name = "lblSecAddress";
            lblSecAddress.Size = new Size(62, 20);
            lblSecAddress.TabIndex = 1;
            lblSecAddress.Text = "Address";
            // 
            // lblSecName
            // 
            lblSecName.AutoSize = true;
            lblSecName.Location = new Point(15, 20);
            lblSecName.Name = "lblSecName";
            lblSecName.Size = new Size(49, 20);
            lblSecName.TabIndex = 0;
            lblSecName.Text = "Name";
            // 
            // tabTrainers
            // 
            tabTrainers.BackColor = Color.White;
            tabTrainers.Controls.Add(dgvTrainerCourses);
            tabTrainers.Controls.Add(dgvTrainers);
            tabTrainers.Controls.Add(btnSearchTrainer);
            tabTrainers.Controls.Add(btnDeleteTrainer);
            tabTrainers.Controls.Add(btnUpdateTrainer);
            tabTrainers.Controls.Add(btnAddTrainer);
            tabTrainers.Controls.Add(txtTrainerSearch);
            tabTrainers.Controls.Add(txtTrSalary);
            tabTrainers.Controls.Add(txtTrAddress);
            tabTrainers.Controls.Add(txtTrName);
            tabTrainers.Controls.Add(lblTrainerCourses);
            tabTrainers.Controls.Add(lblTrainerSearch);
            tabTrainers.Controls.Add(lblTrSalary);
            tabTrainers.Controls.Add(lblTrAddress);
            tabTrainers.Controls.Add(lblTrName);
            tabTrainers.Location = new Point(4, 29);
            tabTrainers.Name = "tabTrainers";
            tabTrainers.Padding = new Padding(3);
            tabTrainers.Size = new Size(852, 507);
            tabTrainers.TabIndex = 1;
            tabTrainers.Text = "Trainers";
            // 
            // dgvTrainerCourses
            // 
            dgvTrainerCourses.AllowUserToAddRows = false;
            dgvTrainerCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainerCourses.BackgroundColor = Color.White;
            dgvTrainerCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTrainerCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTrainerCourses.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTrainerCourses.EnableHeadersVisualStyles = false;
            dgvTrainerCourses.Location = new Point(310, 305);
            dgvTrainerCourses.Name = "dgvTrainerCourses";
            dgvTrainerCourses.ReadOnly = true;
            dgvTrainerCourses.RowHeadersVisible = false;
            dgvTrainerCourses.RowHeadersWidth = 51;
            dgvTrainerCourses.Size = new Size(530, 180);
            dgvTrainerCourses.TabIndex = 14;
            // 
            // dgvTrainers
            // 
            dgvTrainers.AllowUserToAddRows = false;
            dgvTrainers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainers.BackgroundColor = Color.White;
            dgvTrainers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTrainers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvTrainers.DefaultCellStyle = dataGridViewCellStyle4;
            dgvTrainers.EnableHeadersVisualStyles = false;
            dgvTrainers.Location = new Point(310, 55);
            dgvTrainers.MultiSelect = false;
            dgvTrainers.Name = "dgvTrainers";
            dgvTrainers.ReadOnly = true;
            dgvTrainers.RowHeadersVisible = false;
            dgvTrainers.RowHeadersWidth = 51;
            dgvTrainers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrainers.Size = new Size(530, 210);
            dgvTrainers.TabIndex = 13;
            dgvTrainers.CellClick += dgvTrainers_CellClick;
            // 
            // btnSearchTrainer
            // 
            btnSearchTrainer.BackColor = Color.FromArgb(31, 58, 95);
            btnSearchTrainer.FlatAppearance.BorderSize = 0;
            btnSearchTrainer.FlatStyle = FlatStyle.Flat;
            btnSearchTrainer.ForeColor = Color.White;
            btnSearchTrainer.Location = new Point(665, 14);
            btnSearchTrainer.Name = "btnSearchTrainer";
            btnSearchTrainer.Size = new Size(110, 32);
            btnSearchTrainer.TabIndex = 12;
            btnSearchTrainer.Text = "Search";
            btnSearchTrainer.UseVisualStyleBackColor = false;
            btnSearchTrainer.Click += btnSearchTrainer_Click;
            // 
            // btnDeleteTrainer
            // 
            btnDeleteTrainer.BackColor = Color.FromArgb(178, 58, 58);
            btnDeleteTrainer.FlatAppearance.BorderSize = 0;
            btnDeleteTrainer.FlatStyle = FlatStyle.Flat;
            btnDeleteTrainer.ForeColor = Color.White;
            btnDeleteTrainer.Location = new Point(15, 205);
            btnDeleteTrainer.Name = "btnDeleteTrainer";
            btnDeleteTrainer.Size = new Size(130, 35);
            btnDeleteTrainer.TabIndex = 11;
            btnDeleteTrainer.Text = "Delete";
            btnDeleteTrainer.UseVisualStyleBackColor = false;
            btnDeleteTrainer.Click += btnDeleteTrainer_Click;
            // 
            // btnUpdateTrainer
            // 
            btnUpdateTrainer.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdateTrainer.FlatAppearance.BorderSize = 0;
            btnUpdateTrainer.FlatStyle = FlatStyle.Flat;
            btnUpdateTrainer.ForeColor = Color.White;
            btnUpdateTrainer.Location = new Point(160, 160);
            btnUpdateTrainer.Name = "btnUpdateTrainer";
            btnUpdateTrainer.Size = new Size(130, 35);
            btnUpdateTrainer.TabIndex = 10;
            btnUpdateTrainer.Text = "Update";
            btnUpdateTrainer.UseVisualStyleBackColor = false;
            btnUpdateTrainer.Click += btnUpdateTrainer_Click;
            // 
            // btnAddTrainer
            // 
            btnAddTrainer.BackColor = Color.FromArgb(31, 58, 95);
            btnAddTrainer.FlatAppearance.BorderSize = 0;
            btnAddTrainer.FlatStyle = FlatStyle.Flat;
            btnAddTrainer.ForeColor = Color.White;
            btnAddTrainer.Location = new Point(15, 160);
            btnAddTrainer.Name = "btnAddTrainer";
            btnAddTrainer.Size = new Size(130, 35);
            btnAddTrainer.TabIndex = 9;
            btnAddTrainer.Text = "Add";
            btnAddTrainer.UseVisualStyleBackColor = false;
            btnAddTrainer.Click += btnAddTrainer_Click;
            // 
            // txtTrainerSearch
            // 
            txtTrainerSearch.Location = new Point(430, 17);
            txtTrainerSearch.Name = "txtTrainerSearch";
            txtTrainerSearch.Size = new Size(220, 27);
            txtTrainerSearch.TabIndex = 8;
            // 
            // txtTrSalary
            // 
            txtTrSalary.Location = new Point(110, 107);
            txtTrSalary.Name = "txtTrSalary";
            txtTrSalary.Size = new Size(180, 27);
            txtTrSalary.TabIndex = 7;
            // 
            // txtTrAddress
            // 
            txtTrAddress.Location = new Point(110, 62);
            txtTrAddress.Name = "txtTrAddress";
            txtTrAddress.Size = new Size(180, 27);
            txtTrAddress.TabIndex = 6;
            // 
            // txtTrName
            // 
            txtTrName.Location = new Point(110, 17);
            txtTrName.Name = "txtTrName";
            txtTrName.Size = new Size(180, 27);
            txtTrName.TabIndex = 5;
            // 
            // lblTrainerCourses
            // 
            lblTrainerCourses.AutoSize = true;
            lblTrainerCourses.Location = new Point(310, 280);
            lblTrainerCourses.Name = "lblTrainerCourses";
            lblTrainerCourses.Size = new Size(258, 20);
            lblTrainerCourses.TabIndex = 4;
            lblTrainerCourses.Text = "Courses taught by the selected trainer";
            // 
            // lblTrainerSearch
            // 
            lblTrainerSearch.AutoSize = true;
            lblTrainerSearch.Location = new Point(310, 20);
            lblTrainerSearch.Name = "lblTrainerSearch";
            lblTrainerSearch.Size = new Size(114, 20);
            lblTrainerSearch.TabIndex = 3;
            lblTrainerSearch.Text = "Search by name";
            // 
            // lblTrSalary
            // 
            lblTrSalary.AutoSize = true;
            lblTrSalary.Location = new Point(15, 110);
            lblTrSalary.Name = "lblTrSalary";
            lblTrSalary.Size = new Size(49, 20);
            lblTrSalary.TabIndex = 2;
            lblTrSalary.Text = "Salary";
            // 
            // lblTrAddress
            // 
            lblTrAddress.AutoSize = true;
            lblTrAddress.Location = new Point(15, 65);
            lblTrAddress.Name = "lblTrAddress";
            lblTrAddress.Size = new Size(62, 20);
            lblTrAddress.TabIndex = 1;
            lblTrAddress.Text = "Address";
            // 
            // lblTrName
            // 
            lblTrName.AutoSize = true;
            lblTrName.Location = new Point(15, 20);
            lblTrName.Name = "lblTrName";
            lblTrName.Size = new Size(49, 20);
            lblTrName.TabIndex = 0;
            lblTrName.Text = "Name";
            // 
            // tabCourses
            // 
            tabCourses.BackColor = Color.White;
            tabCourses.Controls.Add(dgvCourses);
            tabCourses.Controls.Add(btnSearchCourse);
            tabCourses.Controls.Add(btnDeleteCourse);
            tabCourses.Controls.Add(btnUpdateCourse);
            tabCourses.Controls.Add(btnAddCourse);
            tabCourses.Controls.Add(cmbCrsTrainer);
            tabCourses.Controls.Add(txtCourseSearch);
            tabCourses.Controls.Add(txtCrsFee);
            tabCourses.Controls.Add(txtCrsDescription);
            tabCourses.Controls.Add(txtCrsTitle);
            tabCourses.Controls.Add(lblCourseSearch);
            tabCourses.Controls.Add(lblCrsTrainer);
            tabCourses.Controls.Add(lblCrsFee);
            tabCourses.Controls.Add(lblCrsDescription);
            tabCourses.Controls.Add(lblCrsTitle);
            tabCourses.Location = new Point(4, 29);
            tabCourses.Name = "tabCourses";
            tabCourses.Size = new Size(852, 507);
            tabCourses.TabIndex = 2;
            tabCourses.Text = "Courses";
            // 
            // dgvCourses
            // 
            dgvCourses.AllowUserToAddRows = false;
            dgvCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCourses.BackgroundColor = Color.White;
            dgvCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvCourses.DefaultCellStyle = dataGridViewCellStyle5;
            dgvCourses.EnableHeadersVisualStyles = false;
            dgvCourses.Location = new Point(310, 55);
            dgvCourses.MultiSelect = false;
            dgvCourses.Name = "dgvCourses";
            dgvCourses.ReadOnly = true;
            dgvCourses.RowHeadersVisible = false;
            dgvCourses.RowHeadersWidth = 51;
            dgvCourses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCourses.Size = new Size(530, 430);
            dgvCourses.TabIndex = 14;
            dgvCourses.CellClick += dgvCourses_CellClick;
            // 
            // btnSearchCourse
            // 
            btnSearchCourse.BackColor = Color.FromArgb(31, 58, 95);
            btnSearchCourse.FlatAppearance.BorderSize = 0;
            btnSearchCourse.FlatStyle = FlatStyle.Flat;
            btnSearchCourse.ForeColor = Color.White;
            btnSearchCourse.Location = new Point(665, 14);
            btnSearchCourse.Name = "btnSearchCourse";
            btnSearchCourse.Size = new Size(110, 32);
            btnSearchCourse.TabIndex = 13;
            btnSearchCourse.Text = "Search";
            btnSearchCourse.UseVisualStyleBackColor = false;
            btnSearchCourse.Click += btnSearchCourse_Click;
            // 
            // btnDeleteCourse
            // 
            btnDeleteCourse.BackColor = Color.FromArgb(178, 58, 58);
            btnDeleteCourse.FlatAppearance.BorderSize = 0;
            btnDeleteCourse.FlatStyle = FlatStyle.Flat;
            btnDeleteCourse.ForeColor = Color.White;
            btnDeleteCourse.Location = new Point(15, 250);
            btnDeleteCourse.Name = "btnDeleteCourse";
            btnDeleteCourse.Size = new Size(130, 35);
            btnDeleteCourse.TabIndex = 12;
            btnDeleteCourse.Text = "Delete";
            btnDeleteCourse.UseVisualStyleBackColor = false;
            btnDeleteCourse.Click += btnDeleteCourse_Click;
            // 
            // btnUpdateCourse
            // 
            btnUpdateCourse.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdateCourse.FlatAppearance.BorderSize = 0;
            btnUpdateCourse.FlatStyle = FlatStyle.Flat;
            btnUpdateCourse.ForeColor = Color.White;
            btnUpdateCourse.Location = new Point(160, 205);
            btnUpdateCourse.Name = "btnUpdateCourse";
            btnUpdateCourse.Size = new Size(130, 35);
            btnUpdateCourse.TabIndex = 11;
            btnUpdateCourse.Text = "Update";
            btnUpdateCourse.UseVisualStyleBackColor = false;
            btnUpdateCourse.Click += btnUpdateCourse_Click;
            // 
            // btnAddCourse
            // 
            btnAddCourse.BackColor = Color.FromArgb(31, 58, 95);
            btnAddCourse.FlatAppearance.BorderSize = 0;
            btnAddCourse.FlatStyle = FlatStyle.Flat;
            btnAddCourse.ForeColor = Color.White;
            btnAddCourse.Location = new Point(15, 205);
            btnAddCourse.Name = "btnAddCourse";
            btnAddCourse.Size = new Size(130, 35);
            btnAddCourse.TabIndex = 10;
            btnAddCourse.Text = "Add";
            btnAddCourse.UseVisualStyleBackColor = false;
            btnAddCourse.Click += btnAddCourse_Click;
            // 
            // cmbCrsTrainer
            // 
            cmbCrsTrainer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCrsTrainer.FormattingEnabled = true;
            cmbCrsTrainer.Location = new Point(110, 152);
            cmbCrsTrainer.Name = "cmbCrsTrainer";
            cmbCrsTrainer.Size = new Size(180, 28);
            cmbCrsTrainer.TabIndex = 9;
            // 
            // txtCourseSearch
            // 
            txtCourseSearch.Location = new Point(430, 17);
            txtCourseSearch.Name = "txtCourseSearch";
            txtCourseSearch.Size = new Size(220, 27);
            txtCourseSearch.TabIndex = 8;
            // 
            // txtCrsFee
            // 
            txtCrsFee.Location = new Point(110, 107);
            txtCrsFee.Name = "txtCrsFee";
            txtCrsFee.Size = new Size(180, 27);
            txtCrsFee.TabIndex = 7;
            // 
            // txtCrsDescription
            // 
            txtCrsDescription.Location = new Point(110, 62);
            txtCrsDescription.Name = "txtCrsDescription";
            txtCrsDescription.Size = new Size(180, 27);
            txtCrsDescription.TabIndex = 6;
            // 
            // txtCrsTitle
            // 
            txtCrsTitle.Location = new Point(110, 17);
            txtCrsTitle.Name = "txtCrsTitle";
            txtCrsTitle.Size = new Size(180, 27);
            txtCrsTitle.TabIndex = 5;
            // 
            // lblCourseSearch
            // 
            lblCourseSearch.AutoSize = true;
            lblCourseSearch.Location = new Point(310, 20);
            lblCourseSearch.Name = "lblCourseSearch";
            lblCourseSearch.Size = new Size(103, 20);
            lblCourseSearch.TabIndex = 4;
            lblCourseSearch.Text = "Search by title";
            // 
            // lblCrsTrainer
            // 
            lblCrsTrainer.AutoSize = true;
            lblCrsTrainer.Location = new Point(15, 155);
            lblCrsTrainer.Name = "lblCrsTrainer";
            lblCrsTrainer.Size = new Size(54, 20);
            lblCrsTrainer.TabIndex = 3;
            lblCrsTrainer.Text = "Trainer";
            // 
            // lblCrsFee
            // 
            lblCrsFee.AutoSize = true;
            lblCrsFee.Location = new Point(15, 110);
            lblCrsFee.Name = "lblCrsFee";
            lblCrsFee.Size = new Size(32, 20);
            lblCrsFee.TabIndex = 2;
            lblCrsFee.Text = "Fee";
            // 
            // lblCrsDescription
            // 
            lblCrsDescription.AutoSize = true;
            lblCrsDescription.Location = new Point(15, 65);
            lblCrsDescription.Name = "lblCrsDescription";
            lblCrsDescription.Size = new Size(85, 20);
            lblCrsDescription.TabIndex = 1;
            lblCrsDescription.Text = "Description";
            // 
            // lblCrsTitle
            // 
            lblCrsTitle.AutoSize = true;
            lblCrsTitle.Location = new Point(15, 20);
            lblCrsTitle.Name = "lblCrsTitle";
            lblCrsTitle.Size = new Size(38, 20);
            lblCrsTitle.TabIndex = 0;
            lblCrsTitle.Text = "Title";
            // 
            // tabReports
            // 
            tabReports.BackColor = Color.White;
            tabReports.Controls.Add(dgvReports);
            tabReports.Controls.Add(lblReportTitle);
            tabReports.Controls.Add(btnTopCourse);
            tabReports.Controls.Add(btnPayPerCourse);
            tabReports.Controls.Add(btnRegPerCourse);
            tabReports.Location = new Point(4, 29);
            tabReports.Name = "tabReports";
            tabReports.Size = new Size(852, 507);
            tabReports.TabIndex = 3;
            tabReports.Text = "Reports";
            // 
            // dgvReports
            // 
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.BackgroundColor = Color.White;
            dgvReports.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvReports.DefaultCellStyle = dataGridViewCellStyle6;
            dgvReports.EnableHeadersVisualStyles = false;
            dgvReports.Location = new Point(15, 100);
            dgvReports.Name = "dgvReports";
            dgvReports.ReadOnly = true;
            dgvReports.RowHeadersVisible = false;
            dgvReports.RowHeadersWidth = 51;
            dgvReports.Size = new Size(825, 385);
            dgvReports.TabIndex = 4;
            // 
            // lblReportTitle
            // 
            lblReportTitle.AutoSize = true;
            lblReportTitle.Location = new Point(15, 70);
            lblReportTitle.Name = "lblReportTitle";
            lblReportTitle.Size = new Size(0, 20);
            lblReportTitle.TabIndex = 3;
            // 
            // btnTopCourse
            // 
            btnTopCourse.BackColor = Color.FromArgb(31, 58, 95);
            btnTopCourse.FlatAppearance.BorderSize = 0;
            btnTopCourse.FlatStyle = FlatStyle.Flat;
            btnTopCourse.ForeColor = Color.White;
            btnTopCourse.Location = new Point(555, 15);
            btnTopCourse.Name = "btnTopCourse";
            btnTopCourse.Size = new Size(250, 40);
            btnTopCourse.TabIndex = 2;
            btnTopCourse.Text = "Most registered course";
            btnTopCourse.UseVisualStyleBackColor = false;
            btnTopCourse.Click += btnTopCourse_Click;
            // 
            // btnPayPerCourse
            // 
            btnPayPerCourse.BackColor = Color.FromArgb(31, 58, 95);
            btnPayPerCourse.FlatAppearance.BorderSize = 0;
            btnPayPerCourse.FlatStyle = FlatStyle.Flat;
            btnPayPerCourse.ForeColor = Color.White;
            btnPayPerCourse.Location = new Point(285, 15);
            btnPayPerCourse.Name = "btnPayPerCourse";
            btnPayPerCourse.Size = new Size(250, 40);
            btnPayPerCourse.TabIndex = 1;
            btnPayPerCourse.Text = "Total payments per course";
            btnPayPerCourse.UseVisualStyleBackColor = false;
            btnPayPerCourse.Click += btnPayPerCourse_Click;
            // 
            // btnRegPerCourse
            // 
            btnRegPerCourse.BackColor = Color.FromArgb(31, 58, 95);
            btnRegPerCourse.FlatAppearance.BorderSize = 0;
            btnRegPerCourse.FlatStyle = FlatStyle.Flat;
            btnRegPerCourse.ForeColor = Color.White;
            btnRegPerCourse.Location = new Point(15, 15);
            btnRegPerCourse.Name = "btnRegPerCourse";
            btnRegPerCourse.Size = new Size(250, 40);
            btnRegPerCourse.TabIndex = 0;
            btnRegPerCourse.Text = "Registered trainees per course";
            btnRegPerCourse.UseVisualStyleBackColor = false;
            btnRegPerCourse.Click += btnRegPerCourse_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(882, 630);
            Controls.Add(tabAdmin);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin";
            pnlHeader.ResumeLayout(false);
            tabAdmin.ResumeLayout(false);
            tabSecretaries.ResumeLayout(false);
            tabSecretaries.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSecretaries).EndInit();
            tabTrainers.ResumeLayout(false);
            tabTrainers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrainerCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrainers).EndInit();
            tabCourses.ResumeLayout(false);
            tabCourses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCourses).EndInit();
            tabReports.ResumeLayout(false);
            tabReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReports).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlHeader;
        private Label lblCenterName;
        private Label lblRole;
        private Button btnLogout;
        private TabControl tabAdmin;
        private TabPage tabSecretaries;
        private TabPage tabTrainers;
        private TabPage tabCourses;
        private TabPage tabReports;
        private Button btnUpdateSecretary;
        private Button btnAddSecretary;
        private TextBox txtSecPassword;
        private TextBox txtSecUsername;
        private TextBox txtSecAddress;
        private TextBox txtSecName;
        private Label lblSecPassword;
        private Label lblSecUsername;
        private Label lblSecAddress;
        private Label lblSecName;
        private DataGridView dgvSecretaries;
        private DataGridView dgvTrainerCourses;
        private DataGridView dgvTrainers;
        private Button btnSearchTrainer;
        private Button btnDeleteTrainer;
        private Button btnUpdateTrainer;
        private Button btnAddTrainer;
        private TextBox txtTrainerSearch;
        private TextBox txtTrSalary;
        private TextBox txtTrAddress;
        private TextBox txtTrName;
        private Label lblTrainerCourses;
        private Label lblTrainerSearch;
        private Label lblTrSalary;
        private Label lblTrAddress;
        private Label lblTrName;
        private DataGridView dgvCourses;
        private Button btnSearchCourse;
        private Button btnDeleteCourse;
        private Button btnUpdateCourse;
        private Button btnAddCourse;
        private ComboBox cmbCrsTrainer;
        private TextBox txtCourseSearch;
        private TextBox txtCrsFee;
        private TextBox txtCrsDescription;
        private TextBox txtCrsTitle;
        private Label lblCourseSearch;
        private Label lblCrsTrainer;
        private Label lblCrsFee;
        private Label lblCrsDescription;
        private Label lblCrsTitle;
        private DataGridView dgvReports;
        private Label lblReportTitle;
        private Button btnTopCourse;
        private Button btnPayPerCourse;
        private Button btnRegPerCourse;
    }
}