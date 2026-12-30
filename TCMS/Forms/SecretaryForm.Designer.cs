namespace TCMS.Forms
{
    partial class SecretaryForm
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblCenterName = new Label();
            lblRole = new Label();
            btnLogout = new Button();
            tabSecretary = new TabControl();
            tabTrainees = new TabPage();
            txtTraineeSearch = new TextBox();
            dgvTraineeCourses = new DataGridView();
            dgvTrainees = new DataGridView();
            btnSearchTrainee = new Button();
            btnUpdateTrainee = new Button();
            btnAddTrainee = new Button();
            txtTraineePhone = new TextBox();
            txtTraineeAddress = new TextBox();
            txtTraineeName = new TextBox();
            lblTraineeCourses = new Label();
            lblTraineeSearch = new Label();
            lblTraineePhone = new Label();
            lblTraineeAddress = new Label();
            lblTraineeName = new Label();
            tabGroups = new TabPage();
            dgvGroups = new DataGridView();
            btnUpdateGroup = new Button();
            btnAddGroup = new Button();
            txtGroupRoom = new TextBox();
            lblGroupRoom = new Label();
            txtGroupTime = new TextBox();
            lblGroupTime = new Label();
            btnShowGroups = new Button();
            cmbGroupCourse = new ComboBox();
            lblGroupCourse = new Label();
            tabRegistration = new TabPage();
            dgvRegistered = new DataGridView();
            dtpRegDate = new DateTimePicker();
            btnRegister = new Button();
            btnShowRegistered = new Button();
            cmbRegTrainee = new ComboBox();
            cmbRegCourse = new ComboBox();
            lblRegDate = new Label();
            lblRegTrainee = new Label();
            lblRegCourse = new Label();
            tabAllocation = new TabPage();
            dgvTraineeGroups = new DataGridView();
            dgvGroupTrainees = new DataGridView();
            dgvAllocGroups = new DataGridView();
            dgvUnassigned = new DataGridView();
            btnRemove = new Button();
            btnAssign = new Button();
            btnShowAllocation = new Button();
            cmbAllocCourse = new ComboBox();
            lblTraineeGroups = new Label();
            lblGroupTrainees = new Label();
            lblAllocGroups = new Label();
            lblUnassigned = new Label();
            lblAllocCourse = new Label();
            tabPayments = new TabPage();
            dgvPayments = new DataGridView();
            txtPayAmount = new TextBox();
            dtpPayDate = new DateTimePicker();
            btnAddPayment = new Button();
            btnShowPayments = new Button();
            cmbPayCourse = new ComboBox();
            cmbPayTrainee = new ComboBox();
            lblPayAmount = new Label();
            lblPayDate = new Label();
            lblRemaining = new Label();
            lblPaid = new Label();
            lblFee = new Label();
            lblPayCourse = new Label();
            lblPayTrainee = new Label();
            pnlHeader.SuspendLayout();
            tabSecretary.SuspendLayout();
            tabTrainees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTraineeCourses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrainees).BeginInit();
            tabGroups.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGroups).BeginInit();
            tabRegistration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegistered).BeginInit();
            tabAllocation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTraineeGroups).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvGroupTrainees).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAllocGroups).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUnassigned).BeginInit();
            tabPayments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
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
            lblRole.Text = "Secretary Panel";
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
            // tabSecretary
            // 
            tabSecretary.Controls.Add(tabTrainees);
            tabSecretary.Controls.Add(tabGroups);
            tabSecretary.Controls.Add(tabRegistration);
            tabSecretary.Controls.Add(tabAllocation);
            tabSecretary.Controls.Add(tabPayments);
            tabSecretary.Location = new Point(10, 80);
            tabSecretary.Name = "tabSecretary";
            tabSecretary.SelectedIndex = 0;
            tabSecretary.Size = new Size(860, 540);
            tabSecretary.TabIndex = 0;
            // 
            // tabTrainees
            // 
            tabTrainees.BackColor = Color.White;
            tabTrainees.Controls.Add(txtTraineeSearch);
            tabTrainees.Controls.Add(dgvTraineeCourses);
            tabTrainees.Controls.Add(dgvTrainees);
            tabTrainees.Controls.Add(btnSearchTrainee);
            tabTrainees.Controls.Add(btnUpdateTrainee);
            tabTrainees.Controls.Add(btnAddTrainee);
            tabTrainees.Controls.Add(txtTraineePhone);
            tabTrainees.Controls.Add(txtTraineeAddress);
            tabTrainees.Controls.Add(txtTraineeName);
            tabTrainees.Controls.Add(lblTraineeCourses);
            tabTrainees.Controls.Add(lblTraineeSearch);
            tabTrainees.Controls.Add(lblTraineePhone);
            tabTrainees.Controls.Add(lblTraineeAddress);
            tabTrainees.Controls.Add(lblTraineeName);
            tabTrainees.Location = new Point(4, 29);
            tabTrainees.Name = "tabTrainees";
            tabTrainees.Padding = new Padding(3);
            tabTrainees.Size = new Size(852, 507);
            tabTrainees.TabIndex = 0;
            tabTrainees.Text = "Trainees";
            // 
            // txtTraineeSearch
            // 
            txtTraineeSearch.Location = new Point(430, 17);
            txtTraineeSearch.Name = "txtTraineeSearch";
            txtTraineeSearch.Size = new Size(220, 27);
            txtTraineeSearch.TabIndex = 14;
            // 
            // dgvTraineeCourses
            // 
            dgvTraineeCourses.AllowUserToAddRows = false;
            dgvTraineeCourses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTraineeCourses.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(31, 58, 95);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvTraineeCourses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTraineeCourses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTraineeCourses.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTraineeCourses.EnableHeadersVisualStyles = false;
            dgvTraineeCourses.Location = new Point(310, 305);
            dgvTraineeCourses.Name = "dgvTraineeCourses";
            dgvTraineeCourses.ReadOnly = true;
            dgvTraineeCourses.RowHeadersVisible = false;
            dgvTraineeCourses.RowHeadersWidth = 51;
            dgvTraineeCourses.Size = new Size(530, 180);
            dgvTraineeCourses.TabIndex = 13;
            // 
            // dgvTrainees
            // 
            dgvTrainees.AllowUserToAddRows = false;
            dgvTrainees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrainees.BackgroundColor = Color.White;
            dgvTrainees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTrainees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTrainees.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTrainees.EnableHeadersVisualStyles = false;
            dgvTrainees.Location = new Point(310, 55);
            dgvTrainees.MultiSelect = false;
            dgvTrainees.Name = "dgvTrainees";
            dgvTrainees.ReadOnly = true;
            dgvTrainees.RowHeadersVisible = false;
            dgvTrainees.RowHeadersWidth = 51;
            dgvTrainees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrainees.Size = new Size(530, 210);
            dgvTrainees.TabIndex = 12;
            dgvTrainees.CellClick += dgvTrainees_CellClick;
            // 
            // btnSearchTrainee
            // 
            btnSearchTrainee.BackColor = Color.FromArgb(31, 58, 95);
            btnSearchTrainee.FlatAppearance.BorderSize = 0;
            btnSearchTrainee.FlatStyle = FlatStyle.Flat;
            btnSearchTrainee.ForeColor = Color.White;
            btnSearchTrainee.Location = new Point(665, 14);
            btnSearchTrainee.Name = "btnSearchTrainee";
            btnSearchTrainee.Size = new Size(110, 32);
            btnSearchTrainee.TabIndex = 11;
            btnSearchTrainee.Text = "Search";
            btnSearchTrainee.UseVisualStyleBackColor = false;
            btnSearchTrainee.Click += btnSearchTrainee_Click;
            // 
            // btnUpdateTrainee
            // 
            btnUpdateTrainee.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdateTrainee.FlatAppearance.BorderSize = 0;
            btnUpdateTrainee.FlatStyle = FlatStyle.Flat;
            btnUpdateTrainee.ForeColor = Color.White;
            btnUpdateTrainee.Location = new Point(160, 160);
            btnUpdateTrainee.Name = "btnUpdateTrainee";
            btnUpdateTrainee.Size = new Size(130, 35);
            btnUpdateTrainee.TabIndex = 10;
            btnUpdateTrainee.Text = "Update";
            btnUpdateTrainee.UseVisualStyleBackColor = false;
            btnUpdateTrainee.Click += btnUpdateTrainee_Click;
            // 
            // btnAddTrainee
            // 
            btnAddTrainee.BackColor = Color.FromArgb(31, 58, 95);
            btnAddTrainee.FlatAppearance.BorderSize = 0;
            btnAddTrainee.FlatStyle = FlatStyle.Flat;
            btnAddTrainee.ForeColor = Color.White;
            btnAddTrainee.Location = new Point(15, 160);
            btnAddTrainee.Name = "btnAddTrainee";
            btnAddTrainee.Size = new Size(130, 35);
            btnAddTrainee.TabIndex = 9;
            btnAddTrainee.Text = "Add";
            btnAddTrainee.UseVisualStyleBackColor = false;
            btnAddTrainee.Click += btnAddTrainee_Click;
            // 
            // txtTraineePhone
            // 
            txtTraineePhone.Location = new Point(110, 107);
            txtTraineePhone.Name = "txtTraineePhone";
            txtTraineePhone.Size = new Size(180, 27);
            txtTraineePhone.TabIndex = 7;
            // 
            // txtTraineeAddress
            // 
            txtTraineeAddress.Location = new Point(110, 62);
            txtTraineeAddress.Name = "txtTraineeAddress";
            txtTraineeAddress.Size = new Size(180, 27);
            txtTraineeAddress.TabIndex = 6;
            // 
            // txtTraineeName
            // 
            txtTraineeName.Location = new Point(110, 17);
            txtTraineeName.Name = "txtTraineeName";
            txtTraineeName.Size = new Size(180, 27);
            txtTraineeName.TabIndex = 5;
            // 
            // lblTraineeCourses
            // 
            lblTraineeCourses.AutoSize = true;
            lblTraineeCourses.Location = new Point(310, 280);
            lblTraineeCourses.Name = "lblTraineeCourses";
            lblTraineeCourses.Size = new Size(285, 20);
            lblTraineeCourses.TabIndex = 4;
            lblTraineeCourses.Text = "Courses registered by the selected trainee";
            // 
            // lblTraineeSearch
            // 
            lblTraineeSearch.AutoSize = true;
            lblTraineeSearch.Location = new Point(310, 20);
            lblTraineeSearch.Name = "lblTraineeSearch";
            lblTraineeSearch.Size = new Size(114, 20);
            lblTraineeSearch.TabIndex = 3;
            lblTraineeSearch.Text = "Search by name";
            // 
            // lblTraineePhone
            // 
            lblTraineePhone.AutoSize = true;
            lblTraineePhone.Location = new Point(15, 110);
            lblTraineePhone.Name = "lblTraineePhone";
            lblTraineePhone.Size = new Size(50, 20);
            lblTraineePhone.TabIndex = 2;
            lblTraineePhone.Text = "Phone";
            // 
            // lblTraineeAddress
            // 
            lblTraineeAddress.AutoSize = true;
            lblTraineeAddress.Location = new Point(15, 65);
            lblTraineeAddress.Name = "lblTraineeAddress";
            lblTraineeAddress.Size = new Size(62, 20);
            lblTraineeAddress.TabIndex = 1;
            lblTraineeAddress.Text = "Address";
            // 
            // lblTraineeName
            // 
            lblTraineeName.AutoSize = true;
            lblTraineeName.Location = new Point(15, 20);
            lblTraineeName.Name = "lblTraineeName";
            lblTraineeName.Size = new Size(49, 20);
            lblTraineeName.TabIndex = 0;
            lblTraineeName.Text = "Name";
            // 
            // tabGroups
            // 
            tabGroups.BackColor = Color.White;
            tabGroups.Controls.Add(dgvGroups);
            tabGroups.Controls.Add(btnUpdateGroup);
            tabGroups.Controls.Add(btnAddGroup);
            tabGroups.Controls.Add(txtGroupRoom);
            tabGroups.Controls.Add(lblGroupRoom);
            tabGroups.Controls.Add(txtGroupTime);
            tabGroups.Controls.Add(lblGroupTime);
            tabGroups.Controls.Add(btnShowGroups);
            tabGroups.Controls.Add(cmbGroupCourse);
            tabGroups.Controls.Add(lblGroupCourse);
            tabGroups.Location = new Point(4, 29);
            tabGroups.Name = "tabGroups";
            tabGroups.Padding = new Padding(3);
            tabGroups.Size = new Size(852, 507);
            tabGroups.TabIndex = 1;
            tabGroups.Text = "Training Groups";
            // 
            // dgvGroups
            // 
            dgvGroups.AllowUserToAddRows = false;
            dgvGroups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGroups.BackgroundColor = Color.White;
            dgvGroups.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvGroups.DefaultCellStyle = dataGridViewCellStyle4;
            dgvGroups.EnableHeadersVisualStyles = false;
            dgvGroups.Location = new Point(310, 17);
            dgvGroups.MultiSelect = false;
            dgvGroups.Name = "dgvGroups";
            dgvGroups.ReadOnly = true;
            dgvGroups.RowHeadersVisible = false;
            dgvGroups.RowHeadersWidth = 51;
            dgvGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGroups.Size = new Size(530, 468);
            dgvGroups.TabIndex = 9;
            dgvGroups.CellClick += dgvGroups_CellClick;
            // 
            // btnUpdateGroup
            // 
            btnUpdateGroup.BackColor = Color.FromArgb(31, 58, 95);
            btnUpdateGroup.FlatAppearance.BorderSize = 0;
            btnUpdateGroup.FlatStyle = FlatStyle.Flat;
            btnUpdateGroup.ForeColor = Color.White;
            btnUpdateGroup.Location = new Point(160, 205);
            btnUpdateGroup.Name = "btnUpdateGroup";
            btnUpdateGroup.Size = new Size(130, 35);
            btnUpdateGroup.TabIndex = 8;
            btnUpdateGroup.Text = "Update";
            btnUpdateGroup.UseVisualStyleBackColor = false;
            btnUpdateGroup.Click += btnUpdateGroup_Click;
            // 
            // btnAddGroup
            // 
            btnAddGroup.BackColor = Color.FromArgb(31, 58, 95);
            btnAddGroup.FlatAppearance.BorderSize = 0;
            btnAddGroup.FlatStyle = FlatStyle.Flat;
            btnAddGroup.ForeColor = Color.White;
            btnAddGroup.Location = new Point(15, 205);
            btnAddGroup.Name = "btnAddGroup";
            btnAddGroup.Size = new Size(130, 35);
            btnAddGroup.TabIndex = 7;
            btnAddGroup.Text = "Add";
            btnAddGroup.UseVisualStyleBackColor = false;
            btnAddGroup.Click += btnAddGroup_Click;
            // 
            // txtGroupRoom
            // 
            txtGroupRoom.Location = new Point(110, 157);
            txtGroupRoom.Name = "txtGroupRoom";
            txtGroupRoom.Size = new Size(180, 27);
            txtGroupRoom.TabIndex = 6;
            // 
            // lblGroupRoom
            // 
            lblGroupRoom.AutoSize = true;
            lblGroupRoom.Location = new Point(15, 160);
            lblGroupRoom.Name = "lblGroupRoom";
            lblGroupRoom.Size = new Size(49, 20);
            lblGroupRoom.TabIndex = 5;
            lblGroupRoom.Text = "Room";
            // 
            // txtGroupTime
            // 
            txtGroupTime.Location = new Point(110, 112);
            txtGroupTime.Name = "txtGroupTime";
            txtGroupTime.Size = new Size(180, 27);
            txtGroupTime.TabIndex = 4;
            // 
            // lblGroupTime
            // 
            lblGroupTime.AutoSize = true;
            lblGroupTime.Location = new Point(15, 115);
            lblGroupTime.Name = "lblGroupTime";
            lblGroupTime.Size = new Size(42, 20);
            lblGroupTime.TabIndex = 3;
            lblGroupTime.Text = "Time";
            // 
            // btnShowGroups
            // 
            btnShowGroups.BackColor = Color.FromArgb(31, 58, 95);
            btnShowGroups.FlatAppearance.BorderSize = 0;
            btnShowGroups.FlatStyle = FlatStyle.Flat;
            btnShowGroups.ForeColor = Color.White;
            btnShowGroups.Location = new Point(110, 55);
            btnShowGroups.Name = "btnShowGroups";
            btnShowGroups.Size = new Size(180, 35);
            btnShowGroups.TabIndex = 2;
            btnShowGroups.Text = "Show Groups";
            btnShowGroups.UseVisualStyleBackColor = false;
            btnShowGroups.Click += btnShowGroups_Click;
            // 
            // cmbGroupCourse
            // 
            cmbGroupCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGroupCourse.FormattingEnabled = true;
            cmbGroupCourse.Location = new Point(110, 17);
            cmbGroupCourse.Name = "cmbGroupCourse";
            cmbGroupCourse.Size = new Size(180, 28);
            cmbGroupCourse.TabIndex = 1;
            // 
            // lblGroupCourse
            // 
            lblGroupCourse.AutoSize = true;
            lblGroupCourse.Location = new Point(15, 20);
            lblGroupCourse.Name = "lblGroupCourse";
            lblGroupCourse.Size = new Size(54, 20);
            lblGroupCourse.TabIndex = 0;
            lblGroupCourse.Text = "Course";
            // 
            // tabRegistration
            // 
            tabRegistration.BackColor = Color.White;
            tabRegistration.Controls.Add(dgvRegistered);
            tabRegistration.Controls.Add(dtpRegDate);
            tabRegistration.Controls.Add(btnRegister);
            tabRegistration.Controls.Add(btnShowRegistered);
            tabRegistration.Controls.Add(cmbRegTrainee);
            tabRegistration.Controls.Add(cmbRegCourse);
            tabRegistration.Controls.Add(lblRegDate);
            tabRegistration.Controls.Add(lblRegTrainee);
            tabRegistration.Controls.Add(lblRegCourse);
            tabRegistration.Location = new Point(4, 29);
            tabRegistration.Name = "tabRegistration";
            tabRegistration.Size = new Size(852, 507);
            tabRegistration.TabIndex = 2;
            tabRegistration.Text = "Registration";
            // 
            // dgvRegistered
            // 
            dgvRegistered.AllowUserToAddRows = false;
            dgvRegistered.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistered.BackgroundColor = Color.White;
            dgvRegistered.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRegistered.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle5.SelectionForeColor = Color.Black;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvRegistered.DefaultCellStyle = dataGridViewCellStyle5;
            dgvRegistered.EnableHeadersVisualStyles = false;
            dgvRegistered.Location = new Point(310, 17);
            dgvRegistered.Name = "dgvRegistered";
            dgvRegistered.ReadOnly = true;
            dgvRegistered.RowHeadersVisible = false;
            dgvRegistered.RowHeadersWidth = 51;
            dgvRegistered.Size = new Size(530, 468);
            dgvRegistered.TabIndex = 8;
            // 
            // dtpRegDate
            // 
            dtpRegDate.Format = DateTimePickerFormat.Short;
            dtpRegDate.Location = new Point(110, 157);
            dtpRegDate.Name = "dtpRegDate";
            dtpRegDate.Size = new Size(180, 27);
            dtpRegDate.TabIndex = 7;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(31, 58, 95);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(110, 205);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(180, 35);
            btnRegister.TabIndex = 6;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnShowRegistered
            // 
            btnShowRegistered.BackColor = Color.FromArgb(31, 58, 95);
            btnShowRegistered.FlatAppearance.BorderSize = 0;
            btnShowRegistered.FlatStyle = FlatStyle.Flat;
            btnShowRegistered.ForeColor = Color.White;
            btnShowRegistered.Location = new Point(110, 55);
            btnShowRegistered.Name = "btnShowRegistered";
            btnShowRegistered.Size = new Size(180, 35);
            btnShowRegistered.TabIndex = 5;
            btnShowRegistered.Text = "Show Registered";
            btnShowRegistered.UseVisualStyleBackColor = false;
            btnShowRegistered.Click += btnShowRegistered_Click;
            // 
            // cmbRegTrainee
            // 
            cmbRegTrainee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegTrainee.FormattingEnabled = true;
            cmbRegTrainee.Location = new Point(110, 112);
            cmbRegTrainee.Name = "cmbRegTrainee";
            cmbRegTrainee.Size = new Size(180, 28);
            cmbRegTrainee.TabIndex = 4;
            // 
            // cmbRegCourse
            // 
            cmbRegCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegCourse.FormattingEnabled = true;
            cmbRegCourse.Location = new Point(110, 17);
            cmbRegCourse.Name = "cmbRegCourse";
            cmbRegCourse.Size = new Size(180, 28);
            cmbRegCourse.TabIndex = 3;
            // 
            // lblRegDate
            // 
            lblRegDate.AutoSize = true;
            lblRegDate.Location = new Point(15, 160);
            lblRegDate.Name = "lblRegDate";
            lblRegDate.Size = new Size(41, 20);
            lblRegDate.TabIndex = 2;
            lblRegDate.Text = "Date";
            // 
            // lblRegTrainee
            // 
            lblRegTrainee.AutoSize = true;
            lblRegTrainee.Location = new Point(15, 115);
            lblRegTrainee.Name = "lblRegTrainee";
            lblRegTrainee.Size = new Size(57, 20);
            lblRegTrainee.TabIndex = 1;
            lblRegTrainee.Text = "Trainee";
            // 
            // lblRegCourse
            // 
            lblRegCourse.AutoSize = true;
            lblRegCourse.Location = new Point(15, 20);
            lblRegCourse.Name = "lblRegCourse";
            lblRegCourse.Size = new Size(54, 20);
            lblRegCourse.TabIndex = 0;
            lblRegCourse.Text = "Course";
            // 
            // tabAllocation
            // 
            tabAllocation.BackColor = Color.White;
            tabAllocation.Controls.Add(dgvTraineeGroups);
            tabAllocation.Controls.Add(dgvGroupTrainees);
            tabAllocation.Controls.Add(dgvAllocGroups);
            tabAllocation.Controls.Add(dgvUnassigned);
            tabAllocation.Controls.Add(btnRemove);
            tabAllocation.Controls.Add(btnAssign);
            tabAllocation.Controls.Add(btnShowAllocation);
            tabAllocation.Controls.Add(cmbAllocCourse);
            tabAllocation.Controls.Add(lblTraineeGroups);
            tabAllocation.Controls.Add(lblGroupTrainees);
            tabAllocation.Controls.Add(lblAllocGroups);
            tabAllocation.Controls.Add(lblUnassigned);
            tabAllocation.Controls.Add(lblAllocCourse);
            tabAllocation.Location = new Point(4, 29);
            tabAllocation.Name = "tabAllocation";
            tabAllocation.Size = new Size(852, 507);
            tabAllocation.TabIndex = 3;
            tabAllocation.Text = "Group Allocation";
            // 
            // dgvTraineeGroups
            // 
            dgvTraineeGroups.AllowUserToAddRows = false;
            dgvTraineeGroups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTraineeGroups.BackgroundColor = Color.White;
            dgvTraineeGroups.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTraineeGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvTraineeGroups.DefaultCellStyle = dataGridViewCellStyle6;
            dgvTraineeGroups.EnableHeadersVisualStyles = false;
            dgvTraineeGroups.Location = new Point(435, 320);
            dgvTraineeGroups.MultiSelect = false;
            dgvTraineeGroups.Name = "dgvTraineeGroups";
            dgvTraineeGroups.ReadOnly = true;
            dgvTraineeGroups.RowHeadersVisible = false;
            dgvTraineeGroups.RowHeadersWidth = 51;
            dgvTraineeGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTraineeGroups.Size = new Size(405, 165);
            dgvTraineeGroups.TabIndex = 12;
            // 
            // dgvGroupTrainees
            // 
            dgvGroupTrainees.AllowUserToAddRows = false;
            dgvGroupTrainees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGroupTrainees.BackgroundColor = Color.White;
            dgvGroupTrainees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvGroupTrainees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle7.SelectionForeColor = Color.Black;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvGroupTrainees.DefaultCellStyle = dataGridViewCellStyle7;
            dgvGroupTrainees.EnableHeadersVisualStyles = false;
            dgvGroupTrainees.Location = new Point(15, 320);
            dgvGroupTrainees.MultiSelect = false;
            dgvGroupTrainees.Name = "dgvGroupTrainees";
            dgvGroupTrainees.ReadOnly = true;
            dgvGroupTrainees.RowHeadersVisible = false;
            dgvGroupTrainees.RowHeadersWidth = 51;
            dgvGroupTrainees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGroupTrainees.Size = new Size(400, 165);
            dgvGroupTrainees.TabIndex = 11;
            dgvGroupTrainees.CellClick += dgvGroupTrainees_CellClick;
            // 
            // dgvAllocGroups
            // 
            dgvAllocGroups.AllowUserToAddRows = false;
            dgvAllocGroups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllocGroups.BackgroundColor = Color.White;
            dgvAllocGroups.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllocGroups.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle8.SelectionForeColor = Color.Black;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvAllocGroups.DefaultCellStyle = dataGridViewCellStyle8;
            dgvAllocGroups.EnableHeadersVisualStyles = false;
            dgvAllocGroups.Location = new Point(435, 85);
            dgvAllocGroups.MultiSelect = false;
            dgvAllocGroups.Name = "dgvAllocGroups";
            dgvAllocGroups.ReadOnly = true;
            dgvAllocGroups.RowHeadersVisible = false;
            dgvAllocGroups.RowHeadersWidth = 51;
            dgvAllocGroups.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllocGroups.Size = new Size(405, 150);
            dgvAllocGroups.TabIndex = 10;
            dgvAllocGroups.CellClick += dgvAllocGroups_CellClick;
            // 
            // dgvUnassigned
            // 
            dgvUnassigned.AllowUserToAddRows = false;
            dgvUnassigned.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUnassigned.BackgroundColor = Color.White;
            dgvUnassigned.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUnassigned.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle9.SelectionForeColor = Color.Black;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvUnassigned.DefaultCellStyle = dataGridViewCellStyle9;
            dgvUnassigned.EnableHeadersVisualStyles = false;
            dgvUnassigned.Location = new Point(15, 85);
            dgvUnassigned.MultiSelect = false;
            dgvUnassigned.Name = "dgvUnassigned";
            dgvUnassigned.ReadOnly = true;
            dgvUnassigned.RowHeadersVisible = false;
            dgvUnassigned.RowHeadersWidth = 51;
            dgvUnassigned.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUnassigned.Size = new Size(400, 150);
            dgvUnassigned.TabIndex = 9;
            dgvUnassigned.CellClick += dgvUnassigned_CellClick;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(178, 58, 58);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(225, 245);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(190, 35);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "Remove from group";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAssign
            // 
            btnAssign.BackColor = Color.FromArgb(31, 58, 95);
            btnAssign.FlatAppearance.BorderSize = 0;
            btnAssign.FlatStyle = FlatStyle.Flat;
            btnAssign.ForeColor = Color.White;
            btnAssign.Location = new Point(15, 245);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(190, 35);
            btnAssign.TabIndex = 7;
            btnAssign.Text = "Assign to group";
            btnAssign.UseVisualStyleBackColor = false;
            btnAssign.Click += btnAssign_Click;
            // 
            // btnShowAllocation
            // 
            btnShowAllocation.BackColor = Color.FromArgb(31, 58, 95);
            btnShowAllocation.FlatAppearance.BorderSize = 0;
            btnShowAllocation.FlatStyle = FlatStyle.Flat;
            btnShowAllocation.ForeColor = Color.White;
            btnShowAllocation.Location = new Point(315, 14);
            btnShowAllocation.Name = "btnShowAllocation";
            btnShowAllocation.Size = new Size(100, 32);
            btnShowAllocation.TabIndex = 6;
            btnShowAllocation.Text = "Show";
            btnShowAllocation.UseVisualStyleBackColor = false;
            btnShowAllocation.Click += btnShowAllocation_Click;
            // 
            // cmbAllocCourse
            // 
            cmbAllocCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAllocCourse.FormattingEnabled = true;
            cmbAllocCourse.Location = new Point(80, 17);
            cmbAllocCourse.Name = "cmbAllocCourse";
            cmbAllocCourse.Size = new Size(220, 28);
            cmbAllocCourse.TabIndex = 5;
            // 
            // lblTraineeGroups
            // 
            lblTraineeGroups.AutoSize = true;
            lblTraineeGroups.Location = new Point(435, 295);
            lblTraineeGroups.Name = "lblTraineeGroups";
            lblTraineeGroups.Size = new Size(208, 20);
            lblTraineeGroups.TabIndex = 4;
            lblTraineeGroups.Text = "Groups of the selected trainee";
            // 
            // lblGroupTrainees
            // 
            lblGroupTrainees.AutoSize = true;
            lblGroupTrainees.Location = new Point(15, 295);
            lblGroupTrainees.Name = "lblGroupTrainees";
            lblGroupTrainees.Size = new Size(207, 20);
            lblGroupTrainees.TabIndex = 3;
            lblGroupTrainees.Text = "Trainees in the selected group";
            // 
            // lblAllocGroups
            // 
            lblAllocGroups.AutoSize = true;
            lblAllocGroups.Location = new Point(435, 60);
            lblAllocGroups.Name = "lblAllocGroups";
            lblAllocGroups.Size = new Size(104, 20);
            lblAllocGroups.TabIndex = 2;
            lblAllocGroups.Text = "Course groups";
            // 
            // lblUnassigned
            // 
            lblUnassigned.AutoSize = true;
            lblUnassigned.Location = new Point(15, 60);
            lblUnassigned.Name = "lblUnassigned";
            lblUnassigned.Size = new Size(173, 20);
            lblUnassigned.TabIndex = 1;
            lblUnassigned.Text = "Trainees without a group";
            // 
            // lblAllocCourse
            // 
            lblAllocCourse.AutoSize = true;
            lblAllocCourse.Location = new Point(15, 20);
            lblAllocCourse.Name = "lblAllocCourse";
            lblAllocCourse.Size = new Size(54, 20);
            lblAllocCourse.TabIndex = 0;
            lblAllocCourse.Text = "Course";
            // 
            // tabPayments
            // 
            tabPayments.BackColor = Color.White;
            tabPayments.Controls.Add(dgvPayments);
            tabPayments.Controls.Add(txtPayAmount);
            tabPayments.Controls.Add(dtpPayDate);
            tabPayments.Controls.Add(btnAddPayment);
            tabPayments.Controls.Add(btnShowPayments);
            tabPayments.Controls.Add(cmbPayCourse);
            tabPayments.Controls.Add(cmbPayTrainee);
            tabPayments.Controls.Add(lblPayAmount);
            tabPayments.Controls.Add(lblPayDate);
            tabPayments.Controls.Add(lblRemaining);
            tabPayments.Controls.Add(lblPaid);
            tabPayments.Controls.Add(lblFee);
            tabPayments.Controls.Add(lblPayCourse);
            tabPayments.Controls.Add(lblPayTrainee);
            tabPayments.Location = new Point(4, 29);
            tabPayments.Name = "tabPayments";
            tabPayments.Size = new Size(852, 507);
            tabPayments.TabIndex = 4;
            tabPayments.Text = "Payments";
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle10.ForeColor = Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(214, 226, 241);
            dataGridViewCellStyle10.SelectionForeColor = Color.Black;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvPayments.DefaultCellStyle = dataGridViewCellStyle10;
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.Location = new Point(310, 17);
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersVisible = false;
            dgvPayments.RowHeadersWidth = 51;
            dgvPayments.Size = new Size(530, 468);
            dgvPayments.TabIndex = 13;
            // 
            // txtPayAmount
            // 
            txtPayAmount.Location = new Point(110, 312);
            txtPayAmount.Name = "txtPayAmount";
            txtPayAmount.Size = new Size(180, 27);
            txtPayAmount.TabIndex = 12;
            // 
            // dtpPayDate
            // 
            dtpPayDate.Format = DateTimePickerFormat.Short;
            dtpPayDate.Location = new Point(110, 267);
            dtpPayDate.Name = "dtpPayDate";
            dtpPayDate.Size = new Size(180, 27);
            dtpPayDate.TabIndex = 11;
            // 
            // btnAddPayment
            // 
            btnAddPayment.BackColor = Color.FromArgb(31, 58, 95);
            btnAddPayment.FlatAppearance.BorderSize = 0;
            btnAddPayment.FlatStyle = FlatStyle.Flat;
            btnAddPayment.ForeColor = Color.White;
            btnAddPayment.Location = new Point(110, 355);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(180, 35);
            btnAddPayment.TabIndex = 10;
            btnAddPayment.Text = "Add Payment";
            btnAddPayment.UseVisualStyleBackColor = false;
            btnAddPayment.Click += btnAddPayment_Click;
            // 
            // btnShowPayments
            // 
            btnShowPayments.BackColor = Color.FromArgb(31, 58, 95);
            btnShowPayments.FlatAppearance.BorderSize = 0;
            btnShowPayments.FlatStyle = FlatStyle.Flat;
            btnShowPayments.ForeColor = Color.White;
            btnShowPayments.Location = new Point(110, 102);
            btnShowPayments.Name = "btnShowPayments";
            btnShowPayments.Size = new Size(180, 35);
            btnShowPayments.TabIndex = 9;
            btnShowPayments.Text = "Show Payments";
            btnShowPayments.UseVisualStyleBackColor = false;
            btnShowPayments.Click += btnShowPayments_Click;
            // 
            // cmbPayCourse
            // 
            cmbPayCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayCourse.FormattingEnabled = true;
            cmbPayCourse.Location = new Point(110, 62);
            cmbPayCourse.Name = "cmbPayCourse";
            cmbPayCourse.Size = new Size(180, 28);
            cmbPayCourse.TabIndex = 8;
            // 
            // cmbPayTrainee
            // 
            cmbPayTrainee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayTrainee.FormattingEnabled = true;
            cmbPayTrainee.Location = new Point(110, 17);
            cmbPayTrainee.Name = "cmbPayTrainee";
            cmbPayTrainee.Size = new Size(180, 28);
            cmbPayTrainee.TabIndex = 7;
            // 
            // lblPayAmount
            // 
            lblPayAmount.AutoSize = true;
            lblPayAmount.Location = new Point(15, 315);
            lblPayAmount.Name = "lblPayAmount";
            lblPayAmount.Size = new Size(62, 20);
            lblPayAmount.TabIndex = 6;
            lblPayAmount.Text = "Amount";
            // 
            // lblPayDate
            // 
            lblPayDate.AutoSize = true;
            lblPayDate.Location = new Point(15, 270);
            lblPayDate.Name = "lblPayDate";
            lblPayDate.Size = new Size(41, 20);
            lblPayDate.TabIndex = 5;
            lblPayDate.Text = "Date";
            // 
            // lblRemaining
            // 
            lblRemaining.AutoSize = true;
            lblRemaining.Location = new Point(15, 220);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(83, 20);
            lblRemaining.TabIndex = 4;
            lblRemaining.Text = "Remaining:";
            // 
            // lblPaid
            // 
            lblPaid.AutoSize = true;
            lblPaid.Location = new Point(15, 190);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(79, 20);
            lblPaid.TabIndex = 3;
            lblPaid.Text = "Total paid:";
            // 
            // lblFee
            // 
            lblFee.AutoSize = true;
            lblFee.Location = new Point(15, 160);
            lblFee.Name = "lblFee";
            lblFee.Size = new Size(82, 20);
            lblFee.TabIndex = 2;
            lblFee.Text = "Course fee:";
            // 
            // lblPayCourse
            // 
            lblPayCourse.AutoSize = true;
            lblPayCourse.Location = new Point(15, 65);
            lblPayCourse.Name = "lblPayCourse";
            lblPayCourse.Size = new Size(54, 20);
            lblPayCourse.TabIndex = 1;
            lblPayCourse.Text = "Course";
            // 
            // lblPayTrainee
            // 
            lblPayTrainee.AutoSize = true;
            lblPayTrainee.Location = new Point(15, 20);
            lblPayTrainee.Name = "lblPayTrainee";
            lblPayTrainee.Size = new Size(57, 20);
            lblPayTrainee.TabIndex = 0;
            lblPayTrainee.Text = "Trainee";
            // 
            // SecretaryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(882, 630);
            Controls.Add(tabSecretary);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SecretaryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Secretary";
            pnlHeader.ResumeLayout(false);
            tabSecretary.ResumeLayout(false);
            tabTrainees.ResumeLayout(false);
            tabTrainees.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTraineeCourses).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrainees).EndInit();
            tabGroups.ResumeLayout(false);
            tabGroups.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGroups).EndInit();
            tabRegistration.ResumeLayout(false);
            tabRegistration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRegistered).EndInit();
            tabAllocation.ResumeLayout(false);
            tabAllocation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTraineeGroups).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvGroupTrainees).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAllocGroups).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUnassigned).EndInit();
            tabPayments.ResumeLayout(false);
            tabPayments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnlHeader;
        private Label lblCenterName;
        private Label lblRole;
        private Button btnLogout;
        private TabControl tabSecretary;
        private TabPage tabTrainees;
        private TabPage tabGroups;
        private TabPage tabRegistration;
        private TabPage tabAllocation;
        private TabPage tabPayments;
        private DataGridView dgvTraineeCourses;
        private DataGridView dgvTrainees;
        private Button btnSearchTrainee;
        private Button btnUpdateTrainee;
        private Button btnAddTrainee;
        private TextBox txtTraineePhone;
        private TextBox txtTraineeAddress;
        private TextBox txtTraineeName;
        private Label lblTraineeCourses;
        private Label lblTraineeSearch;
        private Label lblTraineePhone;
        private Label lblTraineeAddress;
        private Label lblTraineeName;
        private TextBox txtTraineeSearch;
        private DataGridView dgvGroups;
        private Button btnUpdateGroup;
        private Button btnAddGroup;
        private TextBox txtGroupRoom;
        private Label lblGroupRoom;
        private TextBox txtGroupTime;
        private Label lblGroupTime;
        private Button btnShowGroups;
        private ComboBox cmbGroupCourse;
        private Label lblGroupCourse;
        private DataGridView dgvRegistered;
        private DateTimePicker dtpRegDate;
        private Button btnRegister;
        private Button btnShowRegistered;
        private ComboBox cmbRegTrainee;
        private ComboBox cmbRegCourse;
        private Label lblRegDate;
        private Label lblRegTrainee;
        private Label lblRegCourse;
        private Label lblUnassigned;
        private Label lblAllocCourse;
        private DataGridView dgvTraineeGroups;
        private DataGridView dgvGroupTrainees;
        private DataGridView dgvAllocGroups;
        private DataGridView dgvUnassigned;
        private Button btnRemove;
        private Button btnAssign;
        private Button btnShowAllocation;
        private ComboBox cmbAllocCourse;
        private Label lblTraineeGroups;
        private Label lblGroupTrainees;
        private Label lblAllocGroups;
        private DateTimePicker dtpPayDate;
        private Button btnAddPayment;
        private Button btnShowPayments;
        private ComboBox cmbPayCourse;
        private ComboBox cmbPayTrainee;
        private Label lblPayAmount;
        private Label lblPayDate;
        private Label lblRemaining;
        private Label lblPaid;
        private Label lblFee;
        private Label lblPayCourse;
        private Label lblPayTrainee;
        private DataGridView dgvPayments;
        private TextBox txtPayAmount;
    }
}